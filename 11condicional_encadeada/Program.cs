// Variável

Console.Write("Digite a nota do(a) aluno(a): ");
double media = Convert.ToInt16(Console.ReadLine());

// Estrutura Encadeada
if (media >= 7)
{
    Console.WriteLine("Aprovado!");
}
else if (media >= 5)
{
    Console.WriteLine("Em exame!");
}
else if (media > 10 || media < 0)
{
    Console.WriteLine("Número invalido!");
}
else
{
    Console.WriteLine("Reprovado!");
}