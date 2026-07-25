using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeberCRUD.Clases
{
    // ============================================================
    //  Database.cs — Base de datos en memoria (Lista estática)
    //  Mismo patrón que el proyecto de ejemplo.
    //  La lista guarda todos los empleados mientras la app corre.
    // ============================================================
    public static class Database
    {
        public static List<Empleado> empleados = new List<Empleado>();
    }
}
