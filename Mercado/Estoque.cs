using System;
using System.Collections.Generic;
using System.Text;

namespace Mercado
{
    public class Estoque
    {
       

        public Estoque(Produto produto, int quantidade)
        {
            this.produto = produto;
            this.quantidade = quantidade;
        }
        public Produto produto { get; set; }
        public int quantidade { get; set; }
    }
}
