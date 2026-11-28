
using UnityEngine;

public class EventManager : MonoBehaviour
{
    private const int EventsPerLevel = 5;

    private int currentEvent = -1;
    private int previousEvent = -1;

    // Resource effects for event outcomes.
    // Negative values are costs; positive values are gains.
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

    // Shortcuts for defining events.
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

    // Events 0-4: Havana
    // Events 5-9: Rural Clinic
    private readonly EventDefinition[] definitions =
        new EventDefinition[]
    {
        // =====================================
        // LEVEL 1: HAVANA
        // =====================================

        new EventDefinition(
            "FOOD SHIPMENT DELAYED\n\n" +
            "A vendor has limited food available " +
            "at an increased price.",

            C(
                "Buy Food ($20)",
                "Spend $20 to gain 5 Food. " +
                "If unaffordable, lose 8 Health.",
                E(
                    "Bought scarce food: -$20, +5 Food.",
                    money: -20, food: 5),
                E(
                    "You couldn't afford food: -8 Health.",
                    health: -8)
            ),

            C(
                "Ration Food",
                "Conserve supplies, but lose 7 Health.",
                E(
                    "Your family rationed meals: -7 Health.",
                    health: -7)
            ),

            C(
                "Ask Neighbors",
                "50% chance of +4 Food. " +
                "Otherwise lose 4 Health.",
                E(
                    "Neighbors helped: +4 Food.",
                    food: 4),
                E(
                    "No neighbors could help: -4 Health.",
                    health: -4),
                chance: 0.5f
            )
        ),

        new EventDefinition(
            "NEIGHBORHOOD BLACKOUT\n\n" +
            "The power fails across your " +
            "Havana neighborhood.",

            C(
                "Use Fuel (1)",
                "Spend 1 Fuel for backup power. " +
                "If unavailable, lose 10 Health.",
                E(
                    "Used backup power: -1 Fuel.",
                    fuel: -1),
                E(
                    "No backup fuel: -10 Health.",
                    health: -10)
            ),

            C(
                "Endure Outage",
                "Keep your supplies, " +
                "but lose 10 Health.",
                E(
                    "The family endured the blackout: " +
                    "-10 Health.",
                    health: -10)
            ),

            C(
                "Help Repairs",
                "Lose 5 Health helping with repairs " +
                "and earn $8.",
                E(
                    "Helped repair the neighborhood: " +
                    "-5 Health, +$8.",
                    money: 8, health: -5)
            )
        ),

        new EventDefinition(
            "ILLNESS AT HOME\n\n" +
            "A family member develops a fever " +
            "and needs treatment.",

            C(
                "Use Medicine (1)",
                "Spend 1 Medicine and restore 12 Health. " +
                "If unavailable, lose 12 Health.",
                E(
                    "Treated the illness: " +
                    "-1 Medicine, +12 Health.",
                    medicine: -1, health: 12),
                E(
                    "No medicine was available: " +
                    "-12 Health.",
                    health: -12)
            ),

            C(
                "Visit Doctor ($15)",
                "Spend $15 and restore 8 Health. " +
                "If unaffordable, lose 12 Health.",
                E(
                    "Paid for medical care: " +
                    "-$15, +8 Health.",
                    money: -15, health: 8),
                E(
                    "Medical care was unaffordable: " +
                    "-12 Health.",
                    health: -12)
            ),

            C(
                "Wait It Out",
                "Keep supplies, but lose 12 Health.",
                E(
                    "The untreated illness worsened: " +
                    "-12 Health.",
                    health: -12)
            )
        ),

        new EventDefinition(
            "COMMUNITY KITCHEN\n\n" +
            "Neighbors organize a shared meal " +
            "but need volunteers and supplies.",

            C(
                "Volunteer",
                "Lose 5 Health from volunteering, " +
                "but gain 4 Food.",
                E(
                    "Helped at the kitchen: " +
                    "-5 Health, +4 Food.",
                    food: 4, health: -5)
            ),

            C(
                "Share Fuel (1)",
                "Spend 1 Fuel and gain 5 Food. " +
                "If unavailable, nothing happens.",
                E(
                    "Supplied cooking fuel: " +
                    "-1 Fuel, +5 Food.",
                    fuel: -1, food: 5),
                E(
                    "No spare fuel was available.")
            ),

            C(
                "Go Home",
                "Decline the offer. " +
                "No resources change.",
                E(
                    "Returned home without participating.")
            )
        ),

        new EventDefinition(
            "PHARMACY STOCK ARRIVES\n\n" +
            "A small quantity of medicine " +
            "becomes available in Havana.",

            C(
                "Buy Medicine ($14)",
                "Spend $14 and gain 2 Medicine. " +
                "If unaffordable, nothing happens.",
                E(
                    "Bought medicine: " +
                    "-$14, +2 Medicine.",
                    money: -14, medicine: 2),
                E(
                    "Not enough money for medicine.")
            ),

            C(
                "Trade Food (2)",
                "Spend 2 Food and gain 1 Medicine. " +
                "If unavailable, nothing happens.",
                E(
                    "Traded food for medicine: " +
                    "-2 Food, +1 Medicine.",
                    food: -2, medicine: 1),
                E(
                    "Not enough food to trade.")
            ),

            C(
                "Skip Purchase",
                "Save your supplies. " +
                "No resources change.",
                E(
                    "Kept your resources for another day.")
            )
        ),

        // =====================================
        // LEVEL 2: RURAL CLINIC
        // =====================================

        new EventDefinition(
            "MEDICAL SUPPLY SHORTAGE\n\n" +
            "The rural clinic receives fewer " +
            "medical supplies than expected.",

            C(
                "Buy Supplies ($20)",
                "Spend $20 and gain 3 Medicine. " +
                "If unaffordable, lose 12 Clinic.",
                E(
                    "Purchased supplies: " +
                    "-$20, +3 Medicine.",
                    money: -20, medicine: 3),
                E(
                    "Supplies were unaffordable: " +
                    "-12 Clinic.",
                    clinic: -12)
            ),

            C(
                "Ration Supplies",
                "Keep your Medicine, " +
                "but lose 12 Clinic.",
                E(
                    "Rationing reduced clinic capacity: " +
                    "-12 Clinic.",
                    clinic: -12)
            ),

            C(
                "Request Help",
                "50% chance of +2 Medicine. " +
                "Otherwise lose 8 Clinic.",
                E(
                    "Emergency help arrived: " +
                    "+2 Medicine.",
                    medicine: 2),
                E(
                    "Assistance did not arrive: " +
                    "-8 Clinic.",
                    clinic: -8),
                chance: 0.5f
            )
        ),

        new EventDefinition(
            "GENERATOR FAILURE\n\n" +
            "The clinic generator fails " +
            "while patients need electricity.",

            C(
                "Repair ($18)",
                "Spend $18 to prevent damage. " +
                "If unaffordable, lose 15 Clinic.",
                E(
                    "Repaired the generator: -$18.",
                    money: -18),
                E(
                    "Generator remained broken: " +
                    "-15 Clinic.",
                    clinic: -15)
            ),

            C(
                "Use Fuel (2)",
                "Spend 2 Fuel to restore power. " +
                "If unavailable, lose 15 Clinic.",
                E(
                    "Backup generator restored: " +
                    "-2 Fuel.",
                    fuel: -2),
                E(
                    "Not enough emergency fuel: " +
                    "-15 Clinic.",
                    clinic: -15)
            ),

            C(
                "No Power",
                "Keep supplies, " +
                "but lose 15 Clinic.",
                E(
                    "The clinic lost power: -15 Clinic.",
                    clinic: -15)
            )
        ),

        new EventDefinition(
            "PATIENT SURGE\n\n" +
            "More patients arrive than " +
            "the clinic staff can manage.",

            C(
                "Treat with Medicine",
                "Spend 1 Medicine and restore 14 Clinic. " +
                "If unavailable, lose 12 Clinic.",
                E(
                    "Patients received treatment: " +
                    "-1 Medicine, +14 Clinic.",
                    medicine: -1, clinic: 14),
                E(
                    "No medicine remained: " +
                    "-12 Clinic.",
                    clinic: -12)
            ),

            C(
                "Work Overtime",
                "Lose 7 Health to restore 8 Clinic.",
                E(
                    "The team worked overtime: " +
                    "-7 Health, +8 Clinic.",
                    health: -7, clinic: 8)
            ),

            C(
                "Turn Patients Away",
                "Conserve supplies, " +
                "but lose 12 Clinic.",
                E(
                    "Staff turned patients away: " +
                    "-12 Clinic.",
                    clinic: -12)
            )
        ),

        new EventDefinition(
            "REFRIGERATION FAILURE\n\n" +
            "The clinic's cold-storage system " +
            "begins to fail.",

            C(
                "Use Fuel (1)",
                "Spend 1 Fuel to preserve supplies. " +
                "If unavailable, lose 6 Clinic.",
                E(
                    "Emergency cooling worked: -1 Fuel.",
                    fuel: -1),
                E(
                    "No fuel for cold storage: -6 Clinic.",
                    clinic: -6)
            ),

            C(
                "Pay Repair ($12)",
                "Spend $12 to repair refrigeration. " +
                "If unaffordable, lose 6 Clinic.",
                E(
                    "Refrigeration repaired: -$12.",
                    money: -12),
                E(
                    "Repairs were unaffordable: -6 Clinic.",
                    clinic: -6)
            ),

            C(
                "Let Supplies Spoil",
                "Lose 1 Medicine and 6 Clinic. " +
                "If you have no Medicine, " +
                "lose 6 Clinic.",
                E(
                    "Medicine spoiled: " +
                    "-1 Medicine, -6 Clinic.",
                    medicine: -1, clinic: -6),
                E(
                    "Care deteriorated without " +
                    "refrigeration: -6 Clinic.",
                    clinic: -6)
            )
        ),

        new EventDefinition(
            "RELIEF DELIVERY\n\n" +
            "A small relief shipment " +
            "reaches the rural clinic.",

            C(
                "Help Unload",
                "Lose 5 Health helping, " +
                "but gain 3 Medicine.",
                E(
                    "Helped unload supplies: " +
                    "-5 Health, +3 Medicine.",
                    health: -5, medicine: 3)
            ),

            C(
                "Pay Transport ($10)",
                "Spend $10 and gain 4 Food " +
                "and 1 Medicine. " +
                "If unaffordable, nothing happens.",
                E(
                    "Paid transport for relief supplies: " +
                    "-$10, +4 Food, +1 Medicine.",
                    money: -10, food: 4, medicine: 1),
                E(
                    "Couldn't pay transport costs.")
            ),

            C(
                "Decline Delivery",
                "Keep resources. " +
                "Nothing changes.",
                E(
                    "Declined the delivery.")
            )
        )
    };

    // =====================================
    // EVENT SELECTION
    // =====================================

    public void GenerateEvent(int level)
    {
        int first = level == 1
            ? 0
            : EventsPerLevel;

        int choice = Random.Range(
            first, first + EventsPerLevel);

        // Avoid repeating the previous event.
        if (choice == previousEvent)
        {
            int offset = Random.Range(
                1, EventsPerLevel);

            choice = first +
                (choice - first + offset) %
                EventsPerLevel;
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

    // Used by the event hover tooltips.
    public string GetChoiceTooltip(int choice)
    {
        if (currentEvent < 0 ||
            choice < 1 || choice > 3)
            return "";

        return definitions[currentEvent]
            .Choices[choice - 1].Tooltip;
    }

    // =====================================
    // EVENT RESOLUTION
    // =====================================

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

        Choice option = definitions[currentEvent]
            .Choices[choice - 1];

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
