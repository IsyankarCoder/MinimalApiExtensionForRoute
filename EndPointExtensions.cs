using Microsoft.AspNetCore.OpenApi;
public static class EndPointExtensions
{
    public static void MapProductExtensions(this IEndpointRouteBuilder endpoints)
    {
        /* endpoints.MapGet("/products", async context =>
         {
             await context.Response.WriteAsync("Product Extensions Endpoint");
         });
         endpoints.MapGet("/products/{id}",  context =>
         {
             var id = context.Request.RouteValues["id"];
             return (Task)Results.Ok($"Product Details for ID: {id}");
             //await context.Response.WriteAsync($"Product Details for ID: {id}");
         });
         endpoints.MapPost("/products", async context =>
         {
             await context.Response.WriteAsync("Product Created");
         });*/
    }

    public static void MapProductExtensionsOld(this WebApplication webApplication)
    {
        /* webApplication.MapGet("/products", async context =>
         {
             await context.Response.WriteAsync("Product Extensions Endpoint");
         }).WithName("GetProducts").WithDisplayName("Get Products")
         .WithDescription("Retrieves a list of products").WithOpenApi(); // Swagger için


         webApplication.MapGet("/products/{id}", async context =>
         {
             var id = context.Request.RouteValues["id"];
             await Results.Ok($"Product Details for ID: {id}").ExecuteAsync(context);
         }).WithName("GetProductById");

         webApplication.MapPost("/products", async context =>
         {
             await context.Response.WriteAsync("Product Created");
         }).WithName("CreateProduct");*/
    }
    public static void MapProductExtensions(this WebApplication webApplication)
    {
        webApplication.MapGet("/products", () => "Product Extensions Endpoint")
            .WithName("GetProducts")
            .WithOpenApi();

        webApplication.MapGet("/products/{id}", (string id) => $"Product Details for ID: {id}")
            .WithName("GetProductById")
            .WithOpenApi();

        webApplication.MapPost("/products", () => "Product Created")
            .WithName("CreateProduct")
            .WithOpenApi();
    }
}
