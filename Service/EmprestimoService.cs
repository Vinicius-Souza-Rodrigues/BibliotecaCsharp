using SistemaDeBiblioteca_Models;
using SistemaDeBiblioteca_Enums;
using SistemaDeBiblioteca_Repository;
using SistemaDeBiblioteca_DTO;

namespace SistemaDeBiblioteca_Service;

public class EmprestimoService
{
    public EmprestimoService(Database database)
    {
        SimulacaoDatabase = database;
    }

    private Database SimulacaoDatabase { get; set; }
    public void RealizarEmprestimo(EmprestimoCorpoDTO emprestimoDTO)
    {
        Usuario usuario = SimulacaoDatabase.ListarUsuariosPorNome(emprestimoDTO.usuarioNome);
        Livro livro = SimulacaoDatabase.ListarLivrosPorNome(emprestimoDTO.livroNome);

        if (usuario == null)
        {
            Console.WriteLine("o usuario está nulo");
            return;
        }

        if (livro == null)
        {
            Console.WriteLine("o livro está nulo");
            return;
        }

        if (livro.StatusDoLivro == StatusLivroEnum.Emprestado)
        {
            Console.WriteLine("O livro escolhido ja foi emprestado");
            return;
        }

        Emprestimo emprestimo = new Emprestimo(usuario, livro);

        livro.StatusDoLivro = StatusLivroEnum.Emprestado;

        SimulacaoDatabase.AdicionarEmprestimo(emprestimo);
    }

    public void RealizarDevolucao(Usuario usuario, Livro livro)
    {
        
    }
}
