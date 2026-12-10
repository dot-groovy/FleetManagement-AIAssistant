using System.ComponentModel.DataAnnotations;
namespace GestaoFrota.Models;

public class Veiculo
{
    public int Id { get; set; }

    [Required(ErrorMessage = "A Matrícula é obrigatória")]
    [StringLength(20)]
    public string Matricula { get; set; } = null!;

    [Required(ErrorMessage = "A Marca é obrigatória")]
    [StringLength(50)]
    public string Marca { get; set; } = null!;

    [Required(ErrorMessage = "O Modelo é obrigatório")]
    [StringLength(50)]
    public string Modelo { get; set; } = null!;

    [Required(ErrorMessage = "Selecione um Motorista")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um Motorista")]
    public int MotoristaId { get; set; }

    public Motorista? Motorista { get; set; }

    public ICollection<Manutencao> Manutencoes { get; set; } = new List<Manutencao>();
}
