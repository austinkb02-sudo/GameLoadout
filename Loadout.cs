using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameLoadout
{
    /// <summary>
    /// Enum representing weapon types in tier order (lowest to highest)
    /// </summary>
    public enum WeaponType
    {
        Dagger = 0,
        Sword = 1,
        Axe = 2,
        Bow = 3,
        Staff = 4
    }

    /// <summary>
    /// Enum representing armor types in tier order (lowest to highest)
    /// </summary>
    public enum ArmorType
    {
        Cloth = 0,
        Leather = 1,
        Chain = 2,
        Plate = 3
    }

    /// <summary>
    /// Represents a game character loadout with weapon, armor, and modifiers
    /// </summary>
    public class Loadout : IComparable<Loadout>, IEquatable<Loadout>
    {
        // Valid modifier names
        private static readonly HashSet<string> ValidModifiers = new HashSet<string>
        {
            "CritChance",
            "AttackSpeed",
            "LifeSteal",
            "Poison",
            "Fire",
            "Ice",
            "Lightning",
            "DefenseBoost",
            "HealthBoost"
        };

        // Fields
        private WeaponType weapon;
        private ArmorType armor;
        private HashSet<string> modifiers; // Using HashSet to prevent duplicates

        /// <summary>
        /// Default constructor - initializes with lowest tier equipment and no modifiers
        /// </summary>
        public Loadout()
        {
            weapon = WeaponType.Dagger;
            armor = ArmorType.Cloth;
            modifiers = new HashSet<string>();
        }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="weapon">Weapon type</param>
        /// <param name="armor">Armor type</param>
        /// <param name="modifiers">List of modifiers (optional)</param>
        public Loadout(WeaponType weapon, ArmorType armor, IEnumerable<string> modifiers = null)
        {
            this.weapon = weapon;
            this.armor = armor;
            this.modifiers = new HashSet<string>();

            if (modifiers != null)
            {
                foreach (var mod in modifiers)
                {
                    AddModifier(mod);
                }
            }
        }

        // Properties
        public WeaponType Weapon
        {
            get { return weapon; }
            set { weapon = value; }
        }

        public ArmorType Armor
        {
            get { return armor; }
            set { armor = value; }
        }

        public IReadOnlyCollection<string> Modifiers
        {
            get { return modifiers; }
        }

        /// <summary>
        /// Adds a modifier to the loadout
        /// </summary>
        /// <param name="modifierName">Name of the modifier to add</param>
        /// <returns>True if added, false if duplicate or invalid</returns>
        public bool AddModifier(string modifierName)
        {
            if (!ValidModifiers.Contains(modifierName))
            {
                throw new ArgumentException($"Invalid modifier: {modifierName}. Must be one of: {string.Join(", ", ValidModifiers)}");
            }

            return modifiers.Add(modifierName); // HashSet prevents duplicates automatically
        }

        /// <summary>
        /// Returns a readable string representation of the loadout
        /// </summary>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Loadout:");
            sb.AppendLine($"  Weapon:  {weapon}");
            sb.AppendLine($"  Armor:   {armor}");
            sb.Append("  Modifiers: ");

            if (modifiers.Count == 0)
            {
                sb.AppendLine("none");
            }
            else
            {
                sb.AppendLine();
                foreach (var mod in modifiers.OrderBy(m => m))
                {
                    sb.AppendLine($"    {mod}");
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Determines equality based on weapon, armor, and modifier COUNT (not names)
        /// </summary>
        public override bool Equals(object obj)
        {
            return Equals(obj as Loadout);
        }

        /// <summary>
        /// Determines equality based on weapon, armor, and modifier COUNT (not names)
        /// </summary>
        public bool Equals(Loadout other)
        {
            if (other == null)
                return false;

            return this.weapon == other.weapon &&
                   this.armor == other.armor &&
                   this.modifiers.Count == other.modifiers.Count;
        }

        /// <summary>
        /// Hash code implementation
        /// </summary>
        public override int GetHashCode()
        {
            return HashCode.Combine(weapon, armor, modifiers.Count);
        }

        /// <summary>
        /// Compares loadouts for ordering:
        /// 1. By modifier count (more = greater)
        /// 2. By weapon tier (higher tier = greater)
        /// 3. By armor tier (higher tier = greater)
        /// </summary>
        public int CompareTo(Loadout other)
        {
            if (other == null)
                return 1;

            // 1. Compare by number of modifiers (more is better)
            int modifierComparison = this.modifiers.Count.CompareTo(other.modifiers.Count);
            if (modifierComparison != 0)
                return modifierComparison;

            // 2. Compare by weapon tier (higher tier is better)
            int weaponComparison = this.weapon.CompareTo(other.weapon);
            if (weaponComparison != 0)
                return weaponComparison;

            // 3. Compare by armor tier (higher tier is better)
            return this.armor.CompareTo(other.armor);
        }

        // Operator overloads for convenience
        public static bool operator ==(Loadout left, Loadout right)
        {
            if (ReferenceEquals(left, null))
                return ReferenceEquals(right, null);

            return left.Equals(right);
        }

        public static bool operator !=(Loadout left, Loadout right)
        {
            return !(left == right);
        }

        public static bool operator <(Loadout left, Loadout right)
        {
            return left.CompareTo(right) < 0;
        }

        public static bool operator >(Loadout left, Loadout right)
        {
            return left.CompareTo(right) > 0;
        }

        public static bool operator <=(Loadout left, Loadout right)
        {
            return left.CompareTo(right) <= 0;
        }

        public static bool operator >=(Loadout left, Loadout right)
        {
            return left.CompareTo(right) >= 0;
        }
    }
}
