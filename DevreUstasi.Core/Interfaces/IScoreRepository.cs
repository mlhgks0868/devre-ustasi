using System.Collections.Generic;
using DevreUstasi.Core.Models;

namespace DevreUstasi.Core.Interfaces
{
    public interface IScoreRepository
    {
        void Save(int userId, GameResult result);
        IList<GameResult> GetByUser(int userId);
    }
}