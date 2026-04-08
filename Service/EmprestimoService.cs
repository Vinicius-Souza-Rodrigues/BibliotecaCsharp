using SistemaDeBiblioteca_Models;
using SistemaDeBiblioteca_Enums;
using SistemaDeBiblioteca_Repository;

namespace SistemaDeBiblioteca_Service;

public class EmprestimoService
{
    public EmprestimoService(Database database)
    {
        SimulacaoDatabase = database;
    }

    private Database SimulacaoDatabase { get; set; }
    public void RealizarEmprestimo(Usuario usuario, Livro livro)
    {

        if (livro.StatusDoLivro == StatusLivroEnum.Emprestado)
        {
            Console.WriteLine("O livro escolhido ja foi emprestado");
            return;
        }

        Emprestimo emprestimo = new Emprestimo(usuario, livro, DateTime.Now);

        livro.StatusDoLivro = StatusLivroEnum.Emprestado;

        SimulacaoDatabase.AdicionarEmprestimo(emprestimo);
    }

    public void RealizarDevolucao(Usuario usuario, Livro livro)
    {
        
    }
}
