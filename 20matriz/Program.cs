// Matriz

string[,] dados =
{
    {"Felipe", "São Raimundo Nonato"},
    {"Juliana", "Campinas"},
    {"Cleber", "Joinville"},
    {"Marcela", "Londrina"}
};

// Exibir Dados

Console.WriteLine(dados[0,0]);

foreach(string dado in dados)
{
    Console.WriteLine(dado);
}