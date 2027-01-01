using ProjectNoctis.Domain.SheetDatabase.Models;
using System.Collections.Generic;

namespace ProjectNoctis.Services.Models
{
    public class EternalForce
    {
        public SheetEternalForces Info { get; set; }

        public Dictionary<string, List<SheetStatus>> ForceStatuses { get; set; }

        public IList<EternalForceCommand> ReplacedCommands { get; set; }

        /// <summary>True when the sheet says the Eternal Boost can only be triggered once per battle.</summary>
        public bool BoostIsOncePerBattle { get; set; }
    }

    /// <summary>An ability that takes the place of the Attack or Defend command.</summary>
    public class EternalForceCommand
    {
        /// <summary>"Attack" or "Defend".</summary>
        public string Replaces { get; set; }

        public string Name { get; set; }

        public string Uses { get; set; }

        /// <summary>Null when the ability isn't in the Abilities tab.</summary>
        public SheetAbilities Ability { get; set; }

        public Dictionary<string, List<SheetStatus>> AbilityStatuses { get; set; }
    }
}
