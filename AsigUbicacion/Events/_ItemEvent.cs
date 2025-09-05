using System;

namespace AsigUbicacion.Events
{
    class _ItemEvent
    {
        private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(typeof(_ItemEvent));
        public void DoAction(string FormUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                switch (pVal.FormTypeEx)
                {
                    //case "134":
                    //    ItemEvent.BPItemEvent bpItemEvent= new ItemEvent.BPItemEvent();
                    //    bpItemEvent.ItemAction(FormUID, ref pVal, out BubbleEvent);
                    //    break;
                    case "143":
                        ItemEvent.EMCItemEvent bpItemEvent= new ItemEvent.EMCItemEvent();
                        bpItemEvent.ItemAction(FormUID, ref pVal, out BubbleEvent);
                        break;
                    case "141":
                        ItemEvent.FPItemEvent fpItemEvent = new ItemEvent.FPItemEvent();
                        fpItemEvent.ItemAction(FormUID, ref pVal, out BubbleEvent);
                        break;
                    case "179":
                        ItemEvent.NCItemEvent ncItemEvent = new ItemEvent.NCItemEvent();
                        ncItemEvent.ItemAction(FormUID, ref pVal, out BubbleEvent);
                        break;
                    case "180":
                        ItemEvent.DMItemEvent dmItemEvent = new ItemEvent.DMItemEvent();
                        dmItemEvent.ItemAction(FormUID, ref pVal, out BubbleEvent);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
        }
    }
}