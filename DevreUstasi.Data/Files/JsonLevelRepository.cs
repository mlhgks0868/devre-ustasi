using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DevreUstasi.Core.Interfaces;
using DevreUstasi.Core.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace DevreUstasi.Data.Files
{
    public class JsonLevelRepository : ILevelRepository
    {
        private readonly string _folder;

        // "Corner" gibi yazıları TileType enum'una çevirir
        private static readonly JsonSerializerSettings Settings =
            new JsonSerializerSettings { Converters = { new StringEnumConverter() } };

        public JsonLevelRepository(string folder) { _folder = folder; }

        public LevelDefinition Load(int id)
        {
            string path = Path.Combine(_folder, "level" + id + ".json");
            if (!File.Exists(path))
                throw new FileNotFoundException("Seviye dosyası bulunamadı.", path);
            return Parse(path);
        }

        public IList<LevelDefinition> LoadAll() =>
            Directory.Exists(_folder)
                ? Directory.GetFiles(_folder, "level*.json").Select(Parse).OrderBy(l => l.Id).ToList()
                : new List<LevelDefinition>();

        private static LevelDefinition Parse(string path) =>
            JsonConvert.DeserializeObject<LevelDefinition>(File.ReadAllText(path, Encoding.UTF8), Settings);
    }
}