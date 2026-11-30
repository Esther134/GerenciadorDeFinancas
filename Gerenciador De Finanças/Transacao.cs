using System;
using System.Collections.Generic;
using System.Text;

namespace Gerenciador_De_Finanças
{
    internal class Transacao
    {
        public class Transacao1
        {
            public string Descricao { get; set; } = string.Empty;
            public decimal Valor { get; set; }
            public string Tipo { get; set; } = string.Empty;
            public string Categoria { get; set; } = string.Empty;
            public DateTime Data { get; set; }
        }
    }
}
