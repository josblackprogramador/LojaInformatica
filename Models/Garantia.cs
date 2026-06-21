using LojaInformatica.Enums;
using LojaInformatica.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.Models
{
    public class Garantia
    {
        public int IdGarantia { get; set; }
        public ItemVenda ItemVenda { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public EstadoGarantia Estado { get; set; }

        public Garantia() { }

        // Geração automática: 1 ano de garantia a partir da venda
        public Garantia(ItemVenda item)
        {
            ItemVenda = item;
            DataInicio = DateTime.Today;
            DataFim = DateTime.Today.AddYears(1);
            Estado = EstadoGarantia.ACTIVA;
        }

        // Verifica se a garantia ainda é válida
        public bool VerificarValidade()
        {
            if (DateTime.Today > DataFim)
            {
                Estado = EstadoGarantia.EXPIRADA;
                return false;
            }
            return Estado == EstadoGarantia.ACTIVA;
        }

        public void Cancelar()
        {
            Estado = EstadoGarantia.CANCELADA;
        }

        // Lança excepção se a garantia estiver expirada
        public void ValidarOuLancarExcepcao()
        {
            if (!VerificarValidade())
                throw new GarantiaExpiradaException(
                    $"Garantia expirada em {DataFim:dd/MM/yyyy}.");
        }

        public int DiasRestantes() => (DataFim - DateTime.Today).Days;
    }
}