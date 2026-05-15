using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FeitoDosFez.Models
{
    [Table("SegundaFeira")]  // nome real da tabela no banco
    public class Fez
    {
        [Key]
        public int FeitoId { get; set; }

        public int PelegoId { get; set; }

        public DateTime DataDeQuemFeFez { get; set; }

        public decimal EsforçoEmHoras { get; set; }
    }
}
