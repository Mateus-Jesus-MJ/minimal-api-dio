using MinimalApi.Dominio.DTOs;

var builder = WebApplication.CreateSlimBuilder(args);

var app = builder.Build();

app.MapPost("/login", (LoginDTO loginDTO) =>
{
    if (loginDTO.Email == "adm@teste.com" && loginDTO.Senha == "123456")
        return Results.Ok("Login com sucesso");
    else
        return Results.Unauthorized();
});

app.Run();
