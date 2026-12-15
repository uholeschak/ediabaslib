using System;
using System.Diagnostics;
using System.Globalization;
using System.ServiceModel;
using System.ServiceModel.Channels;
using BMW.ISPI.IstaServices.Contract;
using BMW.Rheingold.ProcessCommunication.WcfCommon;

namespace BMW.ISPI.IstaServices.Client
{
    public abstract class IstaServiceClient<TServiceContract> : IstaServiceClientBase<TServiceContract>, IIstaService where TServiceContract : IIstaService
    {
        protected IstaServiceClient()
            : base(CreateChannelFactory())
        {
        }

        private static ChannelFactory<TServiceContract> CreateChannelFactory()
        {
            NetNamedPipeBinding binding = new NetNamedPipeBinding
            {
                ReceiveTimeout = TimeSpan.MaxValue,
                SendTimeout = TimeSpan.MaxValue,
                MaxReceivedMessageSize = 2147483647L
            };
            EndpointAddress remoteAddress = new EndpointAddress(new Uri(string.Format(CultureInfo.InvariantCulture, "net.pipe://localhost/IstaServicesHost/{0}", typeof(TServiceContract).Name)), AddressHeader.CreateAddressHeader("PID", string.Empty, Process.GetCurrentProcess().Id.ToString()));
            return new ChannelFactory<TServiceContract>(binding, remoteAddress);
        }

        public bool IsAvailable()
        {
            try
            {
                return CallFunction((TServiceContract channel) => channel.IsAvailable());
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
