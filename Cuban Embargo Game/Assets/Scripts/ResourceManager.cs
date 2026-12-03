
using System.Collections.Generic;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public int Money { get; private set; }
    public int Food { get; private set; }
    public int Fuel { get; private set; }
    public int Medicine { get; private set; }
    public int Health { get; private set; }
    public int ClinicCondition { get; private set; }

    public string LastDailyReport { get; private set; } = "";

    public void ResetResources()
    {
        Money = 75;
        Food = 8;
        Fuel = 4;
        Medicine = 3;
        Health = 85;
        ClinicCondition = 60;

        LastDailyReport = "";
    }

    public bool SpendMoney(int amount)
    {
        if (Money < amount)
            return false;

        Money -= amount;
        return true;
    }

    public void AddMoney(int amount)
    {
        Money = Mathf.Max(0, Money + amount);
    }

    public void AddFood(int amount)
    {
        Food = Mathf.Max(0, Food + amount);
    }

    public void AddFuel(int amount)
    {
        Fuel = Mathf.Max(0, Fuel + amount);
    }

    public bool UseFuel(int amount)
    {
        if (Fuel < amount)
            return false;

        Fuel -= amount;
        return true;
    }

    public void AddMedicine(int amount)
    {
        Medicine = Mathf.Max(0, Medicine + amount);
    }

    public bool UseMedicine(int amount)
    {
        if (Medicine < amount)
            return false;

        Medicine -= amount;
        return true;
    }

    public void ChangeHealth(int amount)
    {
        Health = Mathf.Clamp(Health + amount, 0, 100);
    }

    public void ChangeClinic(int amount)
    {
        ClinicCondition = Mathf.Clamp(
            ClinicCondition + amount, 0, 100);
    }

    // ======================================
    // DAILY RESOURCE CONSUMPTION
    // ======================================

    public void ApplyDailyCosts(int level, int day)
    {
        List<string> changes = new List<string>();

        // Food: 2 per day.
        int foodConsumed = Mathf.Min(Food, 2);
        Food -= foodConsumed;

        changes.Add(
            "Family meals: -" + foodConsumed + " Food");

        int missingFood = 2 - foodConsumed;

        if (missingFood > 0)
        {
            int penalty = 6 * missingFood;
            ChangeHealth(-penalty);

            changes.Add(
                "Food shortage: -" +
                penalty + " Health");
        }

        // Fuel: every second day.
        if (day % 2 == 0)
        {
            if (UseFuel(1))
            {
                changes.Add("Power/cooking: -1 Fuel");
            }
            else if (level == 1)
            {
                ChangeHealth(-7);
                changes.Add("No fuel in Havana: -7 Health");
            }
            else
            {
                ChangeClinic(-8);
                changes.Add("Clinic without fuel: -8 Clinic");
            }
        }

        // NEW: Medicine every third day.
        if (day % 3 == 0)
        {
            if (UseMedicine(1))
            {
                changes.Add(
                    "Routine medical care: -1 Medicine");
            }
            else if (level == 1)
            {
                ChangeHealth(-6);

                changes.Add(
                    "No Medicine for routine care: " +
                    "-6 Health");
            }
            else
            {
                ChangeClinic(-6);

                changes.Add(
                    "No Medicine for clinic care: " +
                    "-6 Clinic");
            }
        }

        // Existing clinic condition consumption.
        if (level == 2)
        {
            ChangeClinic(-6);

            changes.Add(
                "Daily patient demand: -6 Clinic");
        }

        LastDailyReport =
            "Daily needs: " +
            string.Join(" | ", changes);

        Debug.Log(LastDailyReport);
    }
}
