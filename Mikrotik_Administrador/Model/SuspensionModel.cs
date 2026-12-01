using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mikrotik_Administrador.Model
{
    public class SuspensionModel
    {
        public int Id { get; set; }
        public DateTime? Fecha { get; set; }
        public string Nota { get; set; }
        public bool Estatus { get; set; }
        public int IdUsuarioM { get; set; }
        public int IdUsuario { get; set; }
    }
}
