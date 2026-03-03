// Variiáveis

Console.Write("Digite um número: ");
int numero1 = Convert.ToInt16(Console.ReadLine());

Console.Write("Digite um outro número: ");
int numero2 = Convert.ToInt16(Console.ReadLine());

if (numero1 == numero2)
{
    int soma = numero1 + numero2;

    Console.Write($"A soma dos dois números é: {soma}");
}
else
{
    int multiplicacao = numero1 * numero2;

    Console.Write($"A multiplicação dos números é: {multiplicacao}");
}