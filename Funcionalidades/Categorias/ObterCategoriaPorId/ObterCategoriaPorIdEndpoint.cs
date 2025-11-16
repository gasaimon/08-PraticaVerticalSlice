using Microsoft.AspNetCore.Mvc;

//namespace PraticaVerticalSlice08.Funcionalidades.Categorias.ObterCategoriaPorId;
namespace AprendizadoVerticalSlice.Funcionalidades.Categorias.ObterCategoriaPorId;

public static class ObterCategoriaPorIdEndpoint
{
    public static IEndpointRouteBuilder MapObterCategoriaPorId(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/categorias/{id:int}", async (
            int id,
            [FromServices] ObterCategoriaPorIdHandler handler) =>
        {
            var resposta = await handler.Executar(id);

            if (resposta is null)
                return Results.NotFound();

            return Results.Ok(resposta);
        })
        .WithName("ObterCategoriaPorId")
        .WithTags("Categorias")
        .Produces<CategoriaResposta>(200)
        .Produces(404);

        return endpoints;
    }
}
