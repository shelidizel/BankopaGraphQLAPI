global using System.Collections.Generic;
global using System.Linq;
global using Bankopa.Interfaces;
global using Bankopa.Models;
global using Microsoft.EntityFrameworkCore;
global using System.ComponentModel.DataAnnotations;

global using Microsoft.AspNetCore.Mvc;
global using System;
global using Microsoft.AspNetCore.Authorization;

global using Microsoft.Extensions.Logging;
global using System.Diagnostics;

global using Microsoft.AspNetCore.Mvc.Rendering;
global using Microsoft.AspNetCore.Hosting;
global using System.IO;
global using Microsoft.AspNetCore.Http;
global using System.ComponentModel.DataAnnotations.Schema;
global using Microsoft.AspNetCore.Identity;

using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Bankopa.Repositories;
using Bankopa.GraphQLService;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllersWithViews();

//merge PurchaseOrderRepo with PurchaseOrderInterface
builder.Services.AddScoped<IAccount, AccountRepo>();
builder.Services.AddScoped<IAccountType, AccountTypeRepo>();
builder.Services.AddScoped<IJournal, JournalRepo>();
builder.Services.AddScoped<IUnit, UnitRepository>();
builder.Services.AddScoped<IProduct, ProductRepo>();
builder.Services.AddScoped<ISupplier, SupplierRepo>();
builder.Services.AddScoped<ICategory, CategoryRepo>();
builder.Services.AddScoped<IBrand, BrandRepo>();
builder.Services.AddScoped<IProductProfile, ProductProfileRepo>();
builder.Services.AddScoped<IProductGroup, ProductGroupRepo>();
builder.Services.AddScoped<ICurrency, CurrencyRepo>();
builder.Services.AddScoped<ITransType, TransTypeRepo>();
builder.Services.AddScoped<ITitle, TitleRepo>();
builder.Services.AddScoped<IDrCr, DrCrRepo>();

builder.Services.AddScoped<GraphQlService>();

//services.AddScoped<IProductAttribute, ProductAttributeRepo>();

IServiceCollection serviceCollection = builder.Services.AddDbContext<AppDBContext>(options => options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings:dbconn").Value));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<AppDBContext>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
       builder => builder.AllowAnyOrigin()
                               .AllowAnyMethod()
                               .AllowAnyHeader());
});

builder.Services.AddHttpClient();

var app = builder.Build();
//register the Encoding provider; serves pdf, excel
System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
//string WebRoot = _webHostEnvironment.WebRootPath;

if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowAllOrigins");
app.UseAuthentication();
app.UseAuthorization();


app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    endpoints.MapRazorPages();

});

app.Run();
