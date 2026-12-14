using ECommerce.Application.AppServices.Contracts;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace ECommerce.API.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInSec;
        public RedisCacheAttribute(int durationInSec = 120)
        {
            _durationInSec = durationInSec;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //Get the cache service from container
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            var cacheKey = CreateCacheKey(context.HttpContext.Request);


            var data = await cacheService.GetDataAsync(cacheKey);
            //if data exists in cache => take it + skip Endpoint

            if (!string.IsNullOrEmpty(data))
            {
              
                context.Result = new ContentResult()
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }

            //if data not exists in cache => execute endpoint + store data in cache if response is 200 OK

            var executedContext = await next.Invoke();
            if(executedContext.Result is OkObjectResult { Value : not null } ok)
            {
                await cacheService.SetDataAsync(cacheKey, ok.Value , TimeSpan.FromSeconds(_durationInSec));
            }
        }

        private string CreateCacheKey(HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path);
            if(request.Query.Any())
            {
                key.Append("?");
                foreach(var (k, v) in request.Query.OrderBy(x => x.Key))
                {
                    key.Append(k).Append("=").Append(v).Append("&");
                }

            }
            return key.ToString();
        }

    }
}
