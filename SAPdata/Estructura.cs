using log4net;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SAPdata
{
    internal class Estructura
    {
        private static readonly ILog logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType.Name);

        private static readonly List<CampoUsuario> ListaCamposUsuario = new List<CampoUsuario>
{
    new CampoUsuario
    {
        Tabla = "@EXX_PROD",
        Codigo = "CODIGO",
        Descripcion = "Codigo",
        Tipo = BoFieldTypes.db_Alpha,
        Tamaño = 50,
        TamañoEditable = 50
    },
    new CampoUsuario
    {
        Tabla = "@EXX_PROD",
        Codigo = "DESC",
        Descripcion = "Descripcion",
        Tipo = BoFieldTypes.db_Alpha,
        Tamaño = 150,
        TamañoEditable = 150
    },
    new CampoUsuario
    {
        Tabla = "@EXX_PROD",
        Codigo = "VERSION",
        Descripcion = "Version",
        Tipo = BoFieldTypes.db_Alpha,
        Tamaño = 50,
        TamañoEditable = 50
    },
    new CampoUsuario
    {
        Tabla = "@EXX_PROD",
        Codigo = "AUTORIZACION",
        Descripcion = "Autorizacion",
        Tipo = BoFieldTypes.db_Alpha,
        Tamaño = 150,
        TamañoEditable = 150
    }
};

        public static void ValidarEstructura()
        {
            UserTable userTable = null;
            try
            {
                userTable = Conexion.oCompany.UserTables.Item("EXX_PROD");
            }
            catch
            {
            }

            if (userTable == null)
            {
                CrearTablaUsuario(out var error);
                if (string.IsNullOrEmpty(error))
                {
                    CrearCamposUsuario(out error);
                }

                if (!string.IsNullOrEmpty(error))
                {
                    logger.Error("No se pudo crear la estructura: " + error);
                }
            }
        }

        private static bool CrearTablaUsuario(out string error)
        {
            error = string.Empty;
            UserTablesMD userTablesMD = null;
            try
            {
                userTablesMD = (UserTablesMD)(dynamic)Conexion.oCompany.GetBusinessObject(BoObjectTypes.oUserTables);
                userTablesMD.TableName = "EXX_PROD";
                userTablesMD.TableDescription = "EXX - Productos";
                userTablesMD.TableType = BoUTBTableType.bott_NoObject;
                if (userTablesMD.Add() != 0)
                {
                    throw new Exception(Conexion.oCompany.GetLastErrorDescription());
                }

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                logger.Error(ex.Message, ex);
            }
            finally
            {
                if (userTablesMD != null)
                {
                    Marshal.ReleaseComObject(userTablesMD);
                }

                userTablesMD = null;
                GC.Collect();
            }

            return false;
        }

        private static bool CrearCamposUsuario(out string error)
        {
            error = string.Empty;
            UserFieldsMD userFieldsMD = null;
            try
            {
                foreach (CampoUsuario item in ListaCamposUsuario)
                {
                    userFieldsMD = (dynamic)Conexion.oCompany.GetBusinessObject(BoObjectTypes.oUserFields);
                    userFieldsMD.TableName = item.Tabla;
                    userFieldsMD.Name = item.Codigo;
                    userFieldsMD.Description = item.Descripcion;
                    userFieldsMD.Type = item.Tipo;
                    if (item.SubTipo != 0)
                    {
                        userFieldsMD.SubType = item.SubTipo;
                    }

                    if (item.Tamaño != 0)
                    {
                        userFieldsMD.Size = item.Tamaño;
                        userFieldsMD.EditSize = item.TamañoEditable;
                    }

                    if (userFieldsMD.Add() != 0)
                    {
                        throw new Exception(Conexion.oCompany.GetLastErrorDescription());
                    }

                    logger.Debug("CrearCampoUsuario: " + item.Tabla + "." + item.Codigo + " creado con éxito");
                }

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                logger.Error("CrearCampoUsuario", ex);
            }
            finally
            {
                if (userFieldsMD != null)
                {
                    Marshal.ReleaseComObject(userFieldsMD);
                }

                userFieldsMD = null;
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }

            return false;
        }
    }
}
