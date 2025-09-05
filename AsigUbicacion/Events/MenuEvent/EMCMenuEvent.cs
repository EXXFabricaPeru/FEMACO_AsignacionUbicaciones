using SAPbouiCOM;

namespace AsigUbicacion.Events.MenuEvent
{
     class EMCMenuEvent
    {
        Form oForm;
        public void MenuAction(ref SAPbouiCOM.MenuEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                oForm = ClsMain.oApplication.Forms.ActiveForm;

                switch (pVal.MenuUID)
                {
                    case "1281":
                        oForm.Items.Item("4111").Visible = false;
                        break;
                    case "1282":
                        oForm.Items.Item("4111").Visible = true;
                        break;
                }
            }
            catch { }
        }
    }
}
