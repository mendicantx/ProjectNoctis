using ProjectNoctis.Domain.Repository.Interfaces;
using ProjectNoctis.Domain.SheetDatabase;
using ProjectNoctis.Domain.SheetDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectNoctis.Domain.Repository.Concrete
{
    public class EternalForceRepository : IEternalForceRepository
    {
        private readonly IFfrkSheetContext dbContext;

        public EternalForceRepository(IFfrkSheetContext ffrkSheetContext)
        {
            this.dbContext = ffrkSheetContext;
        }

        // The Eternal Force tab has no Source column. Its Name is the soul break's name.
        public List<SheetEternalForces> GetEternalForcesByCharacterAndSoulbreak(string character, string soulbreak)
        {
            return dbContext.EternalForces
                .Where(x => string.Equals(x.Character.Trim(), character.Trim(), StringComparison.OrdinalIgnoreCase)
                    && string.Equals(x.Name.Trim(), soulbreak.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
