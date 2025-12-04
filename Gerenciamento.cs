using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Produto
{
    public class Gerenciamento
    {
        public string Nome { get; set; }

        public double Preco { get; set; }

        public int Quantidade { get; set; }

        public double ValorTotal()
        {
            return (Quantidade * Preco);
            
        }
    }
}