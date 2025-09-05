using SAPbobsCOM;
using System;
using ExxisBibliotecaClases;
using MySQLconnector.Entidades;
using SAPbouiCOM;


namespace AsigUbicacion
{
    class ClsInit
    {
        private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(typeof(ClsInit));
        public static SAPdata.Producto producto = new SAPdata.Producto();
        public SAPbouiCOM.EventFilters oFilters;
        public SAPbouiCOM.EventFilter oFilter;
        private static bool instalado = false;

        public ClsInit()
        {
            Init();
        }

        public void Init()
        {
            try
            {
                logger.Error("Iniciando aplicación");
                SetApplication();
                SetCompany();
                //SetProducto();
                SetFilters();
                SetEvents();
             
                ClsMain.MensajeSuccess("Addon Asignación de Ubicaciones ha cargado satisfactoriamente");
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
        }

        private void SetApplication()
        {


            ClsMain.oApplication = SAPbouiCOM.Framework.Application.SBO_Application; 

            //log4net.Config.XmlConfigurator.Configure();
            //SAPbouiCOM.SboGuiApi SboGuiApi = null;
            //string sConnectionString = null;
            //SboGuiApi = new SAPbouiCOM.SboGuiApi();
            //sConnectionString = Convert.ToString(Environment.GetCommandLineArgs().GetValue(1));
            ////sConnectionString = "0030002C0030002C00530041005000420044005F00440061007400650076002C0050004C006F006D0056004900490056";
            //SboGuiApi.Connect(sConnectionString);
            //ClsMain.oApplication = SboGuiApi.GetApplication();

            //SAPbouiCOM.Framework.Application oApp = null;

            //oApp = new SAPbouiCOM.Framework.Application();


            //ClsMain.oApplicationF = oApp;


        }

        private void SetCompany()
        {
            try
            {
                ClsMain.oCompany = (SAPbobsCOM.Company)ClsMain.oApplication.Company.GetDICompany();



                //ClsMain.oCompany = new SAPbobsCOM.Company();
                //string cookie = ClsMain.oCompany.GetContextCookie();
                //string conStr = ClsMain.oApplication.Company.GetConnectionContext(cookie);

                //if (ClsMain.oCompany.Connected)
                //{
                //    ClsMain.oCompany.Disconnect();
                //}

                //int ret = ClsMain.oCompany.SetSboLoginContext(conStr);
                //if (ret != 0)
                //{
                //    throw new Exception("Login context failed");
                //}
                //ret = ClsMain.oCompany.Connect();

                ClsMain.esSAP10 = ClsMain.oCompany.Version.ToString().StartsWith("10");
            }
            catch (Exception ex)
            {
                logger.Error("Error en conexión: " + ex.Message, ex);
            }
        }

        private void SetFilters()
        {
            oFilters = new SAPbouiCOM.EventFilters();

            //oFilter = oFilters.Add(SAPbouiCOM.BoEventTypes.et_FORM_DATA_LOAD);
            //oFilter.AddEx("134");

            //oFilter = oFilters.Add(SAPbouiCOM.BoEventTypes.et_MENU_CLICK);
            //oFilter.AddEx("134");
            //oFilter.AddEx("0");

            //oFilter = oFilters.Add(SAPbouiCOM.BoEventTypes.et_FORM_LOAD);
            //oFilter.AddEx("134");
            //oFilter.AddEx("0");

            //oFilter = oFilters.Add(SAPbouiCOM.BoEventTypes.et_ITEM_PRESSED);
            //oFilter.AddEx("134");
            //oFilter.AddEx("0");

            //Entrada Mercancías
            oFilter = oFilters.Add(SAPbouiCOM.BoEventTypes.et_FORM_DATA_LOAD);
            oFilter.AddEx("143");
            oFilter.AddEx("141");
            oFilter.AddEx("179");
            oFilter.AddEx("180");

            oFilter = oFilters.Add(SAPbouiCOM.BoEventTypes.et_MENU_CLICK);
            oFilter.AddEx("143");
            oFilter.AddEx("141");
            oFilter.AddEx("179");
            oFilter.AddEx("180");
            oFilter.AddEx("0");

            oFilter = oFilters.Add(SAPbouiCOM.BoEventTypes.et_FORM_LOAD);
            oFilter.AddEx("143");
            oFilter.AddEx("141");
            oFilter.AddEx("179");
            oFilter.AddEx("180");
            oFilter.AddEx("0");

            oFilter = oFilters.Add(SAPbouiCOM.BoEventTypes.et_ITEM_PRESSED);
            oFilter.AddEx("143");
            oFilter.AddEx("141");
            oFilter.AddEx("179");
            oFilter.AddEx("180");
            oFilter.AddEx("0");

            

            ClsMain.oApplication.SetFilter(oFilters);
        }

        private void SetEvents()
        {
            Events._AppEvent oAppEvent = new Events._AppEvent();
            Events._MenuEvent oMenuEvent = new Events._MenuEvent();
            Events._ItemEvent oItemEvent = new Events._ItemEvent();
            Events._FormDataEvent oFormDataEvent = new Events._FormDataEvent();

            ClsMain.oApplication.AppEvent += new SAPbouiCOM._IApplicationEvents_AppEventEventHandler(oAppEvent.DoAction);
            ClsMain.oApplication.MenuEvent += new SAPbouiCOM._IApplicationEvents_MenuEventEventHandler(oMenuEvent.DoAction);
            ClsMain.oApplication.ItemEvent += new SAPbouiCOM._IApplicationEvents_ItemEventEventHandler(oItemEvent.DoAction);
            ClsMain.oApplication.FormDataEvent += new SAPbouiCOM._IApplicationEvents_FormDataEventEventHandler(oFormDataEvent.DoAction);
        }

       

       
     
       
    }
}