using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

// Регистрируем SignalR
builder.Services.AddSignalR();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Регистрируем Hub — тип VoteHub должен быть доступен
app.MapHub<VoteHub>("/voteHub");

app.Run();
