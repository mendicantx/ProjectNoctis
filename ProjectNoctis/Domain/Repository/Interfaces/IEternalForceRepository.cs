using ProjectNoctis.Domain.SheetDatabase.Models;
using System.Collections.Generic;

namespace ProjectNoctis.Domain.Repository.Interfaces
{
    public interface IEternalForceRepository
    {
        List<SheetEternalForces> GetEternalForcesByCharacterAndSoulbreak(string character, string soulbreak);
    }
}
