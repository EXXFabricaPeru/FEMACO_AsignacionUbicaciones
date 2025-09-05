using SAPbouiCOM;
using System;

namespace AsigUbicacion.Events.FormDataEvent
{
    class BPFormDataEvent
    {
        private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(typeof(BPFormDataEvent));
        Form oForm;
        public void DataFormAction(ref BusinessObjectInfo BusinessObjectInfo, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                if (BusinessObjectInfo.BeforeAction) return;
                oForm = ClsMain.oApplication.Forms.Item(BusinessObjectInfo.FormUID);
                if (BusinessObjectInfo.EventType == BoEventTypes.et_FORM_DATA_LOAD)
                {
                    oForm.Items.Item("9901").Visible = true;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
        }
    }
}