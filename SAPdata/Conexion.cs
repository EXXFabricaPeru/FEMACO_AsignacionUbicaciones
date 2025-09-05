using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SAPdata
{
    public class Conexion
    {
        public static Application oApplication;

        public static SAPbobsCOM.Company oCompany;//= (SAPbobsCOM.Company)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("632F4591-AA62-4219-8FB6-22BCF5F60100")));

        private static bool ConexionCliente = false;

        //public static void SetConexion(SAPbobsCOM.Company cmpny)
        //{
        //    oCompany = cmpny;
        //    ConexionCliente = false;
        //}

        //public static bool ConectarCliente()
        //{
        //    try
        //    {
        //        string text = null;
        //        SboGuiApi obj = (SboGuiApi)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("6CF0D1E0-470B-4684-B9B5-70F9A5ACBB06")));
        //        text = "0030002C0030002C00530041005000420044005F00440061007400650076002C0050004C006F006D0056004900490056";
        //        obj.Connect(text);
        //        oApplication = obj.GetApplication();
        //        oCompany = (SAPbobsCOM.Company)(dynamic)oApplication.Company.GetDICompany();
        //        ConexionCliente = true;
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}
        public static bool ConectarClienteSAP10(SAPbobsCOM.Company _oCompany, Application _oApplication)
        {
            try
            {
                string text = null;

                oApplication = _oApplication;// (Application)SAPbouiCOM.Framework.Application.SBO_Application; //obj.GetApplication();
                oCompany = _oCompany;// (SAPbobsCOM.Company)(dynamic)oApplication.Company.GetDICompany();
                ConexionCliente = true;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void DesconectarCliente()
        {
            try
            {
                if (oCompany.Connected)
                {
                    oCompany.Disconnect();
                }
            }
            catch
            {
            }
        }

        public static string GetServer()
        {
            return oCompany.Server;
        }

        public static bool EsCliente()
        {
            return ConexionCliente;
        }

        public static string GetLastErrorMessage()
        {
            return oCompany.GetLastErrorDescription();
        }
    }
}
