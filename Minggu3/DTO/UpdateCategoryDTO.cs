using System.ComponentModel.DataAnnotations;

namespace Minggu3.DTO
{
    public class UpdateCategoryDTO
    {
        [Required(ErrorMessage = "Name tidak boleh kosong")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Description tidak boleh kosong")]
        public string Description { get; set; } = string.Empty;
    }
}
