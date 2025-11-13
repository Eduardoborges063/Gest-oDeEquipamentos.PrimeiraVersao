using GestaoEquipamentos.Models;
using GestaoEquipamentos.Repositories;

namespace GestaoEquipamentos.Services
{
    public class EquipamentoService
    {
        private readonly RepositorioEquipamentos repo;

        public EquipamentoService(RepositorioEquipamentos repo)
        {
            this.repo = repo;
        }

        public IEnumerable<Equipamento> Listar() => repo.GetAll();

        public Equipamento? ConsultarPorId(int id) => repo.GetById(id);

        public (bool ok, string message) Criar(string nome, decimal preco, string numeroSerie, DateTime dataFabricacao, string fabricante)
        {
            // Validações
            if (string.IsNullOrWhiteSpace(nome) || nome.Length < 6)
                return (false, "Nome deve ter pelo menos 6 caracteres.");
            if (preco < 0) return (false, "Preço inválido.");
            if (string.IsNullOrWhiteSpace(numeroSerie)) return (false, "Número de série obrigatório.");
            if (string.IsNullOrWhiteSpace(fabricante)) return (false, "Fabricante obrigatório.");

            var e = new Equipamento(0, nome.Trim(), preco, numeroSerie.Trim(), dataFabricacao.Date, fabricante.Trim());
            repo.Add(e);
            return (true, "Equipamento adicionado com sucesso.");
        }

        public (bool ok, string message) Atualizar(int id, string nome, decimal preco, string numeroSerie, DateTime dataFabricacao, string fabricante)
        {
            var existente = repo.GetById(id);
            if (existente == null) return (false, "Equipamento não encontrado.");

            if (string.IsNullOrWhiteSpace(nome) || nome.Length < 6)
                return (false, "Nome deve ter pelo menos 6 caracteres.");
            if (preco < 0) return (false, "Preço inválido.");
            if (string.IsNullOrWhiteSpace(numeroSerie)) return (false, "Número de série obrigatório.");
            if (string.IsNullOrWhiteSpace(fabricante)) return (false, "Fabricante obrigatório.");

            existente.Nome = nome.Trim();
            existente.Preco = preco;
            existente.NumeroSerie = numeroSerie.Trim();
            existente.DataFabricacao = dataFabricacao.Date;
            existente.Fabricante = fabricante.Trim();

            repo.Update(existente);
            return (true, "Equipamento atualizado com sucesso.");
        }

        public bool Remover(int id) => repo.Delete(id);
    }
}
