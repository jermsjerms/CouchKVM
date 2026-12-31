namespace PowerToys.GPOWrapper
{
    public enum GpoRuleConfigured
    {
        NotConfigured = 0,
        Enabled = 1,
        Disabled = 2,
    }

    public static class GPOWrapper
    {
        public static GpoRuleConfigured GetConfiguredMouseWithoutBordersEnabledValue() => GpoRuleConfigured.NotConfigured;
        public static GpoRuleConfigured GetConfiguredMwbAllowServiceModeValue() => GpoRuleConfigured.NotConfigured;
        public static GpoRuleConfigured GetConfiguredMwbClipboardSharingEnabledValue() => GpoRuleConfigured.NotConfigured;
        public static GpoRuleConfigured GetConfiguredMwbDisableUserDefinedIpMappingRulesValue() => GpoRuleConfigured.NotConfigured;
        public static GpoRuleConfigured GetConfiguredMwbDisallowBlockingScreensaverValue() => GpoRuleConfigured.NotConfigured;
        public static GpoRuleConfigured GetConfiguredMwbFileTransferEnabledValue() => GpoRuleConfigured.NotConfigured;
        public static GpoRuleConfigured GetConfiguredMwbSameSubnetOnlyValue() => GpoRuleConfigured.NotConfigured;
        public static GpoRuleConfigured GetConfiguredMwbUseOriginalUserInterfaceValue() => GpoRuleConfigured.NotConfigured;
        public static GpoRuleConfigured GetConfiguredMwbValidateRemoteIpValue() => GpoRuleConfigured.NotConfigured;
        public static string GetConfiguredMwbPolicyDefinedIpMappingRules() => string.Empty;
    }
}
