using ProjectNoctis.Domain.Repository.Interfaces;
using ProjectNoctis.Domain.SheetDatabase;
using ProjectNoctis.Domain.SheetDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectNoctis.Domain.Repository.Concrete
{
    public class ExtraAbilityRepository : IExtraAbilityRepository
    {
        private readonly IFfrkSheetContext dbContext;

        public ExtraAbilityRepository(IFfrkSheetContext ffrkSheetContext)
        {
            this.dbContext = ffrkSheetContext;
        }

        public List<SheetExtraAbilities> GetExtraAbilityBySoulbreakName(string soulBreakName)
        {
            var abilities = dbContext.ExtraAbilities.Where(x => x.Source.ToLower().Trim() == soulBreakName.ToLower().Trim()).ToList();
            return abilities;
        }
    }
}
