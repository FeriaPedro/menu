using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace VanessaFeria

{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao = 0;
            while (opcao != 6)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.BackgroundColor = ConsoleColor.White;
                Console.WriteLine(@"
██╗░░░██╗░█████╗░███╗░░██╗███████╗░██████╗░██████╗░█████╗░  ███████╗███████╗██████╗░██╗░█████╗░  ░░░░░░
██║░░░██║██╔══██╗████╗░██║██╔════╝██╔════╝██╔════╝██╔══██╗  ██╔════╝██╔════╝██╔══██╗██║██╔══██╗  ░░░░░░
╚██╗░██╔╝███████║██╔██╗██║█████╗░░╚█████╗░╚█████╗░███████║  █████╗░░█████╗░░██████╔╝██║███████║  █████╗
░╚████╔╝░██╔══██║██║╚████║██╔══╝░░░╚═══██╗░╚═══██╗██╔══██║  ██╔══╝░░██╔══╝░░██╔══██╗██║██╔══██║  ╚════╝
░░╚██╔╝░░██║░░██║██║░╚███║███████╗██████╔╝██████╔╝██║░░██║  ██║░░░░░███████╗██║░░██║██║██║░░██║  ░░░░░░
░░░╚═╝░░░╚═╝░░╚═╝╚═╝░░╚══╝╚══════╝╚═════╝░╚═════╝░╚═╝░░╚═╝  ╚═╝░░░░░╚══════╝╚═╝░░╚═╝╚═╝╚═╝░░╚═╝  ░░░░░░

██████╗░░█████╗░██╗░░░░░░█████╗░░██████╗░░░  ██████╗░░█████╗░░█████╗░███████╗░██████╗  ███████╗
██╔══██╗██╔══██╗██║░░░░░██╔══██╗██╔════╝░░░  ██╔══██╗██╔══██╗██╔══██╗██╔════╝██╔════╝  ██╔════╝
██████╦╝██║░░██║██║░░░░░██║░░██║╚█████╗░░░░  ██║░░██║██║░░██║██║░░╚═╝█████╗░░╚█████╗░  █████╗░░
██╔══██╗██║░░██║██║░░░░░██║░░██║░╚═══██╗██╗  ██║░░██║██║░░██║██║░░██╗██╔══╝░░░╚═══██╗  ██╔══╝░░
██████╦╝╚█████╔╝███████╗╚█████╔╝██████╔╝╚█║  ██████╔╝╚█████╔╝╚█████╔╝███████╗██████╔╝  ███████╗
╚═════╝░░╚════╝░╚══════╝░╚════╝░╚═════╝░░╚╝  ╚═════╝░░╚════╝░░╚════╝░╚══════╝╚═════╝░  ╚══════╝

░██████╗░█████╗░██╗░░░░░░██████╗░░█████╗░██████╗░░█████╗░░██████╗
██╔════╝██╔══██╗██║░░░░░██╔════╝░██╔══██╗██╔══██╗██╔══██╗██╔════╝
╚█████╗░███████║██║░░░░░██║░░██╗░███████║██║░░██║██║░░██║╚█████╗░
░╚═══██╗██╔══██║██║░░░░░██║░░╚██╗██╔══██║██║░░██║██║░░██║░╚═══██╗
██████╔╝██║░░██║███████╗╚██████╔╝██║░░██║██████╔╝╚█████╔╝██████╔╝
╚═════╝░╚═╝░░╚═╝╚══════╝░╚═════╝░╚═╝░░╚═╝╚═════╝░░╚════╝░╚═════╝░");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine("\n1 - Bolos: ");  // massa ( gosto ou cor); se quiser, recheio e cobertura; kg; se quiser, decoração
                Console.WriteLine("\n2 - Doces: ");  // sabor, cor das forminhas, quantidade
                Console.WriteLine("\n3 - Salgados: "); //tipo, quantidade
                Console.WriteLine("\n4 - Cadastro para retirada:");// nome completo, numero de celular
                Console.WriteLine("\n5 - Folha de pagamento: "); //pix do vendedor, valor a ser pago, data de pagamento
                Console.WriteLine("\n6 - Sair: \n"); // sair do programa

                Console.ResetColor();
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Bolo();
                        break;

                    case 2:
                        Doces();
                        break;

                    case 3:
                        Salgadinhos();
                        break;

                    case 4:
                        Cadastro();
                        break;

                    case 5:
                        Pagamento();
                        break;

                    case 6:
                        break;
                    default:
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("\n Opção invalida, tente novamente");
                        Console.ResetColor();
                        Thread.Sleep(1300);
                        break;
                }


            }


        }
        static void Bolo()
        {
            Console.Clear();
            Console.WriteLine(@"
██████╗░░█████╗░██╗░░░░░░█████╗░░██████╗
██╔══██╗██╔══██╗██║░░░░░██╔══██╗██╔════╝
██████╦╝██║░░██║██║░░░░░██║░░██║╚█████╗░
██╔══██╗██║░░██║██║░░░░░██║░░██║░╚═══██╗
██████╦╝╚█████╔╝███████╗╚█████╔╝██████╔╝
╚═════╝░░╚════╝░╚══════╝░╚════╝░╚═════╝░");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\nQual seria a massa do seu bolo:  ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            string massa = Console.ReadLine();



            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\nQual seria o seu recheio? \n escreva 'SEM recheio' se nao quiser recheio");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            string recheio = Console.ReadLine();



            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(" \nQual seria sua cobertura? \n Escreva 'SEM cobertura' se nao quiser cobertura ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            string cobertura = Console.ReadLine();



            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(" \nDe quantos kgs seria o seu bolo? ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            double kg = double.Parse(Console.ReadLine());



            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\nQual seria sua decoração? \n Escreva 'SEM decoração' se nao quiser decoração");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            string dec = Console.ReadLine();
            Console.Clear();

            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\nCerto! Pedido Feito com SUCESSO!");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\n Seu bolo é" + "" +
                "" +
                $"\nMASSA : {massa} " +
                $"\nRECHEIO: {recheio}" +
                $"\nCOBERTURA: {cobertura}" +
                $"\nKG: {kg}" +
                $"\nDECORAÇÃO: {dec}");


            Thread.Sleep(7300);
        }

        static void Doces()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(@"
██████╗░░█████╗░░█████╗░███████╗░██████╗
██╔══██╗██╔══██╗██╔══██╗██╔════╝██╔════╝
██║░░██║██║░░██║██║░░╚═╝█████╗░░╚█████╗░
██║░░██║██║░░██║██║░░██╗██╔══╝░░░╚═══██╗
██████╔╝╚█████╔╝╚█████╔╝███████╗██████╔╝
╚═════╝░░╚════╝░░╚════╝░╚══════╝╚═════╝░");



            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Qual o sabor de docinhos você quer?  ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            string sabor = Console.ReadLine();


            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Qual a cor das forminhas que você quer pedir? ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            string forma = Console.ReadLine();


            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nQual a quantidade que você quer de doces?? ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            string quantidade = Console.ReadLine();

            Console.Clear();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"\nSABOR: {sabor}" +
                $"\nCOR DA FORMINHA: {forma}" +
                $"\nQUANTIDADE DE DOCINHOS: {quantidade}");

            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nCerto! Pedido Feito com SUCESSO!");
            Thread.Sleep(6300);
        }


        static void Salgadinhos()
        {
            Console.Clear();
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"
░██████╗░█████╗░██╗░░░░░░██████╗░░█████╗░██████╗░██╗███╗░░██╗██╗░░██╗░█████╗░░██████╗
██╔════╝██╔══██╗██║░░░░░██╔════╝░██╔══██╗██╔══██╗██║████╗░██║██║░░██║██╔══██╗██╔════╝
╚█████╗░███████║██║░░░░░██║░░██╗░███████║██║░░██║██║██╔██╗██║███████║██║░░██║╚█████╗░
░╚═══██╗██╔══██║██║░░░░░██║░░╚██╗██╔══██║██║░░██║██║██║╚████║██╔══██║██║░░██║░╚═══██╗
██████╔╝██║░░██║███████╗╚██████╔╝██║░░██║██████╔╝██║██║░╚███║██║░░██║╚█████╔╝██████╔╝
╚═════╝░╚═╝░░╚═╝╚══════╝░╚═════╝░╚═╝░░╚═╝╚═════╝░╚═╝╚═╝░░╚══╝╚═╝░░╚═╝░╚════╝░╚═════╝░");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nQual tipo de salgadinho você quer? ");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
             string salgadinho = Console.ReadLine();

            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\nQual a quantidade de {salgadinho} você quer? ");
            int quantidade = int.Parse(Console.ReadLine());

            Console.Clear();
            Console.WriteLine($"\nCerto! Pedido Feito!" +
                $"\n TIPO DE SALGADINHO: {salgadinho}" +
                $"\n QUANTIDADE DE SALGADINHOS: {quantidade} ");
            Thread.Sleep(6300);


        }
        static void Cadastro()
            {
                Console.Clear();
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

██████╗░███████╗████████╗██╗██████╗░░█████╗░██████╗░░█████╗░
██╔══██╗██╔════╝╚══██╔══╝██║██╔══██╗██╔══██╗██╔══██╗██╔══██╗
██████╔╝█████╗░░░░░██║░░░██║██████╔╝███████║██║░░██║███████║
██╔══██╗██╔══╝░░░░░██║░░░██║██╔══██╗██╔══██║██║░░██║██╔══██║
██║░░██║███████╗░░░██║░░░██║██║░░██║██║░░██║██████╔╝██║░░██║
╚═╝░░╚═╝╚══════╝░░░╚═╝░░░╚═╝╚═╝░░╚═╝╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝");


                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(@"
            █▀▀ █▄░█ █▀▄ █▀▀ █▀█ █▀▀ █▀▀ █▀█
            ██▄ █░▀█ █▄▀ ██▄ █▀▄ ██▄ █▄▄ █▄█");
                Console.WriteLine("\n Avenida America - 375, Jardim Bela Vista");


                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\nNome completo: ");
                string nome = Console.ReadLine();

            Console.WriteLine("\nSeu numero de telefone : ");
                    int numero = int.Parse(Console.ReadLine());
            Console.Clear();

            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"
▀█▀ █░█ █▀▄ █▀█   █▀▀ █▀▀ █▀█ ▀█▀ █▀█ █   █▀ █▀█   █ █▀█   █▀█ ▄▀█ █▀█ ▄▀█   █▀█
░█░ █▄█ █▄▀ █▄█   █▄▄ ██▄ █▀▄ ░█░ █▄█ ▄   ▄█ █▄█   █ █▀▄   █▀▀ █▀█ █▀▄ █▀█   █▄█

█▀▀ █▄░█ █▀▄ █▀▀ █▀█ █▀▀ █▀▀ █▀█   █▀▄ █▀▀   █▀▀ █▀█ █░░ █▀▀ ▀█▀ ▄▀█ █
██▄ █░▀█ █▄▀ ██▄ █▀▄ ██▄ █▄▄ █▄█   █▄▀ ██▄   █▄▄ █▄█ █▄▄ ██▄ ░█░ █▀█ ▄");

                Thread.Sleep(6300);
            }


            static void Pagamento()
            {
                Console.Clear();
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine(@"
███████╗░█████╗░██╗░░░░░██╗░░██╗░█████╗░  ██████╗░███████╗
██╔════╝██╔══██╗██║░░░░░██║░░██║██╔══██╗  ██╔══██╗██╔════╝
█████╗░░██║░░██║██║░░░░░███████║███████║  ██║░░██║█████╗░░
██╔══╝░░██║░░██║██║░░░░░██╔══██║██╔══██║  ██║░░██║██╔══╝░░
██║░░░░░╚█████╔╝███████╗██║░░██║██║░░██║  ██████╔╝███████╗
╚═╝░░░░░░╚════╝░╚══════╝╚═╝░░╚═╝╚═╝░░╚═╝  ╚═════╝░╚══════╝

██████╗░░█████╗░░██████╗░░█████╗░███╗░░░███╗███████╗███╗░░██╗████████╗░█████╗░
██╔══██╗██╔══██╗██╔════╝░██╔══██╗████╗░████║██╔════╝████╗░██║╚══██╔══╝██╔══██╗
██████╔╝███████║██║░░██╗░███████║██╔████╔██║█████╗░░██╔██╗██║░░░██║░░░██║░░██║
██╔═══╝░██╔══██║██║░░╚██╗██╔══██║██║╚██╔╝██║██╔══╝░░██║╚████║░░░██║░░░██║░░██║
██║░░░░░██║░░██║╚██████╔╝██║░░██║██║░╚═╝░██║███████╗██║░╚███║░░░██║░░░╚█████╔╝
╚═╝░░░░░╚═╝░░╚═╝░╚═════╝░╚═╝░░╚═╝╚═╝░░░░░╚═╝╚══════╝╚═╝░░╚══╝░░░╚═╝░░░░╚════╝░");


            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nPix do Vendedor:");
            double pix = double.Parse(Console.ReadLine());


            Console.WriteLine("\nValor a ser Pago: ");
            double valor = double.Parse(Console.ReadLine());


            Console.WriteLine("\nData para fazer o pagamento: "); 
            string data = Console.ReadLine();
            Console.Clear();
            
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(@"
░█████╗░░█████╗░███╗░░░███╗██████╗░██████╗░░█████╗░██╗░░░██╗░█████╗░███╗░░██╗████████╗███████╗
██╔══██╗██╔══██╗████╗░████║██╔══██╗██╔══██╗██╔══██╗██║░░░██║██╔══██╗████╗░██║╚══██╔══╝██╔════╝
██║░░╚═╝██║░░██║██╔████╔██║██████╔╝██████╔╝██║░░██║╚██╗░██╔╝███████║██╔██╗██║░░░██║░░░█████╗░░
██║░░██╗██║░░██║██║╚██╔╝██║██╔═══╝░██╔══██╗██║░░██║░╚████╔╝░██╔══██║██║╚████║░░░██║░░░██╔══╝░░
╚█████╔╝╚█████╔╝██║░╚═╝░██║██║░░░░░██║░░██║╚█████╔╝░░╚██╔╝░░██║░░██║██║░╚███║░░░██║░░░███████╗
░╚════╝░░╚════╝░╚═╝░░░░░╚═╝╚═╝░░░░░╚═╝░░╚═╝░╚════╝░░░░╚═╝░░░╚═╝░░╚═╝╚═╝░░╚══╝░░░╚═╝░░░╚══════╝");

            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine( $"\nValor pago: {valor} " +
                $"\n Dia do pagamento: {data}" );

            Console.WriteLine(@"
█▀█ █▄▄ █▀█ █ █▀▀ ▄▀█ █▀▄ █▀█   █
█▄█ █▄█ █▀▄ █ █▄█ █▀█ █▄▀ █▄█   ▄");


            Thread.Sleep(6300);






        }






    }

    }


    


