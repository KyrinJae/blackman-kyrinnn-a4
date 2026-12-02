namespace MohawkGame2D
{
    public class Game
    {
        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Blob Siege");
        }

        public void Update()
        {
            Window.ClearBackground(new Color("#15242B"));
            Text.Color = Color.White;
            Text.Draw("Blob Siege", 24, 24);
        }
    }
}
