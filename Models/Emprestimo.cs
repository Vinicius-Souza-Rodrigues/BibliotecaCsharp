namespace SistemaDeBiblioteca_Models;

public class Emprestimo
{
    public Emprestimo(Usuario usuario, Livro livro, DateTime dataEmprestimo)
    {
         UsuarioEmprestimo = usuario;
         LivroEmprestimo = livro;
         DataEmprestimo = dataEmprestimo;
    }

    public Usuario UsuarioEmprestimo { get; set; }
    public Livro LivroEmprestimo { get; set; }
    public DateTime DataEmprestimo { get; set; }
    public int QuantidadeEmprestimo { get; set; }
}
