using Discord;
using Google.Apis.Util;
using Microsoft.Extensions.DependencyInjection;
using ProjectNoctis.Domain.Models;
using ProjectNoctis.Domain.SheetDatabase.Models;
using ProjectNoctis.Factories.Interfaces;
using ProjectNoctis.Services.Interfaces;
using ProjectNoctis.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace ProjectNoctis.Factories.Concrete
{
public class EmbedBuilderFactory : IEmbedBuilderFactory
    {

        private readonly ICharacterService characterService;
        private readonly IAbilityService abilityService;
        private readonly IHeroAbilityService heroAbilityService;
        private readonly ISoulbreakService soulbreakService;
        private readonly IDiveService diveService;
        private readonly IMagiciteService magiciteService;
        private readonly IStatusService statusService;
        private readonly IMateriaService materiaService;
        private readonly Settings settings;

        public EmbedBuilderFactory
            (
                ICharacterService characterService, 
                IAbilityService abilityService,
                IHeroAbilityService heroAbilityService,
                ISoulbreakService soulbreakService,
                IDiveService diveService,
                IMagiciteService magiciteService,
                IStatusService statusService,
                IMateriaService materiaService,
                Settings settings
            )
        {
            this.characterService = characterService;
            this.abilityService = abilityService;
            this.heroAbilityService = heroAbilityService;
            this.soulbreakService = soulbreakService;
            this.diveService = diveService;
            this.magiciteService = magiciteService;
            this.statusService = statusService;
            this.materiaService = materiaService;
            this.settings = settings;
        }
        
        public List<Embed> BuildsEmbedsForUniqueEquipment(string name)
        {
            var uniqueEquipment = characterService.BuildUniqueEquipmentForCharacterByName(name);

            var embeds = new List<Embed>();

            var setEmbed = new EmbedBuilder();

            if (uniqueEquipment == null)
            {
                setEmbed.Title = "No Matches Found";
                return new List<Embed> { setEmbed.Build() };
            }

            if (uniqueEquipment.UniqueEquipmentSets.Info != null) {
                setEmbed.Title = $"{uniqueEquipment.UniqueEquipmentSets.Info.Character}'s Unique Equipment Sets";

                setEmbed.Fields.Add(new EmbedFieldBuilder()
                { Name = "Two Set Bonus", Value = uniqueEquipment.UniqueEquipmentSets.Info.TwoSetBonus, IsInline = true });

                setEmbed.Fields.Add(new EmbedFieldBuilder()
                { Name = "Three Set Bonus", Value = uniqueEquipment.UniqueEquipmentSets.Info.ThreeSetBonus, IsInline = true });

                var statusFields = BuildStatusEmbedFields(uniqueEquipment.UniqueEquipmentSets.Statuses);

                setEmbed.Fields.AddRange(statusFields);

            } else {
                setEmbed.Title = "Set Bonuses not found in DB.";
            }


            setEmbed.ThumbnailUrl = uniqueEquipment.CharacterUrl;

            embeds.Add(setEmbed.Build());

            foreach(var equip in uniqueEquipment.UniqueEquipments)
            {
                embeds.Add(BuildUniqueEquipmentEmbed(equip));
            }

            return embeds;

        }

        public Embed BuildUniqueEquipmentEmbed(UniqueEquip uniqueEquipment)
        {
            var embed = new EmbedBuilder();

            embed.Title = uniqueEquipment.Info.Name;

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Season Group", Value = $"{uniqueEquipment.Info.Season} {uniqueEquipment.Info.Group}", IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Level", Value = uniqueEquipment.Info.Level, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Atk", Value = uniqueEquipment.Info.Atk, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Mag", Value = uniqueEquipment.Info.Mag, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Acc", Value = uniqueEquipment.Info.Acc, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Def", Value = uniqueEquipment.Info.Def, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Eva", Value = uniqueEquipment.Info.Eva, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Mnd ", Value = uniqueEquipment.Info.Mnd, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Res", Value = uniqueEquipment.Info.Res, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Fixed Passives", Value = uniqueEquipment.Info.FixedPassives, IsInline = false });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Random Passives", Value = uniqueEquipment.Info.RandomPassives, IsInline = false });

            var statusFields = BuildStatusEmbedFields(uniqueEquipment.Statuses);

            embed.Fields.AddRange(statusFields);

            embed.ThumbnailUrl = uniqueEquipment.Info.EquipmentImage;

            return embed.Build();
        }

        public Embed BuildEmbedForBasicCharacterInfo(string name)
        {

            var character = characterService.BuildBasicCharacterInfoByName(name);

            var abilities = character.Info.Skills.OrderByDescending(x => x.Value, StringComparer.Ordinal).GroupBy(x => x.Value);

            var abilityList = abilities.Select(x => new KeyValuePair<string, string>(x.Key, $"{string.Join(",  ", x.Select(y => y.Key))}"));

            var diveAbilities = character.DiveAbilities;

            var nightMareDives = new List<string>();

            foreach (var abil in Constants.Constants.nightmareEnhancedSkills)
            {
                if (diveAbilities.Contains($"{abil} 5★"))
                {
                    nightMareDives.Add($"{abil} 6★");
                }
            }

            var embed = new EmbedBuilder();

            embed.Title = $"{character.Info.Name}'s Usable Abilities/Equipment";


            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Base Hp", Value = character.Info.BaseHp, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Base Atk", Value = character.Info.BaseAtk, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Base Mag", Value = character.Info.BaseMag, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Base Acc", Value = character.Info.BaseAcc, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Base Def", Value = character.Info.BaseDef, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Base Spd", Value = character.Info.BaseSpd, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Base Eva", Value = character.Info.BaseEva, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Base Mnd ", Value = character.Info.BaseMnd, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Base Res", Value = character.Info.BaseRes, IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Weapons", Value = string.Join(",  ", character.Info.Equipment.Where(x => Constants.Constants.weaponList.Contains(x))), IsInline = true });

            embed.Fields.Add(new EmbedFieldBuilder()
            { Name = "Armor", Value = string.Join(",  ", character.Info.Equipment.Where(x => Constants.Constants.armorList.Contains(x))), IsInline = true });

            embed.AddField(new EmbedFieldBuilder() { Name = "\u200B", Value = "\u200B", IsInline = true });

            foreach (var abilityLevel in abilityList)
            {
                embed.Fields.Add(new EmbedFieldBuilder()
                { Name = $"{FormatSkillLevel(abilityLevel.Key)} Ability Access", Value = abilityLevel.Value, IsInline = true });
            }

            if (diveAbilities.Count() != 0)
            {
                embed.Fields.Add(new EmbedFieldBuilder()
                { Name = "Abilities Gained From Dive", Value = string.Join(",  ", diveAbilities) });
            }

            if (nightMareDives.Count() != 0)
            {
                embed.Fields.Add(new EmbedFieldBuilder()
                { Name = "Abilities Gained From Nightmare + Dive", Value = string.Join(",  ", nightMareDives) });
            }

            embed.ThumbnailUrl = character.Info.CharacterImage;

            return embed.Build();

        }

        // "3" -> "3★", "3 (4)" -> "3★ (4★ with Record Dive)", "(4)" -> "(4★ with Record Dive)"
        private static string FormatSkillLevel(string level)
        {
            var parts = level.Split('(', ')');
            var baseLevel = parts[0].Trim();
            var labels = new List<string>();

            if (baseLevel != "")
            {
                labels.Add($"{baseLevel}★");
            }

            if (parts.Length > 1)
            {
                labels.Add($"({parts[1].Trim()}★ with Record Dive)");
            }

            return string.Join(" ", labels);
        }

        public Embed BuildEmbedForAbilityBySchoolInformation(string school, string rank, string element)
        {
            var embed = new EmbedBuilder();

            var abilities = abilityService.BuildAbilityBySchoolInfo(school, rank, element);

            if (abilities.Count() == 0)
            {
                embed.Title = "No Matches Found";
                return embed.Build();
            }

            element = element != null ? abilities.Select(x => x.Info.Element).FirstOrDefault() : null;

            if (element == "-")
            {
                element = "Non-Elemental";
            }

            embed.Title = $"{abilities.Select(x => x.Info.School).FirstOrDefault()} {rank}{" " + element + " "}Ability List";
            var abilityGroups = abilities.GroupBy(x => x.Info.Element);

            var abilityList = abilityGroups.Select(x => new KeyValuePair<string, string>(x.Key, $"{string.Join(",  ", x.Select(y => y.Info.Name.Contains("Only") ? y.Info.Name : $"**{y.Info.Name}**"))}"));
            var abilityDict = new Dictionary<string, string>();

            foreach (var abil in abilityList)
            {
                abilityDict.Add(abil.Key, abil.Value);
            }

            var abilDictCopy = new Dictionary<string, string>(abilityDict);

            foreach (var abilElement in abilDictCopy)
            {
                if (abilElement.Key.Contains(","))
                {
                    var eleList = abilElement.Key.Split(',').Select(x => x.Trim()).ToList();

                    foreach (var ele in eleList)
                    {
                        if (abilityDict.ContainsKey(ele))
                        {
                            abilityDict[ele] += $", {abilElement.Value}";
                        }
                        else
                        {
                            if (ele == "NE")
                            {
                                if (abilityDict.ContainsKey("-"))
                                {
                                    abilityDict["-"] += $", {abilElement.Value}";
                                }
                                else
                                {
                                    abilityDict.Add("-", abilElement.Value);
                                }
                            }
                            else
                            {
                                abilityDict.Add(ele, abilElement.Value);
                            }
                        }
                    }
                }
            }

            abilityDict.Keys.Where(x => x.Contains(',')).ToList().ForEach(x => abilityDict.Remove(x));

            foreach (var ability in abilityDict)
            {
                embed.AddField(new EmbedFieldBuilder()
                {
                    Name = ability.Key != "-" && ability.Key != string.Empty ? ability.Key : "Non-Elemental",
                    Value = ability.Value
                });
            }

            return embed.Build();
        }

        public List<Embed> BuildEmbedForAbilityInformation(string name)
        {
            var abilities = new List<Ability>() { abilityService.BuildAbilityInfo(name) };
            var embeds = new List<Embed>();

            if (abilities == null)
            {
                var embed = new EmbedBuilder();
                embed.Title = "No Matches Found";
                embeds.Add(embed.Build());
                return embeds;
            }

            foreach (var ability in abilities)
            {
                var embed = new EmbedBuilder();

                if (ability == null)
                {
                    embed.Title = "No Matches Found";
                    embeds.Add(embed.Build());
                    return embeds;
                }

                embed.Title = ability.Info.Name;
                embed.ThumbnailUrl = ability.Info.AbilityImage;

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effect",
                    Value = ability.Info.Effects != string.Empty ? ability.Info.Effects : "-"
                });

                var statusFields = BuildStatusEmbedFields(ability.AbilityStatuses);

                embed.Fields.AddRange(statusFields);

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Type",
                    Value = ability.Info.Type != string.Empty ? ability.Info.Type : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Target",
                    Value = ability.Info.Target != string.Empty ? ability.Info.Target : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Multiplier",
                    Value = ability.Info.Multiplier != string.Empty ? ability.Info.Multiplier : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Cast Time",
                    Value = ability.Info.Time != string.Empty ? ability.Info.Time : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Charge",
                    Value = ability.Info.SB != string.Empty ? ability.Info.SB : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "School",
                    Value = ability.Info.School != string.Empty ? ability.Info.School : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Element",
                    Value = ability.Info.Element != string.Empty ? ability.Info.Element : "-",
                    IsInline = true
                });

                var orbs = new List<string>();

                foreach (var orb in ability.Info.OrbsRequired.Keys)
                {
                    var orbReq = $"**{ability.Info.OrbsRequired[orb]}: **";
                    var total = 0;

                    for (int i = 1; i <= 5; i++)
                    {
                        if (ability.Info.OrbCosts.ContainsKey($"{orb}-R{i}"))
                        {
                            var orbCost = ability.Info.OrbCosts[$"{orb}-R{i}"];

                            if (orbCost == "-")
                            {
                                continue;
                            }

                            total += Int32.Parse(orbCost);
                            orbReq += $"| {orbCost} ";
                        }
                        else
                        {
                            break;
                        }
                    }

                    orbReq += $"| ({total})";

                    orbs.Add(orbReq);
                }

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Orbs Required",
                    Value = string.Join("\n", orbs),
                    IsInline = false
                });

                embeds.Add(embed.Build());
            }

            return embeds;
        }

        public List<Embed> BuildEmbedForHeroAbilityAbilityInformation(string name)
        {
            var abilities = heroAbilityService.BuildHeroAbilityInfo(name);
            var embeds = new List<Embed>();

            if (abilities == null)
            {
                var embed = new EmbedBuilder();
                embed.Title = "No Matches Found";
                embeds.Add(embed.Build());
                return embeds;
            }

            foreach (var ability in abilities)
            {
                var embed = new EmbedBuilder();

                if (ability == null)
                {
                    embed.Title = "No Matches Found";
                    embeds.Add(embed.Build());
                    return embeds;
                }

                embed.Title = ability.Info.Name + " (" + ability.Info.Character + " Only)";
                embed.ThumbnailUrl = ability.Info.AbilityImage;

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effect",
                    Value = ability.Info.Effects != string.Empty ? ability.Info.Effects : "-"
                });

                var statusFields = BuildStatusEmbedFields(ability.AbilityStatuses);

                embed.Fields.AddRange(statusFields);

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Type",
                    Value = ability.Info.Type != string.Empty ? ability.Info.Type : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Target",
                    Value = ability.Info.Target != string.Empty ? ability.Info.Target : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Multiplier",
                    Value = ability.Info.Multiplier != string.Empty ? ability.Info.Multiplier : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Cast Time",
                    Value = ability.Info.Time != string.Empty ? ability.Info.Time : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Charge",
                    Value = ability.Info.SB != string.Empty ? ability.Info.SB : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "School",
                    Value = ability.Info.School != string.Empty ? ability.Info.School : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Element",
                    Value = ability.Info.Element != string.Empty ? ability.Info.Element : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Version",
                    Value = ability.Info.HAVersion,
                    IsInline = true
                });

                var orbs = new List<string>();

                foreach (var orb in ability.Info.OrbsRequired.Keys)
                {
                    var orbReq = $"**{ability.Info.OrbsRequired[orb]}: **";
                    var total = 0;

                    for (int i = 1; i <= 5; i++)
                    {
                        if (ability.Info.OrbCosts.ContainsKey($"{orb}-R{i}"))
                        {
                            var orbCost = ability.Info.OrbCosts[$"{orb}-R{i}"];

                            if (orbCost == "-")
                            {
                                continue;
                            }

                            total += Int32.Parse(orbCost);
                            orbReq += $"| {orbCost} ";
                        }
                        else
                        {
                            break;
                        }
                    }

                    orbReq += $"| ({total})";

                    orbs.Add(orbReq);
                }

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Orbs Required",
                    Value = string.Join("\n", orbs),
                    IsInline = false
                });

                embeds.Add(embed.Build());
            }

            return embeds;
        }

        public List<Embed> BuildEmbedForHeroAbilityBySchoolInformation(string school) {
            var heroAbilities = abilityService.BuildAbilityBySchoolInfo(school, "HA");
            heroAbilities = heroAbilities.Where(x => x.IsHeroAbility()).ToList();


            var pageAmount = Math.Ceiling(heroAbilities.Count() / 20.0);

            var embedGroup = new List<Embed>();

            if (heroAbilities.Count() == 0)
            {
                var errorEmbed = new EmbedBuilder();
                errorEmbed.Title = "No Matches Found For School: " + school;

                embedGroup.Add(errorEmbed.Build());

                return embedGroup;
            }

            for (int i = 0; i < pageAmount; i++)
            {
                var heroAbilityPage = GetPage(heroAbilities, i, 20);
                var embed = new EmbedBuilder();
                embed.Title = $"{school}'s Hero Abilities (Page {i + 1} of {pageAmount}) ({heroAbilities.Count} Total)";
                
                foreach (var heroAbility in heroAbilityPage)
                {
                    embed.Fields.Add(new EmbedFieldBuilder()
                    {
                        Name = $"{heroAbility.Info.Name}",
                        Value = $"{heroAbility.Info.Effects} - {heroAbility.Info.Type} - {heroAbility.Info.Formula} - {heroAbility.Info.Multiplier} - {heroAbility.Info.Target} - {heroAbility.Info.Time} - {heroAbility.Info.SB}"
                    });
                }

                embedGroup.Add(embed.Build());
            }

            return embedGroup;
        }

        public List<List<Embed>> BuildSoulbreakEmbeds(string tier, string charName, int? index)
        {

            var soulbreaks = soulbreakService.BuildSoulbreakInfoFromCharNameAndTier(tier, charName, index);
            if(tier == "CSB")
            {
                soulbreaks.AddRange(soulbreakService.BuildSoulbreakInfoFromCharNameAndTier("CSB+", charName, index));
            }
            var embeds = new List<List<Embed>>();

            if (soulbreaks.Count() == 0)
            {
                var embedGroupTemp = new List<Embed>();
                var tempEmbed = new EmbedBuilder();
                tempEmbed.Title = "No Matches Found";

                embedGroupTemp.Add(tempEmbed.Build());
                embeds.Add(embedGroupTemp);
            }

            foreach (var soulbreak in soulbreaks)
            {
                var embedGroup = new List<Embed>();
                var embed = new EmbedBuilder();

                embed.Title = $"{soulbreak.Info.Character}: {soulbreak.Info.Name}  {{{soulbreak.Info.Relic}}}";
                embed.ThumbnailUrl = soulbreak.Info.SoulbreakImage;

                if (soulbreak.IsEternal())
                {
                    // The Eternal Force is active from the start of battle, so it comes before the boost it lets you trigger.
                    embedGroup.AddRange(BuildEternalForceEmbeds(soulbreak));

                    if (!HasSheetValue(soulbreak.Info.Effects))
                    {
                        embed.Description = soulbreak.EternalForces.Count() == 0
                            ? "Details not entered in the sheet yet."
                            : "**Eternal Boost (when triggered):** details not entered in the sheet yet.";
                        embedGroup.Add(embed.Build());
                        embeds.Add(embedGroup);
                        continue;
                    }

                    embed.Description = "**Eternal Boost: when triggered in battle**";
                }

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effects",
                    Value = soulbreak.Info.Effects != string.Empty ? soulbreak.Info.Effects : "-"
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Element",
                    Value = soulbreak.Info.Element != string.Empty ? soulbreak.Info.Element : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Type",
                    Value = soulbreak.Info.Type != string.Empty ? soulbreak.Info.Type : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Target",
                    Value = soulbreak.Info.Target != string.Empty ? soulbreak.Info.Target : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Multiplier",
                    Value = soulbreak.Info.Multiplier != string.Empty ? soulbreak.Info.Multiplier : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Cast Time",
                    Value = soulbreak.Info.Time != string.Empty ? soulbreak.Info.Time : "-",
                    IsInline = true
                });

                if (soulbreak.Info.Anima != null)
                {
                    var animaValue = $"Yes (Wave: {soulbreak.Info.Anima})";

                    if(soulbreak.Info.Anima == settings.JpAnimaWave)
                    {
                        animaValue = $"JP Only (Wave: {soulbreak.Info.Anima})";
                    }

                    if(soulbreak.Info.Anima == "")
                    {
                        animaValue = "No";
                    }

                    embed.Fields.Add(new EmbedFieldBuilder()
                    {
                        Name = "Anima Available",
                        Value = animaValue,
                        IsInline = true
                    });
                }

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Type",
                    Value = soulbreak.Info.Tier != string.Empty ? soulbreak.Info.Tier : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Ver",
                    Value = soulbreak.Info.SoulbreakVersion != string.Empty ? soulbreak.Info.SoulbreakVersion : "-",
                    IsInline = true
                });

                if (soulbreak.IsEternal())
                {
                    if (HasSheetValue(soulbreak.Info.HoningEffects))
                    {
                        embed.AddField("Honing Effects", soulbreak.Info.HoningEffects, true);
                    }

                    if (soulbreak.EternalForces.Any(x => x.BoostIsOncePerBattle))
                    {
                        embed.AddField("Use Limit", "Once per battle", true);
                    }
                }

                embed.Fields.AddRange(BuildStatusEmbedFields(soulbreak.SoulbreakStatuses, soulbreak.SoulbreakOthers, soulbreak.IsEternal()));

                if (soulbreak.BraveCommands.Count() != 0 && tier != "brave")
                {
                    var character = GetCharacterNameForCommands(soulbreak.Info.Character);

                    embed.AddField(new EmbedFieldBuilder()
                    {
                        Name = "Commands",
                        Value = $"**Please use ?brave to see commands and use index if there are multiple braves for that character (e.g: ?brave {character} 1)**",
                        IsInline = false
                    });
                }

                if (soulbreak.BurstCommands.Count() != 0 && (index == null || index < 0 || index >= soulbreaks.Count()) && soulbreaks.Count() > 1)
                {
                    var character = GetCharacterNameForCommands(soulbreak.Info.Character);
                    embed.AddField(new EmbedFieldBuilder()
                    {
                        Name = "Commands",
                        Value = $"**Please use ?bsb {character} {soulbreaks.IndexOf(soulbreak) + 1} to see commands for this particular bsb**",
                        IsInline = false
                    });
                }

                if (soulbreak.BraveCommands.Count() != 0 && (index == null || index < 0 || index >= soulbreaks.Count()) && soulbreaks.Count() > 1 && tier == "brave")
                {
                    var character = GetCharacterNameForCommands(soulbreak.Info.Character);
                    embed.AddField(new EmbedFieldBuilder()
                    {
                        Name = "Commands",
                        Value = $"**Please use ?brave {character} {soulbreaks.IndexOf(soulbreak) + 1} to see commands for this particular brave**",
                        IsInline = false
                    });
                }

                embedGroup.AddRange(BuildWithOverflow(embed));

                if (soulbreak.SynchroCommands.Count() != 0 && (index == null || index < 0 || index >= soulbreaks.Count()) && soulbreaks.Count() > 1)
                {
                    var character = GetCharacterNameForCommands(soulbreak.Info.Character);
                    var commandMessage = new EmbedBuilder();
                    commandMessage.AddField(new EmbedFieldBuilder()
                    {
                        Name = "Commands",
                        Value = $"**Please use ?sync {character} {soulbreaks.IndexOf(soulbreak) + 1} to see commands for this particular sync**",
                        IsInline = false
                    });
                    embedGroup.Add(commandMessage.Build());
                }


                if (soulbreak.BraveCommands.Count() != 0 && tier == "brave" && (soulbreaks.Count() == 1 || (index == null && index > -1 && index < soulbreaks.Count())))
                {
                    embedGroup.AddRange(BuildBraveCommandEmbeds(soulbreak.BraveCommands));
                }

                if (soulbreak.BurstCommands.Count() != 0 && (soulbreaks.Count() == 1 || (index == null && index > -1 && index < soulbreaks.Count())))
                {
                    embedGroup.AddRange(BuildBurstCommandEmbeds(soulbreak.BurstCommands));
                }

                if (soulbreak.SynchroCommands.Count() != 0 && (soulbreaks.Count() == 1 || (index == null && index > -1 && index < soulbreaks.Count())))
                {
                    embedGroup.AddRange(BuildSynchroCommandEmbeds(soulbreak.SynchroCommands));
                }

                if (soulbreak.ZenithAbilities.Count() != 0) {
                    embedGroup.AddRange(BuildZenithAbilityEmbeds(soulbreak.ZenithAbilities));
                }

                if (soulbreak.ExtraAbilities.Count() != 0) {
                    embedGroup.AddRange(BuildExtraAbilityEmbeds(soulbreak.ExtraAbilities));
                }

                if (soulbreak.CrystalForceAbilities.Count() != 0) {
                    embedGroup.AddRange(BuildCrystalForceAbilityEmbeds(soulbreak.CrystalForceAbilities));
                }

                if (soulbreak.IsDualShift()) {
                    embedGroup.AddRange(BuildDualAwakeningModePrioritiesEmbeds(soulbreak));
                }

                embeds.Add(embedGroup);
            }

            return embeds;
        }

        /// <summary>
        /// Builds the cards for what an Eternal soul break gives from the start of battle: its lasting
        /// effects and the abilities that take the place of Attack and Defend.
        /// </summary>
        private List<Embed> BuildEternalForceEmbeds(Soulbreak soulbreak)
        {
            var embeds = new List<Embed>();

            foreach (var force in soulbreak.EternalForces)
            {
                var embed = new EmbedBuilder
                {
                    Title = $"{soulbreak.Info.Character}: {soulbreak.Info.Name}  {{{soulbreak.Info.Relic}}}",
                    ThumbnailUrl = soulbreak.Info.SoulbreakImage,
                    Description = "**Eternal Force: active from the start of battle**"
                };

                embed.AddField("Effects", ValueOrDash(force.Info.Effects));
                embed.AddField("Force", ValueOrDash(force.Info.Force), true);
                embed.AddField("EF Ver", ValueOrDash(force.Info.ForceVersion), true);
                embed.AddField("Target", ValueOrDash(force.Info.Target), true);

                embed.Fields.AddRange(BuildStatusEmbedFields(force.ForceStatuses, null, true));

                foreach (var command in force.ReplacedCommands)
                {
                    embed.Fields.AddRange(BuildReplacedCommandFields(command));
                }

                embeds.AddRange(BuildWithOverflow(embed));
            }

            return embeds;
        }

        private List<EmbedFieldBuilder> BuildReplacedCommandFields(EternalForceCommand command)
        {
            var name = $":crossed_swords: Replaces {command.Replaces}: {command.Name}";

            if (HasSheetValue(command.Uses))
            {
                name += $" (Uses: {command.Uses})";
            }

            var ability = command.Ability;

            if (ability == null)
            {
                return BuildChunkedFields(name, $"{name} (cont.)", new List<string> { "Not in DB." });
            }

            var lines = new List<string> { ValueOrDash(ability.Effects) };
            var details = BuildDetails(
                true,
                ("Element", ability.Element),
                ("Type", ability.Type),
                ("Target", ability.Target),
                ("Multiplier", ability.Multiplier),
                ("Cast Time", ability.Time),
                ("SB Charge", ability.SB),
                ("School", ability.School));

            if (details.Length > 0)
            {
                lines.Add(details);
            }

            var fields = BuildChunkedFields(name, $"{name} (cont.)", lines);
            fields.AddRange(BuildStatusEmbedFields(command.AbilityStatuses));

            return fields;
        }

        // The sheet uses "-" for none and "?" for unknown.
        private static bool HasSheetValue(string value)
        {
            return !string.IsNullOrWhiteSpace(value) && value != "-" && value != "?";
        }

        private static string ValueOrDash(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : value;
        }

        public IList<Embed> BuildZenithAbilityEmbeds(IList<ZenithAbility> zenithAbilities)
        {
            var embeds = new List<Embed>();

            if (zenithAbilities == null)
            {
                var embed = new EmbedBuilder();
                embed.Title = "No Zenith Abilities Found";
                embeds.Add(embed.Build());
                return embeds;
            }

            foreach (var ability in zenithAbilities)
            {
                var embed = new EmbedBuilder();

                if (ability == null)
                {
                    embed.Title = "No Ability Found";
                    embeds.Add(embed.Build());
                    return embeds;
                }

                embed.Title = ability.Info.Name;
                embed.ThumbnailUrl = ability.Info.AbilityImage;

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Ability Source",
                    Value = ability.Info.Source != string.Empty ? ability.Info.Source : "-"
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effect",
                    Value = ability.Info.Effects != string.Empty ? ability.Info.Effects : "-"
                });

                var statusFields = BuildStatusEmbedFields(ability.AbilityStatuses);

                embed.Fields.AddRange(statusFields);

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Type",
                    Value = ability.Info.Type != string.Empty ? ability.Info.Type : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Target",
                    Value = ability.Info.Target != string.Empty ? ability.Info.Target : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Multiplier",
                    Value = ability.Info.Multiplier != string.Empty ? ability.Info.Multiplier : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Cast Time",
                    Value = ability.Info.Time != string.Empty ? ability.Info.Time : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Charge",
                    Value = ability.Info.SB != string.Empty ? ability.Info.SB : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "School",
                    Value = ability.Info.School != string.Empty ? ability.Info.School : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Element",
                    Value = ability.Info.Element != string.Empty ? ability.Info.Element : "-",
                    IsInline = true
                });


                embeds.Add(embed.Build());
            }

            return embeds;
        }
        public IList<Embed> BuildExtraAbilityEmbeds(IList<ExtraAbility> extraAbilities)
        {
            var embeds = new List<Embed>();

            if (extraAbilities == null)
            {
                var embed = new EmbedBuilder();
                embed.Title = "No Extra Abilities Found";
                embeds.Add(embed.Build());
                return embeds;
            }

            foreach (var ability in extraAbilities)
            {
                var embed = new EmbedBuilder();

                if (ability == null)
                {
                    embed.Title = "No Ability Found";
                    embeds.Add(embed.Build());
                    return embeds;
                }

                embed.Title = ability.Info.Name;
                embed.ThumbnailUrl = ability.Info.AbilityImage;

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Ability Source",
                    Value = ability.Info.Source != string.Empty ? ability.Info.Source : "-"
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effect",
                    Value = ability.Info.Effects != string.Empty ? ability.Info.Effects : "-"
                });

                var statusFields = BuildStatusEmbedFields(ability.AbilityStatuses);
                embed.Fields.AddRange(statusFields);

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Type",
                    Value = ability.Info.Type != string.Empty ? ability.Info.Type : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Target",
                    Value = ability.Info.Target != string.Empty ? ability.Info.Target : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Multiplier",
                    Value = ability.Info.Multiplier != string.Empty ? ability.Info.Multiplier : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Cast Time",
                    Value = ability.Info.Time != string.Empty ? ability.Info.Time : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Counter",
                    Value = ability.Info.Counter != string.Empty ? ability.Info.Counter : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Charge",
                    Value = ability.Info.SB != string.Empty ? ability.Info.SB : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "School",
                    Value = ability.Info.School != string.Empty ? ability.Info.School : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Element",
                    Value = ability.Info.Element != string.Empty ? ability.Info.Element : "-",
                    IsInline = true
                });

                embeds.Add(embed.Build());
            }

            return embeds;
        }

        public IList<Embed> BuildCrystalForceAbilityEmbeds(IList<CrystalForceAbility> crystalForceAbilities)
        {
            var embeds = new List<Embed>();

            if (crystalForceAbilities == null)
            {
                var embed = new EmbedBuilder();
                embed.Title = "No Crystal Force Abilities Found";
                embeds.Add(embed.Build());
                return embeds;
            }

            foreach (var ability in crystalForceAbilities)
            {
                var embed = new EmbedBuilder();

                if (ability == null)
                {
                    embed.Title = "No Ability Found";
                    embeds.Add(embed.Build());
                    return embeds;
                }

                embed.Title = ability.Info.Name;
                embed.ThumbnailUrl = ability.Info.AbilityImage;

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Ability Source",
                    Value = ability.Info.Source != string.Empty ? ability.Info.Source : "-"
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effect",
                    Value = ability.Info.Effects != string.Empty ? ability.Info.Effects : "-"
                });

                var statusFields = BuildStatusEmbedFields(ability.AbilityStatuses);

                embed.Fields.AddRange(statusFields);

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Type",
                    Value = ability.Info.Type != string.Empty ? ability.Info.Type : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Target",
                    Value = ability.Info.Target != string.Empty ? ability.Info.Target : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Multiplier",
                    Value = ability.Info.Multiplier != string.Empty ? ability.Info.Multiplier : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Cast Time",
                    Value = ability.Info.Time != string.Empty ? ability.Info.Time : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Charge",
                    Value = ability.Info.SB != string.Empty ? ability.Info.SB : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "School",
                    Value = ability.Info.School != string.Empty ? ability.Info.School : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Element",
                    Value = ability.Info.Element != string.Empty ? ability.Info.Element : "-",
                    IsInline = true
                });


                embeds.Add(embed.Build());
            }

            return embeds;
        }

        public List<Embed> BuildDualAwakeningModePrioritiesEmbeds(Soulbreak soulbreak) {

            var embeds = new List<Embed>();

            var embed = new EmbedBuilder();

            if (soulbreak.SoulbreakStatuses.Count() == 0)
                return embeds;
                
            var statuses = soulbreak.SoulbreakStatuses.FirstOrDefault(x => x.Key.ToUpper().Contains("(DUAL SHIFT)"));
                
            var status = statuses.Value.FirstOrDefault(x => x.Name.ToUpper().Contains("II"));
            if (status == null)
                return embeds;

            embed.Title = status.Name + " Mode Priorities";

            embed.Description = status.ExclusiveStatus;

            embeds.Add(embed.Build());

            return embeds;
        }
        public List<Embed> BuildLimitBreakEmbeds(string tier, string charName, int? index)
        {
            if (index != null)
            {
                index = index - 1;
            }

            var limits = soulbreakService.BuildLimitInfoFromCharNameAndTier(tier, charName, index);
            var embeds = new List<Embed>();

            if (limits.Count() == 0)
            {
                var tempEmbed = new EmbedBuilder();
                tempEmbed.Title = "No Matches Found";

                embeds.Add(tempEmbed.Build());
                return embeds;
            }

            foreach (var limit in limits)
            {
                var embed = new EmbedBuilder();

                embed.Title = $"{limit.Info.Character}: {limit.Info.Name}  {{{limit.Info.Relic}}}";
                embed.ThumbnailUrl = limit.Info.LimitBreakImage;

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effects",
                    Value = limit.Info.Effects != string.Empty ? limit.Info.Effects : "-"
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Element",
                    Value = limit.Info.Element != string.Empty ? limit.Info.Element : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Type",
                    Value = limit.Info.Type != string.Empty ? limit.Info.Type : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Target",
                    Value = limit.Info.Target != string.Empty ? limit.Info.Target : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Multiplier",
                    Value = limit.Info.Multiplier != string.Empty ? limit.Info.Multiplier : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Honing Effects",
                    Value = limit.Info.LimitBonus != string.Empty ? limit.Info.LimitBonus : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Cast Time",
                    Value = limit.Info.Time != string.Empty ? limit.Info.Time : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Type",
                    Value = limit.Info.Tier != string.Empty ? limit.Info.Tier : "-",
                    IsInline = true
                });

                embed.Fields.AddRange(BuildStatusEmbedFields(limit.LimitStatuses, limit.LimitOthers));
                embeds.AddRange(BuildWithOverflow(embed));
                embeds.AddRange(BuildGuardianCommandEmbeds(limit.GuardianCommands));
            }

            return embeds;
        }

        public List<Embed> BuildBraveCommandEmbeds(IList<BraveCommand> braveCommands)
        {
            var braveEmbeds = new List<Embed>();

            foreach (var command in braveCommands)
            {
                var embed = new EmbedBuilder();

                embed.Title = $"{command.Info.Source}'s {command.Info.Name} Level {command.Info.BraveLevel}";
                embed.ThumbnailUrl = command.Info.BraveImage;

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effects",
                    Value = command.Info.Effects != string.Empty ? command.Info.Effects : "-"
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Levels Up On",
                    Value = command.Info.BraveCondition != string.Empty ? command.Info.BraveCondition : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "School",
                    Value = command.Info.School != string.Empty ? command.Info.School : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Element",
                    Value = command.Info.Element != string.Empty ? command.Info.Element : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Type",
                    Value = command.Info.Type != string.Empty ? command.Info.Type : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Multiplier",
                    Value = command.Info.Multiplier != string.Empty ? command.Info.Multiplier: "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Target",
                    Value = command.Info.Target != string.Empty ? command.Info.Target : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Cast Time",
                    Value = command.Info.Time != string.Empty ? command.Info.Time : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Charge",
                    Value = command.Info.SB != string.Empty ? command.Info.SB : "-",
                    IsInline = true
                });

                embed.Fields.AddRange(BuildStatusEmbedFields(command.BraveStatuses, command.BraveOthers));

                braveEmbeds.AddRange(BuildWithOverflow(embed));
            }

            return braveEmbeds;
        }

        public List<Embed> BuildBurstCommandEmbeds(IList<BurstCommand> burstCommands)
        {
            var burstEmbeds = new List<Embed>();

            foreach (var command in burstCommands)
            {
                var embed = new EmbedBuilder();

                embed.Title = $"{command.Info.Source}'s {command.Info.Name}";
                embed.ThumbnailUrl = command.Info.BurstImage;

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effects",
                    Value = command.Info.Effects != string.Empty ? command.Info.Effects : "-"
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "School",
                    Value = command.Info.School != string.Empty ? command.Info.School : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Element",
                    Value = command.Info.Element != string.Empty ? command.Info.Element : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Type",
                    Value = command.Info.Type != string.Empty ? command.Info.Type : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Multiplier",
                    Value = command.Info.Multiplier != string.Empty ? command.Info.Multiplier : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Target",
                    Value = command.Info.Target != string.Empty ? command.Info.Target : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Cast Time",
                    Value = command.Info.Time != string.Empty ? command.Info.Time : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Charge",
                    Value = command.Info.SB != string.Empty ? command.Info.SB : "-",
                    IsInline = true
                });

                embed.Fields.AddRange(BuildStatusEmbedFields(command.BurstStatuses, command.BurstOthers));

                burstEmbeds.AddRange(BuildWithOverflow(embed));
            }

            return burstEmbeds;
        }

        public List<Embed> BuildSynchroCommandEmbeds(IList<SynchroCommand> synchroCommands)
        {
            var synchroEmbeds = new List<Embed>();

            foreach (var command in synchroCommands)
            {
                var embed = new EmbedBuilder();

                embed.Title = $"{command.Info.Source}'s {command.Info.Name} ( Slot {command.Info.SynchroSlot} )";
                embed.ThumbnailUrl = command.Info.SynchroImage;

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effects",
                    Value = command.Info.Effects != string.Empty ? command.Info.Effects : "-"
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Links On",
                    Value = command.Info.SynchroCondition != string.Empty ? command.Info.SynchroCondition : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "School",
                    Value = command.Info.School != string.Empty ? command.Info.School : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Element",
                    Value = command.Info.Element != string.Empty ? command.Info.Element : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Type",
                    Value = command.Info.Type != string.Empty ? command.Info.Type : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Multiplier",
                    Value = command.Info.Multiplier != string.Empty ? command.Info.Multiplier : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Target",
                    Value = command.Info.Target != string.Empty ? command.Info.Target : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Cast Time",
                    Value = command.Info.Time != string.Empty ? command.Info.Time : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Charge",
                    Value = command.Info.SB != string.Empty ? command.Info.SB : "-",
                    IsInline = true
                });

                embed.Fields.AddRange(BuildStatusEmbedFields(command.SynchroStatuses, command.SynchroOthers));

                synchroEmbeds.AddRange(BuildWithOverflow(embed));
            }

            return synchroEmbeds;
        }

        public List<Embed> BuildGuardianCommandEmbeds(IList<GuardianCommand> guardianCommands)
        {
            var guardianEmbeds = new List<Embed>();

            foreach (var command in guardianCommands)
            {
                var embed = new EmbedBuilder();

                embed.Title = $"{command.Info.Source}'s {command.Info.Name} ( Slot {command.Info.GuardianSlot} )";

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effects",
                    Value = command.Info.Effects != string.Empty ? command.Info.Effects : "-"
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "School",
                    Value = command.Info.School != string.Empty ? command.Info.School : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Element",
                    Value = command.Info.Element != string.Empty ? command.Info.Element : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Type",
                    Value = command.Info.Type != string.Empty ? command.Info.Type : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Multiplier",
                    Value = command.Info.Multiplier != string.Empty ? command.Info.Multiplier : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Target",
                    Value = command.Info.Target != string.Empty ? command.Info.Target : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Cast Time",
                    Value = command.Info.Time != string.Empty ? command.Info.Time : "-",
                    IsInline = true
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "SB Charge",
                    Value = command.Info.SB != string.Empty ? command.Info.SB : "-",
                    IsInline = true
                });

                embed.Fields.AddRange(BuildStatusEmbedFields(command.GuardianStatuses, command.GuardianOthers));

                guardianEmbeds.AddRange(BuildWithOverflow(embed));
            }

            return guardianEmbeds;
        }

        public Embed BuildEmbedForRecordDive(string name)
        {
            var dive = diveService.BuildRecordDiveByCharacter(name);
            var character = characterService.BuildBasicCharacterInfoByName(name);

            var embed = new EmbedBuilder();

            if (dive.RecordDive == null)
            {
                embed.Title = "Character does not appear to have a record dive yet.";
                return embed.Build();
            }

            embed.Title = character.Info.Name;
            embed.ThumbnailUrl = character.Info.CharacterImage;

            var stats = BuildSortedStringFromStats(dive.RecordDive.Stats);
            var misc = string.Join(", ", dive.RecordDive.Misc);

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Stats",
                Value = stats != string.Empty ? stats : "-"
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Misc",
                Value = misc != string.Empty ? misc : "-"
            });

            return embed.Build();
        }

        public Embed BuildEmbedForLegendDive(string name)
        {
            var dive = diveService.BuildLegendDiveByCharacter(name);
            var character = characterService.BuildBasicCharacterInfoByName(name);

            var embed = new EmbedBuilder();

            if (dive.LegendDive == null)
            {
                embed.Title = "Character does not appear to have a legend dive yet.";
                return embed.Build();
            }

            embed.Title = character.Info.Name;
            embed.ThumbnailUrl = character.Info.CharacterImage;

            var stats = BuildSortedStringFromStats(dive.LegendDive.Stats);
            var misc = string.Join(", ", dive.LegendDive.Misc.Where(x => !Constants.Constants.miscFilter.Contains(x)));
            var motesRequired = $"{dive.LegendDive.MoteOne}, {dive.LegendDive.MoteTwo}";

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Stats",
                Value = stats != string.Empty ? stats : "-",
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Motes Required",
                Value = motesRequired != string.Empty ? motesRequired : "-",
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Misc",
                Value = misc != string.Empty ? misc : "-"
            });

            return embed.Build();
        }

        public Embed BuildEmbedForRecordBoard(string name)
        {
            var dive = diveService.BuildRecordBoardByCharacter(name);
            var character = characterService.BuildBasicCharacterInfoByName(name);

            var embed = new EmbedBuilder();

            if (dive.Board == null)
            {
                embed.Title = "Character does not appear to have a board yet.";
                return embed.Build();
            }

            embed.Title = character.Info.Name;
            embed.ThumbnailUrl = character.Info.CharacterImage;


            var stats = BuildSortedStringFromStats(dive.Board.BoardBonusStats);
            var misc = string.Join(", ", dive.Board.BoardMisc.Where(x => !Constants.Constants.miscFilter.Contains(x)));

            if (dive.Board.MotesRequired.ContainsKey("100"))
            {
                dive.Board.MotesRequired.Add("Record Sapphire", 100);
                dive.Board.MotesRequired.Remove("100");
            }

            var motesRequired = string.Join("\n", dive.Board.MotesRequired.Select(x => $"**{x.Key}:** {x.Value}").ToList());

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Stats",
                Value = stats != string.Empty ? stats : "-",
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Motes Required",
                Value = motesRequired != string.Empty ? motesRequired : "-",
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Misc",
                Value = misc != string.Empty ? misc : "-"
            });

            return embed.Build();
        }

        public Embed BuildEmbedForFullDive(string name)
        {
            var dive = diveService.BuildFullDiveByCharacter(name);
            var character = characterService.BuildBasicCharacterInfoByName(name);

            var embed = new EmbedBuilder();

            if (dive.Board == null && dive.LegendDive == null && dive.RecordDive == null)
            {
                embed.Title = "Character does not appear to have any dives yet.";
                return embed.Build();
            }

            embed.Title = character.Info.Name;
            embed.ThumbnailUrl = character.Info.CharacterImage;

            var fullDiveStats = new Dictionary<string, int>();
            var fullMisc = new List<string>();


            var miscGroups = new List<List<string>>()
            {
                dive.RecordDive?.Misc
            };

            var diveGroups = new List<Dictionary<string, int>>()
            {
                dive.RecordDive.Stats
            };

            if (dive.LegendDive != null)
            {
                diveGroups.Add(dive.LegendDive.Stats);
                miscGroups.Add(dive.LegendDive.Misc);
            }

            if (dive.Board != null)
            {
                diveGroups.Add(dive.Board.BoardBonusStats);
                miscGroups.Add(dive.Board.BoardMisc);

                if (dive.Board.MotesRequired.ContainsKey("100"))
                {
                    dive.Board.MotesRequired.Add("Record Sapphire", 100);
                    dive.Board.MotesRequired.Remove("100");
                }
            }

            foreach (var statGroup in diveGroups)
            {
                foreach (var stat in statGroup)
                {
                    if (fullDiveStats.ContainsKey(stat.Key))
                    {
                        fullDiveStats[stat.Key] += stat.Value;
                    }
                    else
                    {
                        fullDiveStats.Add(stat.Key, stat.Value);
                    }
                }
            }

            foreach (var miscGroup in miscGroups)
            {
                fullMisc.AddRange(miscGroup);
            }
            string boardMotesRequired = "-";
            string motesRequired = "-";
            var stats = BuildSortedStringFromStats(fullDiveStats);
            if (dive.LegendDive != null)
            {
                motesRequired = $"{dive.LegendDive.MoteOne}, {dive.LegendDive.MoteTwo}";
            }

            if (dive.Board != null)
            {
                boardMotesRequired = string.Join("\n", dive.Board.MotesRequired.Select(x => $"{x.Key}: {x.Value}").ToList());
            }
            var misc = string.Join(", ", fullMisc.Where(x => !Constants.Constants.miscFilter.Contains(x)));

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Stats",
                Value = stats != string.Empty ? stats : "-",
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Motes Required",
                Value = $"**Legend Motes:** \n {motesRequired} \n **Board Motes:** \n {boardMotesRequired}",
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Misc",
                Value = misc != string.Empty ? misc : "-",
            });

            if (dive.LegendDive == null)
            {
                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Missing Legend Dive",
                    Value = "This character does not have a legend dive. Dive has been calculated without it."
                });
            }

            if (dive.Board == null)
            {
                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Missing Record Board",
                    Value = "This character does not have a record board. Dive has been calculated without it."
                });
            }

            return embed.Build();
        }

        public Embed BuildEmbedForMagicite(string name)
        {
            var magiciteMatch = magiciteService.BuildMagiciteInfoFromName(name);

            var embed = new EmbedBuilder();
            embed.Title = $"{magiciteMatch.Info.Name} {magiciteMatch.Info.Rarity}★";
            embed.ThumbnailUrl = magiciteMatch.Info.MagiciteImage;

            var passiveString = string.Join(", ",magiciteMatch.Info.Passives.Select(x => $"{x.Key} {x.Value}"));

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Element",
                Value = magiciteMatch.Info.Element != string.Empty ? magiciteMatch.Info.Element : "-",
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Weakness",
                Value = magiciteMatch.Info.Weakness,
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = $"Ultra Skill: {magiciteMatch.Info.MagiciteUltra} ({magiciteMatch.Info.UltraElement})",
                Value = magiciteMatch.Info.Effects != string.Empty ? magiciteMatch.Info.Effects : "-"
            });

            embed.Fields.AddRange(BuildStatusEmbedFields(magiciteMatch.MagiciteStatuses));

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Passives",
                Value = passiveString != string.Empty ? passiveString : "-"
            });

            return embed.Build();
        }

        public List<Embed> BuildEmbedsForCharacterSoulbreaks(string name)
        {
            var soulbreaks = soulbreakService.BuildSoulbreakInfoForAllCharSoulbreaksFromName(name);
            var character = characterService.BuildBasicCharacterInfoByName(name);

            var pageAmount = Math.Ceiling(soulbreaks.Count() / 20.0);

            var embedGroup = new List<Embed>();

            if (soulbreaks.Count() == 0)
            {
                var errorEmbed = new EmbedBuilder();
                errorEmbed.Title = "No Matches Found For Character";

                embedGroup.Add(errorEmbed.Build());

                return embedGroup;
            }

            for (int i = 0; i < pageAmount; i++)
            {
                var soulbreakPage = GetPage(soulbreaks, i, 20);
                var embed = new EmbedBuilder();
                embed.Title = $"{character.Info.Name}'s Soulbreaks (Page {i + 1} of {pageAmount})";
                embed.ThumbnailUrl = character.Info.CharacterImage;

                foreach (var soulbreak in soulbreakPage)
                {
                    embed.Fields.Add(new EmbedFieldBuilder()
                    {
                        Name = $"{soulbreak.Info.Name} - {soulbreak.Info.Tier}",
                        Value = soulbreak.Info.Effects != string.Empty ? soulbreak.Info.Effects : "-"
                    });
                }

                embedGroup.Add(embed.Build());
            }

            return embedGroup;
        }

        public Embed BuildEmbedForStatus(string name)
        {
            var embed = new EmbedBuilder();

            var status = statusService.BuildStatusInfoFromName(name);

            embed.Title = status.Info.Name;
            embed.ThumbnailUrl = "https://cdn.discordapp.com/attachments/717498404040605784/721817184644366346/FFRK_Status.png";

            embed.AddField(new EmbedFieldBuilder()
            {
                Name = "Effects",
                Value = status.Info.Effects != string.Empty ? status.Info.Effects : "-"
            });

            embed.AddField(new EmbedFieldBuilder()
            {
                Name = "Default Duration",
                Value = status.Info.DefaultDuration != string.Empty || status.Info.DefaultDuration != "-" ? $"{status.Info.DefaultDuration}s" : "-",
                IsInline = true
            });

            embed.AddField(new EmbedFieldBuilder()
            {
                Name = "Exclusive Statuses",
                Value = status.Info.ExclusiveStatus != string.Empty ? status.Info.ExclusiveStatus : "-",
                IsInline = true
            });

            embed.Fields.AddRange(BuildStatusEmbedFields(status.Statuses, status.StatusOthers));

            return embed.Build();
        }

        public Embed BuildEmbedForOther(string name)
        {
            var embed = new EmbedBuilder();

            var other = statusService.BuildOtherInfoFromName(name);

            embed.Title = other.Info.Name;
            embed.ThumbnailUrl = "https://cdn.discordapp.com/attachments/717498404040605784/721817180877881394/FFRK_Misc.png";

            embed.AddField(new EmbedFieldBuilder()
            {
                Name = "Effects",
                Value = other.Info.Effects != string.Empty ? other.Info.Effects : "-"
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "School",
                Value = other.Info.School != string.Empty ? other.Info.School : "-",
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Element",
                Value = other.Info.Element != string.Empty ? other.Info.Element : "-",
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Type",
                Value = other.Info.Type != string.Empty ? other.Info.Type : "-",
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Target",
                Value = other.Info.Target != string.Empty ? other.Info.Target : "-",
                IsInline = true
            });

            embed.Fields.Add(new EmbedFieldBuilder()
            {
                Name = "Cast Time",
                Value = other.Info.Time != string.Empty ? other.Info.Time : "-",
                IsInline = true
            });

            embed.Fields.AddRange(BuildStatusEmbedFields(other.Statuses, other.Others));

            return embed.Build();
        }

        public List<Embed> BuildEmbedsForRecordMaterias(string name)
        {
            var embeds = new List<Embed>();

            var recordMaterias = materiaService.BuildRecordMateriaInfoByName(name);

            foreach (var materia in recordMaterias)
            {
                var embed = new EmbedBuilder();

                embed.Title = materia.Info.Name;
                embed.ThumbnailUrl = materia.Info.MateriaImage;

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effects",
                    Value = materia.Info.Effect != string.Empty ? materia.Info.Effect : "-"
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "How to Obtain",
                    Value = materia.Info.UnlockCriteria != string.Empty ? materia.Info.UnlockCriteria : "-"
                });


                embed.Fields.AddRange(BuildStatusEmbedFields(materia.Statuses));

                embeds.Add(embed.Build());
            }

            return embeds;
        }

        public List<Embed> BuildEmbedsForAnimaWave(string wave, string tier) {
            var embeds = new List<Embed>();

            
            if (tier == "lmr") {
                var lmrs = materiaService.BuildLegendMateriaInfoByAnimaWave(wave).ToList();

                var realms = lmrs.GroupBy(x => x.Info.Realm);

                for (int realmPage = 0; realmPage < 3; realmPage++) {

                    var embed = new EmbedBuilder();
                    embed.Title = $"Anima Wave {wave} - LMR";
                    var currentRealms = realms.Skip(realmPage*6).Take(6);


                    foreach (var realm in currentRealms) {
                        var realmLmrs = realm.ToList();

                        for (int realmLmrPage = 0; realmLmrPage < 5; realmLmrPage++) {
                            var realmLmrStrings = realmLmrs.Skip(realmLmrPage*10).Take(10).Select(x => $"{x.Info.Character} {x.Info.LMVer} - {x.Info.Effect}");

                            if (realmLmrStrings.Count() == 0)
                                break;

                            embed.Fields.Add(new EmbedFieldBuilder() {
                                Name = realmLmrPage > 0 ? $"{realm.Key} - (Part {realmLmrPage+1})" : realm.Key,
                                Value = String.Join(Environment.NewLine, realmLmrStrings)
                            });

                        }

                    }
                    
                    embeds.Add(embed.Build());

                }


            } else {

                var soulbreaks = soulbreakService.BuildSoulbreakInfoForAnimaWave(wave).ToList();

                if (tier == "glint") {
                    soulbreaks = soulbreaks.Where(x => x.Info.Tier.ToLower() == "glint" || x.Info.Tier.ToLower() == "glint+" || x.Info.Tier.ToLower() == "glint++").ToList();
                } else if ( tier == "unique") {
                    soulbreaks = soulbreaks.Where(x => x.Info.Tier.ToLower() == "sb").ToList();
                } else {
                    soulbreaks = soulbreaks.Where(x => x.Info.Tier.ToLower() == tier).ToList();
                }

                var embed = new EmbedBuilder();
                embed.Title = $"Anima Wave {wave} - {tier.ToUpper()}";
                var realms = soulbreaks.GroupBy(x => x.Info.Realm);

                foreach (var realm in realms) {
                    var realmSbs = realm.ToList();
                    var realmSbStrings = realmSbs.Select(x => $"{x.Info.Character} {x.Info.SoulbreakVersion} - {x.Info.Name}");

                    embed.Fields.Add(new EmbedFieldBuilder() {
                        Name = realm.Key,
                        Value = String.Join(Environment.NewLine, realmSbStrings)
                    });

                }

                embeds.Add(embed.Build());
            }

            return embeds;
        }

        public List<Embed> BuildEmbedsForLegendMaterias(string name)
        {
            var embeds = new List<Embed>();

            var legendMaterias = materiaService.BuildLegendMateriaInfoByName(name);

            foreach (var materia in legendMaterias)
            {
                var embed = new EmbedBuilder();
                var relic = materia.Info.Relic == "-" ? "Dive" : materia.Info.Relic;
                embed.Title = $"{materia.Info.Name} ({relic})";
                embed.ThumbnailUrl = materia.Info.MateriaImage;

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "Effects",
                    Value = materia.Info.Effect != string.Empty ? materia.Info.Effect : "-"
                });

                embed.Fields.Add(new EmbedFieldBuilder()
                {
                    Name = "JP Name",
                    Value = materia.Info.JPName != string.Empty ? materia.Info.JPName : "-",
                    IsInline = true
                });

                if (materia.Info.Anima != null && materia.Info.Relic != "-")
                {
                    var animaValue = $"Yes (Wave: {materia.Info.Anima})";

                    if (materia.Info.Anima == settings.JpAnimaWave)
                    {
                        animaValue = $"JP Only (Wave: {materia.Info.Anima})";
                    }

                    if (materia.Info.Anima == "")
                    {
                        animaValue = "No";
                    }

                    embed.Fields.Add(new EmbedFieldBuilder()
                    {
                        Name = "Anima Available",
                        Value = animaValue,
                        IsInline = true
                    });
                }

                embed.Fields.AddRange(BuildStatusEmbedFields(materia.Statuses, materia.Others));


                embeds.Add(embed.Build());
            }

            return embeds;
        }

        IList<Soulbreak> GetPage(IList<Soulbreak> list, int page, int pageSize)
        {
            return list.Skip(page * pageSize).Take(pageSize).ToList();
        }

        IList<Ability> GetPage(IList<Ability> list, int page, int pageSize)
        {
            return list.Skip(page * pageSize).Take(pageSize).ToList();
        }

        public string BuildSortedStringFromStats(Dictionary<string, int> statsDict)
        {
            var stats = statsDict.Select(x => new KeyValuePair<string, string>(x.Key, x.Value.ToString())).ToList();

            stats = stats.OrderByDescending(x => CustomStatSorter(x.Key)).ToList();

            string statString = string.Empty;

            foreach (var stat in stats)
            {
                var statValue = CustomStatSorter(stat.Key) == 0 ? $"{stat.Value}%" : stat.Value;

                statString += $"**{stat.Key.Replace("dam.", "Damage").Replace("ability", "Ability").Replace("heal", "Heal").Trim()}:** {statValue} \n";
            }

            return statString;
        }

        public int CustomStatSorter(string stat)
        {
            if (stat.ToLower().Contains("dam") || stat.ToLower().Contains("heal") || stat.ToLower().Contains("cast speed"))
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        // Discord's embed limits.
        private const int MaxFieldNameLength = 256;
        private const int MaxFieldValueLength = 1024;
        private const int MaxFieldsPerEmbed = 25;
        private const int MaxEmbedLength = 6000;

        // Matches the recursion limit in StatusRepository.GetStatusByNamesAndSource, plus one.
        private const int MaxStatusDepth = 8;

        public List<EmbedFieldBuilder> BuildStatusEmbedFields(Dictionary<string, List<SheetStatus>> statuses)
        {
            return BuildStatusEmbedFields(statuses, null);
        }

        /// <summary>
        /// Builds one field per top-level status. The statuses and follow-up attacks a status grants are
        /// listed inside its field as "⮑" lines, and a field that would pass Discord's 1,024-character
        /// limit continues in a "(cont.)" field. Follow-up attacks that no status grants get their own
        /// Chase field, with their statuses nested the same way.
        ///
        /// A status that has its own field is never nested in another field: effects such as
        /// "removed if the character hasn't [X]" mention X without granting it. Any other status is
        /// listed under every top-level status that grants it, but only once within a field.
        ///
        /// With includeNotes, each top-level status also shows the sheet's note about it, if it has one.
        /// </summary>
        public List<EmbedFieldBuilder> BuildStatusEmbedFields(Dictionary<string, List<SheetStatus>> statuses, Dictionary<string, List<SheetOthers>> others, bool includeNotes = false)
        {
            statuses ??= new Dictionary<string, List<SheetStatus>>();
            others ??= new Dictionary<string, List<SheetOthers>>();

            var tree = new StatusTree(statuses, others);
            var fields = new List<EmbedFieldBuilder>();
            var topLevel = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var ownFields = new HashSet<string>(
                tree.Roots.SelectMany(x => statuses[x]).Select(x => x.Name),
                StringComparer.OrdinalIgnoreCase);

            void AddStatusField(SheetStatus status)
            {
                if (!topLevel.Add(status.Name))
                {
                    return;
                }

                tree.MarkShown(status.Name);

                var lines = new List<string> { !string.IsNullOrWhiteSpace(status.Effects) ? status.Effects : "Not in DB." };

                if (includeNotes && HasSheetValue(status.Notes))
                {
                    lines.Add($"*{status.Notes}*");
                }

                tree.AppendChildren(status.Name, status.Effects, new FieldScope(status.Name, ownFields), lines, 1);

                var time = !string.IsNullOrWhiteSpace(status.DefaultDuration) && status.DefaultDuration != "-" ? $": {status.DefaultDuration}" : string.Empty;
                fields.AddRange(BuildChunkedFields(
                    $":small_orange_diamond: Status: {status.Name}{time}",
                    $":small_orange_diamond: Status: {status.Name} (cont.)",
                    lines));
            }

            // Statuses the soul break, ability or command grants directly.
            foreach (var root in tree.Roots)
            {
                tree.MarkExpanded(root);
                foreach (var status in statuses[root])
                {
                    AddStatusField(status);
                }
            }

            // Statuses whose parent the tree never reached get their own fields, so nothing is dropped.
            foreach (var source in statuses.Keys.ToList())
            {
                if (tree.IsExpanded(source))
                {
                    continue;
                }

                tree.MarkExpanded(source);
                foreach (var status in statuses[source].Where(x => !tree.IsShown(x.Name)))
                {
                    AddStatusField(status);
                }
            }

            // Follow-up attacks that weren't listed under a status.
            var seenOthers = new HashSet<SheetOthers>();
            foreach (var other in others.Values.SelectMany(x => x))
            {
                if (tree.IsRendered(other) || !seenOthers.Add(other))
                {
                    continue;
                }

                var lines = new List<string> { !string.IsNullOrWhiteSpace(other.Effects) ? other.Effects : "-" };
                var details = BuildOtherDetails(other);
                if (details.Length > 0)
                {
                    lines.Add(details);
                }

                StatusTree.AppendOtherStatuses(other, new FieldScope(null, ownFields), lines, 1);

                fields.AddRange(BuildChunkedFields(
                    $":crossed_swords: Chase: {other.Name}",
                    $":crossed_swords: Chase: {other.Name} (cont.)",
                    lines));
            }

            return fields;
        }

        /// <summary>
        /// Builds the embed, moving any fields past Discord's limit of 25 fields or 6,000 characters
        /// into follow-on embeds titled "(cont.)".
        /// </summary>
        private static List<Embed> BuildWithOverflow(EmbedBuilder embed)
        {
            var allFields = embed.Fields.ToList();
            var embeds = new List<Embed>();

            embed.Fields = new List<EmbedFieldBuilder>();
            var current = embed;

            foreach (var field in allFields)
            {
                var fieldLength = (field.Name?.Length ?? 0) + (field.Value?.ToString()?.Length ?? 0);

                if (current.Fields.Count > 0 && (current.Fields.Count >= MaxFieldsPerEmbed || current.Length + fieldLength > MaxEmbedLength))
                {
                    embeds.Add(current.Build());
                    current = new EmbedBuilder
                    {
                        Title = Truncate($"{embed.Title} (cont.)", MaxFieldNameLength),
                        Color = embed.Color
                    };
                }

                current.Fields.Add(field);
            }

            embeds.Add(current.Build());
            return embeds;
        }

        private static List<EmbedFieldBuilder> BuildChunkedFields(string name, string continuedName, List<string> lines)
        {
            var fields = new List<EmbedFieldBuilder>();
            var value = new System.Text.StringBuilder();

            void Flush()
            {
                fields.Add(new EmbedFieldBuilder()
                {
                    Name = Truncate(fields.Count == 0 ? name : continuedName, MaxFieldNameLength),
                    Value = value.ToString(),
                    IsInline = false
                });
                value.Clear();
            }

            foreach (var line in lines.SelectMany(x => SplitLongLine(x, MaxFieldValueLength)))
            {
                if (value.Length > 0 && value.Length + 1 + line.Length > MaxFieldValueLength)
                {
                    Flush();
                }

                if (value.Length > 0)
                {
                    value.Append('\n');
                }

                value.Append(line);
            }

            if (value.Length > 0 || fields.Count == 0)
            {
                if (value.Length == 0)
                {
                    value.Append('-');
                }

                Flush();
            }

            return fields;
        }

        private static IEnumerable<string> SplitLongLine(string line, int maxLength)
        {
            while (line.Length > maxLength)
            {
                var cut = line.LastIndexOf(' ', maxLength - 1);
                if (cut < maxLength / 2)
                {
                    cut = maxLength;
                }

                yield return line.Substring(0, cut).TrimEnd();
                line = line.Substring(cut).TrimStart();
            }

            if (line.Length > 0)
            {
                yield return line;
            }
        }

        private static string Truncate(string text, int maxLength)
        {
            return text.Length <= maxLength ? text : text.Substring(0, maxLength - 1) + "…";
        }

        private static string FormatDuration(SheetStatus status)
        {
            return !string.IsNullOrWhiteSpace(status.DefaultDuration) && status.DefaultDuration != "-" ? $" ({status.DefaultDuration})" : string.Empty;
        }

        private static string BuildOtherDetails(SheetOthers other, bool boldLabels = true)
        {
            return BuildDetails(
                boldLabels,
                ("Element", other.Element),
                ("Type", other.Type),
                ("Target", other.Target),
                ("Multiplier", other.Multiplier),
                ("Cast Time", other.Time),
                ("SB Charge", other.SB),
                ("School", other.School));
        }

        private static string BuildDetails(bool boldLabels, params (string Label, string Value)[] parts)
        {
            return string.Join(" | ", parts
                .Where(x => !string.IsNullOrWhiteSpace(x.Value) && x.Value != "-")
                .Select(x => boldLabels ? $"**{x.Label}:** {x.Value}" : $"{x.Label}: {x.Value}"));
        }

        /// <summary>
        /// Walks the status dictionaries the repositories return. Each key is a source (a soul break,
        /// ability, status or follow-up attack name) and each value is what that source grants.
        /// </summary>
        private sealed class StatusTree
        {
            private readonly Dictionary<string, List<SheetStatus>> statuses;
            private readonly Dictionary<string, List<SheetOthers>> others;
            private readonly HashSet<string> expandedSources = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            private readonly HashSet<string> shownStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            private readonly HashSet<SheetOthers> renderedOthers = new HashSet<SheetOthers>();

            public StatusTree(Dictionary<string, List<SheetStatus>> statuses, Dictionary<string, List<SheetOthers>> others)
            {
                this.statuses = statuses;
                this.others = others ?? new Dictionary<string, List<SheetOthers>>();
            }

            /// <summary>Sources that no status in the dictionary grants, in the order they were added.</summary>
            public List<string> Roots
            {
                get
                {
                    var granted = new HashSet<string>(statuses.Values.SelectMany(x => x).Select(x => x.Name), StringComparer.OrdinalIgnoreCase);
                    return statuses.Keys.Where(x => !granted.Contains(x)).ToList();
                }
            }

            public void MarkExpanded(string source) => expandedSources.Add(source);
            public bool IsExpanded(string source) => expandedSources.Contains(source);
            public void MarkShown(string statusName) => shownStatuses.Add(statusName);
            public bool IsShown(string statusName) => shownStatuses.Contains(statusName);
            public bool IsRendered(SheetOthers other) => renderedOthers.Contains(other);

            /// <summary>
            /// Adds a "⮑" line for everything the source grants, depth first, skipping anything the
            /// scope says not to list. Skipping what the field already lists also stops loops.
            /// </summary>
            public void AppendChildren(string source, string sourceEffects, FieldScope scope, List<string> lines, int depth)
            {
                expandedSources.Add(source);

                if (depth > MaxStatusDepth)
                {
                    return;
                }

                if (statuses.TryGetValue(source, out var children))
                {
                    foreach (var child in children)
                    {
                        if (IsOnlyMentioned(sourceEffects, child.Name) || !scope.TryList(child.Name))
                        {
                            continue;
                        }

                        shownStatuses.Add(child.Name);

                        var effects = !string.IsNullOrWhiteSpace(child.Effects) ? child.Effects : "Not in DB.";
                        lines.Add($"⮑ **{child.Name}**{FormatDuration(child)}: {effects}");

                        AppendChildren(child.Name, child.Effects, scope, lines, depth + 1);
                    }
                }

                if (others.TryGetValue(source, out var followUps))
                {
                    foreach (var other in followUps)
                    {
                        renderedOthers.Add(other);

                        if (!scope.TryList(FieldScope.OtherKey(other.Name)))
                        {
                            continue;
                        }

                        // Details go on the same line, so each "⮑" line is one whole effect.
                        var effects = !string.IsNullOrWhiteSpace(other.Effects) ? other.Effects : "-";
                        var details = BuildOtherDetails(other, boldLabels: false);
                        lines.Add($"⮑ :crossed_swords: **{other.Name}**: {effects}{(details.Length > 0 ? $" ({details})" : string.Empty)}");

                        AppendOtherStatuses(other, scope, lines, depth + 1);
                    }
                }
            }

            /// <summary>
            /// True if the effect text only refers to the status rather than granting it, as in
            /// "removed if the user hasn't [X]" or "removes [X]". Decided by the last verb before each
            /// "[X]"; if any mention is a grant, or the name isn't found, the status counts as granted.
            /// </summary>
            private static bool IsOnlyMentioned(string effects, string statusName)
            {
                if (string.IsNullOrEmpty(effects))
                {
                    return false;
                }

                var target = $"[{statusName}]";
                var found = false;
                var index = effects.IndexOf(target, StringComparison.OrdinalIgnoreCase);

                while (index >= 0)
                {
                    found = true;

                    // Blank out other bracketed names so words inside them aren't read as verbs.
                    var before = BracketedName.Replace(effects.Substring(0, index), "[]");
                    var verb = StatusVerb.Matches(before).LastOrDefault()?.Value.ToLowerInvariant();

                    if (verb == null || !MentionVerbs.Contains(verb))
                    {
                        return false;
                    }

                    index = effects.IndexOf(target, index + target.Length, StringComparison.OrdinalIgnoreCase);
                }

                return found;
            }

            private static readonly System.Text.RegularExpressions.Regex BracketedName =
                new System.Text.RegularExpressions.Regex(@"\[[^\]]*\]");

            private static readonly System.Text.RegularExpressions.Regex StatusVerb =
                new System.Text.RegularExpressions.Regex(
                    @"\b(grants?|casts?|causes?|triggers?|removes?|hasn't|has|haven't|have)(?![\w'])",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            private static readonly HashSet<string> MentionVerbs =
                new HashSet<string> { "remove", "removes", "hasn't", "has", "haven't", "have" };

            /// <summary>Adds the statuses a follow-up attack grants as "⮑" lines.</summary>
            public static void AppendOtherStatuses(SheetOthers other, FieldScope scope, List<string> lines, int depth)
            {
                if (other.OtherStatuses == null || other.OtherStatuses.Count == 0 || depth > MaxStatusDepth)
                {
                    return;
                }

                var subTree = new StatusTree(other.OtherStatuses, null);

                foreach (var root in subTree.Roots)
                {
                    subTree.AppendChildren(root, other.Effects, scope, lines, depth);
                }

                foreach (var source in other.OtherStatuses.Keys.ToList())
                {
                    if (!subTree.IsExpanded(source))
                    {
                        subTree.AppendChildren(source, null, scope, lines, depth);
                    }
                }
            }
        }

        /// <summary>Decides what may be listed inside one field.</summary>
        private sealed class FieldScope
        {
            private readonly HashSet<string> listed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            private readonly ISet<string> ownFields;

            /// <param name="fieldStatusName">The field's own status, or null for a Chase field.</param>
            /// <param name="ownFields">Statuses that have their own top-level field.</param>
            public FieldScope(string fieldStatusName, ISet<string> ownFields)
            {
                this.ownFields = ownFields;

                if (fieldStatusName != null)
                {
                    listed.Add(fieldStatusName);
                }
            }

            public static string OtherKey(string otherName) => "other:" + otherName;

            /// <summary>
            /// Records the name and returns true if it should be listed: false if the field already
            /// lists it, or if it's a status with its own field.
            /// </summary>
            public bool TryList(string key) => !ownFields.Contains(key) && listed.Add(key);
        }

        private string GetCharacterNameForCommands(string character) {
            if (character.IndexOf(" ") > 0)
                return $"\"{character}\"";

            return character;

        }
    }
}
