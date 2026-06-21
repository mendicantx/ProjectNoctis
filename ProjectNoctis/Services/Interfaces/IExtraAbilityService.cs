using ProjectNoctis.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectNoctis.Services.Interfaces
{
    public interface IExtraAbilityService
    {
        List<ExtraAbility> BuildAbilityInfoBySoulbreakName(string soulbreakName);
    }
}
