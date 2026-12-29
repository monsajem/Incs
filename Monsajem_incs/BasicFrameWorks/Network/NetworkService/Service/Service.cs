using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Monsajem_Incs.Net.Base.Service
{
    internal class Service<AddressType>
        where AddressType : IComparable<AddressType>
    {
        private SortedDictionary<AddressType, Func<Task>> Services =
                [];
        private IAsyncOprations Link;

        public Service(IAsyncOprations link)
        {
            Link = link;
        }

        public void AddService(
            AddressType ServiceAddress,
            Func<Task> Service)
        {
            Services.Add(ServiceAddress, Service);
        }

        public async Task Response(AddressType EndResponse)
        {
            while (true)
            {
#if DEBUG
                Console.WriteLine("[SERVICE] waiting for request address");
#endif
                var ServiceAddress = await Link.GetData<AddressType>();
#if DEBUG
                Console.WriteLine($"[SERVICE] received request address={ServiceAddress}");
#endif
                if (ServiceAddress.Equals(EndResponse))
                {
#if DEBUG
                    Console.WriteLine("[SERVICE] received end marker");
#endif
                    return;
                }
#if DEBUG
                Console.WriteLine($"[SERVICE] dispatching address={ServiceAddress}");
#endif
                await Services[ServiceAddress]();
#if DEBUG
                Console.WriteLine($"[SERVICE] handler completed address={ServiceAddress}");
#endif
            }
        }

        public async Task Request(AddressType ServiceAddress)
        {
#if DEBUG
            Console.WriteLine($"[SERVICE] sending request address={ServiceAddress}");
#endif
            _ = await Link.SendData(ServiceAddress);
        }

        public async Task EndService(AddressType EndResponse)
        {
#if DEBUG
            Console.WriteLine($"[SERVICE] sending end marker={EndResponse}");
#endif
            _ = await Link.SendData(EndResponse);
        }
    }
}