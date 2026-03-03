// Variáveis
Console.Write("Digite o Valor a ser gasto: ");
double valor = Convert.ToInt16(Console.ReadLine());

Console.Write("Forma de pagamento é á vista[Y/N]:");
string pagamento = Console.ReadLine();

// Condicional
if (valor >= 100 && pagamento == "Y")
{
    Console.WriteLine($"Desconto de 10%! Total a pagar R${valor*0.9}");
}
else if(pagamento == "N"){
    Console.WriteLine("A nossa loja não aceita outras formas de pagamento, pedimos perdão!");
    Console.WriteLine("Volte sempre!");
}
else
{
    Console.WriteLine($"O valor a ser pago será R${valor}");
}