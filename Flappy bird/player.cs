using System.Drawing;

namespace Flappy_bird
{

    public class Player
    {
        public float x;
        public float y;
        public System.Drawing.Image birdImg;
        public int size;
        public int score;
        public float gravityValue;
        public bool isAlive;

        public player(int x, int y)
        {
           birdImg = new Bitmap("image/bird.png");
            this.x = x;
            this.y = y;
            size = 50;
            gravityValue = 0.1f;
            isAlive = true;
            score = 0;
        }
    }
}
