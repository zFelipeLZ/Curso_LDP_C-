// Variáveis

int cont = 0;
Console.WriteLine("-- Bem vindo a sua Tabúada automatica! --");

Console.Write("Digite o número desejado:");
int num1 = Convert.ToInt16(Console.ReadLine());


// Estrutura de repetição
for (int i=1; i <= 9; i++)
{
    Console.WriteLine($"{num1} X {i} = {num1 * i}");
}