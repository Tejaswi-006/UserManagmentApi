namespace UserManagementAPI.Middleware;
public class ExceptionMiddleware{
private readonly RequestDelegate next;
public ExceptionMiddleware(RequestDelegate n){next=n;}
public async Task InvokeAsync(HttpContext c){try{await next(c);}catch(Exception){c.Response.StatusCode=500;await c.Response.WriteAsync("Internal Server Error");}}
}