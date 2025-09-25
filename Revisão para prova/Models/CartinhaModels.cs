using System.ComponentModel.DataAnnotations;

namespace Revisão_para_prova.Models
{
    public class CartinhaModels
    {
        [Required (ErrorMessage = "O nome é obrigatório.")] // required é obrigatório o preenchimento
        [MinLength(3, ErrorMessage = "O nome deve ter no mínimo 3 caracteres.")]
        [MaxLength(255, ErrorMessage = "O nome deve ter no máximo 255 caracteres.")]
       //ou
        [StringLength(255, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 255 caracteres.")]
        public string NomeDaCrianca { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Rua { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Bairro { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Numero { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Cidade { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Uf { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Cep { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [Range(0, 14, ErrorMessage = "A idade deve estar entre 0 e 14 anos.")]
        public int Idade { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Texto { get; set; }
    }
}
