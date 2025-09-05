using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;
//using System.Windows.Forms;
using log4net;

namespace SAPdata
{
    internal class ClsFolderFileDialog
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(ClsFolderFileDialog));

        public string ruta;

        private static readonly uint TOKEN_QUERY = 8u;

        public string FindFile()
        {
            Thread thread = null;
            try
            {
                thread = new Thread(ShowOpenFile);
                if (thread.ThreadState == System.Threading.ThreadState.Unstarted)
                {
                    thread.SetApartmentState(ApartmentState.STA);
                    thread.Start();
                }
                else if (thread.ThreadState == System.Threading.ThreadState.Stopped)
                {
                    thread.Start();
                    thread.Join();
                }

                while (thread.ThreadState == System.Threading.ThreadState.Running)
                {
                    Application.DoEvents();
                }

                if (!string.IsNullOrEmpty(ruta))
                {
                    return ruta;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }

            return string.Empty;
        }

        public string FindRuta()
        {
            Thread thread = null;
            try
            {
                thread = new Thread(ShowFolderBrowser);
                if (thread.ThreadState == System.Threading.ThreadState.Unstarted)
                {
                    thread.SetApartmentState(ApartmentState.STA);
                    thread.Start();
                }
                else if (thread.ThreadState == System.Threading.ThreadState.Stopped)
                {
                    thread.Start();
                    thread.Join();
                }

                while (thread.ThreadState == System.Threading.ThreadState.Running)
                {
                    Application.DoEvents();
                }

                if (!string.IsNullOrEmpty(ruta))
                {
                    return ruta;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }

            return string.Empty;
        }

        public void ShowOpenFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            try
            {
                openFileDialog.Multiselect = false;
                openFileDialog.Filter = "Archivo de Licencia|*.lic";
                int filterIndex = 0;
                openFileDialog.FilterIndex = filterIndex;
                openFileDialog.RestoreDirectory = true;
                Process[] processesByName = Process.GetProcessesByName("SAP Business One");
                if (processesByName.Length >= 0)
                {
                    WindowWrapper owner = new WindowWrapper(processesByName[0].MainWindowHandle);
                    switch (openFileDialog.ShowDialog(owner))
                    {
                        case DialogResult.OK:
                            ruta = openFileDialog.FileName;
                            return;
                        case DialogResult.Cancel:
                            ruta = "";
                            break;
                    }

                    Application.ExitThread();
                }
            }
            catch
            {
            }
        }

        public void ShowFolderBrowser()
        {
            ruta = "";
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            try
            {
                if (Process.GetProcessesByName("SAP Business One").Length >= 1)
                {
                    Process procesoUsuarioActual = GetProcesoUsuarioActual("SAP Business One");
                    if (procesoUsuarioActual != null)
                    {
                        WindowWrapper owner = new WindowWrapper(procesoUsuarioActual.MainWindowHandle);
                        switch (folderBrowserDialog.ShowDialog(owner))
                        {
                            case DialogResult.OK:
                                ruta = folderBrowserDialog.SelectedPath;
                                folderBrowserDialog.Dispose();
                                return;
                            case DialogResult.Cancel:
                                ruta = "";
                                break;
                        }

                        Application.ExitThread();
                    }
                    else
                    {
                        logger.Error("El usuario actual no está usando SAP Business One. No es posible abrir el navegador de directorios.");
                    }
                }
                else
                {
                    logger.Error("No se encontró una aplicación SAP Business One. No es posible abrir el navegador de directorios.");
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
            }
            finally
            {
                folderBrowserDialog.Dispose();
            }
        }

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseHandle(IntPtr hObject);

        public Process GetProcesoUsuarioActual(string processName)
        {
            Process[] processesByName = Process.GetProcessesByName(processName);
            foreach (Process process in processesByName)
            {
                IntPtr TokenHandle = IntPtr.Zero;
                try
                {
                    OpenProcessToken(process.Handle, TOKEN_QUERY, out TokenHandle);
                    if (new WindowsIdentity(TokenHandle).Name == Environment.UserDomainName + "\\" + Environment.UserName)
                    {
                        return process;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error("GetProcesoUsuarioActual:" + process.ProcessName + ": " + ex.Message, ex);
                }
                finally
                {
                    if (TokenHandle != IntPtr.Zero)
                    {
                        CloseHandle(TokenHandle);
                    }
                }
            }

            return null;
        }
    }
}
