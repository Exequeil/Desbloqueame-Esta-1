using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _1
{
    public class Paddle
    {
        private Texture2D texture;
        private Vector2 position;
        private float speed = 8f;
        private const float Scale = 0.3f;

        private Rectangle gameBounds;

        public Rectangle Bounds => new Rectangle(
            (int)position.X,
            (int)position.Y,
            (int)(texture.Width * Scale),
            (int)(texture.Height * Scale)
        );

        public Vector2 Position => position;
        public int Width => (int)(texture.Width * Scale);

        public Paddle(Texture2D texture, Rectangle bounds)
        {
            this.texture = texture;
            this.gameBounds = bounds;

            // 👉 Paleta más baja dentro de la caja contenedora
            position = new Vector2(
                bounds.Width / 2f - texture.Width * Scale / 2f,
                bounds.Bottom - texture.Height * Scale - 80 // bajada ajustada
            );
        }

        public void Update(KeyboardState keyboard)
        {
            if (keyboard.IsKeyDown(Keys.Left))
                position.X -= speed;
            if (keyboard.IsKeyDown(Keys.Right))
                position.X += speed;

            // 👉 Limitar dentro de la caja contenedora
            if (position.X < gameBounds.Left)
                position.X = gameBounds.Left;
            if (position.X + texture.Width * Scale > gameBounds.Right)
                position.X = gameBounds.Right - texture.Width * Scale;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, position, null, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.None, 0f);
        }
    }
}
