using Bookly.Configurations;
using Bookly.Entity.Mappings;
using Bookly.Repository;

using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("BookingDb"));
});

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddCustomAuthorization();

// WHY DIDINT I DO SWAGGER BEFORE? IT MAKES SO MUCH SENSE FOR API TESTING AND DOCUMENTATION

builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(BranchMappingProfile).Assembly));

builder.Services.AddApplicationServices();
builder.Services.AddValidation();

builder.Services.AddControllers()
    .AddOData(options => options
        .Select().Filter().OrderBy().Expand().Count().SetMaxTop(100)
        .AddRouteComponents("odata", ODataModelBuilderExtensions.GetEdmModel())
    );

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();



public partial class Program { }