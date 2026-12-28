using _2DPixelShooterGame.GameScreenScripts;
using System.Media;

namespace _2DPixelShooterGame.OtherScripts
{
    public class GameWindow : Form
    {
        public static GameWindow Current { get; private set; } = null!;

        public GameWindow()
        {
            Current = this;
            Name = "GameWindow";
            Text = "2DPixelShooterGame";
            Size = new Size(1024, 600);
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            ShowIcon = false;

            SoundPlayer soundPlayer = new SoundPlayer(AssetsLoader.Audio["BG Audio"]);
            soundPlayer.PlayLooping();

            if (!WelcomeScreen.Instance.isSetUp)
                WelcomeScreen.Instance.SetUp();
        }
    }
}
