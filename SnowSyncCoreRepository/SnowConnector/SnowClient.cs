using System.Net;
using SnowSyncCoreRepository.Data.Models;
using SnowSyncCoreRepository.Extensions;

namespace SnowSyncCoreRepository.SnowConnector
{
    public class SnowClient
    {
        /// <summary>
        /// Gets or sets the InstanceName value
        /// </summary>
        public string InstanceName { get; set; }

        /// <summary>
        /// Gets or sets the TableName value
        /// </summary>
        protected string TableName { get; set; }

        /// <summary>
        /// Gets or sets the WebClient values
        /// </summary>
        protected WebClientExtension ServiceNowClient { get; set; }

        /// <summary>
        /// setup instance connection
        /// </summary>
        /// <param name="instanceSettings"></param>
        public SnowClient(InstanceSettings instanceSettings)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            string proxyUrl = null;
            instanceSettings.Password = Utils.Decryptdata(instanceSettings.Password);
            instanceSettings.ProxyUserPassword = Utils.Decryptdata(instanceSettings.ProxyUserPassword);

            var credentials = new NetworkCredential(instanceSettings.UserName, instanceSettings.Password);
            ICredentials proxyCredentials = null;
            if (!string.IsNullOrEmpty(instanceSettings.ProxyServer))
            {
                proxyUrl = $"http://{instanceSettings.ProxyServer}:{(instanceSettings.ProxyPort != null && instanceSettings.ProxyPort > 16 ? instanceSettings.ProxyPort : 8080)}";
            }
            if (!string.IsNullOrEmpty(instanceSettings.ProxyUserName))
            {
                proxyCredentials = new NetworkCredential(instanceSettings.ProxyUserName, instanceSettings.ProxyUserPassword);
            }

            //Initialize the Web Client with proxy
            WebProxy proxy = new WebProxy(proxyUrl, true)
            {
                Credentials = proxyCredentials
            };

            InstanceName = instanceSettings.InstanzName;

            ServiceNowClient = new WebClientExtension { Credentials = credentials, Proxy = proxy };
            
        }

    }
}
