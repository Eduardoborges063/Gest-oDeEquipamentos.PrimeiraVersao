using System.Text.Json;
using GestaoEquipamentos.Models;

namespace GestaoEquipamentos.Repositories
{
    public class RepositorioEquipamentos
    {
        private readonly List<Equipamento> itens = new();
        private int nextId = 1;
        private readonly string path;

        public RepositorioEquipamentos(string dataFolder = "data")
        {
            Directory.CreateDirectory(dataFolder);
            path = Path.Combine(dataFolder, "equipamentos.json");
            Load();
        }

        public IEnumerable<Equipamento> GetAll() => itens.OrderBy(i => i.Id);

        public Equipamento? GetById(int id) => itens.FirstOrDefault(i => i.Id == id);

        public Equipamento Add(Equipamento e)
        {
            e.Id = nextId++;
            itens.Add(e);
            Save();
            return e;
        }

        public bool Update(Equipamento atualizado)
        {
            var existente = GetById(atualizado.Id);
            if (existente == null) return false;

            existente.Nome = atualizado.Nome;
            existente.Preco = atualizado.Preco;
            existente.NumeroSerie = atualizado.NumeroSerie;
            existente.DataFabricacao = atualizado.DataFabricacao;
            existente.Fabricante = atualizado.Fabricante;

            Save();
            return true;
        }

        public bool Delete(int id)
        {
            var e = GetById(id);
            if (e == null) return false;
            itens.Remove(e);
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
                    var items = JsonSerializer.Deserialize<List<Equipamento>>(itemsEl.GetRawText());
                    if (items != null)
                    {
                        itens.Clear();
                        itens.AddRange(items);
                    }
                }
            }
            catch
            {
                // se falhar no load, inicia vazio
                nextId = itens.Any() ? itens.Max(i => i.Id) + 1 : 1;
            }
        }
    }
}
