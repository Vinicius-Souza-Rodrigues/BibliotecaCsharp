using SistemaDeBiblioteca_Models;
using SistemaDeBiblioteca_Repository;
using SistemaDeBiblioteca_DTO;
namespace SistemaDeBiblioteca_Service;

public class LivroService
{
    public LivroService(Database database)
    {
        SimulacaoDatabase = database;
    }

    private Database SimulacaoDatabase { get; set; }
    public void CadastrarLivro(CadastroLivroDTO cadastrolivroDTO)
    {
        foreach (Livro livroBanco in SimulacaoDatabase.ListarLivros())
        {
            if (livroBanco.Nome == cadastrolivroDTO.NomeLivro)
            {
                Console.WriteLine("O livro ja foi cadastrado");
                return;
            }
        }

        Livro livro = new Livro(cadastrolivroDTO.NomeLivro, cadastrolivroDTO.NomeAutor, cadastrolivroDTO.DataPublicacao);

        SimulacaoDatabase.AdicionarLivro(livro);
    }

    public List<Livro> ListarLivros()
    {
        return SimulacaoDatabase.ListarLivros();
    }
}
