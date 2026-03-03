// Variáveis Gerais

using System.Diagnostics;

int op = 0;
double banco = 0;
double retirarBanco;
bool perfil = false;
int cont = 0;
int cont2 = 0;




// Cadastro e Login
string senhaDigitada = "";
string usuarioDigitada = "";
string senhaCadastrada = "";
string usuarioCadastrada = "";
bool login = Convert.ToBoolean(senhaDigitada == senhaCadastrada && usuarioCadastrada == usuarioDigitada);



// Variáveis de Login
// bool login= false;
int verific;

// Variáveis de Cadastro
string senha1 = "";
string senha2 = "";
bool confirmacao = Convert.ToBoolean(senha1 == senha2);


// Variáveis do Perfil

string nome = "";
string cpf = "";
string email = "";
string numero = "";

for (int j = 0 ; j!= cont2; j++)
{
    Console.WriteLine("-- Seja Bem vindo Ao Banco FIC --");
    Console.WriteLine("");

    Console.WriteLine("[0] Fazer login.");
    Console.WriteLine("[1] Registrar-se.");
    Console.Write("Digite a uma opção: ");
    verific = Convert.ToInt16(Console.ReadLine());

    Console.Clear();

    // 00 Fazer Login
    if (verific != 0)
    {
        if (verific == 1)
        {

            for (int k = 1; k == cont2; k++)
            {
                Console.WriteLine("-- Painel de Cadastro --");
                Console.WriteLine("");

                Console.Write("Digite o seu usuarido: ");
                usuarioCadastrada = Convert.ToInt16(Console.ReadLine());

                Console.Write("Digite sua senha:");
                senha1 = Convert.ToInt16(Console.ReadLine());

                Console.Write("Confirme sua senha:");
                senha2 = Convert.ToInt16(Console.ReadLine());

                Console.WriteLine("[0] Continuar.");
                Console.WriteLine("[1] Sair.");

                Console.Write("Escolha a opção");
                cont2 = Convert.ToInt16(Console.ReadLine());
                Console.Clear();

                if (confirmacao = true)
                {
                    Console.Write("Cadastro realizado com sucesso!");
                    cont2++;


                    Console.Write("Pressione Enter para continuar...");
                    Console.ReadKey();
                    Console.Clear();

                }
                else
                {
                    Console.Write("As senhas digitadas são diferentes! Tente novamente.");

                    Console.Write("Pressione Enter para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            cont--;
        }
    }
    // 01 Fazer registro
    else
    {
        Console.WriteLine("-- Painel de Login --");
        Console.WriteLine("");

        Console.Write("Usuario: ");
        _ = Console.ReadLine();

        Console.Write("Senha: ");
        _ = Console.ReadLine();

        if (login == false)
        {
            Console.Write("Usuario ou senha invalida!");
        }
        else if (login == true)
        {

            Console.Write("Login efetuado com sucesso!");
            cont2++;

            Console.Write("Pressione Enter para continuar...");
            Console.ReadKey();
            Console.Clear();
        }

    }


}

// Estrutura de Repetição (Painel)

for(int i = 1; i != cont; i++)
{
    // Escolhas
    Console.WriteLine("-- Bem vindo ao painel de escolha --");
    Console.WriteLine("[1] Acessar painel do cliente.");
    Console.WriteLine("[2] Acessar conta bancaria.");
    Console.WriteLine("[3] Adicionar fundos a conta bancaria.");
    Console.WriteLine("[4] Retirar fundos.");
    Console.WriteLine("[5] Sair do painel.");

    Console.Write("Digie uma opção:");
    op = Convert.ToInt16(Console.ReadLine());
    Console.Clear();

    // Condição

    // 01 painel do cliente
    if(op == 1)
    {
        
        if (perfil == false)
        {
            Console.WriteLine("-- Painel do Cliente --");

            Console.WriteLine("Você não possui uma conta!");

            Console.WriteLine("Pressione Enter para continuar...");
            Console.ReadKey();
            Console.Clear();

            Console.WriteLine("- Criar conta -");

            Console.Write("Digite seu nome: ");
            nome = Console.ReadLine();

            Console.Write("Digite seu seu email: ");
            email = Console.ReadLine();
            
            Console.Write("Digite seu CPF: ");
            cpf = Console.ReadLine();

            Console.Write("Digite seu número: ");
            numero = Console.ReadLine();

            perfil = true;

            Console.WriteLine("Conta criada!!");

            Console.WriteLine("Pressione Enter para voltar...");
            Console.ReadKey();
            Console.Clear();
        }
        else
        {
            Console.WriteLine("-- Painel do Cliente --");

            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"email: {email}");
            Console.WriteLine($"cpf: {cpf}");
            Console.WriteLine($"número: {numero}");

            Console.WriteLine("Pressione Enter para voltar...");
            Console.ReadKey();
            Console.Clear();
        }
    }

    // 02 Acessar conta bancaria.
    if (op == 2)
    {
        Console.WriteLine("-- Painel de Fundos --");
        Console.WriteLine($"Saldo disponivel: {banco}");

        Console.WriteLine("Pressione Enter para voltar...");
        Console.ReadKey();
        Console.Clear();

    }

    // 03 Adicionar fundos
    if(op == 3)
    {
        Console.WriteLine("-- Painel de Fundos --");
        Console.WriteLine($"Seu saldo disponivel: R${banco}");
        Console.Write("Depositar fundos: ");
        banco = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Pressione Enter para voltar...");
        Console.ReadKey();
        Console.Clear();
        
        op = 0;
    }

    // 04 Retirar fundos
    if (op == 4)
    {
        Console.WriteLine("-- Painel de Fundos --");
        Console.WriteLine($"Saldo disponivel: R${banco}");
        Console.WriteLine("Retirar: ");
        retirarBanco = Convert.ToDouble(Console.ReadLine());

        banco = banco - retirarBanco;

        Console.WriteLine($"Você retirou R${retirarBanco}");

        retirarBanco = 0;

        Console.WriteLine("Pressione Enter para voltar...");
        Console.ReadKey();
        Console.Clear();
    }

    // 05 Sair do painel
    if(op == 5)
    {
        Console.WriteLine("Obrigado por acessar nossos serviços! Volte sempre.");

        cont++;

        Console.WriteLine("Pressione Enter para sair...");
        Console.ReadKey();
        Console.Clear();
    }

    i--;
}

