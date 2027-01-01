namespace ProjectNoctis.Domain.SheetDatabase.Models
{
    /// <summary>
    /// A row of the Eternal Force tab: what an Eternal soul break gives from the start of battle.
    /// What it gives when triggered is in the Soul Breaks tab.
    /// </summary>
    public class SheetEternalForces
    {
        public string Character { get; set; }
        public string SoulbreakVersion { get; set; }
        public string Name { get; set; }
        public string Force { get; set; }
        public string ForceVersion { get; set; }
        public string Target { get; set; }
        public string Effects { get; set; }
        public string ReplaceAttackName { get; set; }
        public string ReplaceAttackId { get; set; }
        public string ReplaceAttackUses { get; set; }
        public string ReplaceDefendName { get; set; }
        public string ReplaceDefendId { get; set; }
        public string ReplaceDefendUses { get; set; }
        public string JPName { get; set; }
        public string ID { get; set; }
    }
}
