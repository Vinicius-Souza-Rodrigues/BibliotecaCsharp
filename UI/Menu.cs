using SistemaDeBiblioteca_Models;
using SistemaDeBiblioteca_Service;
using SistemaDeBiblioteca_DTO;

namespace SistemaDeBiblioteca.UI;

public static class Menu
{
    public static int MostrarMenu()
    {
        int opcaoEscolha;

        Console.WriteLine("Qual opção abaixo você quer ver? ");
        Console.WriteLine("1 - Cadastrar Livro ");
        Console.WriteLine("2 - Mostrar Livros");
        Console.WriteLine("3 - Deletar Livro");
        Console.WriteLine("4 - Atualizar Livro ");
        Console.WriteLine("5 - Realizar Emprestimo");
        Console.WriteLine("6 - Devolver Livro");
        Console.WriteLine("7 - Sair");

        while(!int.TryParse(Console.ReadLine(), out opcaoEscolha) || opcaoEscolha < 1 || opcaoEscolha > 7)
        Console.WriteLine("A escolha é invalida, tente novamente");

        return opcaoEscolha;
    }

    public static CadastroLivroDTO CadastrarLivro()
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
        
        return new CadastroLivroDTO(nomeLivro, nomeAutor, anoPublicacao);
    }

    public static void MostrarLivro(List<Livro> listaLivros)
    {
        Console.WriteLine("==================================== Lista de Livros ==================================");
        foreach(Livro livro in listaLivros)
            Console.WriteLine($"-| Nome: {livro.Nome}, Livro: {livro.Autor}, Ano de Publicação: {livro.AnoPublicacao}, Status do livro: {livro.StatusDoLivro} |-\n");
    }

    public static EmprestimoDTO EmprestarLivro()
    {
        string livroNome;
        string usuarioNome;

        Console.WriteLine("Digite o nome do livro que você quer emprestar");
        livroNome = Console.ReadLine();
        while(string.IsNullOrWhiteSpace(livroNome))
        {
            Console.WriteLine("O nome digitado é invalido ou é nulo, tente novamente");
            livroNome = Console.ReadLine();            
        }

        Console.WriteLine("Digite o nome do usuario do emprestimo: ");
        usuarioNome = Console.ReadLine();
        while(string.IsNullOrWhiteSpace(usuarioNome))
        {
            Console.WriteLine("O nome do usuario digitado é invalido ou nulo, tente novamente");
            usuarioNome = Console.ReadLine();
        }
        
        return new EmprestimoDTO(usuarioNome, livroNome);
    }

    public static EmprestimoDTO DevolverLivro()
    {
        string nomeLivro;
        string nomeUsuario;

        Console.WriteLine("Digite o nome do livro que vai ser devolvido: ");
        nomeLivro = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(nomeLivro))
        {
            Console.WriteLine("O valor inserido é invalido, tente novamente!: ");
            nomeLivro = Console.ReadLine();
        }

        Console.WriteLine("Digite o nome do usuario que vai devolver o livro: ");
        nomeUsuario = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(nomeUsuario))
        {
            Console.WriteLine("O nome inserido do usuario é invalido, tente novamente: ");
            nomeUsuario = Console.ReadLine();
        }

        return new EmprestimoDTO(nomeUsuario, nomeLivro);
    }

}
