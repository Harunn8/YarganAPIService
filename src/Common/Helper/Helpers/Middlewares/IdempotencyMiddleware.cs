using Helpers.Caching.Services.Base;
using Helpers.TokenInformation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Helpers.Middlewares
{
    public sealed record IdempotencyOptions 
    {
        public int TtlSeconds { get; set; } = 120;
        public string KeyPrefix { get; set; } = "idempo:";
    }

    public class IdempotencyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IRedisService _cacheService;
        private readonly IdempotencyOptions _options;
        private readonly ITokenInformationService _tokenInformation;

        public IdempotencyMiddleware(RequestDelegate next, IRedisService cacheService, IOptions<IdempotencyOptions> options, ITokenInformationService tokenInformation)
        {
            _next = next;
            _cacheService = cacheService;
            _options = options.Value;
            _tokenInformation = tokenInformation;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if(!IsWriteMethod(context.Request.Method))
            {
                await _next(context);

                return;
            }

            // On Before

            var key = await BuildRequestKeyAsync(context);

            var isFirstRequest = await _cacheService.GetAsync(key);

            if (!isFirstRequest.Equals("-1"))
            {
                context.Response.StatusCode = StatusCodes.Status409Conflict;

                //await context.Response.WriteAsJsonAsync(new { message = "Aynı istek kısa süre önce alındı veya şu an işleniyor." });

                return;
            }

            await _cacheService.StringSetAsync(key, "1", _options.TtlSeconds);

            // On After

            try
            {
                await _next(context);

                if (context.Response.StatusCode >= StatusCodes.Status500InternalServerError) await _cacheService.DeleteAsync(key);
            }
            catch
            {
                await _cacheService.DeleteAsync(key);
                
                throw;
            }
        }

        private static bool IsWriteMethod(string method) => HttpMethods.IsPost(method) || HttpMethods.IsPatch(method) || HttpMethods.IsPut(method);

        private async Task<string> BuildRequestKeyAsync(HttpContext context)
        {
            var userId = _tokenInformation.GetUserId();

            var bodyHash = await ReadBody(context.Request);

            var raw = $"{userId}|{context.Request.Method}|{context.Request.Path.Value}|{bodyHash}";
            
            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw))).ToLowerInvariant();

            return $"idempo:{hash}";
        }

        private static async Task<string> ReadBody(HttpRequest request)
        {
            if (request.ContentLength is null or 0) return string.Empty;

            request.EnableBuffering();
            
            request.Body.Position = 0;

            using var reader = new StreamReader(request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);

            var body = await reader.ReadToEndAsync();

            request.Body.Position = 0;

            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(body))).ToLowerInvariant();
        }
    }
}