using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mikrotik_Administrador.Model
{
    public class ListSuspensionesModel
    {
        public int Id { get; set; }
        public int IdUsuarioM {  get; set; }
        public DateTime? Fecha { get; set; }
        public string Nota { get; set; }
        public string Estatus { get; set; }
    }
}
