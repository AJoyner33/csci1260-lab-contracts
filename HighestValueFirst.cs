using System;
using System.Collections.Generic;
using System.Text;

namespace LabContracts
{
    /// <summary>
    /// Orders ShelfCount records by ValueOnHand, largest first, using the natural order to break ties.
    /// Lives outside ShelfCount so the caller can choose it at the call site.
    /// </summary>
    public class HighestValueFirst : IComparer<ShelfCount>
    {
        /// <summary>Negative when a should print before b: the larger value comes first.</summary>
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

            if (a.ValueOnHand != b.ValueOnHand)
            {
                return b.ValueOnHand.CompareTo(a.ValueOnHand);
            }
            return a.CompareTo(b);
        }
    }
}

