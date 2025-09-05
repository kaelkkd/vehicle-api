using System.ComponentModel.DataAnnotations;

namespace VehicleApi.Models.DTO;

public record ReqAdministratorDTO(
    [Required(ErrorMessage = "O email é obrigatório.")]
    string Email,
    [Required(ErrorMessage = "O nome é obrigatório.")]
    string Name,
    [Required(ErrorMessage = "A senha é obrigatória.")]
    string Password
);