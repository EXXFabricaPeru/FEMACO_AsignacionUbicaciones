using log4net;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SAPdata
{
    public class Licencia
    {
        private static readonly ILog logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType.Name);

        public static bool ValidarLicencia(ref Producto producto, out string error)
        {
            error = string.Empty;
            Estructura.ValidarEstructura();
            string code;
            int codigo;
            string licencia = ObtenerLicencia(producto.Codigo, out code, out codigo, out error);
            switch (codigo)
            {
                case 0:
                    if (ExtraerLicencia(ref producto, licencia))
                    {
                        if (Conexion.EsCliente())
                        {
                            return ValidarLicenciaCliente(ref producto, out error);
                        }

                        return ValidarLicenciaServer(ref producto, out error);
                    }

                    error = "La licencia actual es inválida, por favor gestione una nueva";
                    break;
                case 1:
                    error = "No se encontró una licencia para el producto, por favor instale una";
                    break;
                case 2:
                    RegistrarProducto(producto);
                    error = "No se encontró una licencia para el producto, por favor instale una";
                    break;
            }

            return false;
        }

        private static bool ValidarLicenciaCliente(ref Producto producto, out string error)
        {
            error = string.Empty;
            DateTime companyDate = Conexion.oCompany.GetCompanyDate();
            if (Conexion.oApplication.Company.InstallationId == producto.MacAddress)
            {
                if (companyDate.CompareTo(producto.Vigencia) < 0)
                {
                    return true;
                }

                error = "La licencia ha caducado, por favor gestione una nueva";
            }
            else
            {
                error = "La licencia actual es inválida, por favor gestione una nueva";
            }

            return false;
        }

        private static bool ValidarLicenciaServer(ref Producto producto, out string error)
        {
            error = string.Empty;
            DateTime companyDate = Conexion.oCompany.GetCompanyDate();
            if (ObtenerMac(producto.Server, out var macAddr))
            {
                if (macAddr == producto.MacAddress)
                {
                    if (companyDate.CompareTo(producto.Vigencia) < 0)
                    {
                        return true;
                    }

                    error = "La licencia ha caducado, por favor gestione una nueva";
                }
                else
                {
                    error = "La licencia actual es inválida, por favor gestione una nueva";
                }
            }
            else
            {
                error = "No se pudo obtener la dirección MAC";
            }

            return false;
        }

        public static bool RevisarLicenciaLocal(Producto producto, string directorio)
        {
            using (List<string>.Enumerator enumerator = Directory.GetFiles(directorio, "*.lic").ToList().GetEnumerator())
            {
                if (enumerator.MoveNext())
                {
                    string current = enumerator.Current;
                    if (File.Exists(current))
                    {
                        StreamReader streamReader = new StreamReader(current);
                        string licenciaCrypt = string.Empty;
                        bool flag = false;
                        while (!streamReader.EndOfStream)
                        {
                            string text = streamReader.ReadLine();
                            flag = ValidarArchivoLicencia(ref producto, text, out var _);
                            licenciaCrypt = text;
                            if (flag)
                            {
                                break;
                            }
                        }

                        if (flag)
                        {
                            ActualizarLicencia(producto, licenciaCrypt);
                            return true;
                        }

                        return false;
                    }

                    return false;
                }
            }

            return false;
        }

        private static string ObtenerCodeLicencia(Producto producto)
        {
            string result = string.Empty;
            Estructura.ValidarEstructura();
            ObtenerLicencia(producto.Codigo, out var code, out var codigo, out var error);
            switch (codigo)
            {
                case 0:
                case 1:
                    result = code.ToString();
                    break;
                case 2:
                case 3:
                    RegistrarProducto(producto);
                    ObtenerLicencia(producto.Codigo, out code, out codigo, out error);
                    result = code.ToString();
                    break;
            }

            return result;
        }

        public static bool ValidarArchivoLicencia(ref Producto producto, string licenciaCrypted, out string error)
        {
            error = string.Empty;
            if (ExtraerLicencia(ref producto, licenciaCrypted))
            {
                DateTime companyDate = Conexion.oCompany.GetCompanyDate();
                string text;
                if (!Conexion.EsCliente())
                {
                    if (!ObtenerMac(producto.Server, out var macAddr))
                    {
                        error = "No se pudo obtener la dirección MAC";
                        return false;
                    }

                    text = macAddr;
                    logger.Debug(macAddr);
                }
                else
                {
                    text = Conexion.oApplication.Company.InstallationId;
                }

                if (text == producto.MacAddress)
                {
                    if (companyDate.CompareTo(producto.Vigencia) < 0)
                    {
                        return true;
                    }

                    error = "La licencia del archivo ha caducado, por favor gestione una nueva";
                }
                else
                {
                    error = "La licencia del archivo es inválida, por favor gestione una nueva";
                }
            }
            else
            {
                error = "La licencia del archivo es inválida, por favor gestione una nueva";
            }

            return false;
        }

        public static bool ObtenerMac(string server, out string macAddr)
        {
            LimpiarIP(ref server);
            if (IPAddress.TryParse(server, out var _))
            {
                macAddr = ObtenerMACxIP(server);
            }
            else
            {
                macAddr = ObtenerMACxHost(server);
            }

            return ValidarMac(macAddr);
        }

        private static bool ValidarMac(string macAddr)
        {
            if (string.IsNullOrEmpty(macAddr))
            {
                return false;
            }

            if (macAddr.Split('-').ToList().FindAll((string x) => x.Contains("00"))
                .Count > 4)
            {
                return false;
            }

            return true;
        }

        private static void LimpiarIP(ref string ip)
        {
            if (ip.Contains(":"))
            {
                string[] array = ip.Split(':');
                ip = array[0];
            }
        }

        private static void RegistrarProducto(Producto producto)
        {
            UserTable userTable = null;
            try
            {
                userTable = Conexion.oCompany.UserTables.Item("EXX_PROD");
                userTable.Code = producto.Codigo;
                userTable.Name = producto.Codigo;
                userTable.UserFields.Fields.Item("U_CODIGO").Value = producto.Codigo;
                userTable.UserFields.Fields.Item("U_DESC").Value = producto.Nombre;
                userTable.UserFields.Fields.Item("U_VERSION").Value = producto.Version;
                userTable.Add();
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
            finally
            {
                if (userTable != null)
                {
                    Marshal.ReleaseComObject(userTable);
                }

                userTable = null;
                GC.Collect();
            }
        }

        public static void ActualizarLicencia(Producto producto, string licenciaCrypt)
        {
            UserTable userTable = null;
            try
            {
                userTable = Conexion.oCompany.UserTables.Item("EXX_PROD");
                if (userTable.GetByKey(ObtenerCodeLicencia(producto)))
                {
                    userTable.UserFields.Fields.Item("U_AUTORIZACION").Value = licenciaCrypt;
                    userTable.Update();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
            finally
            {
                if (userTable != null)
                {
                    Marshal.ReleaseComObject(userTable);
                }

                userTable = null;
                GC.Collect();
            }
        }

        public static void ActualizarVersion(Producto producto)
        {
            UserTable userTable = null;
            try
            {
                userTable = Conexion.oCompany.UserTables.Item("EXX_PROD");
                if (userTable.GetByKey(ObtenerCodeLicencia(producto)))
                {
                    userTable.UserFields.Fields.Item("U_VERSION").Value = producto.Version;
                    userTable.Update();
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
            finally
            {
                if (userTable != null)
                {
                    Marshal.ReleaseComObject(userTable);
                }

                userTable = null;
                GC.Collect();
            }
        }

        public static bool ValidarVersion(Producto producto)
        {
            try
            {
                UserTable userTable = Conexion.oCompany.UserTables.Item("EXX_PROD");
                if (userTable.GetByKey(ObtenerCodeLicencia(producto)))
                {
                    string versionlocal = (dynamic)userTable.UserFields.Fields.Item("U_VERSION").Value;
                    return VersionMenor(producto.Version, versionlocal);
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }

            return false;
        }

        private static bool VersionMenor(string versionactual, string versionlocal)
        {
            int[] array = Version(versionactual);
            int[] array2 = Version(versionlocal);
            if (array2[0] < array[0])
            {
                return true;
            }

            if (array2[0] == array[0] && array2[1] < array[1])
            {
                return true;
            }

            if (array2[0] == array[0] && array2[1] == array[1] && array2[2] < array[2])
            {
                return true;
            }

            if (array2[0] == array[0] && array2[1] == array[1] && array2[2] == array[2] && array2[3] < array[3])
            {
                return true;
            }

            return false;
        }

        private static int[] Version(string version)
        {
            int[] array = new int[4];
            string[] array2 = version.Split('.');
            try
            {
                array[0] = int.Parse(array2[0]);
                array[1] = int.Parse(array2[1]);
                if (array2.Length == 2)
                {
                    return array;
                }

                array[2] = int.Parse(array2[2]);
                if (array2.Length == 3)
                {
                    return array;
                }

                array[3] = int.Parse(array2[3]);
            }
            catch
            {
            }

            return array;
        }

        private static string ObtenerLicencia(string producto, out string code, out int codigo, out string error)
        {
            Recordset recordset = null;
            string text = string.Empty;
            codigo = 0;
            code = "0";
            error = string.Empty;
            try
            {
                string queryStr = "SELECT \"Code\", U_AUTORIZACION FROM \"@EXX_PROD\" WHERE U_CODIGO='" + producto + "'";
                recordset = (Recordset)(dynamic)Conexion.oCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
                recordset.DoQuery(queryStr);
                if (!recordset.EoF)
                {
                    text = ((dynamic)recordset.Fields.Item("U_AUTORIZACION").Value).ToString();
                    code = ((dynamic)recordset.Fields.Item("Code").Value).ToString();
                    if (string.IsNullOrEmpty(text))
                    {
                        codigo = 1;
                        error = "No se encontro licencia en la BD actual";
                    }
                }
                else
                {
                    codigo = 2;
                    error = "No se encontro el producto registrado en la BD actual";
                }
            }
            catch (Exception ex)
            {
                codigo = 3;
                error = ex.Message;
                logger.Error(ex.Message, ex);
            }
            finally
            {
                if (recordset != null)
                {
                    Marshal.ReleaseComObject(recordset);
                }

                recordset = null;
                GC.Collect();
            }

            return text;
        }

        private static bool ExtraerLicencia(ref Producto producto, string licencia)
        {
            string text = Crypto.Decrypt(licencia);
            if (licencia.Length > 0 && !licencia.Contains("unsupported"))
            {
                string[] array = text.Split('|');
                if (array.Length == 3)
                {
                    if (producto.Codigo == array[0])
                    {
                        producto.MacAddress = array[1];
                        producto.Vigencia = DateTime.ParseExact(array[2], "yyyyMMdd", null);
                        return true;
                    }

                    return false;
                }

                return false;
            }

            return false;
        }

        [DllImport("iphlpapi.dll", ExactSpelling = true)]
        public static extern int SendARP(int DestIP, int SrcIP, [Out] byte[] pMacAddr, ref int PhyAddrLen);

        private static string ObtenerMACxIP(string ip)
        {
            string result = string.Empty;
            try
            {
                IPAddress iPAddress = IPAddress.Parse(ip);
                byte[] array = new byte[6];
                int PhyAddrLen = array.Length;
                SendARP((int)iPAddress.Address, 0, array, ref PhyAddrLen);
                result = BitConverter.ToString(array, 0, 6);
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }

            return result;
        }

        private static string ObtenerMACxHost(string hostname)
        {
            string result = string.Empty;
            try
            {
                IPHostEntry hostEntry = Dns.GetHostEntry(hostname);
                byte[] array = new byte[6];
                int num = hostEntry.AddressList.ToList().FindIndex((IPAddress x) => x.ToString().Contains("."));
                int num2 = ((num > -1) ? num : 0);
                int PhyAddrLen = array.Length;
                SendARP((int)hostEntry.AddressList[num2].Address, 0, array, ref PhyAddrLen);
                result = BitConverter.ToString(array, 0, 6);
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }

            return result;
        }
    }
}
