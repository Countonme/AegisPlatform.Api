namespace AegisPlatform.Api
{
    public class RequestMiddleware
    {

        private readonly RequestDelegate _next;

        public RequestMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");

            // 👉 可以在这里做鉴权
            // if (!context.Request.Headers.ContainsKey("token")) ...

            await _next(context);

            Console.WriteLine($"Response Status: {context.Response.StatusCode}");
        }
    }
}
