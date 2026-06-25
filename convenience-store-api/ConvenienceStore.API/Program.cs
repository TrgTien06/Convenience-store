using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using FluentValidation;
using FluentValidation.AspNetCore;
using Serilog;
using ConvenienceStore.Infrastructure;
using ConvenienceStore.Application.Validators;
using ConvenienceStore.API.Middleware;
using ConvenienceStore.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ===== Serilog =====
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// ===== Services =====
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

// Infrastructure (DbContext, Repositories, Services, AutoMapper)
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSingleton<IEmailService, EmailService>();

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
            "http://localhost:5173",
            "http://localhost:5035"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ===== Build App =====
var app = builder.Build();

// ===== Auto Reset Oracle Sequences (Fix ORA-32793) =====
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ConvenienceStore.Infrastructure.Data.AppDbContext>();
    try
    {
        var conn = dbContext.Database.GetDbConnection();
        await conn.OpenAsync();

        var resetSql = @"
DECLARE
    v_max_id NUMBER;
    v_curr_val NUMBER;
    v_seq_name VARCHAR2(128);
BEGIN
    FOR rec IN (
        SELECT table_name, column_name, sequence_name
        FROM user_tab_identity_cols
    ) LOOP
        v_seq_name := rec.sequence_name;
        
        EXECUTE IMMEDIATE 'SELECT NVL(MAX(""' || rec.column_name || '""), 0) FROM ""' || rec.table_name || '""'
            INTO v_max_id;
        
        IF v_max_id > 0 THEN
            LOOP
                EXECUTE IMMEDIATE 'SELECT ""' || v_seq_name || '"".NEXTVAL FROM DUAL' INTO v_curr_val;
                EXIT WHEN v_curr_val >= v_max_id;
            END LOOP;
            DBMS_OUTPUT.PUT_LINE('Reset ' || rec.table_name || ': sequence now at ' || v_curr_val);
        END IF;
    END LOOP;
END;";

        using var cmd = conn.CreateCommand();
        cmd.CommandText = resetSql;
        await cmd.ExecuteNonQueryAsync();

        await conn.CloseAsync();
        Log.Information("Oracle sequences reset completed successfully");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Failed to reset Oracle sequences");
    }
}

// ===== Middleware Pipeline =====
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.MapControllers();

// ===== Start =====
Log.Information("Convenience Store API dang khoi dong...");
app.Run();