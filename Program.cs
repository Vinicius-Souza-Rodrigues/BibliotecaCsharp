using SistemaDeBiblioteca.UI;
using SistemaDeBiblioteca_Models;
using SistemaDeBiblioteca_Service;
using SistemaDeBiblioteca_Repository;

int opcaoEscolha;

Database database = new Database();
LivroService livroService = new LivroService(database);
EmprestimoService emprestimoService = new EmprestimoService(database);

while(true)
{
    Menu.MostrarMenu();
    while(!int.TryParse(Console.ReadLine(), out opcaoEscolha) || opcaoEscolha < 1 || opcaoEscolha > 5)
        Console.WriteLine("A escolha é invalida, tente novamente");

    switch(opcaoEscolha)
    {
        case 1:
            Livro livro = Menu.CadastrarLivro();
            livroService.CadastrarLivro(livro);
        break;

        case 2:
            Menu.MotrarLivro(livroService.ListarLivros());
        break;

    }
}
