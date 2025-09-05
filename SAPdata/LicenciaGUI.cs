using log4net;
using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SAPdata
{
    public class LicenciaGUI
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(LicenciaGUI));

        private Form formLicencia;

        public _IApplicationEvents_ItemEventEventHandler itemEventHandler;

        private static Producto oProd = new Producto();

        private static string FormID;

        private static string Mensaje = "No se ha encontrado una Licencia válida para el uso de este producto";

        public bool Correcto { get; set; }

        public LicenciaGUI(Producto producto, string mensaje = "")
        {
            try
            {
                oProd = producto;
                itemEventHandler = new _IApplicationEvents_ItemEventEventHandler(DoAction);
                if (!string.IsNullOrEmpty(mensaje))
                {
                    Mensaje = mensaje;
                }
                Conexion.oApplication.ItemEvent += itemEventHandler;
                Conexion.oApplication.MessageBox("ExxisLicence", 1, "Aceptar", "Cancelar");
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
        }

        private void InicializarModal()
        {
            try
            {
                //Conexion.oApplication.SetStatusBarMessage("InicializarModal", BoMessageTime.bmt_Medium, true);
                for (int i = 0; i < Conexion.oApplication.Forms.Count; i++)
                {
                    Form form = Conexion.oApplication.Forms.Item(i);
                    if (form.Modal && form.TypeEx == "0" && ((StaticText)(dynamic)form.Items.Item("7").Specific).Caption == "ExxisLicence")
                    {
                        formLicencia = form;
                        FormID = form.UniqueID;
                    }
                }

                formLicencia.Title = "[" + oProd.Nombre + "] Archivo de licencia";
                formLicencia.ClientWidth = 584;
                formLicencia.ClientHeight = 170;
                formLicencia.Left = (Conexion.oApplication.Desktop.Width - formLicencia.Width) / 2;
                formLicencia.Top = (Conexion.oApplication.Desktop.Height - formLicencia.Height) / 2 - 100;
                formLicencia.Items.Item("11").Visible = false;
                formLicencia.Items.Item("1").Left = 422;
                formLicencia.Items.Item("1").Top = 134;
                formLicencia.Items.Item("2").Left = 497;
                formLicencia.Items.Item("2").Top = 134;
                formLicencia.Items.Item("7").Visible = false;
                IItem item = formLicencia.Items.Add("lblmsj0", BoFormItemTypes.it_STATIC);
                item.Left = 9;
                item.Top = 8;
                item.Width = 553;
                ((StaticText)(dynamic)item.Specific).Caption = Mensaje + ". A continuación los pasos a seguir:";
                item = formLicencia.Items.Add("lblmsj1", BoFormItemTypes.it_STATIC);
                item.Left = 9;
                item.Top = 41;
                item.Width = 553;
                ((StaticText)(dynamic)item.Specific).Caption = "1. Solicite \"Licencia " + oProd.Nombre + "\" indicando el Installation Number:";
                item = formLicencia.Items.Add("lblmsj2", BoFormItemTypes.it_STATIC);
                item.Left = 350;
                item.Top = 41;
                item.Width = 100;
                ((StaticText)(dynamic)item.Specific).Caption = Conexion.oApplication.Company.InstallationId;
                item = formLicencia.Items.Add("lblmsj3", BoFormItemTypes.it_STATIC);
                item.Left = 9;
                item.Top = 57;
                item.Width = 553;
                ((StaticText)(dynamic)item.Specific).Caption = "2. Descargue el archivo de licencia con extensión .lic entregado y proporcionar su ubicación en el campo indicado.";
                item = formLicencia.Items.Add("txtLicPath", BoFormItemTypes.it_EDIT);
                item.Left = 106;
                item.Top = 92;
                item.Width = 417;
                item = formLicencia.Items.Add("lblLicPath", BoFormItemTypes.it_STATIC);
                item.Left = 9;
                item.Top = 92;
                item.Width = 94;
                item.LinkTo = "txtLicPath";
                ((StaticText)(dynamic)item.Specific).Caption = "Archivo de licencia";
                item = formLicencia.Items.Add("btnLicPath", BoFormItemTypes.it_BUTTON);
                item.Left = 527;
                item.Top = 92;
                item.Width = 35;
                item.Height = 15;
                ((Button)(dynamic)item.Specific).Caption = "...";
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
        }

        private void DoAction(string FormUID, ref ItemEvent pVal, out bool BubbleEvent)
        {
            //Conexion.oApplication.SetStatusBarMessage("DoAction", BoMessageTime.bmt_Medium, true);
            BubbleEvent = true;
            try
            {
                if (!(pVal.FormTypeEx == "0"))
                {
                    return;
                }

                switch (pVal.EventType)
                {
                    case BoEventTypes.et_ITEM_PRESSED:
                        {
                            string itemUID = pVal.ItemUID;
                            if (!(itemUID == "1"))
                            {
                                if (itemUID == "btnLicPath" && !pVal.BeforeAction && FormUID == FormID)
                                {
                                    if (Conexion.oApplication.ClientType == BoClientType.ct_Desktop)
                                    {
                                        BrowseDesktop();
                                    }
                                    else
                                    {
                                        BrowseWeb();
                                    }
                                }
                            }
                            else if (pVal.BeforeAction && FormUID == FormID)
                            {
                                ValidarArchivo(ref BubbleEvent);
                            }

                            break;
                        }
                    case BoEventTypes.et_FORM_LOAD:
                        if (!pVal.BeforeAction)
                        {
                            InicializarModal();
                        }

                        break;
                    case BoEventTypes.et_FORM_UNLOAD:
                        if (!pVal.BeforeAction && FormUID == FormID)
                        {
                            Cerrar();
                        }

                        break;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
        }

        private void BrowseDesktop()
        {
            string value = new ClsFolderFileDialog().FindFile();
            ((EditText)(dynamic)formLicencia.Items.Item("txtLicPath").Specific).Value = value;
        }

        private void BrowseWeb()
        {
            string fileFromBrowser = Conexion.oApplication.GetFileFromBrowser();
            ((EditText)(dynamic)formLicencia.Items.Item("txtLicPath").Specific).Value = fileFromBrowser;
        }

        private void ValidarArchivo(ref bool BubbleEvent)
        {
            string value = ((EditText)(dynamic)formLicencia.Items.Item("txtLicPath").Specific).Value;
            if (File.Exists(value))
            {
                try
                {
                    string licenciaCrypt = string.Empty;
                    StreamReader streamReader = new StreamReader(value);
                    bool flag = false;
                    string error = string.Empty;
                    while (!streamReader.EndOfStream)
                    {
                        string text = streamReader.ReadLine();
                        flag = Licencia.ValidarArchivoLicencia(ref oProd, text, out error);
                        licenciaCrypt = text;
                        if (flag)
                        {
                            break;
                        }
                    }

                    streamReader.Close();
                    if (!flag)
                    {
                        Conexion.oApplication.MessageBox(error);
                        BubbleEvent = false;
                    }
                    else
                    {
                        Correcto = true;
                        Licencia.ActualizarLicencia(oProd, licenciaCrypt);
                    }

                    return;
                }
                catch (Exception ex)
                {
                    Conexion.oApplication.MessageBox("Error al intentar leer el archivo especificado: " + ex.Message);
                    BubbleEvent = false;
                    return;
                }
            }

            Conexion.oApplication.MessageBox("El archivo especificado no existe.");
            BubbleEvent = false;
        }

        private void Cerrar()
        {
            Conexion.oApplication.ItemEvent -= itemEventHandler; //new ComAwareEventInfo(typeof(_IApplicationEvents_Event), "ItemEvent").RemoveEventHandler(Conexion.oApplication, itemEventHandler);
        }
    }
}
