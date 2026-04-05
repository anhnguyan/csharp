using Microsoft.Maui.Media;

namespace FoodApp.Services;

public class AudioService
{
    public async Task Speak(string text)
    {
        await TextToSpeech.Default.SpeakAsync(text);
    }
}