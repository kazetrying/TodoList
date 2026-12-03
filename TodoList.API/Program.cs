using TodoList.BL;
using TodoList.DL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});
builder.Services.AddOpenApi();

builder.Services.AddScoped<IBaseDL, BaseDL>();
builder.Services.AddScoped<IBaseBL, BaseBL>();

DatabaseConstant.ConnectionString = builder.Configuration.GetConnectionString("MySql")!;

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();