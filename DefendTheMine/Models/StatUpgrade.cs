namespace DefendTheMine.Models
{
    public class StatUpgrade
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public float Value { get; set; }
        public StatType Type { get; set; }

        public StatUpgrade(string name, string description, float value, StatType type)
        {
            Name = name;
            Description = description;
            Value = value;
            Type = type;
        }
    }
}