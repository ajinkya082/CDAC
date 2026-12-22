namespace _02Demo_EmptyTable
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            #region app.MapGet
            //app.MapGet("/", () => "Get: Hello World!");
            //app.MapPost("/", () => "Post: Hello World!");
            //app.MapPut("/", () => "Put: Hello World!");
            //app.MapDelete("/", () => "Delete: Hello World!"); 
            #endregion

            app.Use(async (httpContext, next) =>
            {
                await httpContext.Response.WriteAsync("<h1>hello</h1>");
                next(httpContext);

                await httpContext.Response.WriteAsync("<h1>Yeshu!!</h1>");
                await httpContext.Response.WriteAsync("<h1>Happy Birthday!!</h1>");

            });

            app.Use(async (httpContext, next) =>
            {
                await httpContext.Response.WriteAsync("<h1>Bye</h1>");
                next(httpContext);
            });

            app.Run();
        }
    }
}
