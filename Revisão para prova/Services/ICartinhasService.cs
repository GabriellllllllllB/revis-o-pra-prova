using Revisão_para_prova.Models;

namespace Revisão_para_prova.Services
{
    public interface ICartinhasService
    {
        public void AdicionarCartinha(CartinhaModels cartinha);
        public List<CartinhaModels> ListarCartinhas();
    }
}
