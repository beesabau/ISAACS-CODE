using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic; // for List; why isn't this included by default anymore :(
using System; 

// @kurtdekker -- for script base, on GitHub (this guy has been saving my life)

// do NOT attach this script to anything in the scene; for carrying BadEndingScore and important items (i.e. library card) across different scenes

public class PointsItemsManager : MonoBehaviour

{
    internal static object AddItem(string pickupItem)
    {
        throw new NotImplementedException(); // i DON'T KNOW WHAT THIS IS!!!!!!!!!
    }

    public static class PointsItems
    {
        public static int BadEndingScore;
        public static List<string> Inventory = new List<string>(); // list for inventory items; string for characters as opposed to int for numbers. please don't mix them up

        public static void InitGame() // on game initialization
        {
            BadEndingScore = 0;
            Inventory.Clear();
        }
        public static void AddPoints(int points)
        {
            BadEndingScore += points;
        }
        public static void AddItem(string pickupItem)
        {
            Inventory.Add(pickupItem);
        }
        public static bool HasItem(string pickupItem)
        {
            return Inventory.Contains(pickupItem);
        }
    }
}