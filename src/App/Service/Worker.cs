// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Reflection;
using System;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.ServiceProcess;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MouseWithoutBordersService
{
    internal sealed class Worker : IHostedService
    {
        private readonly ILogger<Worker> _logger;
        private readonly Action<ILogger, string, Exception> _infoLogger;
        private readonly string processName = "CouchKVM";
        private readonly IHostApplicationLifetime _lifetime;

        private string[] _cmdArgs;
        private int appSessionId = -1;
        private string myBinary = Assembly.GetExecutingAssembly().Location;

        public Worker(ILogger<Worker> logger, IHostEnvironment environment, IHostApplicationLifetime lifeTime)
        {
            _cmdArgs = CmdArgs.Value;
            _lifetime = lifeTime;
            _logger = logger;
            _infoLogger = LoggerMessage.Define<string>(
                LogLevel.Information,
                new EventId(0, "Info"),
                "{Message}");
        }

        private void Log(string message)
        {
            _infoLogger(_logger, message, null);
        }

        private void LogDebug(string message)
        {
#if DEBUG
            Log(message);
#endif
        }

        private int RunMeUnderSystemAccount(int noOfTry, string activeDesktop, string userLocalAppDataPath)
        {
            int rv = 0;

            try
            {
                string me = "\"" + Path.GetDirectoryName(myBinary) + "\\" + processName + "\"";
                int waitCount = 20;

                while (NativeMethods.WTSGetActiveConsoleSessionId() == 0xFFFFFFFF && waitCount > 0)
                {
                    waitCount--;
                    LogDebug("The session is detached/attached.");
                    Thread.Sleep(500);
                }

                LogDebug("====================");
                if (activeDesktop != null)
                {
                    LogDebug($"Executing {me} on [{activeDesktop}], {NativeMethods.WTSGetActiveConsoleSessionId()}");
                rv += NativeMethods.CreateProcessAsSystemAccountOnSpecificDesktop(me + " \"" + activeDesktop + "\"" + " \"" + userLocalAppDataPath + "\"", activeDesktop, noOfTry) ? 1 : 0;
                }
                else
                {
                    LogDebug($"Executing {me} winlogon, {NativeMethods.WTSGetActiveConsoleSessionId()}");
                rv += NativeMethods.CreateProcessAsSystemAccountOnSpecificDesktop(me + " \"winlogon\" " + " \"" + userLocalAppDataPath + "\"", "winlogon", noOfTry) ? 1 : 0;
                    LogDebug("====================");

                    // BEGIN: This may happen in some slow machine, this is a tentative fix
                    // http://social.msdn.microsoft.com/Forums/en-CA/clr/thread/9f00bdf0-3ea7-4a1f-b5a7-9b5bbc009888
                    Thread.Sleep(1000);

                    // END
                    LogDebug($"Executing {me} default, {NativeMethods.WTSGetActiveConsoleSessionId()}");
                // rv += NativeMethods.CreateProcessAsSystemAccountOnSpecificDesktop(me + " \"default\" " + " \"" + userLocalAppDataPath + "\"", "default", noOfTry) ? 1 : 0;  // Not spawned: the elevated user instance owns the default desktop.

                    if (appSessionId >= 0 && appSessionId != NativeMethods.WTSGetActiveConsoleSessionId())
                    {
                        Thread.Sleep(1000);
                        LogDebug($"Executing {me} default, {(appSessionId >= 0 ? appSessionId : (int)NativeMethods.WTSGetActiveConsoleSessionId())}");
                // rv += NativeMethods.CreateProcessAsSystemAccountOnSpecificDesktop(me + " \"default\" " + " \"" + userLocalAppDataPath + "\"", "default", noOfTry, appSessionId) ? 1 : 0;  // Not spawned: the elevated user instance owns the default desktop.

                        Thread.Sleep(1000);
                        LogDebug("Executing " + me + " \"winlogon\" on session " + appSessionId.ToString(CultureInfo.InvariantCulture));
                rv += NativeMethods.CreateProcessAsSystemAccountOnSpecificDesktop(me + " \"winlogon\" " + " \"" + userLocalAppDataPath + "\"", "winlogon", noOfTry, appSessionId) ? 1 : 0;
                        LogDebug("====================");
                    }
                }

                LogDebug("====================");
            }
            catch (Exception e)
            {
                Log($"Exception: {e.Message}");
            }

            return rv;
        }

        private const string PersistDir = @"C:\ProgramData\SplitKVM";
        private const string PersistFile = @"C:\ProgramData\SplitKVM\lastLocalAppData.txt";

        [StructLayout(LayoutKind.Sequential)]
        private struct TOKEN_USER
        {
            internal IntPtr Sid;
            internal int Attributes;
        }

        [DllImport("wtsapi32.dll", SetLastError = true)]
        private static extern bool WTSQueryUserToken(uint sessionId, out IntPtr token);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool ConvertTokenUser(IntPtr token, out IntPtr tokenUser);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool ConvertSidToStringSid(IntPtr sid, out IntPtr stringSid);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr handle);

        private string ResolveUserLocalAppData(string[] args)
        {
            string path = null;
            if (args.Length > 1 && !string.IsNullOrWhiteSpace(args[1]))
            {
                path = args[1].Trim();
            }
            else
            {
                path = TryGetActiveConsoleUserLocalAppData();
                if (string.IsNullOrEmpty(path))
                {
                    path = ReadPersistedLocalAppData();
                }

                if (string.IsNullOrEmpty(path))
                {
                    path = ReadPersistedRegistryLocalAppData();
                }
            }

            if (!string.IsNullOrEmpty(path))
            {
                PersistLocalAppData(path);
            }

            return path ?? string.Empty;
        }

        private static string TryGetActiveConsoleUserLocalAppData()
        {
            IntPtr token = IntPtr.Zero;
            IntPtr tokenUser = IntPtr.Zero;
            IntPtr stringSid = IntPtr.Zero;
            try
            {
                uint session = NativeMethods.WTSGetActiveConsoleSessionId();
                if (session == 0xFFFFFFFF || !WTSQueryUserToken(session, out token))
                {
                    return null;
                }

                if (!ConvertTokenUser(token, out tokenUser))
                {
                    return null;
                }

                TOKEN_USER tu = Marshal.PtrToStructure<TOKEN_USER>(tokenUser);
                if (!ConvertSidToStringSid(tu.Sid, out stringSid))
                {
                    return null;
                }

                string sid = Marshal.PtrToStringAnsi(stringSid);
                string profile = Registry.GetValue(
                    @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\ProfileList\" + sid,
                    "ProfileImagePath", null) as string;
                if (string.IsNullOrEmpty(profile))
                {
                    return null;
                }

                return Path.Combine(profile, "AppData", "Local");
            }
            catch
            {
                return null;
            }
            finally
            {
                if (stringSid != IntPtr.Zero) { CloseHandle(stringSid); }
                if (tokenUser != IntPtr.Zero) { CloseHandle(tokenUser); }
                if (token != IntPtr.Zero) { CloseHandle(token); }
            }
        }

        private static string ReadPersistedRegistryLocalAppData()
        {
            try
            {
                using var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
                using var key = baseKey.OpenSubKey(@"SOFTWARE\CouchKVM");
                string value = key?.GetValue("LastLocalAppData") as string;
                return string.IsNullOrEmpty(value) ? null : value;
            }
            catch
            {
                return null;
            }
        }

        private static string ReadPersistedLocalAppData()
        {
            try
            {
                if (File.Exists(PersistFile))
                {
                    string value = File.ReadAllText(PersistFile).Trim();
                    return string.IsNullOrEmpty(value) ? null : value;
                }
            }
            catch
            {
            }

            return null;
        }

        private static void PersistLocalAppData(string path)
        {
            try
            {
                Directory.CreateDirectory(PersistDir);
                var acl = new DirectoryInfo(PersistDir).GetAccessControl();
                acl.SetAccessRuleProtection(true, false);
                acl.AddAccessRule(new FileSystemAccessRule(
                    new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null),
                    FileSystemRights.FullControl, AccessControlType.Allow));
                acl.AddAccessRule(new FileSystemAccessRule(
                    new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null),
                    FileSystemRights.FullControl, AccessControlType.Allow));
                new DirectoryInfo(PersistDir).SetAccessControl(acl);
                File.WriteAllText(PersistFile, path);
            }
            catch
            {
            }
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            var args = _cmdArgs;
            string userLocalAppDataPath = ResolveUserLocalAppData(args);

            int noOfTry = 30;
            bool isLoggingOff = false;
            bool isByWindows = false;
            string activeDesktop = null;
            int successRunCount, expectedRunCount, processCount;

            try
            {
                successRunCount = RunMeUnderSystemAccount(noOfTry, activeDesktop, userLocalAppDataPath);

                Process[] p = Process.GetProcessesByName(processName);
                processCount = p != null ? p.Length : 0;
                expectedRunCount = 1; // winlogon only; the elevated user instance owns the default desktop.
                LogDebug($"successRunCount = {successRunCount}, processCount = {processCount}");

                if (isLoggingOff || isByWindows)
                {
                    int c = 0;

                    while ((successRunCount < expectedRunCount || processCount < expectedRunCount) && c++ < 30)
                    {
                        Thread.Sleep(5000);
                        successRunCount = RunMeUnderSystemAccount(noOfTry, activeDesktop, userLocalAppDataPath);
                        Thread.Sleep(5000);
                        p = Process.GetProcessesByName(processName);
                        processCount = p != null ? p.Length : 0;

                        LogDebug($"successRunCount(2) = {successRunCount}, processCount = {processCount}");
                    }

                    Thread.Sleep(30000);

                    p = Process.GetProcessesByName(processName);
                    if (p == null || p.Length < 1)
                    {
                        LogDebug("Found no process, one more try...");
                        successRunCount = RunMeUnderSystemAccount(noOfTry, activeDesktop, userLocalAppDataPath);
                        Thread.Sleep(5000);
                        p = Process.GetProcessesByName(processName);
                        processCount = p != null ? p.Length : 0;
                        LogDebug($"successRunCount(3) = {successRunCount}, processCount = {processCount}");
                    }
                }
                else
                {
                    RunMeUnderSystemAccount(noOfTry, null, userLocalAppDataPath);
                }
            }
            catch (Exception ex)
            {
                Log($"Exception: {ex.Message}");
                Thread.Sleep(1000);
            }

            // Keep the service running after spawning its instances: the app checks
            // this state on launch to guarantee admin/UAC coverage. The spawned
            // instances are independent processes and do not need the service host.
            // CmdArgs.StopServiceDelegate();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
