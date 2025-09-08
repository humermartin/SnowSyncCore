using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SnowSyncCore.Models
{
    public class ResponseModel<T>
    {
        public int Code { get; set; }

        public string Msg { get; set; }

        public T Data { get; set; }

        public static ResponseModel<T> GetResult(int code, string msg, T data = default(T))
        {
            return new ResponseModel<T>
            {
                Code = code,
                Msg = msg,
                Data = data
            };
        }
    }
}
