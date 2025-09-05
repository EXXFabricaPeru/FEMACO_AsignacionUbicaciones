using SAPbouiCOM;

namespace AsigUbicacion.Events
{
    class _MenuEvent
    {
        public void DoAction(ref SAPbouiCOM.MenuEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;

            if (pVal.BeforeAction) return;

            Form oForm = null;

            try
            {
                oForm = ClsMain.oApplication.Forms.ActiveForm;
            }
            catch
            {
                return;
            }
            try
            {
                switch (oForm.TypeEx)
                {
                    //case "134":
                    //    MenuEvent.BPMenuEvent bpMenuEvent = new MenuEvent.BPMenuEvent();
                    //    bpMenuEvent.MenuAction(ref pVal, out BubbleEvent);
                    //    break;
                    case "143":
                        MenuEvent.EMCMenuEvent bpMenuEvent = new MenuEvent.EMCMenuEvent();
                        bpMenuEvent.MenuAction(ref pVal, out BubbleEvent);
                        break;
                    case "141":
                        MenuEvent.FPMenuEvent fpMenuEvent = new MenuEvent.FPMenuEvent();
                        fpMenuEvent.MenuAction(ref pVal, out BubbleEvent);
                        break;
                    case "179":
                        MenuEvent.NCMenuEvent ncMenuEvent = new MenuEvent.NCMenuEvent();
                        ncMenuEvent.MenuAction(ref pVal, out BubbleEvent);
                        break;
                    case "180":
                        MenuEvent.DMMenuEvent dmMenuEvent = new MenuEvent.DMMenuEvent();
                        dmMenuEvent.MenuAction(ref pVal, out BubbleEvent);
                        break;
                    default:
                        break;
                }
            }
            catch { }
        }
    }
}
