using lab4_SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddCors(options => options.AddPolicy("CorsPolicy", p =>
    p.AllowAnyHeader().AllowAnyMethod().SetIsOriginAllowed(_ => true).AllowCredentials()));
var app = builder.Build();
app.UseCors("CorsPolicy");
app.UseRouting();
app.MapControllers();
app.MapHub<ProgressHub>("/progressHub");
app.Run();
