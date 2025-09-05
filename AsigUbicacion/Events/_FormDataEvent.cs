using System;
using SAPbouiCOM;

namespace AsigUbicacion.Events
{
    class _FormDataEvent
    {
        private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(typeof(_FormDataEvent));
        public void DoAction(ref BusinessObjectInfo BusinessObjectInfo, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                switch (BusinessObjectInfo.FormTypeEx)
                {
                    case "134":
                        FormDataEvent.BPFormDataEvent bpFormDataEvent = new FormDataEvent.BPFormDataEvent();
                        bpFormDataEvent.DataFormAction(ref BusinessObjectInfo, out BubbleEvent);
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