using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMC.Models
{
    [Table("AvaliacoesFisicas")]
    public class Medidas
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(100, ErrorMessage = "O nome não pode exceder 100 caracteres")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "A data é obrigatória")]
        [Display(Name = "Data da Avaliação")]
        public DateTime DataRegistro { get; set; } = DateTime.Now;

        #region Dados para IMC
        [Required(ErrorMessage = "Informe o peso")]
        public double Peso { get; set; }

        [Required(ErrorMessage = "Informe a altura")]
        public double Altura { get; set; }
        #endregion

        #region Medidas Corporais (cm)
        [Display(Name = "Tórax (cm)")]
        public double? Torax { get; set; }

        [Display(Name = "Cintura (cm)")]
        public double? Cintura { get; set; }

        [Display(Name = "Abdômen (cm)")]
        public double? Abdomen { get; set; }

        [Required(ErrorMessage = "O sexo é essencial para o cálculo de risco")]
        public string? Sexo { get; set; } // "M" ou "F"

        [Required(ErrorMessage = "Informe a medida do quadril")]
        [Display(Name = "Quadril (cm)")]
        public double? Quadril { get; set; }

        [Display(Name = "Coxa Direita (cm)")]
        public double? CoxaDireita { get; set; }

        [Display(Name = "Coxa Esquerda (cm)")]
        public double? CoxaEsquerda { get; set; }

        [Display(Name = "Panturrilha Direita (cm)")]
        public double? PanturrilhaDireita { get; set; }

        [Display(Name = "Panturrilha Esquerda (cm)")]
        public double? PanturrilhaEsquerda { get; set; }

        [Display(Name = "Braço Direito (cm)")]
        public double? BracoDireito { get; set; }

        [Display(Name = "Braço Esquerdo (cm)")]
        public double? BracoEsquerdo { get; set; }

        public double RCQ => (double)(Quadril > 0 ? Cintura / Quadril : 0);

        #endregion

        #region Propriedades Calculadas
        public double IMC => Altura > 0 ? Peso / (Altura * Altura) : 0;

        public string RiscoCardiovascular
        {
            get
            {
                if (RCQ <= 0.90) return "Baixo Risco";
                if (RCQ <= 0.95) return "Risco Moderado";
                return "Alto Risco (Atenção Cardiovascular)";
            }
        }
        public string ClassificacaoIMC
        {
            get
            {
                if (IMC < 18.5) return "Abaixo do peso";
                if (IMC < 25) return "Peso normal";
                if (IMC < 30) return "Sobrepeso";
                if (IMC < 35) return "Obesidade Grau I";
                if (IMC < 40) return "Obesidade Grau II";
                return "Obesidade Grau III";
            }
        }
        public string AnaliseSimetria
        {
            get
            {
                var avisos = new List<string>();

                double difBraco = Math.Abs((BracoDireito ?? 0) - (BracoEsquerdo ?? 0));
                double difCoxa = Math.Abs((CoxaDireita ?? 0) - (CoxaEsquerda ?? 0));
                double difPanturrilha = Math.Abs((PanturrilhaDireita ?? 0) - (PanturrilhaEsquerda ?? 0));

                if (difBraco > 1.0)
                    avisos.Add("Braços assimétricos");

                if (difCoxa > 2.0)
                    avisos.Add("Coxas assimétricas");

                if (difPanturrilha > 1.5)
                    avisos.Add("Panturrilhas assimétricas");

                if (avisos.Any())
                {
                    return "Alerta: " + string.Join(", ", avisos) + ". Foque em exercícios unilaterais.";
                }

                return "Boa simetria corporal.";
            }
        }
        #endregion
    }
}
