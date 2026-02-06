namespace FoxAndChiks.Creatures.Stats
{
    [System.Serializable]
    public class Modifier
    {
        public bool IsMultiplicator = false; // Множитель в формате от -1 до 1
        public float Value = 0; // Добавляемое значение
        public float Timer = 0; // Время действия модификатора
        public bool IsDeletable = true; // Возможно ли удалить модификатор
        public Modifier(Modifier mod)
        {
            Value = mod.Value;
            IsMultiplicator = mod.IsMultiplicator;
            Timer = mod.Timer;
        }
        public Modifier(float value, bool isMult = false, float timer = 0)
        {
            Value = value;
            IsMultiplicator = isMult;
            Timer = timer;
        }
    }
}