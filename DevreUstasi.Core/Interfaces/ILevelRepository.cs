using System.Collections.Generic;
using DevreUstasi.Core.Models;

namespace DevreUstasi.Core.Interfaces
{
    // Seviyeler nereden gelirse gelsin (dosya, internet, editör) oyun aynı şekilde kullanır
    public interface ILevelRepository
    {
        LevelDefinition Load(int id);
        IList<LevelDefinition> LoadAll();
    }
}