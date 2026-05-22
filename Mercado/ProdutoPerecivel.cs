using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Mercado;

namespace Mercado
{
    public class ProdutoPerecivel : Produto
    {

        public ProdutoPerecivel(int id, string nome, double preco, DateTime DataDeValidade ) : base(id, nome, preco)
        {
            
            this.Preco = preco;
            this.Nome = nome;
            this.Id = id;
            this.DataDeValidade = DataDeValidade;

        }

        public DateTime DataDeValidade { get; private set; }
    }
}
