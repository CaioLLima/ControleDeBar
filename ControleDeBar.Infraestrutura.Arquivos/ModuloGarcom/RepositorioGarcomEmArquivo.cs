using ControleDeBar.Dominio.ModuloGarcom;
using ControleDeBar.Infraestrutura.Arquivos.Compartilhado;

namespace ControleDeBar.Infraestrutura.Arquivos.ModuloGarcom;

public class RepositorioContaEmArquivo : RepositorioBaseEmArquivo<Garcom>
{
    public RepositorioContaEmArquivo(ContextoDados contextoDados) : base(contextoDados)
    {
    }

    protected override List<Garcom> ObterRegistros()
    {
        return contextoDados.Garcons;
    }
}
