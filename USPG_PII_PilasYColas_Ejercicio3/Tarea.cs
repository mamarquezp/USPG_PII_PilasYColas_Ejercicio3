using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USPG_PII_PilasYColas_Ejercicio3
{
    public enum Prioridad
    {
        Alta,
        Normal
    }
    internal class Tarea
    {
        public string Descripcion { get; set; }
        public Prioridad Prioridad { get; set; }
        public int TiempoEstimado { get; set; } // en minutos

        public Tarea(string desc, Prioridad prio, int tiempo)
        {
            Descripcion = desc;
            Prioridad = prio;
            TiempoEstimado = tiempo;
        }

        public override string ToString()
        {
            return $"[{Prioridad}] {Descripcion} ({TiempoEstimado} min)";
        }
    }
}
