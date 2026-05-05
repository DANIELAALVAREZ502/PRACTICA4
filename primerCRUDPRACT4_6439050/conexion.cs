using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace primerCRUDPRACT4_6439050
{
    class conexion
    {
        //Parametros para la cadena conexion
        public string servidor, usuario, clave, db;
        public string cadena;
        //funcion que tendra la cadena de conexion

        public void conec()
        {
            servidor = @"MINYMINYLOVE82\SQLEXPRESS";
            db = "BDPRACT4_6439050";
            usuario = "sa";
            clave = "123456";
            cadena = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
        }
    }
}
