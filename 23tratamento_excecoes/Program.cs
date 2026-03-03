// Estrutura utilizada para identificar erros, e simplificar

try
{
    Console.Write("Informe um número: ");
    int numero = Convert.ToInt16(Console.ReadLine());
}

// mensagem de erro de sistema
catch(Exception error)
{
    Console.WriteLine("Ocorreu uma falha!" + error.Message);
}

// Mensagem de finalização de sistema
finally
{
    Console.WriteLine("Sistema finalizado!");
}