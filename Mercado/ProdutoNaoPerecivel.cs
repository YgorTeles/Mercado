using System;
using System.Collections.Generic;
using System.Text;
using Mercado;  
namespace Mercado
{
  public class ProdutoNaoPerecivel : Produto
    {
        public ProdutoNaoPerecivel(int id, string nome, double preco) : base(id, nome, preco)
        {
            this.Preco = preco;
            this.Nome = nome;
            this.Id = id;
        }
    }
}
