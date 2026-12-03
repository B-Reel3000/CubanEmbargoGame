
using UnityEngine;

public class EventManager : MonoBehaviour
{
    private const int HavanaEvents = 8;
    private const int ClinicEvents = 5;

    private int currentEvent = -1;
    private int previousEvent = -1;

    // ======================================
    // EVENT DATA
    // ======================================

    private sealed class Effect
    {
        public readonly string Message;
        public readonly int Money;
        public readonly int Food;
        public readonly int Fuel;
        public readonly int Medicine;
        public readonly int Health;
        public readonly int Clinic;

        public Effect(
            string message,
            int money,
            int food,
            int fuel,
            int medicine,
            int health,
            int clinic)
        {
            Message = message;
            Money = money;
            Food = food;
            Fuel = fuel;
            Medicine = medicine;
            Health = health;
            Clinic = clinic;
        }
    }

    private sealed class Choice
    {
        public readonly string Label;
        public readonly string Tooltip;
        public readonly Effect Success;
        public readonly Effect Failure;
        public readonly float SuccessChance;

        public Choice(
            string label,
            string tooltip,
            Effect success,
            Effect failure,
            float successChance)
        {
            Label = label;
            Tooltip = tooltip;
            Success = success;
            Failure = failure;
            SuccessChance = successChance;
        }
    }

    private sealed class EventDefinition
    {
        public readonly string Description;
        public readonly Choice[] Choices;

        public EventDefinition(
            string description,
            Choice first,
            Choice second,
            Choice third)
        {
            Description = description;

            Choices = new Choice[]
            {
                first, second, third
            };
        }
    }

    private static Effect E(
        string message,
        int money = 0,
        int food = 0,
        int fuel = 0,
        int medicine = 0,
        int health = 0,
        int clinic = 0)
    {
        return new Effect(
            message, money, food, fuel,
            medicine, health, clinic);
    }

    private static Choice C(
        string label,
        string tooltip,
        Effect success,
        Effect failure = null,
        float chance = 1f)
    {
        return new Choice(
            label, tooltip, success,
            failure, chance);
    }

    // ======================================
    // ALL RANDOM EVENTS
    // ======================================

    // 0-7 = Havana
    // 8-12 = Rural Clinic

    private readonly EventDefinition[] definitions =
        new EventDefinition[]
    {
        // ==================================
        // HAVANA: FOOD SHIPMENT
        // ==================================

        new EventDefinition(
            "FOOD SHIPMENT DELAYED\n\n" +
            "A vendor has limited food available " +
            "at an increased price.",

            C(
                "Buy Food ($20)",
                "Spend $20 to gain 5 Food. " +
                "If unaffordable, lose 8 Health.",
                E("Bought scarce food: -$20, +5 Food.",
                    money: -20, food: 5),
                E("Couldn't afford food: -8 Health.",
                    health: -8)
            ),

            C(
                "Ration Food",
                "Conserve supplies, but lose 7 Health.",
                E("Rationed meals: -7 Health.",
                    health: -7)
            ),

            C(
                "Ask Neighbors",
                "50% chance of +4 Food. " +
                "Otherwise lose 4 Health.",
                E("Neighbors helped: +4 Food.",
                    food: 4),
                E("No assistance: -4 Health.",
                    health: -4),
                chance: 0.5f
            )
        ),

        // ==================================
        // HAVANA: BLACKOUT
        // ==================================

        new EventDefinition(
            "NEIGHBORHOOD BLACKOUT\n\n" +
            "The power fails across your " +
            "Havana neighborhood.",

            C(
                "Use Fuel (1)",
                "Spend 1 Fuel for backup power. " +
                "If unavailable, lose 10 Health.",
                E("Used backup power: -1 Fuel.",
                    fuel: -1),
                E("No backup fuel: -10 Health.",
                    health: -10)
            ),

            C(
                "Endure Outage",
                "Keep supplies, but lose 10 Health.",
                E("Endured outage: -10 Health.",
                    health: -10)
            ),

            C(
                "Help Repairs",
                "Lose 5 Health and earn $8.",
                E("Helped repairs: -5 Health, +$8.",
                    money: 8, health: -5)
            )
        ),

        // ==================================
        // HAVANA: ILLNESS AT HOME
        // ==================================

        new EventDefinition(
            "ILLNESS AT HOME\n\n" +
            "A family member develops a fever " +
            "and needs treatment.",

            C(
                "Use Medicine (1)",
                "Spend 1 Medicine to restore 12 Health. " +
                "If unavailable, lose 12 Health.",
                E("Treated illness: -1 Medicine, +12 Health.",
                    medicine: -1, health: 12),
                E("No Medicine available: -12 Health.",
                    health: -12)
            ),

            C(
                "Visit Doctor ($15)",
                "Spend $15 and restore 8 Health. " +
                "If unaffordable, lose 12 Health.",
                E("Received care: -$15, +8 Health.",
                    money: -15, health: 8),
                E("Care unavailable: -12 Health.",
                    health: -12)
            ),

            C(
                "Wait It Out",
                "Keep supplies, but lose 12 Health.",
                E("Illness worsened: -12 Health.",
                    health: -12)
            )
        ),

        // ==================================
        // HAVANA: COMMUNITY KITCHEN
        // ==================================

        new EventDefinition(
            "COMMUNITY KITCHEN\n\n" +
            "Neighbors organize a shared meal " +
            "but need volunteers and supplies.",

            C(
                "Volunteer",
                "Lose 5 Health, but gain 4 Food.",
                E("Helped at kitchen: -5 Health, +4 Food.",
                    food: 4, health: -5)
            ),

            C(
                "Share Fuel (1)",
                "Spend 1 Fuel to gain 5 Food. " +
                "If unavailable, nothing happens.",
                E("Supplied fuel: -1 Fuel, +5 Food.",
                    fuel: -1, food: 5),
                E("No spare fuel available.")
            ),

            C(
                "Go Home",
                "No resources change.",
                E("Returned home.")
            )
        ),

        // ==================================
        // HAVANA: PHARMACY STOCK
        // ==================================

        new EventDefinition(
            "PHARMACY STOCK ARRIVES\n\n" +
            "A small quantity of medicine " +
            "becomes available in Havana.",

            C(
                "Buy Medicine ($14)",
                "Spend $14 to gain 2 Medicine. " +
                "If unaffordable, nothing happens.",
                E("Bought medicine: -$14, +2 Medicine.",
                    money: -14, medicine: 2),
                E("Not enough money for medicine.")
            ),

            C(
                "Trade Food (2)",
                "Spend 2 Food to gain 1 Medicine. " +
                "If unavailable, nothing happens.",
                E("Traded supplies: -2 Food, +1 Medicine.",
                    food: -2, medicine: 1),
                E("Not enough Food to trade.")
            ),

            C(
                "Skip Purchase",
                "No resources change.",
                E("Kept resources for another day.")
            )
        ),

        // ==================================
        // NEW HAVANA: INJURED RELATIVE
        // ==================================

        new EventDefinition(
            "INJURED RELATIVE\n\n" +
            "A family member is hurt while " +
            "collecting supplies.",

            C(
                "Use Medicine (1)",
                "Spend 1 Medicine to restore 8 Health. " +
                "Without it, lose 10 Health.",
                E("Treated injury: -1 Medicine, +8 Health.",
                    medicine: -1, health: 8),
                E("Injury worsened: -10 Health.",
                    health: -10)
            ),

            C(
                "Pay for Care ($12)",
                "Spend $12 to restore 6 Health. " +
                "If unaffordable, lose 10 Health.",
                E("Paid for care: -$12, +6 Health.",
                    money: -12, health: 6),
                E("Care unaffordable: -10 Health.",
                    health: -10)
            ),

            C(
                "Treat Without Supplies",
                "Save Medicine, but lose 10 Health.",
                E("Untreated injury: -10 Health.",
                    health: -10)
            )
        ),

        // ==================================
        // NEW HAVANA: SICK NEIGHBOR
        // ==================================

        new EventDefinition(
            "NEIGHBOR NEEDS MEDICINE\n\n" +
            "A neighbor offers to exchange " +
            "scarce food for treatment.",

            C(
                "Share Medicine (1)",
                "Spend 1 Medicine to gain 4 Food. " +
                "If unavailable, nothing changes.",
                E("Shared Medicine: -1 Medicine, +4 Food.",
                    medicine: -1, food: 4),
                E("No Medicine available to share.")
            ),

            C(
                "Volunteer Assistance",
                "Lose 5 Health helping and earn $6.",
                E("Helped neighbor: -5 Health, +$6.",
                    health: -5, money: 6)
            ),

            C(
                "Decline",
                "No resources change.",
                E("Saved resources for the family.")
            )
        ),

        // ==================================
        // NEW HAVANA: COMMUNITY HEALTH
        // ==================================

        new EventDefinition(
            "COMMUNITY VACCINE CLINIC\n\n" +
            "A local health team needs extra " +
            "supplies and volunteers.",

            C(
                "Donate Medicine (1)",
                "Spend 1 Medicine and receive 3 Food. " +
                "If unavailable, nothing changes.",
                E("Donated Medicine: -1 Medicine, +3 Food.",
                    medicine: -1, food: 3),
                E("No spare Medicine to donate.")
            ),

            C(
                "Help Staff",
                "Lose 6 Health and gain 1 Medicine.",
                E("Helped staff: -6 Health, +1 Medicine.",
                    health: -6, medicine: 1)
            ),

            C(
                "Go Home",
                "No resources change.",
                E("Returned home with supplies intact.")
            )
        ),

        // ==================================
        // RURAL CLINIC: MEDICAL SHORTAGE
        // ==================================

        new EventDefinition(
            "MEDICAL SUPPLY SHORTAGE\n\n" +
            "The rural clinic receives fewer " +
            "medical supplies than expected.",

            C(
                "Buy Supplies ($20)",
                "Spend $20 to gain 3 Medicine. " +
                "If unaffordable, lose 12 Clinic.",
                E("Bought supplies: -$20, +3 Medicine.",
                    money: -20, medicine: 3),
                E("Supplies unaffordable: -12 Clinic.",
                    clinic: -12)
            ),

            C(
                "Ration Supplies",
                "Keep Medicine, but lose 12 Clinic.",
                E("Rationed supplies: -12 Clinic.",
                    clinic: -12)
            ),

            C(
                "Request Help",
                "50% chance of +2 Medicine. " +
                "Otherwise lose 8 Clinic.",
                E("Help arrived: +2 Medicine.",
                    medicine: 2),
                E("No help arrived: -8 Clinic.",
                    clinic: -8),
                chance: 0.5f
            )
        ),

        // ==================================
        // RURAL CLINIC: GENERATOR FAILURE
        // ==================================

        new EventDefinition(
            "GENERATOR FAILURE\n\n" +
            "The clinic generator fails " +
            "while patients need electricity.",

            C(
                "Repair ($18)",
                "Spend $18 to prevent damage. " +
                "If unaffordable, lose 15 Clinic.",
                E("Repaired generator: -$18.",
                    money: -18),
                E("Generator remained broken: -15 Clinic.",
                    clinic: -15)
            ),

            C(
                "Use Fuel (2)",
                "Spend 2 Fuel to restore power. " +
                "If unavailable, lose 15 Clinic.",
                E("Restored power: -2 Fuel.",
                    fuel: -2),
                E("Not enough Fuel: -15 Clinic.",
                    clinic: -15)
            ),

            C(
                "No Power",
                "Keep supplies, but lose 15 Clinic.",
                E("Clinic lost power: -15 Clinic.",
                    clinic: -15)
            )
        ),

        // ==================================
        // RURAL CLINIC: PATIENT SURGE
        // ==================================

        new EventDefinition(
            "PATIENT SURGE\n\n" +
            "More patients arrive than " +
            "the clinic staff can manage.",

            C(
                "Treat with Medicine",
                "Spend 1 Medicine to restore 14 Clinic. " +
                "If unavailable, lose 12 Clinic.",
                E("Treated patients: -1 Medicine, +14 Clinic.",
                    medicine: -1, clinic: 14),
                E("No Medicine remained: -12 Clinic.",
                    clinic: -12)
            ),

            C(
                "Work Overtime",
                "Lose 7 Health to restore 8 Clinic.",
                E("Worked overtime: -7 Health, +8 Clinic.",
                    health: -7, clinic: 8)
            ),

            C(
                "Turn Patients Away",
                "Keep supplies, but lose 12 Clinic.",
                E("Turned patients away: -12 Clinic.",
                    clinic: -12)
            )
        ),

        // ==================================
        // RURAL CLINIC: REFRIGERATION
        // ==================================

        new EventDefinition(
            "REFRIGERATION FAILURE\n\n" +
            "The clinic's cold-storage system " +
            "begins to fail.",

            C(
                "Use Fuel (1)",
                "Spend 1 Fuel to preserve supplies. " +
                "If unavailable, lose 6 Clinic.",
                E("Emergency cooling worked: -1 Fuel.",
                    fuel: -1),
                E("No Fuel for cooling: -6 Clinic.",
                    clinic: -6)
            ),

            C(
                "Pay Repair ($12)",
                "Spend $12 to repair refrigeration. " +
                "If unaffordable, lose 6 Clinic.",
                E("Refrigeration repaired: -$12.",
                    money: -12),
                E("Repairs unaffordable: -6 Clinic.",
                    clinic: -6)
            ),

            C(
                "Let Supplies Spoil",
                "Lose 1 Medicine and 6 Clinic. " +
                "Without Medicine, lose 6 Clinic.",
                E("Supplies spoiled: -1 Medicine, -6 Clinic.",
                    medicine: -1, clinic: -6),
                E("Care deteriorated: -6 Clinic.",
                    clinic: -6)
            )
        ),

        // ==================================
        // RURAL CLINIC: RELIEF DELIVERY
        // ==================================

        new EventDefinition(
            "RELIEF DELIVERY\n\n" +
            "A small relief shipment " +
            "reaches the rural clinic.",

            C(
                "Help Unload",
                "Lose 5 Health, but gain 3 Medicine.",
                E("Helped unload: -5 Health, +3 Medicine.",
                    health: -5, medicine: 3)
            ),

            C(
                "Pay Transport ($10)",
                "Spend $10 to gain 4 Food and 1 Medicine. " +
                "If unaffordable, nothing happens.",
                E("Paid transport: -$10, +4 Food, +1 Medicine.",
                    money: -10, food: 4, medicine: 1),
                E("Couldn't afford transport.")
            ),

            C(
                "Decline Delivery",
                "No resources change.",
                E("Declined delivery.")
            )
        )
    };

    // ======================================
    // EVENT SELECTION
    // ======================================

    public void GenerateEvent(int level)
    {
        int first =
            level == 1 ? 0 : HavanaEvents;

        int count =
            level == 1 ? HavanaEvents : ClinicEvents;

        int choice =
            Random.Range(first, first + count);

        // Avoid immediately repeating an event.
        if (choice == previousEvent && count > 1)
        {
            int offset = Random.Range(1, count);

            choice = first +
                (choice - first + offset) % count;
        }

        currentEvent = choice;
        previousEvent = choice;
    }

    public string GetEventDescription()
    {
        if (currentEvent < 0)
            return "";

        return definitions[currentEvent].Description;
    }

    public string GetChoiceText(int choice)
    {
        if (currentEvent < 0 ||
            choice < 1 || choice > 3)
            return "";

        return definitions[currentEvent]
            .Choices[choice - 1].Label;
    }

    public string GetChoiceTooltip(int choice)
    {
        if (currentEvent < 0 ||
            choice < 1 || choice > 3)
            return "";

        return definitions[currentEvent]
            .Choices[choice - 1].Tooltip;
    }

    // ======================================
    // EVENT RESOLUTION
    // ======================================

    public string ResolveEvent(
        int choice,
        ResourceManager resources)
    {
        if (currentEvent < 0 ||
            choice < 1 || choice > 3 ||
            resources == null)
        {
            return "Invalid event choice.";
        }

        Choice option =
            definitions[currentEvent].Choices[choice - 1];

        Effect outcome;

        if (!CanAfford(option.Success, resources))
        {
            outcome = option.Failure;
        }
        else if (
            option.SuccessChance >= 1f ||
            Random.value < option.SuccessChance)
        {
            outcome = option.Success;
        }
        else
        {
            outcome = option.Failure;
        }

        if (outcome == null)
            return "No resources changed.";

        Apply(outcome, resources);

        Debug.Log(
            "EVENT RESULT: " + outcome.Message);

        return outcome.Message;
    }

    private static bool CanAfford(
        Effect effect,
        ResourceManager resources)
    {
        return effect != null &&
            resources.Money + effect.Money >= 0 &&
            resources.Food + effect.Food >= 0 &&
            resources.Fuel + effect.Fuel >= 0 &&
            resources.Medicine + effect.Medicine >= 0;
    }

    private static void Apply(
        Effect effect,
        ResourceManager resources)
    {
        if (effect.Money < 0)
            resources.SpendMoney(-effect.Money);
        else if (effect.Money > 0)
            resources.AddMoney(effect.Money);

        if (effect.Food != 0)
            resources.AddFood(effect.Food);

        if (effect.Fuel < 0)
            resources.UseFuel(-effect.Fuel);
        else if (effect.Fuel > 0)
            resources.AddFuel(effect.Fuel);

        if (effect.Medicine < 0)
            resources.UseMedicine(-effect.Medicine);
        else if (effect.Medicine > 0)
            resources.AddMedicine(effect.Medicine);

        if (effect.Health != 0)
            resources.ChangeHealth(effect.Health);

        if (effect.Clinic != 0)
            resources.ChangeClinic(effect.Clinic);
    }
}
