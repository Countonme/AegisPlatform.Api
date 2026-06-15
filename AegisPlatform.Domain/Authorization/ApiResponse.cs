using System;
using System.Collections.Generic;
using System.Text;

namespace AegisPlatform.Domain.Authorization
{
    public class ApiResponse<T>
    {
        public int Code { get; set; } = 0;          // 0=成功，非0=错误
        public string Msg { get; set; } = "ok";

        public int Count { get; set; }              // 当前返回数量
        public long TotalCount { get; set; }        // 总数（分页用）

        public long ElapsedMs { get; set; }         // 响应时间（毫秒）

        public T Data { get; set; }
    }
}
