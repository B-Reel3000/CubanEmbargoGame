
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

    // Explains automatic resource costs to the player.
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

    public void ApplyDailyCosts(int level, int day)
    {
        List<string> changes = new List<string>();

        // The family needs two Food every day.
        int foodConsumed = Mathf.Min(Food, 2);
        Food -= foodConsumed;

        changes.Add(
            "Family meals: -" + foodConsumed + " Food");

        // Each missing Food causes -6 Health.
        int missingFood = 2 - foodConsumed;

        if (missingFood > 0)
        {
            int healthPenalty = 6 * missingFood;

            ChangeHealth(-healthPenalty);

            changes.Add(
                "Food shortage: -" +
                healthPenalty + " Health");
        }

        // Fuel is consumed every even-numbered day.
        if (day % 2 == 0)
        {
            if (UseFuel(1))
            {
                changes.Add(
                    "Power/cooking: -1 Fuel");
            }
            else if (level == 1)
            {
                ChangeHealth(-7);

                changes.Add(
                    "No fuel in Havana: -7 Health");
            }
            else
            {
                ChangeClinic(-8);

                changes.Add(
                    "Clinic without fuel: -8 Clinic");
            }
        }

        // The clinic experiences daily demand.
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
