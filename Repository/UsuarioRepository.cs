using SistemaDeBiblioteca_Models;

namespace SistemaDeBiblioteca_Repository;

public class UsuarioRepository
{
    private readonly List<Usuario> _usuarioRepository = new List<Usuario>();

    public void AdicionarUsuario(Usuario usuario)
    {
        _usuarioRepository.Add(usuario);
    }

    public Usuario ListarUsuariosPorNome(string nomeUsuario)
    {
        foreach(Usuario usuario in _usuarioRepository)
        {
            if (usuario.Nome == nomeUsuario)
                return usuario;
        }

        return null;
    }
}
