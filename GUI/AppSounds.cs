using System.IO;
using System.Media;
using System.Windows.Forms;

namespace GUI_Implementation
{
    internal static class AppSounds
    {
        private static string GetSoundPath(string fileName)
        {
            return Path.Combine(Application.StartupPath, "Sounds", fileName);
        }

        private static void Play(string fileName)
        {
            string path = GetSoundPath(fileName);

            if (!File.Exists(path))
            {
                return;
            }

            new SoundPlayer(path).Play();
        }

        public static void PlayError()
        {
            Play("Microsoft Windows Error.wav");
        }

        public static void PlayMessage()
        {
            Play("Message Sound Effect.wav");
        }
    }
}
