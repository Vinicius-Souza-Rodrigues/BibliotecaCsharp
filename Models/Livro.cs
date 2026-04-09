using SistemaDeBiblioteca_Enums;

namespace SistemaDeBiblioteca_Models;

public class Livro
{
    public Livro(string nome, string autor, int anoPublicacao)
    {
        Nome = nome;
        Autor = autor;
        AnoPublicacao = anoPublicacao;
        StatusDoLivro = StatusLivroEnum.Disponivel;
    }

    public string Nome { get; set; }
    public string Autor { get; set; }
    public int AnoPublicacao { get; set; }
    public StatusLivroEnum StatusDoLivro { get; set; }

    public void EmprestarLivro()
    {
        if (StatusDoLivro == StatusLivroEnum.Disponivel)
        {
            Console.WriteLine("o livro já esta emprestado");
            return;
        }

        StatusDoLivro = StatusLivroEnum.Emprestado;
    }

    public void DevolverLivro()
    {
        if (StatusDoLivro == StatusLivroEnum.Emprestado)
        {
            Console.WriteLine("o livro já esta disponivel");
            return;
        }

        StatusDoLivro = StatusLivroEnum.Disponivel;
    }
}
