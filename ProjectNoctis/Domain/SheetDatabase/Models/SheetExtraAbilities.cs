using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectNoctis.Domain.SheetDatabase.Models
{
    public class SheetExtraAbilities
    {
        public string Character { get; set; }
        public string Source { get; set; }
        public string SoulbreakVersion { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Target { get; set; }
        public string Formula { get; set; }
        public string Multiplier { get; set; }
        public string Element { get; set; }
        public string Time { get; set; }
        public string Effects { get; set; }
        public string Counter { get; set; }
        public string AutoTarget { get; set; }
        public string SB { get; set; }
        public string School { get; set; }
        public string JPName { get; set; }
        public string ID { get; set; }
        public string AbilityImage
        {
            get
            {
                // return $"{Constants.Constants.ffrkImageBaseUrl}ability/{ID}/{ID}_128.png";
                return "https://cdn-image.pf.dena.com/fa9c327e33426cd5e3dff097aa3feee754c90f9a/1/84779325-9e6d-30fa-9b9c-22e7921e8d10.png";
            }
        }
    }
}
