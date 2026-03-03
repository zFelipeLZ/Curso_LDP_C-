// Variáveis

Console.Write("Digite um número: ");
int numero1 = Convert.ToInt16(Console.ReadLine());

// Condição
if (numero1 % 2 == 0)
{
    Console.Write("O número que você digitou é PÁR!");
}
else
{
    Console.Write("O número que você digitou é Ímpar!");
}


// Sistema ternario
// Console.Write(numero1 % 2 == 0 ? "Par" : "Ímpar");