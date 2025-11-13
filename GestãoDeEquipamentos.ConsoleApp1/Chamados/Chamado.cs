using System.Text.Json.Serialization;

namespace GestaoEquipamentos.Models
{
    public class Chamado
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public int EquipamentoId { get; set; }
        public DateTime DataAbertura { get; set; }

        [JsonConstructor]
        public Chamado() { }

        public Chamado(int id, string titulo, string descricao, int equipamentoId, DateTime dataAbertura)
        {
            Id = id;
            Titulo = titulo;
            Descricao = descricao;
            EquipamentoId = equipamentoId;
            DataAbertura = dataAbertura;
        }

        public int DiasAbertos => (int)(DateTime.Now.Date - DataAbertura.Date).TotalDays;

        public override string ToString()
        {
            return $"{Id} | {Titulo} | EqId: {EquipamentoId} | Aberto: {DataAbertura:dd/MM/yyyy} | Dias: {DiasAbertos}";
        }
    }
}
