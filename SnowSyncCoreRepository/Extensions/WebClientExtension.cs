using System;
using System.Net;
using SnowSyncCoreRepository.Constants;

namespace SnowSyncCoreRepository.Extensions
{
    public class WebClientExtension: WebClient
    {
        protected override WebRequest GetWebRequest(Uri address)
        {
            WebRequest wr = base.GetWebRequest(address);
            wr.Timeout = AssetSyncConstants.WebClientTimeout > 100 ? AssetSyncConstants.WebClientTimeout : 200000;
            return wr;
        }
    }
}
