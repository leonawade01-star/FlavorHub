using System.Diagnostics;

namespace FlavorHub.Middleware
{
    // Middleware: runs for EVERY request, before and after the rest of the pipeline.
    // This one writes one line per request to the console window:
    //   GET /api/recipes -> 200 in 12 ms
    public class RequestTimingMiddleware
    {
        // _next is the rest of the pipeline: the middleware that comes after this one.
        private readonly RequestDelegate _next;

        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // BEFORE: the request is on its way in. Start the clock.
            Stopwatch watch = Stopwatch.StartNew();

            // Hand the request on. Everything after this line runs on the way back out.
            await _next(context);

            // AFTER: the response is ready, so the status code is known.
            watch.Stop();
            Console.WriteLine(context.Request.Method + " " + context.Request.Path
                + " -> " + context.Response.StatusCode + " in " + watch.ElapsedMilliseconds + " ms");
        }
    }
}