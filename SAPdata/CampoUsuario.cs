using SAPbobsCOM;

namespace SAPdata
{
    public class CampoUsuario
    {
        public string Tabla { get; set; } = string.Empty;


        public string Codigo { get; set; } = string.Empty;


        public string Descripcion { get; set; } = string.Empty;


        public BoFieldTypes Tipo { get; set; }

        public BoFldSubTypes SubTipo { get; set; }

        public int Tamaño { get; set; }

        public int TamañoEditable { get; set; }
    }
}
