using Microsoft.EntityFrameworkCore;
using CatChat.Server.Data;
using CatChat.Server.Services;
using CatChat.Server.Hubs;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SERVICES CONFIGURATION ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://192.168.1.172:4200") 
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); 
    });
});

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddSingleton<GameWorld>();

builder.Services.AddDbContext<CatChatDbContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<ITokenService, TokenService>();

Program.ConfigureJwtAuthentication(builder);

var app = builder.Build();

// --- 2. MIDDLEWARE PIPELINE ---
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Force the redirect to port 7049
app.Use((context, next) =>
{
    context.Request.Scheme = "https";
    return next();
});

// CORS must be applied BEFORE Auth and Hub mapping
app.UseCors("CorsPolicy"); 

app.UseAuthentication(); 
app.UseAuthorization();  

app.MapControllers();
app.MapHub<ChatHub>("/chathub"); 

// --- 3. BOOT UP THE LIVE GAME WORLD ---
using (IServiceScope iServiceScope = app.Services.CreateScope())
{
    var dbContext = iServiceScope.ServiceProvider.GetRequiredService<CatChatDbContext>();
    var liveWorld = iServiceScope.ServiceProvider.GetRequiredService<GameWorld>();

    var permanentRooms = dbContext.ChatRooms.ToList();

    foreach (var dbRoom in permanentRooms)
    {
        liveWorld.ActiveRooms.TryAdd(dbRoom.Id, new LiveChatRoom { 
            Id                  = dbRoom.Id,
            Name                = dbRoom.Name,
            PNGFilePath         = dbRoom.PNGFilePath,
            MaxCatsAllowed      = dbRoom.MaxCatsAllowed
            });
    }
    
    Console.WriteLine($"[World Engine] Successfully loaded {permanentRooms.Count} permanent rooms into RAM.");
}

app.Run();