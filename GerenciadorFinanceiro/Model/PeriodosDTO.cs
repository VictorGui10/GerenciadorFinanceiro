using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorFinanceiro.DTOS
{
    public class PeriodosDTO
    {
        public int codperiodo {  get; set; }

        public string periodo { get; set; }

        public DateTime datainicio { get; set; }

        public DateTime datafim { get; set; }  
    }
}
