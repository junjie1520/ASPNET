using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CaoJunjie_API.Data;
using CaoJunjie_API.Services;
using Microsoft.EntityFrameworkCore;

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
// Services
builder.Services.AddScoped<AnimalService>();
builder.Services.AddScoped<AdoptantService>();

// --------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RefugiContext>();
    context.Database.EnsureCreated();
}
app.Run();