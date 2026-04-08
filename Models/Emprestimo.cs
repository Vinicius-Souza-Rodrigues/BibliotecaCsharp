namespace SistemaDeBiblioteca_Models;

public class Emprestimo
{
    public Emprestimo(Usuario usuario, Livro livro)
    {
         UsuarioEmprestimo = usuario;
         LivroEmprestimo = livro;
    }

    public Usuario UsuarioEmprestimo { get; set; }
    public Livro LivroEmprestimo { get; set; }
    public DateTime DataEmprestimo { get; set; } = DateTime.Now;
}
