using MySQLconnector.Entidades;
using SAPbouiCOM.Framework;
using System;
using System.Collections.Generic;

namespace AsigUbicacion
{
    static class ClsMain
    {
        public static SAPbobsCOM.Company oCompany;
        public static SAPbouiCOM.Application oApplication;
        public static SAPbouiCOM.Framework.Application oApplicationF;
        public static bool SociedadRetenedora = false;
        public static bool SociedadMultibranch = false;
        public static int filaRetencion = -1;
        public static int filaPercepcion = -1;
        public static int filaPercepcionH = -1;
        public static int filaExcluidoPerc = -1;
        public static int filaBContribu = -1;
        public static int filaActivo = -1;
        public static int filaHabido = -1;
        public static bool BDintermediaCorrecta = false;
        public static bool ConexionMySQL = false;
        public static ConfigServer configuracionServer = new ConfigServer();
        public static bool esSAP10 = false;

                     
        [STAThread]
        static void Main(string[] args)
        {
            Application oApp = null;
            if (args.Length < 1)
            {
                oApp = new Application();
            }
            else
            {
                oApp = new Application(args[0]);
            }


            ClsInit oClsInit = new ClsInit();
            oApp.Run();
            //System.Windows.Forms.Application.Run();
        }

        public static void MensajeSuccess(string mensaje)
        {
            try
            {
                oApplication.StatusBar.SetText(mensaje, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Success);
            }
            catch { }
        }

        public static void MensajeWarning(string mensaje)
        {
            try
            {
                oApplication.StatusBar.SetText(mensaje, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Warning);
            }
            catch { }
        }

        public static void MensajeError(string mensaje, bool estado = false)
        {
            try
            {
                if (!estado)
                    oApplication.MessageBox(mensaje);
                else
                    oApplication.StatusBar.SetText(mensaje, SAPbouiCOM.BoMessageTime.bmt_Short, SAPbouiCOM.BoStatusBarMessageType.smt_Error);
            }
            catch { }
        }
    }
}