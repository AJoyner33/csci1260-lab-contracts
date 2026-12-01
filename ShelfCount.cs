using System;
using System.Collections.Generic;
using System.Text;

namespace LabContracts
{
    /// <summary>
    /// One count of one slot on one aisle, plus the dollar value the clerk found.
    /// Two counts are the same record when aisle and slot match; the measured value is never part of equality.
    /// </summary>
    public class ShelfCount : IEquatable<ShelfCount>, IComparable<ShelfCount>
    {
        private string aisle;
        private int slot;
        private double valueOnHand;

        /// <summary>Aisle name, such as DAIRY (key field one).</summary>
        public string Aisle { get { return aisle; } }

        /// <summary>Slot number on the aisle (key field two).</summary>
        public int Slot { get { return slot; } }

        /// <summary>Dollar value found on the shelf (the measurement, not part of the key).</summary>
        public double ValueOnHand { get { return valueOnHand; } }

        public ShelfCount(string aisle, int slot, double valueOnHand)
        {
            this.aisle = aisle;
            this.slot = slot;
            this.valueOnHand = valueOnHand;
        }

        /// <summary>
        /// Typed equality from IEquatable: true when Aisle (ordinal) and Slot match. ValueOnHand is ignored.
        /// </summary>
        public bool Equals(ShelfCount? other)
        {
            if (other == null)
            {
                return false;
            }
            return string.Equals(Aisle, other.Aisle, StringComparison.Ordinal) && Slot == other.Slot;
        }

        /// <summary>
        /// Overrides the inherited object.Equals and hands the work to the typed version.
        /// </summary>
        public override bool Equals(object? obj)
        {
            return Equals(obj as ShelfCount);
        }

        /// <summary>
        /// Hash code built from exactly the fields Equals uses, so equal records always share a hash code.
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(Aisle, Slot);
        }

        /// <summary>
        /// Natural order: aisle (ordinal) first, then slot. Returns 0 in exactly the cases Equals is true.
        /// </summary>
        public int CompareTo(ShelfCount? other)
        {
            if (other == null)
            {
                return 1;
            }
            int byAisle = string.Compare(Aisle, other.Aisle, StringComparison.Ordinal);
            if (byAisle != 0)
            {
                return byAisle;
            }
            return Slot.CompareTo(other.Slot);
        }

        /// <summary>One-line text such as "DAIRY  #3    21.50".</summary>
        public override string ToString()
        {
            return string.Format("{0,-6} #{1} {2,8:N2}", Aisle, Slot, ValueOnHand);
        }
    }
}
