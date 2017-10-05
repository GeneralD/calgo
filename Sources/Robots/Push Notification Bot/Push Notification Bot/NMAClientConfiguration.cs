// By Casey Watson
// http://www.caseywatson.com/
// Refactory and Modifications By Adriano Maia
// http://nma.usk.bz

using System;
using System.Configuration;

// ReSharper disable once CheckNamespace

namespace NMALib {
    // ReSharper disable once InconsistentNaming
    public class NMAClientConfiguration : ConfigurationSection {
        private const int ApiKeychainMaxLength = 244;
        private const int ApplicationNameMaxLength = 256;

        private const string ApiKeychainCfgPropName = "apiKeychain";
        private const string ApplicationNameCfgPropName = "applicationName";
        private const string BaseUrlCfgPropName = "baseUrl";
        private const string DefaultBaseUrl = @"https://www.notifymyandroid.com/publicapi";

        private const string ExMsgApiKeychainExceedsMaxLength =
            "Provided NMA API keychain exceeds the maximum allowed length [{0}]; unable to proceed.";

        private const string ExMsgApiKeychainNotProvided =
            "NMA API keychain not provided; unable to proceed.";

        private const string ExMsgApplicationNameExceedsMaxLength =
            "Provided NMA application name exceeds the maximum allowed length [{0}]; unable to proceed.";

        private const string ExMsgApplicationNameNotProvided =
            "NMA application name not provided; unable to proceed.";

        private const string ExMsgBaseUrlIsInvalid =
            "Provided NMA API base URL is invalid; unable to proceed.";

        private const string ExMsgBaseUrlNotProvided =
            "NMA API base URL not provided; unable to proceed.";

        private const string DeveloperKeyCfgPropName = "developerKey";

        public void Validate() {
            if (string.IsNullOrEmpty(ApiKeychain))
                throw new InvalidOperationException(ExMsgApiKeychainNotProvided);

            if (ApiKeychain.Length > ApiKeychainMaxLength)
                throw new InvalidOperationException(string.Format(ExMsgApiKeychainExceedsMaxLength,
                    ApiKeychainMaxLength));

            if (string.IsNullOrEmpty(ApplicationName))
                throw new InvalidOperationException(ExMsgApplicationNameNotProvided);

            if (ApplicationName.Length > ApplicationNameMaxLength)
                throw new InvalidOperationException(string.Format(ExMsgApplicationNameExceedsMaxLength,
                    ApplicationNameMaxLength));

            if (string.IsNullOrEmpty(BaseUrl))
                throw new InvalidOperationException(ExMsgBaseUrlNotProvided);

            Uri tempUri;

            if (!(Uri.TryCreate(BaseUrl, UriKind.Absolute, out tempUri)))
                throw new InvalidOperationException(ExMsgBaseUrlIsInvalid);
        }

        [ConfigurationProperty(ApiKeychainCfgPropName, IsRequired = true)]
        public string ApiKeychain {
            get { return this[ApiKeychainCfgPropName] as string; }
            set { this[ApiKeychainCfgPropName] = value; }
        }

        [ConfigurationProperty(ApplicationNameCfgPropName, IsRequired = true)]
        public string ApplicationName {
            get { return this[ApplicationNameCfgPropName] as string; }
            set { this[ApplicationNameCfgPropName] = value; }
        }

        [ConfigurationProperty(BaseUrlCfgPropName, DefaultValue = DefaultBaseUrl)]
        public string BaseUrl {
            get { return this[BaseUrlCfgPropName] as string; }
            set { this[BaseUrlCfgPropName] = value; }
        }

        [ConfigurationProperty(DeveloperKeyCfgPropName)]
        public string ProviderKey {
            get { return this[DeveloperKeyCfgPropName] as string; }
            set { this[DeveloperKeyCfgPropName] = value; }
        }
    }
}