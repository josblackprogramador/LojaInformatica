using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.Models
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }

        public Categoria() { }

        public Categoria(int id, string nome, string descricao)
        {
            IdCategoria = id;
            Nome = nome;
            Descricao = descricao;
        }

        public override string ToString() => Nome;
    }
}