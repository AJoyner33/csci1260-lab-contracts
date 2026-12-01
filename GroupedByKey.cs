using System;
using System.Collections.Generic;
using System.Text;

namespace LabContracts
{
    /// <summary>
    /// Groups ShelfCount records by aisle, then highest value first within each aisle, then by slot.
    /// Lives outside ShelfCount so the caller can choose it at the call site.
    /// </summary>
    public class GroupedByKey : IComparer<ShelfCount>
    {
        /// <summary>Compares aisle (ordinal, ascending), then value (descending), then slot (ascending).</summary>
        public int Compare(ShelfCount? a, ShelfCount? b)
        {
            if (a == null && b == null)
            {
                return 0;
            }
            if (a == null)
            {
                return -1;
            }
            if (b == null)
            {
                return 1;
            }

            int byAisle = string.Compare(a.Aisle, b.Aisle, System.StringComparison.Ordinal);
            if (byAisle != 0)
            {
                return byAisle;
            }

            int byValue = b.ValueOnHand.CompareTo(a.ValueOnHand);
            if (byValue != 0)
            {
                return byValue;
            }

            return a.Slot.CompareTo(b.Slot);
        }
    }
}

