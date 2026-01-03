using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorFinanceiro.DTOS
{
    public class ValoresCadastradosDTO
    {
        public int Idlancamento { get; set; }
        public string categoria { get; set; }
        public string tipo { get; set; }
        public DateTime data { get; set; }
        public double valor { get; set; }
    }
}
