using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guía05_20253446
{
    internal class conexion
    {
        public string servidor, db, cadena;

        public void conec()
        {
            servidor = "(localdb)\\MSSQLLocalDB";
            db = "BD_Avanzada";
            cadena = "server=" + servidor +
                       ";database=" + db +
                       ";integrated security=yes";
        }
    }
}
