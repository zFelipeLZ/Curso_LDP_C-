// Variável

Console.WriteLine("Digite a sua mensagem:");
string linguagem = Console.ReadLine();

// Estrutura de Escolha

// switch (linguagem)
// {
//     case "HTML":
//     Console.WriteLine("Linguagem de marcação.");
//     break;

//     case "CSS":
//     Console.WriteLine("Linguagem de estilização.");
//     break;
    
//     case "C#":
//     Console.WriteLine("Linguagem de programação.");
//     break;

//     default:
//     Console.WriteLine("Linguagem Desconhecida,");
//     break;
// }


// Expressão Switch

string retorno = linguagem switch
{
    
    "HTML"=> "Linguagem de marcação",
    "CSS" => "Linguagem de estilo",
    "C#"  => "Linguagem de programação",
    _     => "Linguagem de marcação",
};

Console.WriteLine(retorno);