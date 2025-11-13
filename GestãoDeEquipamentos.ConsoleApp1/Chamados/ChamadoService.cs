using GestaoEquipamentos.Models;
using GestaoEquipamentos.Repositories;

namespace GestaoEquipamentos.Services
{
    public class ChamadoService
    {
        private readonly RepositorioChamados repoChamados;
        private readonly RepositorioEquipamentos repoEquip;

        public ChamadoService(RepositorioChamados rChamado, RepositorioEquipamentos rEquip)
        {
            repoChamados = rChamado;
            repoEquip = rEquip;
        }

        public IEnumerable<Chamado> Listar() => repoChamados.GetAll();

        public Chamado? ConsultarPorId(int id) => repoChamados.GetById(id);

        public (bool ok, string message) Criar(string titulo, string descricao, int equipamentoId, DateTime dataAbertura)
        {
            if (string.IsNullOrWhiteSpace(titulo)) return (false, "Título obrigatório.");
            if (string.IsNullOrWhiteSpace(descricao)) return (false, "Descrição obrigatória.");
            var equip = repoEquip.GetById(equipamentoId);
            if (equip == null) return (false, "Equipamento não encontrado.");

            var c = new Chamado(0, titulo.Trim(), descricao.Trim(), equipamentoId, dataAbertura.Date);
            repoChamados.Add(c);
            return (true, "Chamado criado com sucesso.");
        }

        public (bool ok, string message) Atualizar(int id, string titulo, string descricao, int equipamentoId, DateTime dataAbertura)
        {
            var existente = repoChamados.GetById(id);
            if (existente == null) return (false, "Chamado não encontrado.");

            if (string.IsNullOrWhiteSpace(titulo)) return (false, "Título obrigatório.");
            if (string.IsNullOrWhiteSpace(descricao)) return (false, "Descrição obrigatória.");
            var equip = repoEquip.GetById(equipamentoId);
            if (equip == null) return (false, "Equipamento não encontrado.");

            existente.Titulo = titulo.Trim();
            existente.Descricao = descricao.Trim();
            existente.EquipamentoId = equipamentoId;
            existente.DataAbertura = dataAbertura.Date;

            repoChamados.Update(existente);
            return (true, "Chamado atualizado com sucesso.");
        }

        public bool Remover(int id) => repoChamados.Delete(id);
    }
}
