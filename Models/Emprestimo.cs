namespace SistemaDeBiblioteca_Models;

public class Emprestimo
{
    public Emprestimo()
    {
         
    }

    public Usuario usuario { get; set; }
    public Livro livro { get; set; }
    public DateTime DataEmprestimo { get; set; }   
}
