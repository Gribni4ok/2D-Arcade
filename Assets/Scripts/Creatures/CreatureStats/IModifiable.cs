namespace FoxAndChiks.Creatures.Stats
{
    public interface IModifiable
    {
        public void AddStatModifier(CreatureStatType stat, Modifier mod);
        public void RemoveStatModifier(CreatureStatType stat, Modifier mod);
    }
}
