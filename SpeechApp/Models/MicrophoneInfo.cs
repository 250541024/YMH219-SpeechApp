namespace SpeechApp.Models
{
    /// <summary>Bilgisayardaki bir ses giriş aygıtı (mikrofon). ComboBox'ta ToString() ile gösterilir.</summary>
    public sealed class MicrophoneInfo
    {
        public int DeviceNumber { get; }
        public string Name { get; }

        public MicrophoneInfo(int deviceNumber, string name)
        {
            DeviceNumber = deviceNumber;
            Name = name;
        }

        public override string ToString() => Name;
    }
}
