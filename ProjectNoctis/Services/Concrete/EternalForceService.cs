using ProjectNoctis.Domain.Repository.Interfaces;
using ProjectNoctis.Domain.SheetDatabase.Models;
using ProjectNoctis.Services.Interfaces;
using ProjectNoctis.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectNoctis.Services.Concrete
{
    public class EternalForceService : IEternalForceService
    {
        private readonly IEternalForceRepository eternalForceRepository;
        private readonly IStatusRepository statusRepository;
        private readonly IAbilityRepository abilityRepository;

        public EternalForceService(IEternalForceRepository eternalForceRepository, IStatusRepository statusRepository, IAbilityRepository abilityRepository)
        {
            this.eternalForceRepository = eternalForceRepository;
            this.statusRepository = statusRepository;
            this.abilityRepository = abilityRepository;
        }

        public List<EternalForce> BuildEternalForcesByCharacterAndSoulbreak(string character, string soulbreak)
        {
            return eternalForceRepository.GetEternalForcesByCharacterAndSoulbreak(character, soulbreak)
                .Select(force => new EternalForce
                {
                    Info = force,
                    ForceStatuses = statusRepository.GetStatusesByEffectText(force.Name, force.Effects),
                    ReplacedCommands = BuildReplacedCommands(force),
                    BoostIsOncePerBattle = IsBoostOncePerBattle(force)
                })
                .ToList();
        }

        private List<EternalForceCommand> BuildReplacedCommands(SheetEternalForces force)
        {
            var commands = new List<EternalForceCommand>();

            AddReplacedCommand(commands, "Attack", force.ReplaceAttackName, force.ReplaceAttackId, force.ReplaceAttackUses);
            AddReplacedCommand(commands, "Defend", force.ReplaceDefendName, force.ReplaceDefendId, force.ReplaceDefendUses);

            return commands;
        }

        private void AddReplacedCommand(List<EternalForceCommand> commands, string replaces, string name, string id, string uses)
        {
            if (string.IsNullOrWhiteSpace(name) || name == "-")
            {
                return;
            }

            var ability = abilityRepository.GetAbilityById(id);

            commands.Add(new EternalForceCommand
            {
                Replaces = replaces,
                Name = name,
                Uses = uses,
                Ability = ability,
                AbilityStatuses = ability != null
                    ? statusRepository.GetStatusesByEffectText(ability.Name, ability.Effects)
                    : new Dictionary<string, List<SheetStatus>>()
            });
        }

        // The limit is only written in the effect of the force's own status, such as "Eternal Force: Alpha".
        private bool IsBoostOncePerBattle(SheetEternalForces force)
        {
            var statusName = $"Eternal Force: {force.Force}";

            return statusRepository.GetStatusByNamesAndSource(statusName, new List<string> { statusName }, 0)
                .SelectMany(x => x.Value)
                .Any(x => x.Name == statusName && x.Effects.Contains("once per battle", StringComparison.OrdinalIgnoreCase));
        }
    }
}
