namespace MyRetroGame
{
    public class Player
    {
        // Core Identity
        public string Name { get; set; }

        // Primary Stats
        public int Level { get; set; }
        public int MaxHP { get; set; }
        public int CurrentHP { get; set; }

        // Future Stats (placeholders)
        public int Attack { get; set; }
        public int Defense { get; set; }

        // Progression
        public int Experience { get; set; }

        // Derived State
        public bool IsAlive => CurrentHP > 0;

        // Constructor
        public Player(string name, int maxHP, int attack, int defense)
        {
            Name = name;
            Level = 1;
            MaxHP = maxHP;
            CurrentHP = maxHP;
            Attack = attack;
            Defense = defense;
            Experience = 0;
        }

        // Core Behavior
        public void TakeDamage(int amount)
        {
            //amount = amount;
            CurrentHP = CurrentHP - amount;
        }

        public void Heal(int amount)
        {
            //amount = amount;
            CurrentHP = CurrentHP + amount;
        }
    }
}