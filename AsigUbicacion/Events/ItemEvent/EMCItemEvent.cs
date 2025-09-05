using SAPbobsCOM;
using SAPbouiCOM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsigUbicacion.Events.ItemEvent
{
    class EMCItemEvent
    {
        private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(typeof(EMCItemEvent));
        Form oForm;
        Form oUserForm;
        private const string matrixDetalle = "38";
        private const string botonAsig = "4111";
        private const string campoComments = "16";

        public void ItemAction(string formUID, ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            try
            {
                oForm = ClsMain.oApplication.Forms.GetForm(pVal.FormTypeEx, pVal.FormTypeCount);

                switch (pVal.EventType)
                {
                    case BoEventTypes.et_FORM_LOAD:
                        FormLoad(ref pVal, out BubbleEvent);
                        break;
                    case BoEventTypes.et_ITEM_PRESSED:
                        ItemPressed(ref pVal, out BubbleEvent);
                        break;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
        }

        private void ItemPressed(ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            if (!pVal.BeforeAction && !pVal.InnerEvent)
            {
                switch (pVal.ItemUID)
                {
                    case botonAsig:
                        try
                        {
                            oUserForm = ClsMain.oApplication.Forms.GetFormByTypeAndCount(-143, pVal.FormTypeCount);
                        }
                        catch
                        {
                            ClsMain.oApplication.Menus.Item("6913").Activate();
                            oUserForm = ClsMain.oApplication.Forms.GetFormByTypeAndCount(-143, pVal.FormTypeCount);
                        }
                        AsignarUbicaciones();
                        break;
                }
            }
        }

        private void AsignarUbicaciones()
        {
            try
            {
                ClsMain.oApplication.SetStatusBarMessage("Iniciando proceso", IsError: false);
                Matrix matrixDetDoc = (Matrix)oForm.Items.Item(matrixDetalle).Specific;
                Form oForAsig;
                for (int i = 1; i <= matrixDetDoc.RowCount; i++)
                {
                    EditText itemcode = (EditText)(matrixDetDoc.Columns.Item(3).Cells.Item(i).Specific);
                    if (!string.IsNullOrEmpty(itemcode.Value))
                    {
                        Column oColumn = (Column)matrixDetDoc.Columns.Item("1470002149");
                        EditText ubiAsig = (EditText)oColumn.Cells.Item(i).Specific;
                        //ubiAsig.lin
                        ubiAsig.Item.Click(BoCellClickType.ct_Linked);

                        matrixDetDoc.Columns.Item("1470002149").Cells.Item(i).Click(BoCellClickType.ct_Linked);
                        ////oLinkedButton.Click(i);

                        //var itemcode2 = (LinkedButton)(matrixDetDoc.Columns.Item("1470002149").ExtendedObject);
                        //var x = itemcode2.Item.LinkTo;

                        //ClsMain.oApplication.ActivateMenuItem("5963");

                        //oForAsig = ClsMain.oApplication.Forms.GetForm("1470000006", 1);
                        oForAsig = ClsMain.oApplication.Forms.ActiveForm;
                        var buttonAsig =(ComboBox) oForAsig.Items.Item("1470000023").Specific;

                        buttonAsig.Select("Ubicación por defecto", BoSearchKey.psk_ByValue);
                        //buttonAsig.Item.Click();

                        Button buttonAsigUpdate = (Button)oForAsig.Items.Item("1470000001").Specific;
                        buttonAsigUpdate.Item.Click();
                        buttonAsigUpdate.Item.Click();
                    }
                }

            }
            catch (Exception ex)
            {
                ClsMain.oApplication.SetStatusBarMessage("Error: " + ex.Message, IsError: true);
            }
        }

        private void FormLoad(ref SAPbouiCOM.ItemEvent pVal, out bool BubbleEvent)
        {
            BubbleEvent = true;
            string ver = ClsMain.oCompany.Version.ToString();

            if (ver.StartsWith("10") && pVal.BeforeAction)
            {
                AddButton();
            }
            else if (!ver.StartsWith("10") && !pVal.BeforeAction)
            {
                AddButton();
            }
        }

        private void AddButton()
        {
            Item oRefItem = oForm.Items.Item(campoComments);
            oForm.Items.Add(botonAsig, BoFormItemTypes.it_BUTTON);
            Item oItem = oForm.Items.Item(botonAsig);
            oItem.Visible = true;
            oItem.Left = oRefItem.Left + oRefItem.Width + 3;
            oItem.Top = oRefItem.Top + 1;
            oItem.Width = 120;
            oItem.Height = oRefItem.Height - 1;
            oItem.Description = "Asignación Ubicaciones";
            oItem.Visible = (oForm.Mode == BoFormMode.fm_ADD_MODE || oForm.Mode == BoFormMode.fm_OK_MODE);
            Button oButton = (Button)oItem.Specific;
            oButton.Caption = "Asig. Ubicaciones";
        }

    }
}
