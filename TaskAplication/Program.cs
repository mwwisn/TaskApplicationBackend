using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TaskAplication.Data;
using TaskAplication.Repository;
using TaskAplication.Services;
using Microsoft.OpenApi.Models;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();
// Add services to the container.
builder.Services.AddDbContext<ToDoDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("TodoConnection")));
builder.Services.AddDbContext<UserDbbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("UserConnection")));


// Rejestracja generycznego repozytorium do tasków
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

// Rejestracja repozytorium u¿ytkownika
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ToDoService>();
//Register our DB Context
builder.Services.AddScoped(typeof(DbContext), typeof(ToDoDbContext));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>

{
    c.SwaggerDoc("v1", new OpenApiInfo


    {
        Version = "v1",

        Title = "JWT Api",

        Description = "SECURES API using JWT",

    }
        );
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()

    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,

        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme."
    }
        );
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    }

        );
}
    );

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"])),
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
    };
}
);
builder.Services.AddScoped<JwtServices>();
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
