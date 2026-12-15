using System;
using System.ServiceModel;
using System.Threading.Tasks;
using BMW.Rheingold.CoreFramework;

namespace BMW.Rheingold.ProcessCommunication.WcfCommon
{
    public abstract class IstaServiceClientBase<TServiceContract> : IDisposable
    {
        private readonly ChannelFactory<TServiceContract> channelFactory;

        protected ChannelFactory<TServiceContract> ChannelFactory => channelFactory;

        public void Dispose()
        {
            channelFactory.Close();
        }

        private static void CloseChannel(TServiceContract channel)
        {
            if (channel is ICommunicationObject communicationObject)
            {
                if (communicationObject.State == CommunicationState.Faulted)
                {
                    communicationObject.Abort();
                }
                else
                {
                    communicationObject.Close();
                }
            }
        }

        protected void CallAction(Action<TServiceContract> action)
        {
            TServiceContract val = default(TServiceContract);
            try
            {
                val = channelFactory.CreateChannel();
                action(val);
            }
            catch (FaultException<TServiceContract>)
            {
                throw;
            }
            catch (FaultException<FbmTransferException>)
            {
                throw;
            }
            catch (FaultException arg)
            {
                Console.WriteLine("{0}", arg);
                throw;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CloseChannel(val);
            }
        }

        protected TResult CallFunction<TResult>(Func<TServiceContract, TResult> func)
        {
            TServiceContract val = default(TServiceContract);
            try
            {
                val = channelFactory.CreateChannel();
                return func(val);
            }
            catch (FaultException<TServiceContract>)
            {
                throw;
            }
            catch (FaultException arg)
            {
                Console.WriteLine("{0}", arg);
                throw;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CloseChannel(val);
            }
        }

        protected async Task CallFunctionAsync(Func<TServiceContract, Task> func)
        {
            TServiceContract channel = default(TServiceContract);
            try
            {
                channel = channelFactory.CreateChannel();
                await func(channel);
            }
            catch (FaultException arg)
            {
                Console.WriteLine("{0}", arg);
                throw;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CloseChannel(channel);
            }
        }

        protected async Task<TResult> CallFunctionAsync<TResult>(Func<TServiceContract, Task<TResult>> func)
        {
            TServiceContract channel = default(TServiceContract);
            try
            {
                channel = channelFactory.CreateChannel();
                return await func(channel);
            }
            catch (FaultException arg)
            {
                Console.WriteLine("{0}", arg);
                throw;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                CloseChannel(channel);
            }
        }

        protected IstaServiceClientBase(ChannelFactory<TServiceContract> channelFactory)
        {
            this.channelFactory = channelFactory;
        }
    }
}
