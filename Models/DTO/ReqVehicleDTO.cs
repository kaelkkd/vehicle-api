using System.ComponentModel.DataAnnotations;

namespace VehicleApi.Models.DTO;

public record ReqVehicleDTO(
    [Required(ErrorMessage = "O modelo do veículo é obrigatório.")]
    string Model,

    [Required]
    string Brand,
    
    [Required(ErrorMessage = "O ano é obrigatório.")]
    [Range(1920, 2026, ErrorMessage = "O ano deve estar entre 1920 e 2026")]
    int Year
);