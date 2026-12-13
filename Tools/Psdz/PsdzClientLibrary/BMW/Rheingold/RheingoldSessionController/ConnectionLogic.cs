using System;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System.IO;
using BMW.Rheingold.VehicleCommunication;

namespace BMW.Rheingold.RheingoldSessionController
{
    public class ConnectionLogic
    {
        public ObservableCollectionEx<VCIDevice> Search(EnumVCIConnectionType connType)
        {
            switch (connType)
            {
                case EnumVCIConnectionType.sim:
                    return SimulationFiles();
                case EnumVCIConnectionType.ediabas:
                    {
                        VCIDevice vCIDevice2 = new VCIDevice(VCIDeviceType.EDIABAS, "EDIABAS", "EDIABAS connection");
                        vCIDevice2.DevType = "-";
                        return new ObservableCollectionEx<VCIDevice> { vCIDevice2 };
                    }
                case EnumVCIConnectionType.ptt:
                    {
                        VCIDevice vCIDevice = new VCIDevice(VCIDeviceType.PTT, "PassThruDevice", "PTT connection");
                        vCIDevice.Serial = PassThruD.GetDeviceName();
                        vCIDevice.DevType = "PTT";
                        return new ObservableCollectionEx<VCIDevice> { vCIDevice };
                    }
                default:
                    Log.Error("Connectionlogic.Search()", "Unknown connection type \"{0}\".", connType);
                    return null;
            }
        }

        private ObservableCollectionEx<VCIDevice> SimulationFiles()
        {
            string pathString = ConfigSettings.getPathString("SimFileDirectory", "..\\..\\..\\Testdaten");
            string configString = ConfigSettings.getConfigString("SimFilePattern", "*.xml");
            ObservableCollectionEx<VCIDevice> observableCollectionEx = new ObservableCollectionEx<VCIDevice>();
            try
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(pathString);
                if (!directoryInfo.Exists)
                {
                    Log.Warning("SimulationFiles", "The simulation directory does not exists!");
                    return observableCollectionEx;
                }
                FileInfo[] files = directoryInfo.GetFiles(configString);
                foreach (FileInfo fileInfo in files)
                {
                    VCIDevice vCIDevice = new VCIDevice(VCIDeviceType.SIM, fileInfo.FullName, "Simulation file");
                    vCIDevice.DevType = "-";
                    if (fileInfo.Name.Length == 40)
                    {
                        vCIDevice.VIN = fileInfo.Name.Substring(15, 17);
                        vCIDevice.Serial = fileInfo.Name;
                        vCIDevice.DevType = fileInfo.Name.Substring(33, 3);
                    }
                    if (fileInfo.Name.Length == 41)
                    {
                        if (fileInfo.Name.Split('_').Length - 1 == 3)
                        {
                            vCIDevice.VIN = fileInfo.Name.Substring(16, 17);
                            vCIDevice.DevType = fileInfo.Name.Substring(34, 3);
                        }
                        else
                        {
                            vCIDevice.VIN = fileInfo.Name.Substring(15, 17);
                            vCIDevice.DevType = fileInfo.Name.Substring(33, 4);
                        }
                        vCIDevice.Serial = fileInfo.Name;
                    }
                    if (fileInfo.Name.Length == 42)
                    {
                        vCIDevice.VIN = fileInfo.Name.Substring(16, 17);
                        vCIDevice.DevType = fileInfo.Name.Substring(34, 4);
                    }
                    observableCollectionEx.Add(vCIDevice);
                }
                return observableCollectionEx;
            }
            catch (Exception exception)
            {
                Log.ErrorException("ConnectionLogic.SimulationFiles()", exception);
                return observableCollectionEx;
            }
        }
    }
}
