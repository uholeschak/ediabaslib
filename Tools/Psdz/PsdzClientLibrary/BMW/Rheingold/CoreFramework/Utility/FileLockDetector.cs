using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

#pragma warning disable CS0649
namespace BMW.Rheingold.CoreFramework.Utility
{
    public static class FileLockDetector
    {
        private struct RM_UNIQUE_PROCESS
        {
            public int dwProcessId;

            public System.Runtime.InteropServices.ComTypes.FILETIME ProcessStartTime;
        }

        private enum RM_APP_TYPE
        {
            RmUnknownApp = 0,
            RmMainWindow = 1,
            RmOtherWindow = 2,
            RmService = 3,
            RmExplorer = 4,
            RmConsole = 5,
            RmCritical = 1000
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct RM_PROCESS_INFO
        {
            public RM_UNIQUE_PROCESS Process;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string strAppName;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
            public string strServiceShortName;

            public RM_APP_TYPE ApplicationType;

            public uint AppStatus;

            public uint TSSessionId;

            [MarshalAs(UnmanagedType.Bool)]
            public bool bRestartable;
        }

        private const int CCH_RM_MAX_APP_NAME = 255;

        private const int CCH_RM_MAX_SVC_NAME = 63;

        private const int ERROR_MORE_DATA = 234;

        [DllImport("rstrtmgr.dll", CharSet = CharSet.Unicode)]
        private static extern int RmStartSession(out uint pSessionHandle, int dwSessionFlags, StringBuilder strSessionKey);

        [DllImport("rstrtmgr.dll")]
        private static extern int RmEndSession(uint pSessionHandle);

        [DllImport("rstrtmgr.dll", CharSet = CharSet.Unicode)]
        private static extern int RmRegisterResources(uint pSessionHandle, uint nFiles, string[] rgsFilenames, uint nApplications, IntPtr rgApplications, uint nServices, string[] rgsServiceNames);

        [DllImport("rstrtmgr.dll")]
        private static extern int RmGetList(uint dwSessionHandle, out uint pnProcInfoNeeded, ref uint pnProcInfo, [In][Out] RM_PROCESS_INFO[] rgAffectedApps, ref uint lpdwRebootReasons);

        public static IReadOnlyList<Process> GetLockingProcesses(string filePath)
        {
            string value = Guid.NewGuid().ToString();
            int num = RmStartSession(out var pSessionHandle, 0, new StringBuilder(value));
            if (num != 0)
            {
                throw new InvalidOperationException($"RmStartSession failed. Error code: {num}");
            }
            try
            {
                num = RmRegisterResources(pSessionHandle, 1u, new string[1] { filePath }, 0u, IntPtr.Zero, 0u, null);
                if (num != 0)
                {
                    throw new InvalidOperationException($"RmRegisterResources failed. Error code: {num}");
                }
                uint pnProcInfoNeeded = 0u;
                uint pnProcInfo = 0u;
                uint lpdwRebootReasons = 0u;
                num = RmGetList(pSessionHandle, out pnProcInfoNeeded, ref pnProcInfo, null, ref lpdwRebootReasons);
                if (num == 234)
                {
                    pnProcInfo = pnProcInfoNeeded;
                    RM_PROCESS_INFO[] array = new RM_PROCESS_INFO[pnProcInfo];
                    num = RmGetList(pSessionHandle, out pnProcInfoNeeded, ref pnProcInfo, array, ref lpdwRebootReasons);
                    if (num != 0)
                    {
                        throw new InvalidOperationException($"RmGetList failed. Error code: {num}");
                    }
                    List<Process> list = new List<Process>();
                    for (int i = 0; i < pnProcInfo; i++)
                    {
                        try
                        {
                            list.Add(Process.GetProcessById(array[i].Process.dwProcessId));
                        }
                        catch
                        {
                        }
                    }
                    return list;
                }
                return Array.Empty<Process>();
            }
            finally
            {
                RmEndSession(pSessionHandle);
            }
        }
    }
}
