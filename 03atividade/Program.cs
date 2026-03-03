// Variáveis

Console.Write("Digite a sua primeira nota: ");
double numero1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Digite a sua segunda nota: ");
double numero2 = Convert.ToDouble(Console.ReadLine());


// Cálculo da média
double media = (numero1+numero2)/2;


// Estrutura Condicional
if (media >= 7)
{
    Console.Write("Aprovado!");
}
else if (media >= 5 && media <= 6.9)
{
    Console.Write("Recuperação!");
}
else
{
    Console.Write("Reprovado!");
}

Console.WriteLine($"Sua média foi: {media}");