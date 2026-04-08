using SistemaDeBiblioteca_Models;

namespace SistemaDeBiblioteca.UI;

public class Menu
{
    public static void MostrarMenu()
    {
        Console.WriteLine("Qual opção abaixo você quer ver? ");
        Console.WriteLine("1 - Cadastrar Livro ");
        Console.WriteLine("2 - Mostrar Livros");
        Console.WriteLine("3 - Deletar Livro");
        Console.WriteLine("4 - Atualizar Livro ");
        Console.WriteLine("5 - Sair");
    }

    public static Livro CadastrarLivro()
    {
        string nomeLivro;
        string nomeAutor;
        int anoPublicacao;

        Console.WriteLine("Digite o nome do livro: ");
        nomeLivro = Console.ReadLine();
        while(string.IsNullOrWhiteSpace(nomeLivro))
        {
            Console.WriteLine("O valor inserido é invalido, tente novamente!: ");
            nomeLivro = Console.ReadLine();
        }

        Console.WriteLine("Digite o nome do autor: ");
        nomeAutor = Console.ReadLine();
        while(string.IsNullOrWhiteSpace(nomeAutor))
        {
            Console.WriteLine("O valor inserido é invalido, tente novamente");
            nomeAutor = Console.ReadLine();
        }

        Console.WriteLine("Digite o ano de publicação do livro!: ");
        while(!int.TryParse(Console.ReadLine(), out anoPublicacao) || anoPublicacao < 0 || anoPublicacao > 2026) 
            Console.WriteLine("O valor inserido é invalido, tente novamente!: ");
        
        return new Livro(nomeLivro, nomeAutor, anoPublicacao);
    }

    public static void MotrarLivro(List<Livro> listaLivros)
    {
        foreach(Livro livro in listaLivros)
        {
            Console.WriteLine($"Nome: {livro.Nome}, Livro: {livro.Autor}");
        }

    }

    public static string MostrarDeletarLivro()
    {
        return "";
    }

    public static string MostrarAtualizarLivro()
    {
        return "";
    }

}
