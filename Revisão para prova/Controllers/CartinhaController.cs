using Microsoft.AspNetCore.Mvc;
using Revisão_para_prova.Models;
using Revisão_para_prova.Repository;
using Revisão_para_prova.Services;

namespace Revisão_para_prova.Controllers
{
    [ApiController()]
    [Route("api/[controller]")]
    public class CartinhaController : Controller
    {
        private readonly ICartinhasService _cartinhasService;

        public CartinhaController(ICartinhasService cartinhasService)
        {
            _cartinhasService = cartinhasService;
        }

        [HttpPost]
        [Route("CriarCartinha")]
        public IActionResult CriarCartinha(CartinhaModels cartinhaModels)
        {
           
            _cartinhasService.AdicionarCartinha(cartinhaModels);
            return Ok("Criado com sucesso");
        }

        [HttpGet]
        public IActionResult ListarCartinhas()
        {
            
            return Ok(_cartinhasService.ListarCartinhas());
        }
    }
}
