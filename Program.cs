using SistemaDeBiblioteca.UI;
using SistemaDeBiblioteca_Models;
using SistemaDeBiblioteca_Service;
using SistemaDeBiblioteca_Repository;
using SistemaDeBiblioteca_DTO;

int opcaoEscolha;
LivroRepository livroRepository = new LivroRepository();
EmprestimoRepository emprestimoRepository = new EmprestimoRepository();
UsuarioRepository usuarioRepository = new UsuarioRepository();
LivroService livroService = new LivroService(livroRepository);
EmprestimoService emprestimoService = new EmprestimoService(emprestimoRepository, usuarioRepository, livroRepository);

// usuarioRepository.AdicionarUsuario(new Usuario("pedro", "pedro@gmail.com", "123"));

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
            EmprestimoDTO emprestimo = Menu.EmprestarLivro();
            emprestimoService.RealizarEmprestimo(emprestimo);
        break;

        case 6:
            EmprestimoDTO devolucao = Menu.DevolverLivro();
            emprestimoService.RealizarDevolucao(devolucao);
        break;

        case 7:
        break;

    }
}
