using System.Drawing;

namespace Flappy_bird
{
    internal class TheWall
    {
        public int x;
        public int y;
        public System.Drawing.Image wallImg;
        public int sizeX;
        public int sizeY;

        public TheWall(int x, int y, bool isRotatedImage = false)

        {
            wallImg = new Bitmap("C:\\Users\\frykt\\source\\repos\\Flappybird\\image\\tube.png");
            this.x = x;
            this.y = y;
            sizeX = 30;
            sizeY = 350;
            if (isRotatedImage)
                wallImg.RotateFlip(RotateFlipType.Rotate180FlipX);//генерація верхньої стінки

        }
    }
}
