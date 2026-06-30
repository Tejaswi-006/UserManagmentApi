namespace UserManagementAPI.Middleware;
public class LoggingMiddleware{
private readonly RequestDelegate next;
public LoggingMiddleware(RequestDelegate n){next=n;}
public async Task InvokeAsync(HttpContext c){Console.WriteLine($"{c.Request.Method} {c.Request.Path}");await next(c);}
}