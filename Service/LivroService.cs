using SistemaDeBiblioteca_Models;
using SistemaDeBiblioteca_Repository;
namespace SistemaDeBiblioteca_Service;

public class LivroService
{
    public LivroService(Database database)
    {
        SimulacaoDatabase = database;
    }

    private Database SimulacaoDatabase { get; set; }
    public void CadastrarLivro(Livro livro)
    {
        //validaca aq dps se o livro existe ja
        SimulacaoDatabase.AdicionarLivro(livro);
    }

    public List<Livro> ListarLivros()
    {
        return SimulacaoDatabase.ListarLivros();
    }
}
