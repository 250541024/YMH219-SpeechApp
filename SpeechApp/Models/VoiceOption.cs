namespace SpeechApp.Models
{
    /// <summary>
    /// Bilgisayarda yüklü bir metin okuma sesi. ComboBox'ta ToString() ile gösterilir.
    /// </summary>
    public sealed class VoiceOption
    {
        public string Id { get; }
        public string DisplayName { get; }
        public string Language { get; }
        public string Gender { get; }

        public VoiceOption(string id, string displayName, string language, string gender)
        {
            Id = id;
            DisplayName = displayName;
            Language = language;
            Gender = gender;
        }

        public override string ToString() => DisplayName + " (" + Language + ")";
    }
}
