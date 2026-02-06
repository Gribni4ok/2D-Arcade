namespace FoxAndChiks.Creatures
{
    public class CreatureBehaviourFlagsHandler
    {
        public bool IsAttackingMelee { get; set; } = false;
        public bool IsAttackingRange { get; set; } = false;
        public bool IsPlayerVisible { get; set; } = false;
        public bool IsCaught { get; set; } = false;
        public bool IsCrouching { get; set; } = false;
    }
}