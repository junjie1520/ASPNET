using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.EntityFrameworkCore;
using RefugiApp;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<RefugiContext>(o =>
    o.UseSqlite(builder.Configuration
            .GetConnectionString("Refugi"))
        .UseLazyLoadingProxies());

builder.Services.AddControllers().AddJsonOptions(o =>
{
    var j = o.JsonSerializerOptions;
    j.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    j.Converters.Add(new JsonStringEnumConverter());
    j.PropertyNamingPolicy = null;
    j.NumberHandling = JsonNumberHandling.Strict;
    j.TypeInfoResolver = new DefaultJsonTypeInfoResolver
    {
        Modifiers = { t =>
        {
            foreach (var p in t.Properties.ToList())
                if (p.AttributeProvider is MemberInfo m
                    && Attribute.IsDefined(m, typeof(JsonIgnoreAttribute), true))
                    t.Properties.Remove(p);
        } }
    };
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();