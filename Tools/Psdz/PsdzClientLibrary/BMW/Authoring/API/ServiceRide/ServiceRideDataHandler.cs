using BMW.ISPI.IstaServices.Contract.PUK;
using BMW.ISPI.IstaServices.Contract.PUK.Data;
using BMW.ISPI.TRIC.ISTA.Configuration.Constants;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.InfoProvider.KAI.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BMW.Rheingold.InfoProvider.KAI;

namespace BMW.Authoring.API.ServiceRide
{
    public sealed class ServiceRideDataHandler : IServiceRideDataHandler, IHideObjectMembers
    {
        private enum UsedBackend
        {
            IPS,
            ServiceRide
        }

        private readonly string vin17;

        private readonly IIstaPukService pukClient;

        private readonly IKAIProcessor kaiProcessor;

        private readonly IAuthoringModule module;

        public ServiceRideDataHandler(IAuthoringModule module, IKAIProcessor kaiProcessorArg, IIstaPukService istaPukService)
        {
            kaiProcessor = kaiProcessorArg;
            pukClient = istaPukService;
            vin17 = module.Vehicle.VIN17;
            this.module = module;
        }

        public IMaintenanceSchedule ImportMaintenanceScheduleInfo()
        {
            Task<IMaintenanceSchedule> task = Task.Run((Func<IMaintenanceSchedule>)CallIps);
            Task<IMaintenanceSchedule> task2 = Task.Run((Func<IMaintenanceSchedule>)CallServiceRide);
            Task[] tasks = new List<Task<IMaintenanceSchedule>> { task, task2 }.ToArray();
            Task.WaitAll(tasks);
            IMaintenanceSchedule result = task.Result;
            IMaintenanceSchedule result2 = task2.Result;
            Log.Info(Log.CurrentMethod(), $"IPS call was successfull: {result != null}");
            Log.Info(Log.CurrentMethod(), $"ServiceRide call was successfull: {result2?.ApiResult.State ?? false}");
            if (result != null && result2 != null && result2.ApiResult.State)
            {
                if (result2.DueServiceDate.CompareTo(result.DueServiceDate) >= 0)
                {
                    ProtocolUsage(result2.ApiResult);
                    return result2;
                }
                ProtocolUsage(result.ApiResult);
                return result;
            }
            if (result?.ApiResult != null)
            {
                ProtocolUsage(result.ApiResult);
                return result;
            }
            if (result2 != null && result2.ApiResult.State)
            {
                ProtocolUsage(result2.ApiResult);
                return result2;
            }
            return null;
        }

        private IMaintenanceSchedule CallIps()
        {
            PukMaintenanceScheduleInfo pukMaintenanceScheduleInfo = pukClient.ImportMaintenanceScheduleInfo(vin17);
            if (pukMaintenanceScheduleInfo != null)
            {
                return new MaintenanceSchedule
                {
                    TodaysServiceDate = pukMaintenanceScheduleInfo.TodaysServiceDate,
                    TodaysServiceMileage = pukMaintenanceScheduleInfo.TodaysServiceMileage,
                    DueServiceDate = pukMaintenanceScheduleInfo.DueServiceDate,
                    DueServiceMileage = pukMaintenanceScheduleInfo.DueServiceMileage,
                    ApiResult = new ApiResult
                    {
                        State = true,
                        Context = UsedBackend.IPS.ToString()
                    }
                };
            }
            return null;
        }

        private IMaintenanceSchedule CallServiceRide()
        {
            MaintenanceSchedule maintenanceSchedule = new MaintenanceSchedule();
            string buNo = module.SessionInfo.BuNo;
            IBoolResultObject<GetVehicleServiceForecastResponse> vehicleServiceForecast = kaiProcessor.GetVehicleServiceForecast(buNo, vin17);
            maintenanceSchedule.ApiResult = new ApiResult(vehicleServiceForecast)
            {
                Context = UsedBackend.ServiceRide.ToString()
            };
            if (maintenanceSchedule.ApiResult.State)
            {
                maintenanceSchedule.DueServiceDate = vehicleServiceForecast.ResultObject.SubsequentServiceDate;
                maintenanceSchedule.DueServiceMileage = vehicleServiceForecast.ResultObject.SubsequentServiceMileage;
                maintenanceSchedule.TodaysServiceDate = vehicleServiceForecast.ResultObject.CurrentServiceDate;
                maintenanceSchedule.TodaysServiceMileage = vehicleServiceForecast.ResultObject.CurrentServiceMileage;
            }
            return maintenanceSchedule;
        }

        private void ProtocolUsage(IApiResult result)
        {
            try
            {
                string sUC_ServiceRideExecuted_nu_LF = ServiceCodes.SUC_ServiceRideExecuted_nu_LF;
                string context = result.Context;
                string text = (result.State ? "success" : result.ErrorMessage);
                string value = context + ", " + text;
                module.FastaProtocolerBase.AddServiceCode(sUC_ServiceRideExecuted_nu_LF, value, LayoutGroup.D, allowMultipleEntries: true);
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), "Error protocolling SUC_ServiceRideExecuted_nu_LF", exception);
            }
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
