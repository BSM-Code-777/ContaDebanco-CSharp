using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace conta_de_banco
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double deposito = 0;
            string[] nome = new string[2];
            string auxnome;
            double[] saldo = new double[2];
            double trans, saque, acumsaldo = 0, contsaldo = 0, mediageral = 0, maiorsaldo = 0, aux = 0;
            int op = -1;
            int i, x, cod = 0, cod2 = 0, cont = 0;

            while(op != 0)
            {
                Console.WriteLine("1 - cadastro");
                Console.WriteLine("2 - deposito");
                Console.WriteLine("3 - transferencia");
                Console.WriteLine("4 - saque");
                Console.WriteLine("5 - lista de clientes com saldos");
                Console.WriteLine("6 - saldo de um cliente");
                Console.WriteLine("7 - maior saldo");
                Console.WriteLine("8 - saldo maior que a media");
                Console.WriteLine("9 - listar do maior para o menor saldo");
                Console.WriteLine("0 - para sair");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        for (i = 0; i < 2; i++)
                        {
                            Console.WriteLine("digite seu nome ");
                            nome[i] = Console.ReadLine();
                            cont++;
                            Console.WriteLine("digite seu saldo ");
                            saldo[i] = float.Parse(Console.ReadLine());
                        }
                    break;
                    
                    case 2:
                       
                        Console.WriteLine("qual o codigo da conta do recebedor ");
                        cod = int.Parse(Console.ReadLine());

                        if ((cod > 0) && (cod <= 3))
                        {
                            Console.WriteLine(" qual o valor da deposito ");
                            deposito = double.Parse(Console.ReadLine());
                            if (saldo[cod] >= 0)
                            {
                                saldo[cod] += deposito;
                                Console.WriteLine("deposito realizado com sucesso, novo saldo e: " + deposito);

                            }
                            else if (saldo[cod] <= 0)
                            {
                                Console.WriteLine("deposito nao realizado ");
                            }

                        }
                    break;
                    
                    case 3:

                        Console.WriteLine("digite o codigo da conta ");
                        cod = int.Parse(Console.ReadLine());

                        if ((cod >= 0) && (cod < cont))
                        {
                            Console.WriteLine("qual a conta destino ");
                            cod2 = int.Parse(Console.ReadLine());

                            if ((cod2 >= 0) && (cod2 < cont))
                            {
                                Console.WriteLine("qual o valor da transferencia ");
                                trans = float.Parse(Console.ReadLine());

                                if (saldo[cod] >= trans)
                                {
                                    saldo[cod] -= trans;
                                    saldo[cod2] += trans;

                                    Console.WriteLine(" transação realizada com sucesso !!! o novo saldo de " + nome[cod] + " e: " + saldo[cod]);
                                    Console.WriteLine(" o novo saldo de " + nome[cod] + " e: " + saldo[cod]);
                                    Console.WriteLine(" o novo saldo de " + nome[cod2] + " e: " + saldo[cod2]);
                                }
                                else
                                {
                                    Console.WriteLine("saldo insuficiente ");
                                }
                            }
                            else
                            {
                                Console.WriteLine("conta destino nao encontrada ");
                            }

                        }
                        else
                        {
                            Console.WriteLine("conta nao encontrada ");

                        }
                    break;
                    
                    case 4:
                        Console.WriteLine("qual o codigo da conta de saque ");
                        cod = int.Parse(Console.ReadLine());

                        if((cod >= 0) && (cod <= cont))
                        {
                            Console.WriteLine("qual o valor do saque ");
                            saque = float.Parse(Console.ReadLine());

                            if (saldo[cod] >= saque)
                            {
                                saldo[cod] -= saque;

                                Console.WriteLine(" saque realizado com sucesso !!!");
                                Console.WriteLine("o novo saldo de " + nome[cod] + " e " + saldo[cod]);
                            }
                            else
                            {
                                Console.WriteLine("saldo insuficiente para saque ");
                            }
                        }
                    break;
                    
                    case 5:

                        for(i = 0;i < cont; i++)
                        {
                            Console.WriteLine("nome: " + nome[i] + " | saldo atual: R$ " + saldo[i] + " | posição: " + (i+1));
                        }
                    break;
                    
                    case 6:

                        Console.WriteLine("qual o codigo da conta para conferencia do saldo ");
                        cod = int.Parse(Console.ReadLine());

                        if ((cod >= 0) && (cod <= cont))
                        {
                            Console.WriteLine("o saldo da conta de: " + nome[cod] + " e: R$ " + saldo[cod]);
                        }
                    break;
                    
                    case 7:
                        for(i = 0; i < cont; i++)
                        {
                            if (saldo[i] > maiorsaldo)
                            {
                                maiorsaldo = saldo[i];

                                Console.WriteLine(maiorsaldo);
                            }
                        }
                    break;
                    
                    case 8:
                        for (i = 0; i < cont; i++)
                        {
                            contsaldo++;
                            acumsaldo += saldo[i];
                            

                           
                        }
                        mediageral = acumsaldo / contsaldo;

                        for(i = 0; i < cont; i++)
                        {
                            if (saldo[i] >= mediageral)
                            {
                                Console.WriteLine(saldo[i]);
                            }
                        }
                        
                    break;
                    
                    case 9:
                        for (i = 0; i <cont; i++)
                        {
                            for (x = 0; x < cont; x++)
                            {
                                if (saldo[i] >= saldo[x])
                                {
                                    aux = saldo[x];
                                    saldo[x] = saldo[i];
                                    saldo[i] = aux;

                                    auxnome = nome[x];
                                    nome[x] = nome[i];
                                    nome[i] = auxnome;

                                    
                                    
                                }
                            }
                        }
                        Console.WriteLine(cont);
                        
                        for(i = 0; i < cont; i++)
                        {
                            Console.WriteLine(nome[i] + " " + saldo[i]);
                        }
                        
                    break;
                }
            }
        }
    }
}
