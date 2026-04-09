

using SistemaDeBiblioteca_Models;
using SistemaDeBiblioteca_Enums;
using SistemaDeBiblioteca_Repository;
using SistemaDeBiblioteca_DTO;

namespace SistemaDeBiblioteca_Service;

public class EmprestimoService
{
    public EmprestimoService(EmprestimoRepository emprestimo, UsuarioRepository usuario, LivroRepository livro)
    {
        EmprestimoNoRepository = emprestimo;
        UsuarioNoRepository = usuario;
        LivroNoRepository = livro;
    }

    private EmprestimoRepository EmprestimoNoRepository { get; set; }
    private UsuarioRepository UsuarioNoRepository { get; set; }
    private LivroRepository LivroNoRepository { get; set; }
    public void RealizarEmprestimo(EmprestimoDTO emprestimoDTO)
    {
        Usuario usuario = UsuarioNoRepository.ListarUsuariosPorNome(emprestimoDTO.usuarioNome);
        Livro livro = LivroNoRepository.ListarLivrosPorNome(emprestimoDTO.livroNome);

         if (usuario == null || livro == null)
        {
            Console.WriteLine("o usuario ou livro está nulo");
            return;
        }

        if (livro.StatusDoLivro == StatusLivroEnum.Emprestado)
        {
            Console.WriteLine("O livro escolhido ja foi emprestado");
            return;
        }

        if (EmprestimoNoRepository.ListaEmprestimos().Count(x => x.UsuarioEmprestimo.Nome == usuario.Nome) >= 3)
        {
            Console.WriteLine("O usuario ja tem mais de 3 emprestimos");
            return;
        }

        Emprestimo emprestimo = new Emprestimo(usuario, livro);

        livro.EmprestarLivro();

        EmprestimoNoRepository.AdicionarEmprestimo(emprestimo);
    }

    public void RealizarDevolucao(EmprestimoDTO emprestimoDTO)
    {
        Usuario usuario = UsuarioNoRepository.ListarUsuariosPorNome(emprestimoDTO.usuarioNome);
        Livro livro = LivroNoRepository.ListarLivrosPorNome(emprestimoDTO.livroNome);

        if (usuario == null || livro == null)
        {
            Console.WriteLine("o usuario ou livro está nulo");
            return;
        }

        Emprestimo emprestimo = EmprestimoNoRepository.ListaEmprestimos().FirstOrDefault(x => x.UsuarioEmprestimo.Nome == usuario.Nome && x.LivroEmprestimo.Nome == livro.Nome);

        if (emprestimo == null)
        {
            Console.WriteLine("o usuario não possui um emprestimo cadastrado");
            return;
        }

        emprestimo.AlterarDataDevolucao(DateTime.Now);

        if (emprestimo.DataDevolucao > emprestimo.DataEstimadaDevolucao)
        {
           TimeSpan diferencaDias = emprestimo.DataDevolucao - emprestimo.DataEstimadaDevolucao;
           emprestimo.DefinirMulta(2 * diferencaDias.Days);
        }   
        
        livro.DevolverLivro();
    }
}

