namespace FoxAndChiks.SoundFX
{
    public class AudioClipOnCooldown
    {
        public string AudioClipName { get; private set; }
        public float Timer { get; set; }
        public AudioClipOnCooldown(string name, float time)
        {
            AudioClipName = name;
            Timer = time;
        }
    }
}
