using System.Text.Json.Serialization;

namespace GestaoEquipamentos.Models
{
    public class Equipamento
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty; // mínimo 6 caracteres
        public decimal Preco { get; set; }
        public string NumeroSerie { get; set; } = string.Empty;
        public DateTime DataFabricacao { get; set; }
        public string Fabricante { get; set; } = string.Empty;

        [JsonConstructor]
        public Equipamento() { }

        public Equipamento(int id, string nome, decimal preco, string numeroSerie, DateTime dataFabricacao, string fabricante)
        {
            Id = id;
            Nome = nome;
            Preco = preco;
            NumeroSerie = numeroSerie;
            DataFabricacao = dataFabricacao;
            Fabricante = fabricante;
        }

        public override string ToString()
        {
            return $"{Id} | {Nome} | R$ {Preco:F2} | {Fabricante} | {DataFabricacao:dd/MM/yyyy} | S/N: {NumeroSerie}";
        }
    }
}
