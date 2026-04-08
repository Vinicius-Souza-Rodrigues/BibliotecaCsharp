using SistemaDeBiblioteca.UI;
using SistemaDeBiblioteca_Models;
using SistemaDeBiblioteca_Service;
using SistemaDeBiblioteca_Repository;
using SistemaDeBiblioteca_DTO;

int opcaoEscolha;

Database database = new Database();
LivroService livroService = new LivroService(database);
EmprestimoService emprestimoService = new EmprestimoService(database);

database.AdicionarUsuario(new Usuario("pedro", "pedro@gmail.com", "123"));

while(true)
{
    opcaoEscolha = Menu.MostrarMenu();


    switch(opcaoEscolha)
    {
        case 1:
            CadastroLivroDTO livro = Menu.CadastrarLivro();
            livroService.CadastrarLivro(livro);
        break;

        case 2:
            Menu.MostrarLivro(livroService.ListarLivros());
        break;

        case 3:
        break;

        case 4:
        break;

        case 5:
            var emprestimoCorpo = Menu.EmprestarLivro();
            emprestimoService.RealizarEmprestimo(emprestimoCorpo);
        break;

        case 6:
        break;

    }
}
