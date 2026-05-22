using System;

namespace Mercado
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE GERENCIAMENTO DE MERCADO ===");
            Console.Write("Qual o nome do seu mercado?: ");
            string nomeMercado = Console.ReadLine();

            Mercado meuMercado = new Mercado(nomeMercado);

            while (true)
            {
                Console.WriteLine($"\n=== BEM-VINDO AO {meuMercado.nome.ToUpper()} ===");
                Console.WriteLine("1 - Gerente");
                Console.WriteLine("2 - Cliente");
                Console.WriteLine("0 - Desligar Servidor");
                Console.Write("Acesso: ");
                string perfil = Console.ReadLine();

                if (perfil == "1")
                {
                    while (true)
                    {
                        Console.WriteLine($"\n--- PAINEL DO GERENTE ---");
                        Console.WriteLine("1 - Novo Corredor");
                        Console.WriteLine("2 - Adicionar Produto no Estoque");
                        Console.WriteLine("3 - Remover Vencidos");
                        Console.WriteLine("0 - Voltar à Recepção");
                        Console.Write("Escolha: ");
                        string opGerente = Console.ReadLine();

                        if (opGerente == "1")
                        {
                            Console.Write("Digite o ID numérico do corredor: ");
                            int idDigitado = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Digite o Nome do corredor: ");
                            string nomeDigitado = Console.ReadLine();

                            Corredor novoCorredor = new Corredor(idDigitado, nomeDigitado);
                            meuMercado.adicionarCorredor(novoCorredor);

                            Console.WriteLine($"[SUCESSO] Corredor {nomeDigitado} criado!");
                        }
                        else if (opGerente == "2")
                        {
                            
                            if (meuMercado.Corredores.Count == 0)
                            {
                                Console.WriteLine("[ERRO] Crie um corredor primeiro antes de adicionar produtos!");
                                continue;
                            }

                           
                            Console.Write("Digite o ID numérico do Produto: ");
                            int idProd = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Nome do Produto: ");
                            string nomeProd = Console.ReadLine();

                            Console.Write("Preço do Produto (ex: 10,50): ");
                            double precoProd = Convert.ToDouble(Console.ReadLine());

                            Console.WriteLine("\nQual o tipo do produto?");
                            Console.WriteLine("1 - Perecível (Tem validade)");
                            Console.WriteLine("2 - Não Perecível (Não estraga)");
                            Console.Write("Escolha: ");
                            string tipoProd = Console.ReadLine();

                            Produto produtoCriado = null;

                            if (tipoProd == "1")
                            {
                                Console.Write("Digite a data de validade (ex: 25/12/2026): ");
                                DateTime validade = Convert.ToDateTime(Console.ReadLine());
                                produtoCriado = new ProdutoPerecivel(idProd, nomeProd, precoProd, validade);
                            }
                            else if (tipoProd == "2")
                            {
                                produtoCriado = new ProdutoNaoPerecivel(idProd, nomeProd, precoProd);
                            }
                            else
                            {
                                Console.WriteLine("[ERRO] Tipo inválido!");
                                continue;
                            }

                            Console.Write("Quantidade no estoque: ");
                            int qtdEstoque = Convert.ToInt32(Console.ReadLine());

                            Estoque novaCaixa = new Estoque(produtoCriado, qtdEstoque);

                            Console.WriteLine("\nEm qual corredor você quer colocar essa caixa?");
                            for (int i = 0; i < meuMercado.Corredores.Count; i++)
                            {
                                Console.WriteLine($"[{i}] - {meuMercado.Corredores[i].nome}");
                            }
                            Console.Write("Digite o número do corredor correspondente: ");
                            int indiceCorredor = Convert.ToInt32(Console.ReadLine());

                            meuMercado.Corredores[indiceCorredor].ProdutosDoEstoque.Add(novaCaixa);

                            Console.WriteLine($"[SUCESSO] {qtdEstoque} unidades de {nomeProd} foram para o corredor {meuMercado.Corredores[indiceCorredor].nome}!");
                        }
                        else if (opGerente == "3")
                        {
                            meuMercado.RemoverTodosVencidos();
                        }
                        else if (opGerente == "0")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("[ERRO] Opção inválida!");
                        }
                    }
                }
             
                else if (perfil == "2")
                {
                    while (true)
                    {
                        Console.WriteLine($"\n--- ÁREA DO CLIENTE ---");
                        Console.WriteLine("1 - Ver Vitrine de Produtos");
                        Console.WriteLine("0 - Sair da Loja");
                        Console.Write("Escolha: ");
                        string opCliente = Console.ReadLine();

                        if (opCliente == "1")
                        {
                            meuMercado.listarItensNoTotal();
                        }
                        else if (opCliente == "0")
                        {
                            Console.WriteLine("Obrigado pela preferência. Volte sempre!");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("[ERRO] Opção inválida!");
                        }
                    }
                }
                else if (perfil == "0")
                {
                    Console.WriteLine("Servidor desligado. Encerrando sistema...");
                    break;
                }
                else
                {
                    Console.WriteLine("[ERRO] Opção inválida. Digite 1, 2 ou 0.");
                }
            }
        }
    }
}