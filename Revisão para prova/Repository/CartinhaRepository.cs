using Revisão_para_prova.Models;

namespace Revisão_para_prova.Repository
{
    public class CartinhaRepository : ICartinhaRepository
    {
        private static List<CartinhaModels> cartinhas = new List<CartinhaModels>();
        public void AdicionarCartinha(CartinhaModels cartinha)
        {
            cartinhas.Add(cartinha);
        }
        public List<CartinhaModels> ListarCartinhas()
        {
            return cartinhas;
        }
    }
}
