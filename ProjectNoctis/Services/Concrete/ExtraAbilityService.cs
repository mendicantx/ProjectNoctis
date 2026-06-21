using ProjectNoctis.Domain.Repository.Interfaces;
using ProjectNoctis.Services.Interfaces;
using ProjectNoctis.Services.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ProjectNoctis.Services.Concrete
{
    public class ExtraAbilityService : IExtraAbilityService
    {
        private readonly IExtraAbilityRepository extraAbilityRepository;
        private readonly IStatusRepository statusRepository;

        public ExtraAbilityService(IExtraAbilityRepository extraAbilityRepository, IStatusRepository statusRepository)
        {
            this.extraAbilityRepository = extraAbilityRepository;
            this.statusRepository = statusRepository;
        }

        public List<ExtraAbility> BuildAbilityInfoBySoulbreakName(string soulbreakName)
        {
            var statusRegex = new Regex(Constants.Constants.statusRegex);
            var abilityMatch = extraAbilityRepository.GetExtraAbilityBySoulbreakName(soulbreakName);

            if (abilityMatch.Count == 0)
            {
                return new List<ExtraAbility>();
            }

            var abilityList = new List<ExtraAbility>();

            foreach (var abil in abilityMatch)
            {
                var ability = new ExtraAbility();

                ability.Info = abil;
                var statuses = statusRegex.Matches(abil.Effects).Select(x => x?.Groups[1]?.Value).ToList();
                ability.AbilityStatuses = statusRepository.GetStatusByNamesAndSource(ability.Info.Name, statuses, 0);

                abilityList.Add(ability);
            }

            return abilityList;
        }
    }
}
