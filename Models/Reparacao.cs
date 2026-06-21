using LojaInformatica.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.Models
{
    public class Reparacao
    {
        public int IdReparacao { get; set; }
        public Produto Produto { get; set; }
        public Cliente Cliente { get; set; }
        public string Diagnostico { get; set; }
        public decimal Orcamento { get; set; }
        public EstadoReparacao Estado { get; set; }
        public DateTime DataEntrada { get; set; }
        public DateTime? DataConclusao { get; set; }

        public Reparacao() { DataEntrada = DateTime.Now; Estado = EstadoReparacao.PENDENTE; }

        public Reparacao(Produto produto, Cliente cliente, string diagnostico)
        {
            Produto = produto;
            Cliente = cliente;
            Diagnostico = diagnostico;
            DataEntrada = DateTime.Now;
            Estado = EstadoReparacao.PENDENTE;
        }

        public void ActualizarEstado(EstadoReparacao novoEstado)
        {
            Estado = novoEstado;
            if (novoEstado == EstadoReparacao.CONCLUIDA)
                DataConclusao = DateTime.Now;
        }

        public decimal GerarOrcamento(decimal valorMaoObra, decimal valorPecas)
        {
            Orcamento = valorMaoObra + valorPecas;
            return Orcamento;
        }
    }
}