using MiddlewareDemo.Models;

namespace MiddlewareDemo.ClientInfoRepository
{
    public class ClientInfoRepository : IClientInfoRepository
    {
        public ClientInfo? GetClientInfo(string api)
        {
            if(_clientInfos.ContainsKey(api))
            {
                return _clientInfos[api];
            }
            return null;
        }

        private Dictionary<string , ClientInfo> _clientInfos = new Dictionary<string, ClientInfo>
        {
            { "api1", new ClientInfo { Id = 1, Name = "Client 1" } },
            { "ABCDEF", new ClientInfo { Id = 2, Name = "Client 2" } },
            { "api3", new ClientInfo { Id = 3, Name = "Client 3" } },
        };
    }
}
