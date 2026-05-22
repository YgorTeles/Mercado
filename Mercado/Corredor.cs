using System;
using System.Collections.Generic;
using System.Text;
using Mercado;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Mercado
{
   public class Corredor
    {
        public Corredor(int id, string nome)
        {
            this.id = id;
            this.nome = nome;
            this.ProdutosDoEstoque = new List<Estoque>();
        }

        public int id { get; private set; }
        public string nome { get; private set; }
        public List<Estoque> ProdutosDoEstoque { get; set; }





        public void adicionarProdutoAoCorredor(Estoque novoProduto) {

            this.ProdutosDoEstoque.Add(novoProduto);
        }




        
        public void LimparVencidos()
        {
            int quantidadeRemovida = 0;
            
            foreach (Estoque estoque in this.ProdutosDoEstoque.ToList())
            {
                if(estoque.produto is ProdutoPerecivel produtoPerecivel && produtoPerecivel.DataDeValidade < DateTime.Now)
                {
                    this.ProdutosDoEstoque.Remove(estoque);
                    quantidadeRemovida++;
                }
                
                
            }
            Console.WriteLine($"Foram removidos {quantidadeRemovida} produtos vencidos.");
        }       
    }
}
