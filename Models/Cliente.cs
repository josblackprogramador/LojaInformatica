using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nome { get; set; }
        public string Contacto { get; set; }
        public string Email { get; set; }
        public string Nif { get; set; }

        public Cliente() { }

        public Cliente(int id, string nome, string contacto, string email, string nif)
        {
            IdCliente = id;
            Nome = nome;
            Contacto = contacto;
            Email = email;
            Nif = nif;
        }

        public string GetInfo() => $"{Nome} | NIF: {Nif} | {Contacto}";

        public override string ToString() => Nome;
    }
}