using ProjectNoctis.Services.Models;
using System.Collections.Generic;

namespace ProjectNoctis.Services.Interfaces
{
    public interface IEternalForceService
    {
        List<EternalForce> BuildEternalForcesByCharacterAndSoulbreak(string character, string soulbreak);
    }
}
