using System.Data;
using ProjectNoctis.Domain.SheetDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectNoctis.Services.Models
{
    public class Soulbreak
    {
        public SheetSoulbreaks Info { get; set; }

        public IList<BraveCommand> BraveCommands { get; set; }
        public IList<BurstCommand> BurstCommands { get; set; }
        public IList<SynchroCommand> SynchroCommands { get; set; }
        public IList<ZenithAbility> ZenithAbilities { get; set; }
        public IList<ExtraAbility> ExtraAbilities { get; set; }
        public IList<CrystalForceAbility> CrystalForceAbilities { get; set; }
        public IList<EternalForce> EternalForces { get; set; }
        public Dictionary<string, List<SheetStatus>> SoulbreakStatuses { get; set; }
        public Dictionary<string, List<SheetOthers>> SoulbreakOthers { get; set; }

        public bool IsEternal() {
            return Info.Tier == "ESB";
        }

        public bool IsDualShift() {
            return Info.Name.ToUpper().Contains("(DUAL SHIFT)");
        }
    }
}
