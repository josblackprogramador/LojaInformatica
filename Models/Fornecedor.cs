using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.Models
{
    public class Fornecedor
    {
        public int IdFornecedor { get; set; }
        public string Nome { get; set; }
        public string Contacto { get; set; }
        public string Email { get; set; }
        public string Endereco { get; set; }

        public Fornecedor() { }

        public Fornecedor(int id, string nome, string contacto, string email, string endereco)
        {
            IdFornecedor = id;
            Nome = nome;
            Contacto = contacto;
            Email = email;
            Endereco = endereco;
        }

        public string GetInfo() => $"{Nome} | {Contacto} | {Email}";

        public override string ToString() => Nome;
    }
}
