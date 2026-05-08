using ProducingAPI.Core.Services.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ProducingAPI.Middlewares
{
    public class JwtMiddleware(RequestDelegate next, IServiceProvider serviceProvider, JwtSecurityTokenHandler tokenHandler, ILogger<JwtMiddleware> logger)
    {
        private readonly RequestDelegate _next = next;
        private readonly IServiceProvider _serviceProvider = serviceProvider;
        private readonly JwtSecurityTokenHandler _tokenHandler = tokenHandler;
        private readonly ILogger<JwtMiddleware> _logger = logger;

        public async Task Invoke(HttpContext context)
        {
            var token = context.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();

            if (token != null && context.User?.Identity?.IsAuthenticated != true)
            {
                _logger.LogInformation("Token found, attaching user to context");
                await AttachUserToContext(context, token);
            }
            else
                _logger.LogInformation("No token found in request or user already authenticated");

            await _next(context);

            //if (token != null)
            //{
            //    _logger.LogInformation("Token found, attaching user to context");
            //    await AttachUserToContext(context, token);
            //    await _next(context);
            //}
            //else
            //    await _next(context);
        }

        private async Task AttachUserToContext(HttpContext context, string token)
        {

            // add user to httpcontext only one time skip if exists and its valid.
            try
            {
                var jwtToken = _tokenHandler.ReadJwtToken(token);
                _logger.LogInformation("JWT token read successfully");

                using var scope = _serviceProvider.CreateScope();
                var curvIdentityService = scope.ServiceProvider.GetRequiredService<ICurvIdentityService>();

                var user = await curvIdentityService.GetCurrentUserAsync(token);
                _logger.LogInformation("User retrieved from CurvIdentity service");

                if (user != null)
                {
                    var claims = new List<Claim>
                        {
                            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                            new(ClaimTypes.Name, user.Email),
                            new("email", user.Email),
                            new("uid", user.UserId.ToString()),
                        };

                    foreach (var role in user.Roles)
                        claims.Add(new Claim(ClaimTypes.Role, role));

                    var identity = new ClaimsIdentity(claims, "jwt");
                    context.User = new ClaimsPrincipal(identity);

                    _logger.LogInformation($"User {user.Email} successfully attached to context");
                }
                else
                {
                    _logger.LogWarning("User not found for the given token");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error attaching user to context");
            }
        }
    }
}
//private async Task AttachUserToContext(HttpContext context, string token)
//{
//    try
//    {
//        var jwtToken = _tokenHandler.ReadJwtToken(token);
//        _logger.LogInformation("JWT token read successfully");

//        // Resolve the scoped service within the request scope
//        using (var scope = _serviceProvider.CreateScope())
//        {
//            var curvIdentityService = scope.ServiceProvider.GetRequiredService<ICurvIdentityService>();

//            var user = await curvIdentityService.GetCurrentUserAsync(token);
//            _logger.LogInformation("User retrieved from CurvIdentity service");

//            if (user != null)
//            {
//                var claims = new List<Claim>
//                {
//                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
//                    new Claim(ClaimTypes.Name, user.Email),
//                    new Claim("email", user.Email),
//                    new Claim("uid", user.UserId.ToString()),
//                };

//                foreach (var role in user.Roles)
//                    claims.Add(new Claim(ClaimTypes.Role, role));

//                var identity = new ClaimsIdentity(claims, "jwt");
//                context.User = new ClaimsPrincipal(identity);

//                _logger.LogInformation($"User {user.Email} successfully attached to context");
//            }
//            else
//            {
//                _logger.LogWarning("User not found for the given token");
//            }
//        }
//    }
//    catch (Exception ex)
//    {
//        _logger.LogError(ex, "Error attaching user to context");
//    }
//}


//public class JwtMiddleware
//{
//    private readonly RequestDelegate _next;
//    private readonly ICurvIdentityService _curvIdentityService;
//    private readonly JwtSecurityTokenHandler _tokenHandler;
//    private readonly ILogger<JwtMiddleware> _logger;

//    public JwtMiddleware(RequestDelegate next, ICurvIdentityService curvIdentityService, JwtSecurityTokenHandler tokenHandler, ILogger<JwtMiddleware> logger)
//    {
//        _next = next;
//        _curvIdentityService = curvIdentityService;
//        _tokenHandler = tokenHandler;
//        _logger = logger;
//    }

//    public async Task Invoke(HttpContext context)
//    {
//        var token = context.Request.Headers.Authorization.FirstOrDefault()?.Split(" ").Last();

//        if (token != null)
//            await AttachUserToContext(context, token);

//        await _next(context);
//    }

//    private async Task AttachUserToContext(HttpContext context, string token)
//    {
//        try
//        {
//            var jwtToken = _tokenHandler.ReadJwtToken(token);
//            var user = await _curvIdentityService.GetCurrentUserAsync(token);

//            if (user != null)
//            {
//                var claims = new List<Claim>
//                {
//                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
//                    new Claim(ClaimTypes.Name, user.Email),
//                    new Claim("email", user.Email),
//                    new Claim("uid", user.UserId.ToString()),
//                };

//                // Add roles as claims
//                foreach (var role in user.Roles)
//                    claims.Add(new Claim(ClaimTypes.Role, role));


//                // Add other claims from JWT token
//                //claims.AddRange(jwtToken.Claims.Where(c => c.Type != "sub" && 
//                //                                        c.Type != "jti" && c.Type != "email" && 
//                //                                        c.Type != "uid" && c.Type != ClaimTypes.Role));

//                var identity = new ClaimsIdentity(claims, "jwt");
//                context.User = new ClaimsPrincipal(identity);
//            }
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Error attaching user to context");
//        }
//    }
//}
