using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowKeyModels.ResponseModels;

namespace SnowSyncCoreRepository.Models
{
    public class SingleUserResponse
    {
        [JsonProperty("result")]
        public List<SysUserModelResponse> Results { get; set; }
    }
}
