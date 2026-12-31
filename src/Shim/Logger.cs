using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace ManagedCommon
{
    /// <summary>
    /// Stand-in for PowerToys ManagedCommon.Logger. Writes to %LOCALAPPDATA%\SplitKVM\logs.
    /// Log calls are queued to a bounded background writer; entries are dropped when the queue is full
    /// so hot paths (input hook, send/receive) never block on file I/O.
    /// </summary>
    public static class Logger
    {
        private const int MaxQueueLength = 2048;
        private static readonly ConcurrentQueue<string> Queue = new ConcurrentQueue<string>();
        private static int queuedCount;
        private static readonly AutoResetSignal Signal = new AutoResetSignal();
        private static readonly string LogDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SplitKVM", "logs");
        private static volatile string currentLogFile;
        private static Thread writerThread;

        public static string CurrentVersionLogDirectoryPath => LogDir;
        public static string AppLogDirectoryPath => LogDir;
        public static string CurrentLogFile => currentLogFile;

        public static void InitializeLogger(string applicationLogPath = null, bool isLocalLow = false)
        {
            Directory.CreateDirectory(LogDir);
            currentLogFile = Path.Combine(LogDir, $"SplitKVM-{DateTime.Now:yyyyMMdd}.log");
            EnsureWriter();
        }

        public static string LogDirectoryPath(string applicationLogPath = null, bool isLocalLow = false) => LogDir;

        private static void EnsureWriter()
        {
            if (Volatile.Read(ref writerThread) == null)
            {
                var t = new Thread(WriteLoop) { IsBackground = true, Name = "SplitKVM-LogWriter" };
                Interlocked.CompareExchange(ref writerThread, t, null);
                if (Volatile.Read(ref writerThread) == t)
                {
                    t.Start();
                }
            }
        }

        private static void Enqueue(string line)
        {
            if (Interlocked.Increment(ref queuedCount) > MaxQueueLength)
            {
                Interlocked.Decrement(ref queuedCount);
                return; // drop when full
            }

            Queue.Enqueue(line);
            Signal.Set();
        }

        private static void WriteLoop()
        {
            var batch = new List<string>(256);
            while (true)
            {
                Signal.Wait();
                batch.Clear();
                while (batch.Count < 256 && Queue.TryDequeue(out var line))
                {
                    Interlocked.Decrement(ref queuedCount);
                    batch.Add(line);
                }

                if (batch.Count > 0)
                {
                    FlushBatch(batch);
                }
            }
        }

        private static void FlushBatch(System.Collections.Generic.List<string> batch)
        {
            try
            {
                var file = currentLogFile;
                if (file == null)
                {
                    InitializeLogger();
                    file = currentLogFile;
                }

                using var fs = new FileStream(file, FileMode.Append, FileAccess.Write, FileShare.Read, 4096, useAsync: true);
                using var w = new StreamWriter(fs, Encoding.UTF8);
                foreach (var line in batch)
                {
                    w.Write(line);
                    w.Write(Environment.NewLine);
                }
            }
            catch
            {
                // Logging must never crash the app.
            }
        }

        private static void Write(string level, string message, string memberName, string sourceFilePath, int sourceLineNumber)
        {
            try
            {
                var line = $"{DateTime.Now:O} [{level}] {message} ({Path.GetFileName(sourceFilePath)} {sourceLineNumber}, {memberName})";
                Enqueue(line);
            }
            catch
            {
                // Logging must never crash the app.
            }
        }

        private sealed class AutoResetSignal
        {
            private readonly object sync = new object();
            private bool signaled;

            public void Set()
            {
                lock (sync)
                {
                    signaled = true;
                    Monitor.PulseAll(sync);
                }
            }

            public void Wait()
            {
                lock (sync)
                {
                    while (!signaled)
                    {
                        Monitor.Wait(sync);
                    }

                    signaled = false;
                }
            }
        }

        public static void Log(string message, [System.Runtime.CompilerServices.CallerMemberName] string memberName = "", [System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "", [System.Runtime.CompilerServices.CallerLineNumber] int sourceLineNumber = 0)
            => Write("INFO", message, memberName, sourceFilePath, sourceLineNumber);

        public static void LogInfo(string message, [System.Runtime.CompilerServices.CallerMemberName] string memberName = "", [System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "", [System.Runtime.CompilerServices.CallerLineNumber] int sourceLineNumber = 0)
            => Write("INFO", message, memberName, sourceFilePath, sourceLineNumber);

        public static void LogDebug(string message, [System.Runtime.CompilerServices.CallerMemberName] string memberName = "", [System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "", [System.Runtime.CompilerServices.CallerLineNumber] int sourceLineNumber = 0)
            => Write("DEBUG", message, memberName, sourceFilePath, sourceLineNumber);

        public static void LogWarning(string message, [System.Runtime.CompilerServices.CallerMemberName] string memberName = "", [System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "", [System.Runtime.CompilerServices.CallerLineNumber] int sourceLineNumber = 0)
            => Write("WARN", message, memberName, sourceFilePath, sourceLineNumber);

        public static void LogError(string message, [System.Runtime.CompilerServices.CallerMemberName] string memberName = "", [System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "", [System.Runtime.CompilerServices.CallerLineNumber] int sourceLineNumber = 0)
            => Write("ERROR", message, memberName, sourceFilePath, sourceLineNumber);

        public static void LogError(string message, Exception ex, [System.Runtime.CompilerServices.CallerMemberName] string memberName = "", [System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "", [System.Runtime.CompilerServices.CallerLineNumber] int sourceLineNumber = 0)
            => Write("ERROR", message + " " + ex, memberName, sourceFilePath, sourceLineNumber);

        public static void LogTrace([System.Runtime.CompilerServices.CallerMemberName] string memberName = "", [System.Runtime.CompilerServices.CallerFilePath] string sourceFilePath = "", [System.Runtime.CompilerServices.CallerLineNumber] int sourceLineNumber = 0)
            => Write("TRACE", string.Empty, memberName, sourceFilePath, sourceLineNumber);

        public static void LogCounter(string name, long value = 1) { }

        public static void LogEvent(string message) => LogInfo(message);

        public static void LogStatistics() { }

        public static void TelemetryLogTrace(string message, int severity = 0) { }

        public static void TelemetryLogTrace(Microsoft.PowerToys.Telemetry.SeverityLevel severity) { }

        public static string FormatException(Exception ex) => ex?.ToString() ?? string.Empty;

        public static string GetStackTrace(Exception ex) => ex?.StackTrace ?? string.Empty;

        public static string GetChecksum(string path) => string.Empty;

        public static string MaskName(string name) => string.IsNullOrEmpty(name) ? name : name.Substring(0, 1) + "***";

        public static string MaskAddress(string address) => string.IsNullOrEmpty(address) ? address : "***";

        public static string MaskEndpoint(string endpoint) => string.IsNullOrEmpty(endpoint) ? endpoint : "***";

        public static void DumpObject(object obj) { }

        public static void DumpObjects(params object[] objects) { }

        public static void DumpType(Type type) { }

        public static void DumpStaticTypes(params object[] objects) { }

        public static void DumpProgramLogs() { }

        public static void PrivateDump(string message) => Write("DEBUG", message, string.Empty, string.Empty, 0);
    }
}

