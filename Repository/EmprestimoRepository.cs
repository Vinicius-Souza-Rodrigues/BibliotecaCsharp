using SistemaDeBiblioteca_Models;

namespace SistemaDeBiblioteca_Repository;

public class EmprestimoRepository
{
    private readonly List<Emprestimo> _emprestimoRepository = new List<Emprestimo>();

    public void AdicionarEmprestimo(Emprestimo emprestimo)
    {
        _emprestimoRepository.Add(emprestimo);
    }

    public List<Emprestimo> ListaEmprestimos()
    {
        return _emprestimoRepository;
    }
}
