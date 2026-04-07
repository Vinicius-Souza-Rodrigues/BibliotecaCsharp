using SistemaDeBiblioteca.UI;
using SistemaDeBiblioteca_Models;

int opcaoEscolha;

while(true)
{
    Menu.MostrarMenu();
    while(!int.TryParse(Console.ReadLine(), out opcaoEscolha))
        Console.WriteLine("A escolha é invalida, tente novamente");

    
}
