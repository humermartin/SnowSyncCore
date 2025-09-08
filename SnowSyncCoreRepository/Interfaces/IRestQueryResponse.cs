using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace SnowSyncCoreRepository.Interfaces
{
    /// <summary>
    /// Interface IRestQueryResponse
    /// </summary>
    public interface IRestQueryResponse : IRestResponse
    {
        /// <summary>
        /// Property Result
        /// </summary>
        List<object> Result { get; set; }
    }
}
