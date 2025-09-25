using Revisão_para_prova.Models;

namespace Revisão_para_prova.Repository
{
    public interface ICartinhaRepository
    {
        public void AdicionarCartinha(CartinhaModels cartinhaModels);
        public List<CartinhaModels> ListarCartinhas();

    }
}
