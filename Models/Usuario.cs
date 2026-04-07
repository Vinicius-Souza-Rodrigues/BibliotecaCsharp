namespace SistemaDeBiblioteca_Models;
using SistemaDeBiblioteca_Enums;

public abstract class Usuario
{
    public Usuario(string nome, string email, string senha)
    {
        Nome = nome;
        Email = email;
        Senha = senha;
        StatusDaConta = StatusContaEnum.Ativo;
    }

    protected string Nome { get; set; }
    protected string Email { get; set; }
    protected string Senha { get; set; }
    protected StatusContaEnum StatusDaConta { get; set; }
}
