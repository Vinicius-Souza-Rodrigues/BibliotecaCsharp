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
}
