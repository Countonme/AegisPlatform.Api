using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AegisPlatform.Domain.Authorization;
namespace AegisPlatform.Api.Controllers
{
    [ApiController]
    public class ApiBaseController : ControllerBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="task"></param>
        /// <param name="count"></param>
        /// <param name="total"></param>
        /// <returns></returns>
        protected async Task<ApiResponse<T>> SuccessAsync<T>(Task<T> task, int count = 0, long total = 0)
        {
            var watch = Stopwatch.StartNew();

            var data = await task;

            watch.Stop();

            return new ApiResponse<T>
            {
                Code = 0,
                Msg = "ok",
                Data = data,
                Count = count,
                TotalCount = total,
                ElapsedMs = watch.ElapsedMilliseconds
            };
        }

        protected ApiResponse<T> Fail<T>(string msg, int code = -1)
        {
            return new ApiResponse<T>
            {
                Code = code,
                Msg = msg,
                Data = default
            };
        }
    }
}
