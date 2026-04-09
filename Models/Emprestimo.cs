namespace SistemaDeBiblioteca_Models;

public class Emprestimo
{
    public Emprestimo(Usuario usuario, Livro livro)
    {
         UsuarioEmprestimo = usuario;
         LivroEmprestimo = livro;
         DataEmprestimo = DateTime.Now;
         DataEstimadaDevolucao = DateTime.Now.AddDays(7);
    }

    public Usuario UsuarioEmprestimo { get; private set; }
    public Livro LivroEmprestimo { get; private set; }
    public DateTime DataEmprestimo { get; private set; }
    public DateTime DataDevolucao { get; private set; }
    public DateTime DataEstimadaDevolucao { get; private set; }
    public decimal ValorMulta { get; private set; }

    public void AlterarDataDevolucao(DateTime dateTime)
    {
        DataDevolucao = dateTime;
    }

    public void DefinirMulta(decimal valorDaMulta)
    {
        ValorMulta = valorDaMulta;
    }
}
