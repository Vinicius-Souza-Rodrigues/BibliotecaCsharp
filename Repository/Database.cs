namespace SistemaDeBiblioteca_Repository;
using SistemaDeBiblioteca_Models;

public class Database
{
private readonly List<Usuario> usuariosBanco = [];
private readonly List<Livro> livroBanco = [];
private readonly List<Emprestimo> emprestimoBanco = [];


    public void AdicionarUsuario(Usuario usuario)
    {
        usuariosBanco.Add(usuario);
    }

    public void AdicionarLivro(Livro livro)
    {
        livroBanco.Add(livro);
    }

    public void AdicionarEmprestimo(Emprestimo emprestimo)
    {
        emprestimoBanco.Add(emprestimo);
    }

    public List<Livro> ListarLivros()
    {
        return livroBanco;
    }

    public Livro ListarLivrosPorNome(string nomeLivro)
    {
        foreach(Livro livro in livroBanco)
        {
            if (livro.Nome == nomeLivro)
                return livro;
        }

        return null;
    }

    public Usuario ListarUsuariosPorNome(string nomeUsuario)
    {
        foreach(Usuario usuario in usuariosBanco)
        {
            if (usuario.Nome == nomeUsuario)
                return usuario;
        }

        return null;
    }
}
