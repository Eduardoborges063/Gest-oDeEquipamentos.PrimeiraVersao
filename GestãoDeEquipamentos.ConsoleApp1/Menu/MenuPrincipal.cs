using GestaoEquipamentos.Models;
using GestaoEquipamentos.Repositories;
using GestaoEquipamentos.Services;
using System.Globalization;

namespace GestaoEquipamentos.UI
{
    public class MenuService
    {
        private readonly RepositorioEquipamentos repoEquip;
        private readonly RepositorioChamados repoChamado;
        private readonly EquipamentoService equipamentoService;
        private readonly ChamadoService chamadoService;

        public MenuService()
        {
            repoEquip = new RepositorioEquipamentos();
            repoChamado = new RepositorioChamados();
            equipamentoService = new EquipamentoService(repoEquip);
            chamadoService = new ChamadoService(repoChamado, repoEquip);
        }

        public void Iniciar()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Gestão de Equipamentos ===\n");
                Console.WriteLine("1 - Gerenciar Equipamentos");
                Console.WriteLine("2 - Gerenciar Chamados");
                Console.WriteLine("0 - Sair");
                Console.Write("\nOpção: ");
                var opc = Console.ReadLine()?.Trim();

                if (opc == "1") MenuEquipamentos();
                else if (opc == "2") MenuChamados();
                else if (opc == "0") break;
            }
        }

        #region Equipamentos
        private void MenuEquipamentos()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Equipamentos ===\n");
                Console.WriteLine("1 - Adicionar equipamento");
                Console.WriteLine("2 - Listar equipamentos");
                Console.WriteLine("3 - Editar equipamento");
                Console.WriteLine("4 - Excluir equipamento");
                Console.WriteLine("0 - Voltar");
                Console.Write("\nOpção: ");
                var opc = Console.ReadLine()?.Trim();

                if (opc == "1") AdicionarEquipamento();
                else if (opc == "2") ListarEquipamentos();
                else if (opc == "3") EditarEquipamento();
                else if (opc == "4") ExcluirEquipamento();
                else if (opc == "0") break;
            }
        }

        private void AdicionarEquipamento()
        {
            Console.Clear();
            Console.WriteLine("=== Adicionar Equipamento ===\n");

            Console.Write("Nome (min 6 chars): ");
            var nome = Console.ReadLine();

            Console.Write("Preço (ex: 1200.50): ");
            var precoStr = Console.ReadLine();

            Console.Write("Número de série: ");
            var sn = Console.ReadLine();

            Console.Write("Data de fabricação (dd/MM/yyyy): ");
            var dataStr = Console.ReadLine();

            Console.Write("Fabricante: ");
            var fab = Console.ReadLine();

            if (!decimal.TryParse(precoStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal preco))
            {
                Console.WriteLine("Preço inválido.");
                Pause();
                return;
            }

            if (!TryParseDate(dataStr, out DateTime dataFab))
            {
                Console.WriteLine("Data inválida. Use dd/MM/yyyy ou yyyy-MM-dd.");
                Pause();
                return;
            }

            var (ok, msg) = equipamentoService.Criar(nome ?? "", preco, sn ?? "", dataFab, fab ?? "");
            Console.WriteLine(msg);
            Pause();
        }

        private void ListarEquipamentos()
        {
            Console.Clear();
            Console.WriteLine("=== Lista de Equipamentos ===\n");

            var list = equipamentoService.Listar().ToList();
            if (!list.Any())
            {
                Console.WriteLine("Nenhum equipamento registrado.");
                Pause();
                return;
            }

            Console.WriteLine("Id | Nome | Preço | Fabricante | Data Fabricação | Nº S/N");
            Console.WriteLine(new string('-', 80));
            foreach (var e in list)
            {
                Console.WriteLine($"{e.Id} | {e.Nome} | R$ {e.Preco:F2} | {e.Fabricante} | {e.DataFabricacao:dd/MM/yyyy} | {e.NumeroSerie}");
            }

            Pause();
        }

        private void EditarEquipamento()
        {
            Console.Clear();
            Console.WriteLine("=== Editar Equipamento ===\n");
            ListarEquipamentosInline();

            Console.Write("\nDigite o Id do equipamento a editar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Id inválido.");
                Pause();
                return;
            }

            var e = equipamentoService.ConsultarPorId(id);
            if (e == null)
            {
                Console.WriteLine("Equipamento não encontrado.");
                Pause();
                return;
            }

            Console.WriteLine("\nDeixe em branco para manter o valor atual.\n");

            Console.Write($"Nome ({e.Nome}): ");
            var nome = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nome)) nome = e.Nome;

            Console.Write($"Preço ({e.Preco:F2}): ");
            var precoStr = Console.ReadLine();
            decimal preco = e.Preco;
            if (!string.IsNullOrWhiteSpace(precoStr))
            {
                if (!decimal.TryParse(precoStr, NumberStyles.Any, CultureInfo.InvariantCulture, out preco))
                {
                    Console.WriteLine("Preço inválido.");
                    Pause();
                    return;
                }
            }

            Console.Write($"Número de série ({e.NumeroSerie}): ");
            var sn = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(sn)) sn = e.NumeroSerie;

            Console.Write($"Data fabricação ({e.DataFabricacao:dd/MM/yyyy}): ");
            var dataStr = Console.ReadLine();
            DateTime dataFab = e.DataFabricacao;
            if (!string.IsNullOrWhiteSpace(dataStr))
            {
                if (!TryParseDate(dataStr, out DateTime tmp)) { Console.WriteLine("Data inválida."); Pause(); return; }
                dataFab = tmp;
            }

            Console.Write($"Fabricante ({e.Fabricante}): ");
            var fab = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(fab)) fab = e.Fabricante;

            var (ok, msg) = equipamentoService.Atualizar(e.Id, nome, preco, sn, dataFab, fab);
            Console.WriteLine(msg);
            Pause();
        }

        private void ExcluirEquipamento()
        {
            Console.Clear();
            Console.WriteLine("=== Excluir Equipamento ===\n");
            ListarEquipamentosInline();

            Console.Write("\nDigite o Id do equipamento a excluir: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Id inválido.");
                Pause();
                return;
            }

            // Antes de excluir, verificar se há chamados vinculados
            var chamados = chamadoService.Listar().Where(c => c.EquipamentoId == id).ToList();
            if (chamados.Any())
            {
                Console.WriteLine("Existem chamados vinculados a este equipamento. Exclua os chamados antes ou remova o vínculo.");
                Pause();
                return;
            }

            var okDel = equipamentoService.Remover(id);
            Console.WriteLine(okDel ? "Equipamento excluído." : "Equipamento não encontrado.");
            Pause();
        }

        private void ListarEquipamentosInline()
        {
            var list = equipamentoService.Listar().ToList();
            if (!list.Any()) Console.WriteLine("Nenhum equipamento registrado.");
            else
            {
                Console.WriteLine("Id | Nome");
                foreach (var e in list)
                    Console.WriteLine($"{e.Id} | {e.Nome}");
            }
        }
        #endregion

        #region Chamados
        private void MenuChamados()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Chamados ===\n");
                Console.WriteLine("1 - Abrir chamado");
                Console.WriteLine("2 - Listar chamados");
                Console.WriteLine("3 - Editar chamado");
                Console.WriteLine("4 - Excluir chamado");
                Console.WriteLine("0 - Voltar");
                Console.Write("\nOpção: ");
                var opc = Console.ReadLine()?.Trim();

                if (opc == "1") AbrirChamado();
                else if (opc == "2") ListarChamados();
                else if (opc == "3") EditarChamado();
                else if (opc == "4") ExcluirChamado();
                else if (opc == "0") break;
            }
        }

        private void AbrirChamado()
        {
            Console.Clear();
            Console.WriteLine("=== Abrir Chamado ===\n");
            ListarEquipamentosInline();
            Console.Write("\nId do equipamento: ");
            if (!int.TryParse(Console.ReadLine(), out int equipId))
            {
                Console.WriteLine("Id inválido.");
                Pause();
                return;
            }

            var equip = equipamentoService.ConsultarPorId(equipId);
            if (equip == null)
            {
                Console.WriteLine("Equipamento não encontrado.");
                Pause();
                return;
            }

            Console.Write("Título: ");
            var titulo = Console.ReadLine();
            Console.Write("Descrição: ");
            var desc = Console.ReadLine();

            Console.Write("Data de abertura (dd/MM/yyyy) - ENTER para hoje: ");
            var dataStr = Console.ReadLine();
            DateTime dataAb = DateTime.Now.Date;
            if (!string.IsNullOrWhiteSpace(dataStr))
            {
                if (!TryParseDate(dataStr, out DateTime tmp)) { Console.WriteLine("Data inválida."); Pause(); return; }
                dataAb = tmp;
            }

            var (ok, msg) = chamadoService.Criar(titulo ?? "", desc ?? "", equipId, dataAb);
            Console.WriteLine(msg);
            Pause();
        }

        private void ListarChamados()
        {
            Console.Clear();
            Console.WriteLine("=== Lista de Chamados ===\n");
            var list = chamadoService.Listar().ToList();
            if (!list.Any()) { Console.WriteLine("Nenhum chamado registrado."); Pause(); return; }

            Console.WriteLine("Id | Título | Equipamento | Data Abertura | Dias Abertos");
            Console.WriteLine(new string('-', 100));
            foreach (var c in list)
            {
                var equip = equipamentoService.ConsultarPorId(c.EquipamentoId);
                var nomeEquip = equip != null ? $"{equip.Nome} (Id:{equip.Id})" : $"(Equipamento removido) Id:{c.EquipamentoId}";
                Console.WriteLine($"{c.Id} | {c.Titulo} | {nomeEquip} | {c.DataAbertura:dd/MM/yyyy} | {c.DiasAbertos} dias");
            }

            Pause();
        }

        private void EditarChamado()
        {
            Console.Clear();
            Console.WriteLine("=== Editar Chamado ===\n");
            ListarChamadosInline();

            Console.Write("\nDigite o Id do chamado a editar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Id inválido.");
                Pause();
                return;
            }

            var c = chamadoService.ConsultarPorId(id);
            if (c == null) { Console.WriteLine("Chamado não encontrado."); Pause(); return; }

            Console.WriteLine("\nDeixe em branco para manter o valor atual.\n");

            Console.Write($"Título ({c.Titulo}): ");
            var titulo = Console.ReadLine(); if (string.IsNullOrWhiteSpace(titulo)) titulo = c.Titulo;

            Console.Write($"Descrição ({c.Descricao}): ");
            var desc = Console.ReadLine(); if (string.IsNullOrWhiteSpace(desc)) desc = c.Descricao;

            ListarEquipamentosInline();
            Console.Write($"Equipamento Id ({c.EquipamentoId}): ");
            var equipStr = Console.ReadLine();
            int equipId = c.EquipamentoId;
            if (!string.IsNullOrWhiteSpace(equipStr))
            {
                if (!int.TryParse(equipStr, out equipId)) { Console.WriteLine("Id inválido."); Pause(); return; }
            }

            Console.Write($"Data abertura ({c.DataAbertura:dd/MM/yyyy}): ");
            var dataStr = Console.ReadLine();
            DateTime dataAb = c.DataAbertura;
            if (!string.IsNullOrWhiteSpace(dataStr))
            {
                if (!TryParseDate(dataStr, out DateTime tmp)) { Console.WriteLine("Data inválida."); Pause(); return; }
                dataAb = tmp;
            }

            var (ok, msg) = chamadoService.Atualizar(c.Id, titulo, desc, equipId, dataAb);
            Console.WriteLine(msg);
            Pause();
        }

        private void ExcluirChamado()
        {
            Console.Clear();
            Console.WriteLine("=== Excluir Chamado ===\n");
            ListarChamadosInline();

            Console.Write("\nDigite o Id do chamado a excluir: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Id inválido.");
                Pause();
                return;
            }

            var okDel = chamadoService.Remover(id);
            Console.WriteLine(okDel ? "Chamado excluído." : "Chamado não encontrado.");
            Pause();
        }

        private void ListarChamadosInline()
        {
            var list = chamadoService.Listar().ToList();
            if (!list.Any()) Console.WriteLine("Nenhum chamado registrado.");
            else
            {
                Console.WriteLine("Id | Título | EquipamentoId | Data Abertura");
                foreach (var c in list)
                    Console.WriteLine($"{c.Id} | {c.Titulo} | {c.EquipamentoId} | {c.DataAbertura:dd/MM/yyyy}");
            }
        }
        #endregion

        #region Helpers
        private static bool TryParseDate(string? input, out DateTime dt)
        {
            dt = default;
            if (string.IsNullOrWhiteSpace(input)) return false;
            var formats = new[] { "dd/MM/yyyy", "yyyy-MM-dd", "d/M/yyyy" };
            return DateTime.TryParseExact(input.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
        }

        private void Pause()
        {
            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();
        }
        #endregion
    }
}
