using BankopaGraphQL.Data;
using BankopaGraphQL.GraphQL;
using Microsoft.EntityFrameworkCore;

namespace BankopaGraphQL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<BankopaGraphQLDBContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("default")));

            builder.Services.AddGraphQLServer()
                .AddQueryType<Query>()
                .AddMutationType<Mutation>()
                .AddType<UploadType>() // Essential for file uploads
                .BindRuntimeType<Memory<byte>, ByteArrayType>();

            // Add services to the container.
            builder.Services.AddAuthorization();


            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.MapGraphQL("/graphql");
            app.MapGet("/", () => Results.Redirect("/graphql"));

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.Run();
        }
    }
}
