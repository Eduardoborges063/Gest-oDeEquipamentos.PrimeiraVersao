using System.Text.Json;
using GestaoEquipamentos.Models;

namespace GestaoEquipamentos.Repositories
{
    public class RepositorioChamados
    {
        private readonly List<Chamado> itens = new();
        private int nextId = 1;
        private readonly string path;

        public RepositorioChamados(string dataFolder = "data")
        {
            Directory.CreateDirectory(dataFolder);
            path = Path.Combine(dataFolder, "chamados.json");
            Load();
        }

        public IEnumerable<Chamado> GetAll() => itens.OrderBy(i => i.Id);

        public Chamado? GetById(int id) => itens.FirstOrDefault(i => i.Id == id);

        public Chamado Add(Chamado c)
        {
            c.Id = nextId++;
            itens.Add(c);
            Save();
            return c;
        }

        public bool Update(Chamado atualizado)
        {
            var existente = GetById(atualizado.Id);
            if (existente == null) return false;

            existente.Titulo = atualizado.Titulo;
            existente.Descricao = atualizado.Descricao;
            existente.EquipamentoId = atualizado.EquipamentoId;
            existente.DataAbertura = atualizado.DataAbertura;

            Save();
            return true;
        }

        public bool Delete(int id)
        {
            var c = GetById(id);
            if (c == null) return false;
            itens.Remove(c);
            Save();
            return true;
        }

        private void Save()
        {
            var wrapper = new
            {
                NextId = nextId,
                Items = itens
            };

            var json = JsonSerializer.Serialize(wrapper, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        private void Load()
        {
            if (!File.Exists(path)) return;

            try
            {
                var json = File.ReadAllText(path);
                var doc = JsonSerializer.Deserialize<JsonElement>(json);
                if (doc.TryGetProperty("NextId", out var nid) && nid.TryGetInt32(out int n))
                    nextId = n;
                if (doc.TryGetProperty("Items", out var itemsEl))
                {
                    var items = JsonSerializer.Deserialize<List<Chamado>>(itemsEl.GetRawText());
                    if (items != null)
                    {
                        itens.Clear();
                        itens.AddRange(items);
                    }
                }
            }
            catch
            {
                nextId = itens.Any() ? itens.Max(i => i.Id) + 1 : 1;
            }
        }
    }
}
