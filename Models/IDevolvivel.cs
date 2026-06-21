using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaInformatica.Models
{
    // Interface que define o contrato para objectos que podem ser devolvidos
    public interface IDevolvivel
    {
        bool VerificarPrazoDevolucao();
        void ProcessarDevolucao();
    }
}