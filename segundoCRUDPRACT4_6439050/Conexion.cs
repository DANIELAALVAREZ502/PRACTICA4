using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace segundoCRUDPRACT4_6439050
{
     class Conexion
    {
        public string servidor, usuario, clave, db;
        public string cadena;

        public void conec()
        {
            servidor = @"MINYMINYLOVE82\SQLEXPRESS";
            db = "ControlAcademicoPRACT4_6439050"; 
            usuario = "sa";
            clave = "123456";

            cadena = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
        }
    }
}
