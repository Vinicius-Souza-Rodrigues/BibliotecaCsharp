using SistemaDeBiblioteca_Models;

namespace SistemaDeBiblioteca_Repository;

public class LivroRepository()
{
    private readonly List<Livro> _livroRepository = new List<Livro>();

    public void AdicionarLivro(Livro livro)
    {
        _livroRepository.Add(livro);
    }

    public List<Livro> ListarLivros()
    {
        return _livroRepository;
    }

    public Livro ListarLivrosPorNome(string nomeLivro)
    {
        foreach(Livro livro in _livroRepository)
        {
            if (livro.Nome == nomeLivro)
                return livro;
        }

        return null;
    }

}
