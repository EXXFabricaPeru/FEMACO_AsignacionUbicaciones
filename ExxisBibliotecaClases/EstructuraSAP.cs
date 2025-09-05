using System;
using SAPbobsCOM;

namespace ExxisBibliotecaClases
{
    public class TablaUsuario
    {
        private string _Tabla = string.Empty;
        private string _Descripcion = string.Empty;
        private BoUTBTableType _Type = BoUTBTableType.bott_NoObject;

        public string Tabla { get => _Tabla; set => _Tabla = value; }
        public string Descripcion { get => _Descripcion; set => _Descripcion = value; }
        public BoUTBTableType TableType { get => _Type; set => _Type = value; }
    }
    public class CampoUsuario
    {
        private string _Tabla = string.Empty;
        private string _Codigo = string.Empty;
        private string _Descripcion = string.Empty;
        private BoFieldTypes _Tipo;
        private BoFldSubTypes _SubTipo = BoFldSubTypes.st_None;
        private int _Tamaño;
        private int _TamañoEditable;

        public string Tabla
        {
            get
            {
                return _Tabla;
            }

            set
            {
                _Tabla = value;
            }
        }

        public string Codigo
        {
            get
            {
                return _Codigo;
            }

            set
            {
                _Codigo = value;
            }
        }

        public string Descripcion
        {
            get
            {
                return _Descripcion;
            }

            set
            {
                _Descripcion = value;
            }
        }

        public BoFieldTypes Tipo
        {
            get
            {
                return _Tipo;
            }

            set
            {
                _Tipo = value;
            }
        }

        public BoFldSubTypes SubTipo
        {
            get
            {
                return _SubTipo;
            }

            set
            {
                _SubTipo = value;
            }
        }

        public int Tamaño
        {
            get
            {
                return _Tamaño;
            }

            set
            {
                _Tamaño = value;
            }
        }

        public int TamañoEditable
        {
            get
            {
                return _TamañoEditable;
            }

            set
            {
                _TamañoEditable = value;
            }
        }
    }
    public class EstructuraSAP
    {
        private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(typeof(EstructuraSAP));
        private Company oCompany;

        public EstructuraSAP(Company oCmpy)
        {
            oCompany = oCmpy;
        }

        public bool CrearTablaUsuario(TablaUsuario tUsuario, out string error)
        {
            error = string.Empty;
            UserTablesMD oUserTable = null;
            try
            {
                oUserTable = (UserTablesMD)oCompany.GetBusinessObject(BoObjectTypes.oUserTables);
                oUserTable.TableName = tUsuario.Tabla;
                oUserTable.TableDescription = tUsuario.Descripcion;
                oUserTable.TableType = tUsuario.TableType;
                
                if (oUserTable.Add() != 0)
                {
                    throw new Exception(oCompany.GetLastErrorDescription());
                }
                else
                    return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                logger.Error(ex.Message, ex);
            }
            finally
            {
                if (oUserTable != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(oUserTable);
                oUserTable = null;
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            return false;
        }

        public bool CrearCampoUsuario(CampoUsuario cUsuario, out string error)
        {
            error = string.Empty;
            UserFieldsMD oUserField = null;
            try
            {
                oUserField = (UserFieldsMD)oCompany.GetBusinessObject(BoObjectTypes.oUserFields);
                oUserField.TableName = cUsuario.Tabla;
                oUserField.Name = cUsuario.Codigo;
                oUserField.Description = cUsuario.Descripcion;
                oUserField.Type = cUsuario.Tipo;
                if (cUsuario.SubTipo != BoFldSubTypes.st_None)
                {
                    oUserField.SubType = cUsuario.SubTipo;
                }
                oUserField.Size = cUsuario.Tamaño;
                oUserField.EditSize = cUsuario.TamañoEditable;
                if (oUserField.Add() != 0)
                {
                    throw new Exception(oCompany.GetLastErrorDescription());
                }
                else
                    return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                logger.Error(ex.Message, ex);
            }
            finally
            {
                if (oUserField != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(oUserField);
                oUserField = null;
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            return false;
        }

        public bool ValidarCampoCreado(string Tabla, string Campo)
        {
            Recordset oRecordSet = null;
            try
            {
                oRecordSet = (Recordset)oCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
                string query = string.Empty;

                query = "SELECT COUNT(0) FROM CUFD WHERE \"TableID\" = '" + Tabla + "' AND \"AliasID\" = '" + Campo + "'";
                oRecordSet.DoQuery(query);
                return oRecordSet.Fields.Item(0).Value.ToString() != "0";
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
            finally
            {
                if (oRecordSet != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(oRecordSet);
                oRecordSet = null;
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            return false;
        }

        public bool ValidarTablaCreado(string Tabla)
        {
            Recordset oRecordSet = null;
            try
            {
                oRecordSet = (Recordset)oCompany.GetBusinessObject(BoObjectTypes.BoRecordset);
                string query = string.Empty;

                query = "SELECT COUNT(0) FROM OUTB WHERE \"TableName\" = '" + Tabla + "'";
                oRecordSet.DoQuery(query);
                return oRecordSet.Fields.Item(0).Value.ToString() != "0";
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
            finally
            {
                if (oRecordSet != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(oRecordSet);
                oRecordSet = null;
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            return false;
        }
    }
}