using System;
using System.Collections.Generic;
using System.Text;
using Mercado;

namespace Mercado
{
   public class Mercado
    {
        
        public Mercado( string nome)
        {
            this.nome = nome;
            this.Corredores = new List<Corredor> ();
        }

        public List<Corredor> Corredores { get; private set; }
        public string nome { get; private set; }

        public void adicionarCorredor(Corredor corredor)
            {
            this.Corredores.Add(corredor);
        }

        public void RemoverTodosVencidos()
        {
            foreach (Corredor corredor in this.Corredores)
            {
                corredor.LimparVencidos();
            }
            Console.WriteLine("Produtos vencidos foram removidos de todos os corredores.");
        }

        public void listarItensNoTotal()
        {
            foreach (Corredor corredor in this.Corredores)
            {
                Console.WriteLine($"Corredor: {corredor.nome}");

                foreach (Estoque estoque in corredor.ProdutosDoEstoque)
                {
                    Console.WriteLine($"- Produto: {estoque.produto.Nome}, Preço: {estoque.produto.Preco}, Quantidade: {estoque.quantidade}");
                }
            }
        }

    }
}
