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
    public void RealizarEmprestimo(EmprestimoCorpoDTO emprestimoDTO)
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

        if ()

        Emprestimo emprestimo = new Emprestimo(usuario, livro);

        livro.AlterarStatusLivro();

        EmprestimoNoRepository.AdicionarEmprestimo(emprestimo);
    }

    public void RealizarDevolucao(EmprestimoCorpoDTO emprestimoDTO)
    {
        Usuario usuario = UsuarioNoRepository.ListarUsuariosPorNome(emprestimoDTO.usuarioNome);
        Livro livro = LivroNoRepository.ListarLivrosPorNome(emprestimoDTO.livroNome);

        if (usuario == null || livro == null)
        {
            Console.WriteLine("o usuario ou livro está nulo");
            return;
        }
    }
}
