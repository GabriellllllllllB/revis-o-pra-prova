using Revisão_para_prova.Models;
using Revisão_para_prova.Repository;

namespace Revisão_para_prova.Services
{
    public class CartinhaService : ICartinhasService
    {
        private readonly ICartinhaRepository _cartinhaRepository;
        public CartinhaService(ICartinhaRepository cartinhaRepository)
        {
            _cartinhaRepository = cartinhaRepository;
        }
        public void AdicionarCartinha(CartinhaModels cartinha)
        {
            _cartinhaRepository.AdicionarCartinha(cartinha);
        }
        public List<CartinhaModels> ListarCartinhas()
        {
            return _cartinhaRepository.ListarCartinhas();
        }
    }
}
