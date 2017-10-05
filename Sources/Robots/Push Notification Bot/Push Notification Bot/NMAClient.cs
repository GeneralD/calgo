// By Casey Watson
// http://www.caseywatson.com/
// Refactory and Modifications By Adriano Maia
// http://nma.usk.bz

using System;
using System.Configuration;
using System.Net;
using System.Text;
using System.Web;

// ReSharper disable once CheckNamespace

namespace NMALib {
    // ReSharper disable once InconsistentNaming
    public class NMAClient {
        private const string ClientConfigSectionName = "nmaClient";

        private const string ExMsgClientConfigSectionNotFound =
            "Notify My Android client configuration section [{0}] not found; unable to proceed.";

        private const string PostNotificationBaseMethod =
            "notify?apikey={0}&application={1}&description={2}&event={3}&priority={4}";

        private const string PostNotificationProviderParameter = "&developerkey={0}";
        private const string RequestContentType = "application/x-www-form-urlencoded";
        private const string RequestMethodType = "POST";

        private readonly NMAClientConfiguration _clientCfg;

        public NMAClient() : this(null) { }

        public NMAClient(NMAClientConfiguration clientCfg) {
            if (clientCfg == null) {
                var cfgSection = ConfigurationManager.GetSection(ClientConfigSectionName);

                if (!(cfgSection is NMAClientConfiguration))
                    throw new InvalidOperationException(string.Format(ExMsgClientConfigSectionNotFound,
                        ClientConfigSectionName));

                clientCfg = cfgSection as NMAClientConfiguration;
            }

            _clientCfg = clientCfg;
            _clientCfg.Validate();
        }

        public void PostNotification(NMANotification notification) {
            notification.Validate();

            var updateRequest = WebRequest.Create(BuildNotificationRequestUrl(notification)) as HttpWebRequest;

            if (updateRequest == null) return;
            updateRequest.ContentLength = 0;
            updateRequest.ContentType = RequestContentType;
            updateRequest.Method = RequestMethodType;

            var postResponse = default(WebResponse);

            try {
                postResponse = updateRequest.GetResponse();
            } finally {
                if (postResponse != null) postResponse.Close();
            }
        }

        private string BuildNotificationRequestUrl(NMANotification notification) {
            if (!_clientCfg.BaseUrl.EndsWith("/")) _clientCfg.BaseUrl += "/";

            var nmaUrlSb = new StringBuilder(_clientCfg.BaseUrl);

            nmaUrlSb.AppendFormat(
                PostNotificationBaseMethod,
                HttpUtility.UrlEncode(_clientCfg.ApiKeychain),
                HttpUtility.UrlEncode(_clientCfg.ApplicationName),
                HttpUtility.UrlEncode(notification.Description),
                HttpUtility.UrlEncode(notification.Event),
                (sbyte) notification.Priority);

            if (!string.IsNullOrEmpty(_clientCfg.ProviderKey))
                nmaUrlSb.AppendFormat(
                    PostNotificationProviderParameter,
                    HttpUtility.UrlEncode(_clientCfg.ProviderKey));

            return nmaUrlSb.ToString();
        }
    }
}