// Variáveis
using System.Data;
using System.Diagnostics;
using System.Reflection.Emit;
using System.Runtime.ConstrainedExecution;

string ?nome;

Console.WriteLine("-- Peça um nome até que seja informado 'sair'.");

do
{
    Console.Write("Digite um nome: ");
    nome = Console.ReadLine();
    if (nome != "sair")
    {
        Console.WriteLine($"Nome digitado: {nome}");
        Console.ReadKey();
        Console.Clear();
    }
    else
    {
        Console.WriteLine("Você escolheu a opção de sair!!");
        Console.Write("Obrigado! Volte sempre.");
        Console.ReadKey();
        Console.Clear();
    }

        
}
while(nome != "sair");

Console.ReadKey();