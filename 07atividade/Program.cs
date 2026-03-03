using System.ComponentModel;
using System.Linq.Expressions;
using System.Runtime.ConstrainedExecution;

int cont = 0;
int op = 0;
int op2 = 0;

// Variáveis Saldo/Retirar/Depositar

double banco = 0;
double retirarBanco;
bool perfil = false;

// Variáveis do Perfil

string nome = "";
string cpf = "";
string email = "";
string numero = "";

// Variáveis de Senha

string senha= "";
string confirmSenha= "";

// Variáveis de validação

bool cadastro = false;
bool confirm = false;
bool access = false;

// Variáveis de Cadastro

string usuarioCadastro= "";
string senhaCadastro= "";

string usuario= "";
// string confirmEmail= "";


for(int i = 1;i != cont; i++)
{
    Console.WriteLine("-- Painel de Login --");
    Console.WriteLine("");

    Console.WriteLine("[1] Fazer Login.");
    Console.WriteLine("[2] Fazer Cadastro.");

    if(access == true)
    {
        Console.WriteLine("[3] Acessar Banco.");   
    }

    Console.Write("Escolha uma opção: ");

    op = Convert.ToInt16(Console.ReadLine());
    Console.Clear();

    // 01 Fazer login     

    if (op == 1 && cadastro == true)
    {  
        do
        {
            Console.WriteLine("-- Painel de Login --");
            Console.WriteLine("");

            Console.WriteLine("Digite suas informações ->");
            Console.WriteLine("");

            Console.Write("Usuario: ");
            usuario = Console.ReadLine();

            Console.Write("Senha: ");
            senha = Console.ReadLine();

            Console.Write("Confirme sua senha: ");
            confirmSenha = Console.ReadLine();

            if(usuario != usuarioCadastro)
            {
                Console.WriteLine("Usuario ou senha incorreto!");
                confirm = false;
                Console.ReadKey();
                Console.Clear();
            }
            else
            {
                confirm = true;
                if(senha != confirmSenha)
                {
                    Console.WriteLine("Usuario ou senha incorreto!");
                    confirm = false;
                    Console.ReadKey();
                    Console.Clear();
                }else if (senha == confirmSenha)
                {
                    if(senha == senhaCadastro)
                    {
                        confirm = true;
                        access = true;
                        Console.WriteLine("Login efetuado com sucesso!");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
            }
        }while(confirm == false);
    }
    else if(op == 1 && cadastro == false)
    {
        Console.WriteLine("Você não possui cadastro!");
        Console.ReadKey();
        Console.Clear();
    }

    // 02 Fazer Cadastro
    if(op == 2 && cadastro == false)
    {
        do
        {
                
            Console.WriteLine("-- Painel de Cadastro --");
            Console.WriteLine("");

            Console.WriteLine("Insira suas credenciais ->");
            Console.WriteLine("");

            Console.Write("Usuario: ");
            usuarioCadastro = Console.ReadLine();
            Console.Write("Senha: ");
            senhaCadastro = Console.ReadLine();
            Console.Write("Confirme sua senha: ");
            confirmSenha = Console.ReadLine();

            if(senhaCadastro == confirmSenha)
            {
                cadastro = true;
                Console.WriteLine("Conta criada com sucesso!!");
                Console.WriteLine("");

                Console.WriteLine("Pressione Enter para voltar...");
                Console.ReadKey();
                Console.Clear();
            }
            else
            {
                Console.WriteLine("Você esta usando senhas diferentes!");
                Console.ReadKey();
                Console.Clear();
            }
        }while(cadastro == false);
    }else if(op == 2 && cadastro == true) 
    {
        Console.WriteLine("Você ja possui cadastro!");
        Console.ReadKey();
        Console.Clear();    
    }

    // 03 Acessar banco
    if(op == 3 && access == true)
    {
        Console.WriteLine("Bem vindo! Você acessou o painel do banco FIC.");
        Console.WriteLine("Pressione Enter para continuar...");
        Console.ReadKey();
        Console.Clear();
        break;
    }

}

// Estrutura de Repetição (Painel)

for(int i = 1; i != cont; i++)
{
    // Escolhas
    Console.WriteLine("-- Bem vindo ao painel do banco FIC --");
    Console.WriteLine("[1] Acessar painel do cliente.");
    Console.WriteLine("[2] Acessar conta bancaria.");
    Console.WriteLine("[3] Adicionar fundos a conta bancaria.");
    Console.WriteLine("[4] Retirar fundos.");
    Console.WriteLine("[5] Sair do painel.");

    Console.Write("Digie uma opção: ");
    op2 = Convert.ToInt16(Console.ReadLine());
    Console.Clear();

    // Condição

    // 01 painel do cliente
    if(op2 == 1)
    {
        
        if (perfil == false)
        {
            Console.WriteLine("-- Painel do Cliente --");

            Console.WriteLine("Suas informações não foram cadastradas!");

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
    if (op2 == 2)
    {
        Console.WriteLine("-- Painel de Fundos --");
        Console.WriteLine($"Saldo disponivel: {banco}");

        Console.WriteLine("Pressione Enter para voltar...");
        Console.ReadKey();
        Console.Clear();

    }

    // 03 Adicionar fundos
    if(op2 == 3)
    {
        Console.WriteLine("-- Painel de Fundos --");
        Console.WriteLine($"Seu saldo disponivel: R${banco}");
        Console.Write("Depositar fundos: ");
        banco = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Pressione Enter para voltar...");
        Console.ReadKey();
        Console.Clear();
        
        op2 = 0;
    }

    // 04 Retirar fundos
    if (op2 == 4)
    {
        Console.WriteLine("-- Painel de Fundos --");
        Console.WriteLine($"Saldo disponivel: R${banco}");
        Console.Write("Retirar: ");
        retirarBanco = Convert.ToDouble(Console.ReadLine());
        if(retirarBanco > banco)
        {
            Console.WriteLine("Saldo Insuficiente!");
        }
        else
        {
            banco = banco - retirarBanco;

            Console.WriteLine($"Você retirou R${retirarBanco}");

            retirarBanco = 0;
        }


        Console.WriteLine("Pressione Enter para voltar...");
        Console.ReadKey();
        Console.Clear();
    }

    // 05 Sair do painel
    if(op2 == 5)
    {
        Console.WriteLine("Obrigado por acessar nossos serviços! Volte sempre.");

        Console.WriteLine("Pressione Enter para sair...");
        Console.ReadKey();
        Console.Clear();

        break;
    }
}