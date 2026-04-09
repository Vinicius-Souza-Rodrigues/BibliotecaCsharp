namespace SistemaDeBiblioteca_Models;
using SistemaDeBiblioteca_Enums;

public class Usuario
{
    public Usuario(string nome, string email, string senha)
    {
        Nome = nome;
        Email = email;
        Senha = senha;
        StatusDaConta = StatusContaEnum.Ativo;
    }

    public string Nome { get; set; }
    public string Email { get; set; }
    private string Senha { get; set; }
    public StatusContaEnum StatusDaConta { get; set; }
}
