using System.Text;

namespace Backend.Middlewares
{
    public class CustomMiddleware : IMiddleware
    {
        private readonly ILogger<CustomMiddleware> _logger;
        public CustomMiddleware(ILogger<CustomMiddleware> logger)
        {
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            _logger.LogInformation("Pipeline has started");
            try
            {
                if (context.Request.Path.StartsWithSegments("/api/Demo"))
                {
                    // Allow the request to proceed without authentication
                    await next(context);
                }
                else if (context.Request.Path.StartsWithSegments("/api/signin"))
                {
                    //route it to sign-in method under account controller
                }
                else
                {
                    // Authentication logic
                    //means user is trying to log-in
                    if (!IsAuthenticated(context))
                    {
                        context.Response.StatusCode = 401; // Unauthorized
                        await context.Response.WriteAsync("Unauthorized");
                        return;
                    }

                    // Authorization logic
                    if (!IsAuthorized(context))
                    {
                        context.Response.StatusCode = 403; // Forbidden
                        await context.Response.WriteAsync("Forbidden");
                        return;
                    }
                }

                await next(context);
            }

            catch (Exception ex) {
                Console.WriteLine(ex.ToString());
            }

            
        }

        private bool IsAuthenticated(HttpContext context)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (string.IsNullOrEmpty(token))
            {
                return false;
            }

            try
            {
                // Validate JWT token (assuming a method ValidateToken exists)
                //var validatedToken = ValidateToken(token);
                //if (validatedToken == null)
                //{
                //    return false;
                //}

                // Attach user to context on successful JWT validation
                //context.Items["User"] = validatedToken;
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token validation failed");
                return false;
            }
        }

        //private YourUserClass ValidateToken(string token)
        //{
        //    // Your logic to validate the JWT token and return the user
        //    // For example, using JWT security token handler and validation parameters
        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var key = Encoding.ASCII.GetBytes("yourSuperSecretKey");

        //    tokenHandler.ValidateToken(token, new TokenValidationParameters
        //    {
        //        ValidateIssuerSigningKey = true,
        //        IssuerSigningKey = new SymmetricSecurityKey(key),
        //        ValidateIssuer = true,
        //        ValidateAudience = true,
        //        ValidIssuer = "yourIssuer",
        //        ValidAudience = "yourAudience",
        //        ClockSkew = TimeSpan.Zero
        //    }, out SecurityToken validatedToken);

        //    var jwtToken = (JwtSecurityToken)validatedToken;
        //    var userId = jwtToken.Claims.First(x => x.Type == "id").Value;

        //    // Retrieve user details from your database or another source using userId
        //    return GetUserById(userId);
        //}

        //private YourUserClass GetUserById(string userId)
        //{
        //    // Your logic to retrieve user from your data source
        //    return new YourUserClass(); // Placeholder, replace with actual logic
        //}
        private bool IsAuthorized(HttpContext context)
        {
            // Your authorization logic here
            // Check user roles or permissions
            return false; // Placeholder, replace with actual logic
        }
    }
}
