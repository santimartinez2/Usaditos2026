using System;
using System.Collections.Generic;
using System.Text;
using Usaditos2026.Shared.Constantes;

namespace Usaditos2026.BD.Datos.Entity
{
    public class Categoria : EntityBase
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal PorcentajeConsignante { get; set; } = ConsignacionConstantes.PorcentajeIndumentaria;
        public ICollection<Producto> Productos { get; set; }
    }
}
