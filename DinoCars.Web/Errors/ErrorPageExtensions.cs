using Microsoft.AspNetCore.Diagnostics;

namespace DinoCars.Web.Errors
{
    public static class ErrorPageExtensions
    {
        /// <summary>
        /// Shows the error page (/not-found or /Error) as a normal page view, also when the failed request was a
        /// form post. Without this the error page itself is "posted" to: it then also expects a valid form token,
        /// fails, and the visitor gets the browser's bare "HTTP ERROR 500" instead of our page.
        /// Must come after <c>UseStatusCodePagesWithReExecute</c>, so it runs inside both error re-executions.
        /// </summary>
        public static IApplicationBuilder UseErrorPagesAsPageViews(this IApplicationBuilder app) =>
            app.Use((context, next) =>
            {
                var isErrorPage = context.Features.Get<IStatusCodeReExecuteFeature>() is not null
                    || context.Features.Get<IExceptionHandlerPathFeature>() is not null;

                if (isErrorPage && !HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method))
                {
                    context.Request.Method = HttpMethods.Get;
                }

                return next(context);
            });
    }
}
