using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SAPdata
{
    class WindowWrapper : IWin32Window
    {
        private readonly IntPtr _hwnd;

        public IntPtr Handle => _hwnd;

        public WindowWrapper(IntPtr handle)
        {
            _hwnd = handle;
        }
    }
}
