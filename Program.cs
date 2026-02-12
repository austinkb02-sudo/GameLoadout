using System;
using System.Collections.Generic;

namespace GameLoadout
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("GAME LOADOUT SYSTEM - DEMONSTRATION");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine();

            // ========================================
            // Step 1: Create at least 5 loadouts
            // ========================================
            Console.WriteLine("CREATING LOADOUTS...");
            Console.WriteLine();

            // Loadout 1: Default constructor
            Loadout loadout1 = new Loadout();
            Console.WriteLine("Loadout 1 (Default):");
            Console.WriteLine(loadout1);

            // Loadout 2: Basic warrior with some modifiers
            Loadout loadout2 = new Loadout(
                WeaponType.Sword,
                ArmorType.Plate,
                new List<string> { "CritChance", "DefenseBoost", "HealthBoost" }
            );
            Console.WriteLine("Loadout 2 (Warrior):");
            Console.WriteLine(loadout2);

            // Loadout 3: Rogue build
            Loadout loadout3 = new Loadout(
                WeaponType.Dagger,
                ArmorType.Leather,
                new List<string> { "CritChance", "AttackSpeed", "Poison" }
            );
            Console.WriteLine("Loadout 3 (Rogue):");
            Console.WriteLine(loadout3);

            // Loadout 4: Mage build with many modifiers
            Loadout loadout4 = new Loadout(WeaponType.Staff, ArmorType.Cloth);
            loadout4.AddModifier("Fire");
            loadout4.AddModifier("Ice");
            loadout4.AddModifier("Lightning");
            loadout4.AddModifier("CritChance");
            loadout4.AddModifier("AttackSpeed");
            Console.WriteLine("Loadout 4 (Mage):");
            Console.WriteLine(loadout4);

            // Loadout 5: Ranger build
            Loadout loadout5 = new Loadout(
                WeaponType.Bow,
                ArmorType.Chain,
                new List<string> { "CritChance", "AttackSpeed", "Poison" }
            );
            Console.WriteLine("Loadout 5 (Ranger):");
            Console.WriteLine(loadout5);

            // Loadout 6: Another warrior (for equality testing)
            Loadout loadout6 = new Loadout(
                WeaponType.Sword,
                ArmorType.Plate,
                new List<string> { "Fire", "Ice", "Lightning" } // Different modifiers but same count
            );
            Console.WriteLine("Loadout 6 (Warrior variant):");
            Console.WriteLine(loadout6);

            // ========================================
            // Step 2: Test Equality (at least 3 pairs)
            // ========================================
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("EQUALITY TESTING");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine();

            // Test 1: loadout2 vs loadout6 (same weapon, armor, modifier count but different modifiers)
            Console.WriteLine("Test 1: Loadout 2 vs Loadout 6");
            Console.WriteLine($"  Same weapon? {loadout2.Weapon == loadout6.Weapon}");
            Console.WriteLine($"  Same armor? {loadout2.Armor == loadout6.Armor}");
            Console.WriteLine($"  Same modifier count? {loadout2.Modifiers.Count == loadout6.Modifiers.Count}");
            Console.WriteLine($"  Are they equal? {loadout2.Equals(loadout6)}");
            Console.WriteLine($"  (Should be TRUE - same weapon, armor, and modifier count)");
            Console.WriteLine();

            // Test 2: loadout3 vs loadout5 (different weapons but same modifier count)
            Console.WriteLine("Test 2: Loadout 3 vs Loadout 5");
            Console.WriteLine($"  Same weapon? {loadout3.Weapon == loadout5.Weapon}");
            Console.WriteLine($"  Same armor? {loadout3.Armor == loadout5.Armor}");
            Console.WriteLine($"  Same modifier count? {loadout3.Modifiers.Count == loadout5.Modifiers.Count}");
            Console.WriteLine($"  Are they equal? {loadout3.Equals(loadout5)}");
            Console.WriteLine($"  (Should be FALSE - different weapons)");
            Console.WriteLine();

            // Test 3: loadout1 vs loadout2 (completely different)
            Console.WriteLine("Test 3: Loadout 1 vs Loadout 2");
            Console.WriteLine($"  Same weapon? {loadout1.Weapon == loadout2.Weapon}");
            Console.WriteLine($"  Same armor? {loadout1.Armor == loadout2.Armor}");
            Console.WriteLine($"  Same modifier count? {loadout1.Modifiers.Count == loadout2.Modifiers.Count}");
            Console.WriteLine($"  Are they equal? {loadout1.Equals(loadout2)}");
            Console.WriteLine($"  (Should be FALSE - everything different)");
            Console.WriteLine();

            // Test 4: loadout3 vs loadout3 (same object)
            Console.WriteLine("Test 4: Loadout 3 vs Loadout 3 (self)");
            Console.WriteLine($"  Are they equal? {loadout3.Equals(loadout3)}");
            Console.WriteLine($"  (Should be TRUE - same object)");
            Console.WriteLine();

            // ========================================
            // Step 3: Test Comparison (at least 5 comparisons)
            // ========================================
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("COMPARISON TESTING");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine();

            // Comparison 1: loadout4 vs loadout2 (more modifiers wins)
            Console.WriteLine("Comparison 1: Loadout 4 (5 mods) vs Loadout 2 (3 mods)");
            int comp1 = loadout4.CompareTo(loadout2);
            Console.WriteLine($"  Result: {comp1}");
            Console.WriteLine($"  Loadout 4 is {(comp1 > 0 ? "GREATER" : comp1 < 0 ? "LESS" : "EQUAL")}");
            Console.WriteLine($"  (Should be GREATER - more modifiers)");
            Console.WriteLine();

            // Comparison 2: loadout2 vs loadout6 (equal in all aspects)
            Console.WriteLine("Comparison 2: Loadout 2 vs Loadout 6");
            int comp2 = loadout2.CompareTo(loadout6);
            Console.WriteLine($"  Result: {comp2}");
            Console.WriteLine($"  Loadout 2 is {(comp2 > 0 ? "GREATER" : comp2 < 0 ? "LESS" : "EQUAL")}");
            Console.WriteLine($"  (Should be EQUAL - same weapon, armor, modifier count)");
            Console.WriteLine();

            // Comparison 3: loadout3 vs loadout5 (same mod count, different weapons)
            Console.WriteLine("Comparison 3: Loadout 3 (Dagger) vs Loadout 5 (Bow)");
            int comp3 = loadout3.CompareTo(loadout5);
            Console.WriteLine($"  Result: {comp3}");
            Console.WriteLine($"  Loadout 3 is {(comp3 > 0 ? "GREATER" : comp3 < 0 ? "LESS" : "EQUAL")}");
            Console.WriteLine($"  (Should be LESS - Dagger < Bow)");
            Console.WriteLine();

            // Comparison 4: loadout1 vs loadout3 (same mod count, same weapon, different armor)
            Console.WriteLine("Comparison 4: Loadout 1 (Dagger/Cloth/0) vs Loadout 3 (Dagger/Leather/3)");
            int comp4 = loadout1.CompareTo(loadout3);
            Console.WriteLine($"  Result: {comp4}");
            Console.WriteLine($"  Loadout 1 is {(comp4 > 0 ? "GREATER" : comp4 < 0 ? "LESS" : "EQUAL")}");
            Console.WriteLine($"  (Should be LESS - fewer modifiers)");
            Console.WriteLine();

            // Comparison 5: loadout5 vs loadout2 (same mod count, different weapons)
            Console.WriteLine("Comparison 5: Loadout 5 (Bow) vs Loadout 2 (Sword)");
            int comp5 = loadout5.CompareTo(loadout2);
            Console.WriteLine($"  Result: {comp5}");
            Console.WriteLine($"  Loadout 5 is {(comp5 > 0 ? "GREATER" : comp5 < 0 ? "LESS" : "EQUAL")}");
            Console.WriteLine($"  (Should be GREATER - Bow > Sword in tier)");
            Console.WriteLine();

            // Comparison 6: loadout4 vs loadout1
            Console.WriteLine("Comparison 6: Loadout 4 (Staff/5 mods) vs Loadout 1 (Dagger/0 mods)");
            int comp6 = loadout4.CompareTo(loadout1);
            Console.WriteLine($"  Result: {comp6}");
            Console.WriteLine($"  Loadout 4 is {(comp6 > 0 ? "GREATER" : comp6 < 0 ? "LESS" : "EQUAL")}");
            Console.WriteLine($"  (Should be GREATER - more modifiers)");
            Console.WriteLine();

            // ========================================
            // Step 4: Sort loadouts and display
            // ========================================
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("SORTING LOADOUTS");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine();

            List<Loadout> allLoadouts = new List<Loadout>
            {
                loadout1, loadout2, loadout3, loadout4, loadout5, loadout6
            };

            Console.WriteLine("Before sorting:");
            for (int i = 0; i < allLoadouts.Count; i++)
            {
                Console.WriteLine($"--- Position {i + 1} ---");
                Console.WriteLine(allLoadouts[i]);
            }

            // Sort using the IComparable implementation
            allLoadouts.Sort();

            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("After sorting (weakest to strongest):");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine();
            for (int i = 0; i < allLoadouts.Count; i++)
            {
                Console.WriteLine($"--- Rank {i + 1} ---");
                Console.WriteLine(allLoadouts[i]);
            }

            // ========================================
            // Step 5: Demonstrate error handling
            // ========================================
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("ERROR HANDLING DEMONSTRATION");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine();

            try
            {
                Loadout invalidLoadout = new Loadout();
                Console.WriteLine("Attempting to add invalid modifier 'SuperSpeed'...");
                invalidLoadout.AddModifier("SuperSpeed");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"CAUGHT EXCEPTION: {ex.Message}");
            }
            Console.WriteLine();

            Console.WriteLine("Demonstrating duplicate prevention:");
            Loadout dupTest = new Loadout();
            bool added1 = dupTest.AddModifier("Fire");
            bool added2 = dupTest.AddModifier("Fire"); // Try to add again
            Console.WriteLine($"  First 'Fire' add: {added1} (should be True)");
            Console.WriteLine($"  Second 'Fire' add: {added2} (should be False - duplicate)");
            Console.WriteLine($"  Modifier count: {dupTest.Modifiers.Count} (should be 1)");
            Console.WriteLine();

            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("DEMONSTRATION COMPLETE");
            Console.WriteLine("=".PadRight(60, '='));
        }
    }
}
