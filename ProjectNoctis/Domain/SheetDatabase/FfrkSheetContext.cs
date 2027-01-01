using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using GoogleApiWrapper;
using ProjectNoctis.Domain.SheetDatabase.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ProjectNoctis.Domain.SheetDatabase
{
    public class FfrkSheetContext : IFfrkSheetContext
    {
        public static String spreadsheetId = "1f8OJIQhpycljDQ8QNDk_va1GJ1u7RVoMaNjFcHH0LKk";
        public bool initialUpdate = true;
        public static SheetsService service = new GoogleApi().Service;
        public Spreadsheet spreadsheet_meta = null;
        public List<SheetCharacters> Characters { get; set; }
        public List<SheetAbilities> Abilities { get; set; }
        public List<SheetHeroAbilities> HeroAbilities { get; set; }
        public List<SheetZenithAbilities> ZenithAbilities { get; set; }
        public List<SheetExtraAbilities> ExtraAbilities { get; set; }
        public List<SheetCrystalForceAbilities> CrystalForceAbilities { get; set; }
        public List<SheetEternalForces> EternalForces { get; set; } = new List<SheetEternalForces>();
        public List<SheetMagicites> Magicites { get; set; }
        public List<SheetSoulbreaks> Soulbreaks { get; set; }
        public List<SheetStatus> Statuses { get; set; }
        public List<SheetOthers> Others { get; set; }
        public List<SheetSynchros> Synchros { get; set; }
        public List<SheetBraves> Braves { get; set; }
        public List<SheetBursts> Bursts { get; set; }
        public List<SheetGuardianSummons> GuardianSummons { get; set; }
        public List<SheetRecordMaterias> RecordMaterias { get; set; }
        public List<SheetLegendMaterias> LegendMaterias { get; set; }
        public List<SheetLegendSpheres> LegendSpheres { get; set; }
        public List<SheetRecordSpheres> RecordSpheres { get; set; }
        public List<SheetRecordBoards> RecordBoards { get; set; }
        public List<SheetLimitBreaks> LimitBreaks { get; set; }
        public List<SheetUniqueEquipment> UniqueEquipment { get; set; }
        public List<SheetUniqueEquipmentSets> UniqueEquipmentSets { get; set; }
        public List<SheetEvents> Events { get; set;}
        public bool LastUpdateSuccessful { get; set; }
        public DateTime LastUpdateTime { get; set; }


        public FfrkSheetContext()
        {
            while (!LastUpdateSuccessful)
            {
                LastUpdateSuccessful = SetupProperties().Result;

                if (!LastUpdateSuccessful)
                {
                    Console.WriteLine("Setting up properties failed, initiating sleep");
                    Thread.Sleep(60000);
                }
                else
                {
                    Console.WriteLine("Database Updated");
                }
            }
        }

        public async Task<bool> SetupProperties()
        {
            try
            {
                while (spreadsheet_meta == null)
                {
                    try
                    {
                        spreadsheet_meta = await service.Spreadsheets.Get(spreadsheetId).ExecuteAsync();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Failed To Pull Sheet Retrying..." + ex.StackTrace);
                        Thread.Sleep(10000);
                    }
                }

                foreach (Sheet sheet in spreadsheet_meta.Sheets)
                {
                    string sheetName = sheet.Properties.Title;

                    if (sheetName != "Header" && sheetName != "Calculator")
                    {
                        IList<IList<object>> data = GetSpreadsheetData(sheetName).Result;
                        var headers = data[0];
                        data.Remove(data[0]);
                        switch (sheetName)
                        {
                            case "Events":
                                Console.WriteLine("Started Events ");
                                ParseEvents(data, headers);
                                Console.WriteLine("Updated Events ");
                                break;
                            case "Characters":
                                Console.WriteLine("Started Chars ");
                                ParseCharacters(data, headers);
                                Console.WriteLine("Updated Chars ");
                                break;
                            case "Abilities":
                                Console.WriteLine("Started Abils ");
                                ParseAbilities(data, headers);
                                Console.WriteLine("Updated Abils ");
                                break;
                            case "Hero Abilities":
                                Console.WriteLine("Started Hero Abils ");
                                ParseHeroAbilities(data, headers);
                                Console.WriteLine("Updated Hero Abils ");
                                break;
                            case "Magicite":
                                Console.WriteLine("Started Magicites");
                                ParseMagicites(data, headers);
                                Console.WriteLine("Updated Magicites");
                                break;
                            case "Soul Breaks":
                                Console.WriteLine("Started Sbs");
                                ParseSoulbreaks(data, headers);
                                Console.WriteLine("Updated Sbs");
                                break;
                            case "Limit Breaks":
                                Console.WriteLine("Started LBs");
                                ParseLimitBreaks(data, headers);
                                Console.WriteLine("Updated LBs");
                                break;
                            case "Status":
                                Console.WriteLine("Started Statuses");
                                ParseStatus(data, headers);
                                Console.WriteLine("Updated Statuses");
                                break;
                            case "Other":
                                Console.WriteLine("Started Others");
                                ParseOthers(data, headers);
                                Console.WriteLine("Updated Others");
                                break;
                            case "Synchro":
                                Console.WriteLine("Started Syncs");
                                ParseSynchros(data, headers);
                                Console.WriteLine("Updated Syncs");
                                break;
                            case "Brave":
                                Console.WriteLine("Started Braves ");
                                ParseBraves(data, headers);
                                Console.WriteLine("Updated Braves ");
                                break;
                            case "Burst":
                                Console.WriteLine("Started Burst");
                                ParseBursts(data, headers);
                                Console.WriteLine("Updated Burst");
                                break;
                            case "Record Materia":
                                Console.WriteLine("Started RMs");
                                ParseRecordMaterias(data, headers);
                                Console.WriteLine("Updated RMs");
                                break;
                            case "Legend Materia":
                                Console.WriteLine("Started LMs ");
                                ParseLegendMaterias(data, headers);
                                Console.WriteLine("Updated LMs ");
                                break;
                            case "Legend Spheres":
                                Console.WriteLine("Started LSs");
                                ParseLegendSpheres(data, headers);
                                Console.WriteLine("Updated LSs");
                                break;
                            case "Record Spheres":
                                Console.WriteLine("Started RSs");
                                ParseRecordSpheres(data, headers);
                                Console.WriteLine("Updated RSs");
                                break;
                            case "Record Boards":
                                Console.WriteLine("Started RBs");
                                ParseRecordBoard(data, headers);
                                Console.WriteLine("Updated RBs");
                                break;
                            case "Guardian Summon Commands":
                                Console.WriteLine("Started Guardian Summons");
                                ParseGuardians(data, headers);
                                Console.WriteLine("Updated Guardian Summons");
                                break;
                            case "Hero Artifacts":
                                Console.WriteLine("Started Unique Equipment");
                                ParseUniqueEquipment(data, headers);
                                Console.WriteLine("Updated Unique Equipment");
                                break;
                            case "Hero Artifact Set Bonuses":
                                Console.WriteLine("Started Unique Equipment Sets");
                                ParseUniqueEquipmentSets(data, headers);
                                Console.WriteLine("Updated Unique Equipment Sets");
                                break;
                            case "Zenith SB Abilities":
                                Console.WriteLine("Started Zenith Abilities");
                                ParseZenithAbilities(data, headers);
                                Console.WriteLine("Updated Zenith Abilities");
                                break;
                            case "Extra":
                                Console.WriteLine("Started Extra Abilities");
                                ParseExtraAbilities(data, headers);
                                Console.WriteLine("Updated Extra Abilities");
                                break;
                            case "Crystal Force Abilities":
                                Console.WriteLine("Started Crystal Force Abilities");
                                ParseCrystalForceAbilities(data, headers);
                                Console.WriteLine("Updated Crystal Force Abilities");
                                break;
                            case "Eternal Force":
                                Console.WriteLine("Started Eternal Forces");
                                ParseEternalForces(data, headers);
                                Console.WriteLine("Updated Eternal Forces");
                                break;
                            default:
                                break;
                        }

                    }
                }

                //bindAbilitiesToEventRelease();
                LastUpdateTime = DateTime.Now;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.TargetSite);
                return false;
            }
            
        }

        public void bindAbilitiesToEventRelease() {
            Console.WriteLine("Starting to Bind Abilities to Events");
            foreach (var ability in Abilities) {
                ability.IntroducingEvent = Events.Where(x => x.EventName == ability.IntroducingEventName).FirstOrDefault();
                if(ability.IntroducingEvent == null)
                    ability.IntroducingEvent = new SheetEvents { EventName = "Not found", JPDate = DateTime.MinValue, GLDate = DateTime.MinValue};
            }
            Console.WriteLine("Done Binding Abilities to Events");
        }
        public async Task<IList<IList<object>>> GetSpreadsheetData(string sheetName)
        {
            var data = await service.Spreadsheets.Values.Get(spreadsheetId, sheetName).ExecuteAsync();

            return data.Values;
        }

        public void ParseRecordBoard(IList<IList<object>> boardData, IList<object> headers)
        {
            var recordBoards = new List<SheetRecordBoards>();
            boardData = boardData.Where(x => x.Count() >= 5).ToList();
            var boards = boardData.GroupBy(x => x[1]);
            try
            {
                foreach (var board in boards)
                {
                    var characterStats = new Dictionary<string, int>();
                    var characterMisc = new List<string>();
                    var characterName = board.Key.ToString();
                    var boardMotes = new Dictionary<string, int>();

                    try
                    {
                        foreach (var characterBonus in board)
                        {

                            ParseBoardBonus(characterBonus, headers, characterStats, characterMisc);
                            ParseBoardMotes(characterBonus, headers, boardMotes);
                        }
                    }
                    catch (Exception)
                    {
                        Console.WriteLine($"Throwing out board for {characterName} due to bad data during update");
                        continue;
                    }

                    recordBoards.Add(new SheetRecordBoards
                    {
                        BoardBonusStats = characterStats,
                        BoardMisc = characterMisc,
                        Character = characterName,
                        MotesRequired = boardMotes
                    });
                }

                RecordBoards = recordBoards;
            }
            catch (Exception)
            {
                Console.WriteLine($"Unhandled record boards error due to bad data during update");
            }

        }

        public void ParseBoardBonus(IList<object> board, IList<object> headers, Dictionary<string, int> bonusStats, List<string> misc)
        {
            var effect = GetStringValueFromHeader(board, headers, "Effect").Trim();

            // Stat bonuses look like "ATK +10" or "Spellblade dam. +6%". A "?" means the value is unknown.
            var statMatch = Regex.Match(effect, @"^([^+]+?)\s*\+(\d+|\?)%?$");

            if (statMatch.Success)
            {
                // The trailing space matches the stat names parsed from the spheres, so the full dive can add them up.
                var statName = statMatch.Groups[1].Value + " ";
                Int32.TryParse(statMatch.Groups[2].Value, out var statValue);

                bonusStats[statName] = bonusStats.GetValueOrDefault(statName) + statValue;
                return;
            }

            // Other bonuses have a short name when the effect text is long.
            var name = GetStringValueFromHeader(board, headers, "Name").Trim();
            var bonus = name != "" ? name : effect;

            if (bonus != "")
            {
                misc.Add(bonus);
            }
        }

        public void ParseBoardMotes(IList<object> board, IList<object> headers, Dictionary<string, int> motes)
        {
            var moteHeaders = new[] { "Mote 1 Required", "Mote 2 Required", "Mote 3 Required", "Mote 4 Required", "Hero Mote Required" };

            foreach (var moteHeader in moteHeaders)
            {
                var mote = GetStringValueFromHeader(board, headers, moteHeader);

                // The amount is in the column to the right, which has no header.
                var amountIndex = headers.IndexOf(moteHeader) + 1;

                if (mote != "" && amountIndex < board.Count && Int32.TryParse(board[amountIndex].ToString(), out var amount))
                {
                    motes[mote] = motes.GetValueOrDefault(mote) + amount;
                }
            }
        }

        public void ParseRecordSpheres(IList<IList<object>> recordData, IList<object> headers)
        {
            var characters = new List<SheetRecordSpheres>();
            var characterRecordSpheres = recordData.GroupBy(x => x[1]);

            foreach (var character in characterRecordSpheres)
            {
                try
                {
                    var characterStats = new Dictionary<string, int>();
                    var characterMisc = new List<string>();
                    var characterName = character.Key.ToString();

                    foreach (var recordSphere in character)
                    {
                        ParseStatsFromSpheres(characterStats, characterMisc, recordSphere, 4, 8);
                    }
                    characters.Add(new SheetRecordSpheres
                    {
                        Character = characterName,
                        Misc = characterMisc,
                        Stats = characterStats
                    });
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out Record Sphere for {character.Key} due to bad data during update");
                    continue;
                }
                
            }
            RecordSpheres = characters;
        }
        public void ParseStatsFromSpheres(Dictionary<string, int> stats, List<string> misc, IList<object> sphere, int start, int end)
        {
            for (var i = start; i <= end; i++)
            {
                if (i >= sphere.Count) break;
                var sphereValue = sphere[i].ToString();

                if (sphereValue.Contains("+"))
                {
                    var sphereSplit = sphereValue.Split("+");
                    var statName = sphereSplit[0];
                    var statValue = Int32.Parse(new String(sphereSplit[1].Where(Char.IsDigit).ToArray()));

                    if (stats.ContainsKey(statName))
                    {
                        stats[statName] += statValue;
                    }
                    else
                    {
                        stats.Add(statName, statValue);
                    }
                }
                else if (!sphereValue.Contains("Materia") && sphereValue != "" && sphereValue != "-")
                {
                    misc.Add(sphereValue);
                }
            }
        }
        public void ParseLegendSpheres(IList<IList<object>> legendData, IList<object> headers)
        {
            var characters = new List<SheetLegendSpheres>();
            var characterLegendSpheres = legendData.GroupBy(x => x[1]);

            foreach (var character in characterLegendSpheres)
            {
                try
                {
                    var characterStats = new Dictionary<string, int>();
                    var characterMisc = new List<string>();
                    string mote1 = "";
                    string mote2 = "";
                    var characterName = character.Key.ToString();

                    foreach (var legendSphere in character)
                    {
                        ParseStatsFromSpheres(characterStats, characterMisc, legendSphere, 2, 6);
                        var mote1Idx = headers.IndexOf("Mote 1 Required");
                        var mote2Idx = headers.IndexOf("Mote 2 Required");
                        mote1 = mote1Idx >= 0 && mote1Idx < legendSphere.Count ? legendSphere[mote1Idx].ToString() : "";
                        mote2 = mote2Idx >= 0 && mote2Idx < legendSphere.Count ? legendSphere[mote2Idx].ToString() : "";
                    }
                    characters.Add(new SheetLegendSpheres
                    {
                        Character = characterName,
                        Misc = characterMisc,
                        Stats = characterStats,
                        MoteOne = mote1,
                        MoteTwo = mote2

                    });
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out Legend Sphere for {character.Key} due to bad data during update");
                    continue;
                }
            }
            LegendSpheres = characters;
        }
        public void ParseLegendMaterias(IList<IList<object>> lmData, IList<object> headers)
        {
            var legendMaterias = new List<SheetLegendMaterias>();

            foreach (var lm in lmData)
            {
                if (lm.Count() < 10)
                    continue;

                try
                {
                    string Col(string name) { var i = headers.IndexOf(name); return i >= 0 && i < lm.Count ? lm[i].ToString() : ""; }
                    legendMaterias.Add(new SheetLegendMaterias
                    {
                        Name = Col("Name"),
                        Character = Col("Character"),
                        Effect = Col("Effect"),
                        Realm = Col("Realm"),
                        Master = Col("Mastery Bonus"),
                        JPName = Col("Name (JP)"),
                        LMId = Col("ID"),
                        LMVer = Col("LM Ver"),
                        Relic = Col("Relic"),
                        Anima = Col("Anima")
                    });
                }
                catch (Exception)
                {
                    Console.WriteLine($"Failed To add LM: {string.Join(',', lm)}");
                    continue;
                }
                
            }

            LegendMaterias = legendMaterias;
        }

        public void ParseRecordMaterias(IList<IList<object>> rmData, IList<object> headers)
        {
            var recordMaterias = new List<SheetRecordMaterias>();

            foreach (var rm in rmData)
            {
                try
                {
                    recordMaterias.Add(new SheetRecordMaterias
                    {
                        Name = GetStringValueFromHeader(rm, headers, "Name"),
                        Character = GetStringValueFromHeader(rm, headers, "Character"),
                        Effect = GetStringValueFromHeader(rm, headers, "Effect"),
                        Realm = GetStringValueFromHeader(rm, headers, "Realm"),
                        UnlockCriteria = GetStringValueFromHeader(rm, headers, "Unlock Criteria"),
                        JPName = GetStringValueFromHeader(rm, headers, "Name (JP)"),
                        RMId = GetStringValueFromHeader(rm, headers, "ID")
                    });
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out Record Materia for {GetStringValueFromHeader(rm, headers, "Character")} due to bad data during update");
                    continue;
                }               
            }

            RecordMaterias = recordMaterias;
        }
        public void ParseBursts(IList<IList<object>> burstData, IList<object> headers)
        {
            var bursts = new List<SheetBursts>();

            foreach (var burst in burstData)
            {
                if (burst.Count() < 20)
                    continue;
                try
                {
                    bursts.Add(new SheetBursts
                    {
                        Name = GetStringValueFromHeader(burst, headers, "Name"),
                        Character = GetStringValueFromHeader(burst, headers, "Character"),
                        Effects = GetStringValueFromHeader(burst, headers, "Effects"),
                        Element = GetStringValueFromHeader(burst, headers, "Element"),
                        Formula = GetStringValueFromHeader(burst, headers, "Formula"),
                        JPName = GetStringValueFromHeader(burst, headers, "Name (JP)"),
                        Multiplier = GetStringValueFromHeader(burst, headers, "Multiplier"),
                        SB = GetStringValueFromHeader(burst, headers, "SB"),
                        Source = GetStringValueFromHeader(burst, headers, "Source"),
                        School = GetStringValueFromHeader(burst, headers, "School"),
                        Target = GetStringValueFromHeader(burst, headers, "Target"),
                        BurstId = GetStringValueFromHeader(burst, headers, "ID"),
                        Type = GetStringValueFromHeader(burst, headers, "Type"),
                        Time = GetStringValueFromHeader(burst, headers, "Time")
                    });
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out Burst for {GetStringValueFromHeader(burst, headers, "Character")} due to bad data during update");
                    continue;
                }
               
            }

            Bursts = bursts;
        }

        public void ParseUniqueEquipment(IList<IList<object>> equipmentData, IList<object> headers)
        {
            var equipments = new List<SheetUniqueEquipment>();

            foreach (var equip in equipmentData)
            {
                try
                {
                    string Col(string name) { var i = headers.IndexOf(name); return i >= 0 && i < equip.Count ? equip[i].ToString() : ""; }
                    equipments.Add(new SheetUniqueEquipment
                    {
                        Name = Col("Name"),
                        Character = Col("Character"),
                        Realm = Col("Realm"),
                        Season = Col("Season"),
                        Group = Col("Group"),
                        Type = Col("Type"),
                        Synergy = Col("Synergy"),
                        Combine = Col("Combine"),
                        Rarity = Col("Rarity"),
                        Level = Col("Level"),
                        Atk = Col("ATK"),
                        Def = Col("DEF"),
                        Mag = Col("MAG"),
                        Res = Col("RES"),
                        Mnd = Col("MND"),
                        Acc = Col("ACC"),
                        Eva = Col("EVA"),
                        FixedPassives = Col("Fixed Passive Effects"),
                        RandomPassives = Col("Random Passive Effects"),
                        Id = Col("ID")
                    });
                }
                catch (Exception)
                {
                    Console.WriteLine($"Throwing out Unique Equipment for {equip[headers.IndexOf("Character")]} due to bad data during update");
                    continue;
                }

            }

            UniqueEquipment = equipments;
        }

        public void ParseUniqueEquipmentSets(IList<IList<object>> equipmentData, IList<object> headers)
        {
            var equipments = new List<SheetUniqueEquipmentSets>();

            foreach (var equip in equipmentData)
            {
                try
                {
                    equipments.Add(new SheetUniqueEquipmentSets
                    {
                        Character = GetStringValueFromHeader(equip, headers, "Character"),
                        Realm = GetStringValueFromHeader(equip, headers, "Realm"),
                        Season = GetStringValueFromHeader(equip, headers, "Season"),
                        Group = GetStringValueFromHeader(equip, headers, "Group"),
                        TwoSetBonus = GetStringValueFromHeader(equip, headers, "Set Bonus (2 Piece)"),
                        ThreeSetBonus = GetStringValueFromHeader(equip, headers, "Set Bonus (3 Piece)")
                    });
                }
                catch (Exception)
                {
                    Console.WriteLine($"Throwing out Unique Equipment Set for {GetStringValueFromHeader(equip, headers, "Character")} due to bad data during update");
                    continue;
                }

            }

            UniqueEquipmentSets = equipments;
        }

        public void ParseGuardians(IList<IList<object>> guardianData, IList<object> headers)
        {
            var guardians = new List<SheetGuardianSummons>();

            foreach (var guardian in guardianData)
            {
                if (guardian.Count() < 20)
                    continue;
                try
                {
                    guardians.Add(new SheetGuardianSummons
                    {
                        Name = GetStringValueFromHeader(guardian, headers, "Name"),
                        Character = GetStringValueFromHeader(guardian, headers, "Character"),
                        Effects = GetStringValueFromHeader(guardian, headers, "Effects"),
                        Element = GetStringValueFromHeader(guardian, headers, "Element"),
                        Formula = GetStringValueFromHeader(guardian, headers, "Formula"),
                        JPName = GetStringValueFromHeader(guardian, headers, "Name (JP)"),
                        Multiplier = GetStringValueFromHeader(guardian, headers, "Multiplier"),
                        SB = GetStringValueFromHeader(guardian, headers, "SB"),
                        Source = GetStringValueFromHeader(guardian, headers, "Source"),
                        School = GetStringValueFromHeader(guardian, headers, "School"),
                        GuardianSlot = GetStringValueFromHeader(guardian, headers, "Guardian Ability Slot"),
                        Target = GetStringValueFromHeader(guardian, headers, "Target"),
                        GuardianId = GetStringValueFromHeader(guardian, headers, "ID"),
                        Type = GetStringValueFromHeader(guardian, headers, "Type"),
                        Time = GetStringValueFromHeader(guardian, headers, "Time")
                    });
                }
                catch (Exception)
                {
                    Console.WriteLine($"Throwing out guardian for {GetStringValueFromHeader(guardian, headers, "Character")} due to bad data during update");
                    continue;
                }
            }

            GuardianSummons = guardians;
        }

        public void ParseBraves(IList<IList<object>> braveData, IList<object> headers)
        {
            var braves = new List<SheetBraves>();

            foreach (var brave in braveData)
            {
                if (brave.Count() < 22)
                    continue;

                try
                {
                    braves.Add(new SheetBraves
                    {
                        Name = GetStringValueFromHeader(brave, headers, "Name"),
                        Character = GetStringValueFromHeader(brave, headers, "Character"),
                        Effects = GetStringValueFromHeader(brave, headers, "Effects"),
                        Element = GetStringValueFromHeader(brave, headers, "Element"),
                        Formula = GetStringValueFromHeader(brave, headers, "Formula"),
                        JPName = GetStringValueFromHeader(brave, headers, "Name (JP)"),
                        Multiplier = GetStringValueFromHeader(brave, headers, "Multiplier"),
                        SB = GetStringValueFromHeader(brave, headers, "SB"),
                        Source = GetStringValueFromHeader(brave, headers, "Source"),
                        School = GetStringValueFromHeader(brave, headers, "School"),
                        BraveCondition = GetStringValueFromHeader(brave, headers, "Brave Condition"),
                        BraveLevel = GetStringValueFromHeader(brave, headers, "Brave"),
                        Target = GetStringValueFromHeader(brave, headers, "Target"),
                        BraveId = GetStringValueFromHeader(brave, headers, "ID"),
                        Type = GetStringValueFromHeader(brave, headers, "Type"),
                        Time = GetStringValueFromHeader(brave, headers, "Time")
                    });
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out Brave for {GetStringValueFromHeader(brave, headers, "Character")} due to bad data during update");
                    continue;
                }
            }

            Braves = braves;
        }
        public void ParseEvents(IList<IList<object>> eventData, IList<object> headers)
        {
            var events = new List<SheetEvents>();

            foreach (var sheetEvent in eventData)
            {
                try
                {
                    DateTime.TryParse(GetStringValueFromHeader(sheetEvent, headers, "GL Date"), out var glDate);
                    DateTime.TryParse(GetStringValueFromHeader(sheetEvent, headers, "JP Date"), out var jpDate);

                    events.Add(new SheetEvents
                    {
                        EventName = GetStringValueFromHeader(sheetEvent, headers, "Event Name"),
                        GLDate = glDate,
                        JPDate = jpDate
                    });
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out Event for {GetStringValueFromHeader(sheetEvent, headers, "Event Name")} due to bad data during update");
                    continue;
                }
            }

            Events = events;
        }
        public void ParseSynchros(IList<IList<object>> synchroData, IList<object> headers)
        {
            var synchros = new List<SheetSynchros>();

            foreach (var synchro in synchroData)
            {
                if (synchro.Count() < 20)
                    continue;

                try
                {
                    synchros.Add(new SheetSynchros
                    {
                        Name = GetStringValueFromHeader(synchro, headers, "Name"),
                        Character = GetStringValueFromHeader(synchro, headers, "Character"),
                        Effects = GetStringValueFromHeader(synchro, headers, "Effects"),
                        Element = GetStringValueFromHeader(synchro, headers, "Element"),
                        Formula = GetStringValueFromHeader(synchro, headers, "Formula"),
                        JPName = GetStringValueFromHeader(synchro, headers, "Name (JP)"),
                        Multiplier = GetStringValueFromHeader(synchro, headers, "Multiplier"),
                        SB = GetStringValueFromHeader(synchro, headers, "SB"),
                        Source = GetStringValueFromHeader(synchro, headers, "Source"),
                        School = GetStringValueFromHeader(synchro, headers, "School"),
                        SynchroCondition = GetStringValueFromHeader(synchro, headers, "Synchro Condition"),
                        SynchroConditionId = GetStringValueFromHeader(synchro, headers, "Synchro Condition ID"),
                        Target = GetStringValueFromHeader(synchro, headers, "Target"),
                        SynchroId = GetStringValueFromHeader(synchro, headers, "ID"),
                        Type = GetStringValueFromHeader(synchro, headers, "Type"),
                        SynchroSlot = GetStringValueFromHeader(synchro, headers, "Synchro Ability Slot"),
                        Time = GetStringValueFromHeader(synchro, headers, "Time")
                    });
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out Synchro for {GetStringValueFromHeader(synchro, headers, "Character")} due to bad data during update");
                    continue;
                }
                
            }
            Synchros = synchros;
        }
        public void ParseOthers(IList<IList<object>> otherData, IList<object> headers)
        {
            var others = new List<SheetOthers>();

            foreach (var other in otherData.Where(x => x.Count() >= 18))
            {
                try
                {
                    others.Add(new SheetOthers
                    {
                        Name = GetStringValueFromHeader(other, headers, "Name"),
                        SB = GetStringValueFromHeader(other, headers, "SB"),
                        Effects = GetStringValueFromHeader(other, headers, "Effects"),
                        Element = GetStringValueFromHeader(other, headers, "Element"),
                        School = GetStringValueFromHeader(other, headers, "School"),
                        OtherId = GetStringValueFromHeader(other, headers, "ID"),
                        Source = GetStringValueFromHeader(other, headers, "Source"),
                        Multiplier = GetStringValueFromHeader(other, headers, "Multiplier"),
                        Formula = GetStringValueFromHeader(other, headers, "Formula"),
                        SourceType = GetStringValueFromHeader(other, headers, "Source Type"),
                        Target = GetStringValueFromHeader(other, headers, "Target"),
                        Type = GetStringValueFromHeader(other, headers, "Type"),
                        Time = GetStringValueFromHeader(other, headers, "Time"),
                    });
                }
                catch (Exception)
                {
                    Console.WriteLine($"Throwing out Other for {GetStringValueFromHeader(other, headers, "Character")} due to bad data during update");
                    continue;
                }
            }
            Others = others;
        }
        public void ParseStatus(IList<IList<object>> statusData, IList<object> headers)
        {
            var statuses = new List<SheetStatus>();

            foreach (var status in statusData.Where(x => x.Count() >= 6))
            {
                try
                {
                    statuses.Add(new SheetStatus
                    {
                        DefaultDuration = GetStringValueFromHeader(status, headers, "Default Duration"),
                        Effects = GetStringValueFromHeader(status, headers, "Effects"),
                        ExclusiveStatus = GetStringValueFromHeader(status, headers, "Exclusive Status"),
                        Notes = GetStringValueFromHeader(status, headers, "Notes"),
                        Name = GetStringValueFromHeader(status, headers, "Common Name"),
                        StatusId = GetStringValueFromHeader(status, headers, "ID")
                    });
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out Status {GetStringValueFromHeader(status, headers, "Common Name")} due to bad data during update");
                    continue;
                }
            }

            Statuses = statuses;
        }
        public void ParseSoulbreaks(IList<IList<object>> soulbreakData, IList<object> headers)
        {
            var soulbreaks = new List<SheetSoulbreaks>();

            foreach (var soulbreak in soulbreakData.Where(x => x.Count() >= 19))
            {
                try
                {
                    string Col(string name) { var i = headers.IndexOf(name); return i >= 0 && i < soulbreak.Count ? soulbreak[i].ToString() : ""; }
                    var newSoulbreak = new SheetSoulbreaks
                    {
                        Name = Col("Name"),
                        Anima = Col("Anima"),
                        Character = Col("Character"),
                        Effects = Col("Effects"),
                        Element = Col("Element"),
                        Formula = Col("Formula"),
                        JPName = Col("Name (JP)"),
                        Multiplier = Col("Multiplier"),
                        Points = Col("Points"),
                        Realm = Col("Realm"),
                        Relic = Col("Relic"),
                        SoulbreakBonus = Col("Mastery Bonus"),
                        HoningEffects = Col("Honing Effects"),
                        SoulbreakVersion = Col("SB Ver"),
                        SoulbreakId = Col("ID"),
                        Target = Col("Target"),
                        Tier = Col("Tier"),
                        Type = Col("Type"),
                        Time = Col("Time")
                    };

                    if (newSoulbreak.Name.Length == 0)
                        continue;
                        
                    soulbreaks.Add(newSoulbreak);
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out Soulbreak for {soulbreak[headers.IndexOf("Character")]} due to bad data during update");
                    continue;
                }
                
            }
            Soulbreaks = soulbreaks;
        }

        public void ParseLimitBreaks(IList<IList<object>> limitData, IList<object> headers)
        {
            var limits = new List<SheetLimitBreaks>();

            foreach (var limit in limitData.Where(x => x.Count() >= 19))
            {
                try
                {
                    limits.Add(new SheetLimitBreaks
                    {
                        Name = GetStringValueFromHeader(limit, headers, "Name"),
                        Character = GetStringValueFromHeader(limit, headers, "Character"),
                        Effects = GetStringValueFromHeader(limit, headers, "Effects"),
                        Element = GetStringValueFromHeader(limit, headers, "Element"),
                        Formula = GetStringValueFromHeader(limit, headers, "Formula"),
                        JPName = GetStringValueFromHeader(limit, headers, "Name (JP)"),
                        Multiplier = GetStringValueFromHeader(limit, headers, "Multiplier"),
                        Minimum = GetStringValueFromHeader(limit, headers, "Minimum LB Points"),
                        Realm = GetStringValueFromHeader(limit, headers, "Realm"),
                        Relic = GetStringValueFromHeader(limit, headers, "Relic"),
                        LimitBonus = GetStringValueFromHeader(limit, headers, "Limit Break Bonus"),
                        ID = GetStringValueFromHeader(limit, headers, "ID"),
                        Target = GetStringValueFromHeader(limit, headers, "Target"),
                        Tier = GetStringValueFromHeader(limit, headers, "Tier"),
                        Type = GetStringValueFromHeader(limit, headers, "Type"),
                        Time = GetStringValueFromHeader(limit, headers, "Time"),
                    });
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out limit break for {GetStringValueFromHeader(limit, headers, "Character")} due to bad data during update");
                    continue;
                }
            }
            LimitBreaks = limits;
        }

        public void ParseMagicites(IList<IList<object>> magiciteData, IList<object> headers)
        {
            var magicites = new List<SheetMagicites>();

            foreach (var magicite in magiciteData.Where(x => x.Count() >= 56))
            {
                try
                {
                    magicites.Add(new SheetMagicites
                    {
                        Name = GetStringValueFromHeader(magicite, headers, "Name"),
                        JPName = GetStringValueFromHeader(magicite, headers, "Name (JP)"),
                        Effects = GetStringValueFromHeader(magicite, headers, "Effects"),
                        Element = GetStringValueFromHeader(magicite, headers, "Element"),
                        Formula = GetStringValueFromHeader(magicite, headers, "Formula"),
                        MagiciteId = GetStringValueFromHeader(magicite, headers, "ID"),
                        MagiciteUltra = GetStringValueFromHeader(magicite, headers, "Magicite Ultra Skill"),
                        Multiplier = GetStringValueFromHeader(magicite, headers, "Multiplier"),
                        Rarity = GetIntValueFromHeader(magicite, headers, "Rarity"),
                        UltraElement = GetStringValueFromHeader(magicite, headers, "Ultra Skill Element"),
                        Realm = GetStringValueFromHeader(magicite, headers, "Realm"),
                        Type = GetStringValueFromHeader(magicite, headers, "Type"),
                        Time = GetStringValueFromHeader(magicite, headers, "Time"),
                        Passives = ParseMagicitePassives(magicite, headers)

                    });
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out magicite for {GetStringValueFromHeader(magicite, headers, "Name")} due to bad data during update");
                    continue;
                }
            }

            Magicites = magicites;
        }

        public Dictionary<string, int> ParseMagicitePassives(IList<object> magicite, IList<object> headers)
        {
            var passives = new Dictionary<string, int>();

            // Each "Passive N" column is followed by its level in a column headed "N".
            // Unused slots hold placeholders like "[Inheritance Slot]" with a level of "-" or blank.
            for (var i = 1; i <= 12; i++)
            {
                var passive = GetStringValueFromHeader(magicite, headers, $"Passive {i}").Trim();
                var level = GetStringValueFromHeader(magicite, headers, i.ToString()).Trim();

                if (passive == "" || passive.StartsWith("[") || passives.ContainsKey(passive))
                {
                    continue;
                }

                if (Int32.TryParse(level, out var parsedLevel))
                {
                    passives.Add(passive, parsedLevel);
                }
                else
                {
                    Console.WriteLine($"Throwing out magicite passive {passive} due to bad level '{level}' during update");
                }
            }

            return passives;
        }

        public string GetStringValueFromHeader(IList<object> item, IList<object> headers, string headerValue)
        {
            var i = headers.IndexOf(headerValue);
            return i >= 0 && i < item.Count ? item[i].ToString() : "";
        }

        public int GetIntValueFromHeader(IList<object> item, IList<object> headers, string headerValue)
        {
            var i = headers.IndexOf(headerValue);
            if (i < 0 || i >= item.Count) return 0;
            return Int32.TryParse(item[i].ToString(), out var val) ? val : 0;
        }
        public void ParseAbilities(IList<IList<object>> abilityData, IList<object> headers)
        {
            var abilities = new List<SheetAbilities>();

            foreach (var ability in abilityData)
            {
                try
                {
                    var newAbility = new SheetAbilities
                    {
                        Name = GetStringValueFromHeader(ability, headers, "Name"),
                        School = GetStringValueFromHeader(ability, headers, "School"),
                        SB = GetStringValueFromHeader(ability, headers, "SB"),
                        ID = GetStringValueFromHeader(ability, headers, "ID"),
                        AutoTarget = GetStringValueFromHeader(ability, headers, "Auto Target"),
                        Effects = GetStringValueFromHeader(ability, headers, "Effects"),
                        Element = GetStringValueFromHeader(ability, headers, "Element"),
                        Formula = GetStringValueFromHeader(ability, headers, "Formula"),
                        JPName = GetStringValueFromHeader(ability, headers, "Name (JP)"),
                        Max = GetStringValueFromHeader(ability, headers, "Max"),
                        Multiplier = GetStringValueFromHeader(ability, headers, "Multiplier"),
                        Rarity = GetStringValueFromHeader(ability, headers, "Rarity"),
                        Target = GetStringValueFromHeader(ability, headers, "Target"),
                        Time = GetStringValueFromHeader(ability, headers, "Time"),
                        Type = GetStringValueFromHeader(ability, headers, "Type"),
                        Uses = GetStringValueFromHeader(ability, headers, "Uses"),
                        IntroducingEventName = GetStringValueFromHeader(ability, headers, "Introducing Event"),
                        OrbsRequired = new Dictionary<string, string>(),
                        OrbCosts = new Dictionary<string, string>()
                    };

                    //Orb Required 1-4
                    for (int i = 1; i <= 4; i++)
                    {
                        var orbReq = GetStringValueFromHeader(ability, headers, $"Orb {i} Required");

                        if (orbReq != String.Empty && orbReq != null)
                        {
                            newAbility.OrbsRequired.Add($"{i}", orbReq);
                        }

                        //Ranks 1-5
                        for (int x = 1; x <= 5; x++)
                        {
                            var orbCost = GetStringValueFromHeader(ability, headers, $"{i}-R{x}");

                            if (orbCost != string.Empty && orbCost != null && orbCost != "0")
                            {
                                newAbility.OrbCosts.Add($"{i}-R{x}", orbCost);
                            }
                        }
                    }

                    abilities.Add(newAbility);
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out ability {GetStringValueFromHeader(ability, headers, "Name")} due to bad data during update");
                    continue;
                }
            }

            this.Abilities = abilities;
        }

        public void ParseHeroAbilities(IList<IList<object>> abilityData, IList<object> headers)
        {
            var abilities = new List<SheetHeroAbilities>();

            foreach (var ability in abilityData)
            {
                try
                {
                    var newAbility = new SheetHeroAbilities
                    {
                        Character = GetStringValueFromHeader(ability, headers, "Character"),
                        Name = GetStringValueFromHeader(ability, headers, "Name"),
                        HAVersion = GetStringValueFromHeader(ability, headers, "HA Ver"),
                        Type = GetStringValueFromHeader(ability, headers, "Type"),
                        Target = GetStringValueFromHeader(ability, headers, "Target"),
                        Formula = GetStringValueFromHeader(ability, headers, "Formula"),
                        Multiplier = GetStringValueFromHeader(ability, headers, "Multiplier"),
                        Element = GetStringValueFromHeader(ability, headers, "Element"),
                        Time = GetStringValueFromHeader(ability, headers, "Time"),
                        Effects = GetStringValueFromHeader(ability, headers, "Effects"),
                        Counter = GetStringValueFromHeader(ability, headers, "Counter"),
                        AutoTarget = GetStringValueFromHeader(ability, headers, "Auto Target"),
                        SB = GetStringValueFromHeader(ability, headers, "SB"),
                        Uses = GetStringValueFromHeader(ability, headers, "Uses"),
                        Max = GetStringValueFromHeader(ability, headers, "Max"),
                        School = GetStringValueFromHeader(ability, headers, "School"),
                        JPName = GetStringValueFromHeader(ability, headers, "Name (JP)"),
                        ID = GetStringValueFromHeader(ability, headers, "ID"),
                        OrbsRequired = new Dictionary<string, string>(),
                        OrbCosts = new Dictionary<string, string>()
                    };

                    //Orb Required 1-4
                    for (int i = 1; i <= 3; i++)
                    {
                        var orbReq = GetStringValueFromHeader(ability, headers, $"Orb {i} Required");

                        if (orbReq != String.Empty && orbReq != null)
                        {
                            newAbility.OrbsRequired.Add($"{i}", orbReq);
                        }

                        //Ranks 1-5
                        for (int x = 1; x <= 5; x++)
                        {
                            var orbCost = GetStringValueFromHeader(ability, headers, $"{i}-R{x}");

                            if (orbCost != string.Empty && orbCost != null && orbCost != "0")
                            {
                                newAbility.OrbCosts.Add($"{i}-R{x}", orbCost);
                            }
                        }
                    }

                    abilities.Add(newAbility);
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out ability {GetStringValueFromHeader(ability, headers, "Name")} due to bad data during update");
                    continue;
                }
            }

            this.HeroAbilities = abilities;
        }        
        public void ParseZenithAbilities(IList<IList<object>> abilityData, IList<object> headers)
        {
            var abilities = new List<SheetZenithAbilities>();

            foreach (var ability in abilityData)
            {
                try
                {
                    var newAbility = new SheetZenithAbilities
                    {
                        Name = GetStringValueFromHeader(ability, headers, "Name"),
                        School = GetStringValueFromHeader(ability, headers, "School"),
                        SB = GetStringValueFromHeader(ability, headers, "SB"),
                        ID = GetStringValueFromHeader(ability, headers, "ID"),
                        AutoTarget = GetStringValueFromHeader(ability, headers, "Auto Target"),
                        Effects = GetStringValueFromHeader(ability, headers, "Effects"),
                        Multiplier = GetStringValueFromHeader(ability, headers, "Multiplier"),
                        Element = GetStringValueFromHeader(ability, headers, "Element"),
                        Formula = GetStringValueFromHeader(ability, headers, "Formula"),
                        JPName = GetStringValueFromHeader(ability, headers, "Name (JP)"),
                        Target = GetStringValueFromHeader(ability, headers, "Target"),
                        Time = GetStringValueFromHeader(ability, headers, "Time"),
                        Type = GetStringValueFromHeader(ability, headers, "Type"),
                        Character = GetStringValueFromHeader(ability, headers, "Character"),
                        Source = GetStringValueFromHeader(ability, headers, "Source"),
                        SoulbreakVersion = GetStringValueFromHeader(ability, headers, "SB Ver")
                    };

                    if (newAbility.Source.Length == 0 || newAbility.Name.Length == 0)
                        continue;


                    abilities.Add(newAbility);
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out zenith ability {GetStringValueFromHeader(ability, headers, "Name")} due to bad data during update");
                    continue;
                }
            }

            this.ZenithAbilities = abilities;
        }

        public void ParseExtraAbilities(IList<IList<object>> abilityData, IList<object> headers)
        {
            var abilities = new List<SheetExtraAbilities>();

            foreach (var ability in abilityData)
            {
                try
                {
                    var newAbility = new SheetExtraAbilities
                    {
                        Name = GetStringValueFromHeader(ability, headers, "Name"),
                        School = GetStringValueFromHeader(ability, headers, "School"),
                        SB = GetStringValueFromHeader(ability, headers, "SB"),
                        ID = GetStringValueFromHeader(ability, headers, "ID"),
                        AutoTarget = GetStringValueFromHeader(ability, headers, "Auto Target"),
                        Effects = GetStringValueFromHeader(ability, headers, "Effects"),
                        Counter = GetStringValueFromHeader(ability, headers, "Counter"),
                        Multiplier = GetStringValueFromHeader(ability, headers, "Multiplier"),
                        Element = GetStringValueFromHeader(ability, headers, "Element"),
                        Formula = GetStringValueFromHeader(ability, headers, "Formula"),
                        JPName = GetStringValueFromHeader(ability, headers, "Name (JP)"),
                        Target = GetStringValueFromHeader(ability, headers, "Target"),
                        Time = GetStringValueFromHeader(ability, headers, "Time"),
                        Type = GetStringValueFromHeader(ability, headers, "Type"),
                        Character = GetStringValueFromHeader(ability, headers, "Character"),
                        Source = GetStringValueFromHeader(ability, headers, "Source"),
                        SoulbreakVersion = GetStringValueFromHeader(ability, headers, "SB Ver")
                    };

                    if (newAbility.Source.Length == 0 || newAbility.Name.Length == 0)
                        continue;

                    abilities.Add(newAbility);
                }
                catch (Exception)
                {
                    Console.WriteLine($"Throwing out extra ability {GetStringValueFromHeader(ability, headers, "Name")} due to bad data during update");
                    continue;
                }
            }

            this.ExtraAbilities = abilities;
        }

        public void ParseCrystalForceAbilities(IList<IList<object>> abilityData, IList<object> headers)
        {
            var abilities = new List<SheetCrystalForceAbilities>();

            foreach (var ability in abilityData)
            {
                try
                {
                    var newAbility = new SheetCrystalForceAbilities
                    {
                        Name = GetStringValueFromHeader(ability, headers, "Name"),
                        School = GetStringValueFromHeader(ability, headers, "School"),
                        SB = GetStringValueFromHeader(ability, headers, "SB"),
                        ID = GetStringValueFromHeader(ability, headers, "ID"),
                        AutoTarget = GetStringValueFromHeader(ability, headers, "Auto Target"),
                        Effects = GetStringValueFromHeader(ability, headers, "Effects"),
                        Multiplier = GetStringValueFromHeader(ability, headers, "Multiplier"),
                        Element = GetStringValueFromHeader(ability, headers, "Element"),
                        Formula = GetStringValueFromHeader(ability, headers, "Formula"),
                        JPName = GetStringValueFromHeader(ability, headers, "Name (JP)"),
                        Target = GetStringValueFromHeader(ability, headers, "Target"),
                        Time = GetStringValueFromHeader(ability, headers, "Time"),
                        Type = GetStringValueFromHeader(ability, headers, "Type"),
                        Character = GetStringValueFromHeader(ability, headers, "Character"),
                        Source = GetStringValueFromHeader(ability, headers, "Source"),
                        SoulbreakVersion = GetStringValueFromHeader(ability, headers, "SB Ver")
                    };


                    abilities.Add(newAbility);
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out Crystal Force ability {GetStringValueFromHeader(ability, headers, "Name")} for {GetStringValueFromHeader(ability, headers, "Character")} due to bad data during update");
                    continue;
                }
            }

            this.CrystalForceAbilities = abilities;
        }        

        public void ParseEternalForces(IList<IList<object>> forceData, IList<object> headers)
        {
            var forces = new List<SheetEternalForces>();

            foreach (var force in forceData)
            {
                string Col(string name) => GetStringValueFromHeader(force, headers, name);

                if (Col("Name").Length == 0)
                    continue;

                forces.Add(new SheetEternalForces
                {
                    Character = Col("Character"),
                    SoulbreakVersion = Col("SB Ver"),
                    Name = Col("Name"),
                    Force = Col("Force"),
                    ForceVersion = Col("EF Ver"),
                    Target = Col("Target"),
                    Effects = Col("Effects"),
                    ReplaceAttackName = Col("Replace Attack Name"),
                    ReplaceAttackId = Col("Replace Attack ID"),
                    ReplaceAttackUses = Col("Replace Attack Uses"),
                    ReplaceDefendName = Col("Replace Defend Name"),
                    ReplaceDefendId = Col("Replace Defend ID"),
                    ReplaceDefendUses = Col("Replace Defend Uses"),
                    JPName = Col("Name (JP)"),
                    ID = Col("ID")
                });
            }

            EternalForces = forces;
        }

        public void ParseCharacters(IList<IList<object>> characterData, IList<Object> headers)
        {
            var characters = new List<SheetCharacters>();
            foreach (var character in characterData.Where(x => x.Count >= 104))
            {
                try
                {
                    int StatCol(string name) { var v = GetStringValueFromHeader(character, headers, name); return v != "?" && v != "" ? (Int32.TryParse(v, out var n) ? n : 0) : 0; }
                    characters.Add(new SheetCharacters
                    {
                        Realm = GetStringValueFromHeader(character, headers, "Realm"),
                        Name = GetStringValueFromHeader(character, headers, "Name"),
                        BaseAtk = StatCol("ATK - 99"),
                        BaseAcc = StatCol("ACC - 99"),
                        BaseSpd = StatCol("SPD - 99"),
                        BaseDef = StatCol("DEF - 99"),
                        BaseEva = StatCol("EVA - 99"),
                        BaseHp = StatCol("HP - 99"),
                        BaseMag = StatCol("MAG - 99"),
                        BaseMnd = StatCol("MND - 99"),
                        BaseRes = StatCol("RES - 99"),
                        CharacterId = GetStringValueFromHeader(character, headers, "ID"),
                        Skills = ParseCharacterSkills(character, headers),
                        Equipment = ParseCharacterEquipment(character, headers)
                    });
                }
                catch(Exception)
                {
                    Console.WriteLine($"Throwing out character {GetStringValueFromHeader(character, headers, "Name")} due to bad data during update");
                    continue;
                }
            }

            this.Characters = characters;
        }

        public Dictionary<string, string> ParseCharacterSkills(IList<Object> character, IList<object> headers)
        {
            var skills = new Dictionary<string, string>();

            var skillList = new List<string>()
            {   "Black Magic", "White Magic", "Combat", "Support", "Celerity", "Summoning",
                "Spellblade", "Dragoon", "Monk", "Thief", "Knight", "Samurai","Ninja","Bard",
                "Dancer","Machinist", "Darkness", "Sharpshooter", "Witch", "Heavy"
            };


            foreach (var skill in skillList)
            {
                // "3 (4)" means level 3, or 4 after the record dive. "(4)" means dive only.
                var characterSkill = GetStringValueFromHeader(character, headers, skill).Trim();
                if (characterSkill != "")
                {
                    if (characterSkill == "5" && Constants.Constants.nightmareEnhancedSkills.Contains(skill))
                    {
                        characterSkill = "6";
                    }
                    skills.Add(skill, characterSkill);
                }
            }
            return skills;
        }
        public List<string> ParseCharacterEquipment(IList<object> character, IList<object> headers)
        {
            var equipments = new List<string>();

            var equipmentList = new List<string>()
            {
                "Dagger", "Sword", "Katana", "Axe", "Hammer", "Spear", "Fist", "Rod", "Staff",
                "Bow", "Instrument", "Whip", "Thrown", "Gun", "Book", "Blitzball","Hairpin",
                "Gun-arm", "Gambling Gear", "Doll", "Keyblade", "Shield", "Hat",
                "Helm", "Light Armor", "Heavy Armor", "Robe", "Bracer", "Accessory"
            };

            foreach (var equipment in equipmentList)
            {
                // "(✓)" means the equipment is unlocked by the record dive.
                var mark = GetStringValueFromHeader(character, headers, equipment);
                if (mark == "✓" || mark == "(✓)")
                {
                    equipments.Add(equipment);
                }
            }
            return equipments;
        }
    }
}
