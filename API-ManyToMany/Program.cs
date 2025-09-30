using API_ManyToMany_1.Application;
using API_ManyToMany_1.Data;
using API_ManyToMany_1.Domain;
using ClassLibrary1API_ManyToMany_1.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<UserPostContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("dbconn")));  //add
builder.Services.AddScoped<IUserPost<Post,int>, PostRepository>();

builder.Services.AddScoped<UserRepository>();  //add
 
builder.Services.AddScoped<PostService>();


builder.Services.AddScoped<UserService>();  //add

builder.Services.AddControllers().AddJsonOptions(opt =>
{
    opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;                    //prevent detected cycles error - for include userpost in user
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
