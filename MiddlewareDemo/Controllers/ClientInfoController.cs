using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MiddlewareDemo.ClientInfoRepository;
using MiddlewareDemo.Models;

namespace MiddlewareDemo.Controllers
{
    public class ClientInfoController : Controller
    {
        private readonly IClientInfoRepository _clientInfoRepository;
        public ClientInfoController(IClientInfoRepository clientInfoRepository)
        {
            _clientInfoRepository = clientInfoRepository;
        }

        [Route("/clientinfo")]
        [HttpGet]
        public IActionResult GetClientInfo()
        {
            return Ok(this.HttpContext.Features.Get<ClientInfo>());
        }
    }
}
