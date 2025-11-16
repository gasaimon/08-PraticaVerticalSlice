using Microsoft.EntityFrameworkCore;
using AprendizadoVerticalSlice.Infraestrutura;

//namespace PraticaVerticalSlice08.Funcionalidades.Categorias.ObterCategoriaPorId;
namespace AprendizadoVerticalSlice.Funcionalidades.Categorias.ObterCategoriaPorId;



public class ObterCategoriaPorIdHandler
{
    private readonly BancoDeDados _bancoDeDados;

    public ObterCategoriaPorIdHandler(BancoDeDados bancoDeDados)
    {
        _bancoDeDados = bancoDeDados;
    }

    public async Task<CategoriaResposta?> Executar(int id)
    {
        var categoria = await _bancoDeDados.Categorias
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categoria is null)
            return null;

        return new CategoriaResposta(
            categoria.Id,
            categoria.Nome,
            categoria.Descricao
        );
    }
}

public record CategoriaResposta(
    int Id,
    string Nome,
    string? Descricao
);
