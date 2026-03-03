// Variável

Console.WriteLine("Digite sua idade para verificação: ");
int idade = Convert.ToInt16(Console.ReadLine());

// Condicional

if(idade >= 18)
{
    Console.WriteLine("Pode obter a CNH");
}
else
{
    Console.WriteLine("Idade invalida!");
}