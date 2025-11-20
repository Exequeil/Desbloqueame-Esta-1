using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _1
{
    public class Ball
    {
        private Texture2D texture;
        private Vector2 position;
        private Vector2 velocity;
        private int screenWidth;
        private int screenHeight;
        private bool launched = false;

        private const float Scale = 0.15f;
        private const float SpeedIncrease = 1.05f;

        public bool Fell { get; private set; } = false;

        public Rectangle Bounds => new Rectangle(
            (int)position.X,
            (int)position.Y,
            (int)(texture.Width * Scale),
            (int)(texture.Height * Scale)
        );

        public Vector2 Position => position;

        public Ball(Texture2D texture, int screenWidth, int screenHeight)
        {
            this.texture = texture;
            this.screenWidth = screenWidth;
            this.screenHeight = screenHeight;
        }

        public void Reset(Vector2 paddlePosition, int paddleWidth)
        {
            position = new Vector2(
                paddlePosition.X + (paddleWidth / 2f) - (texture.Width * Scale / 2f),
                paddlePosition.Y - texture.Height * Scale
            );

            velocity = Vector2.Zero;
            launched = false;
            Fell = false;
        }

        public void Update(GameTime gameTime, Rectangle paddleBounds, Vector2 paddlePosition, int paddleWidth, Rectangle containerBox)
        {
            if (!launched)
            {
                position.X = paddlePosition.X + (paddleWidth / 2f) - (texture.Width * Scale / 2f);
                position.Y = paddlePosition.Y - texture.Height * Scale;

                if (Keyboard.GetState().IsKeyDown(Keys.Space))
                {
                    velocity = new Vector2(4, -4);
                    launched = true;
                }
            }
            else
            {
                position += velocity;

                // Rebote contra los bordes de la caja
                if (position.X <= containerBox.Left)
                {
                    position.X = containerBox.Left;
                    velocity.X *= -1;
                }
                if (position.X + texture.Width * Scale >= containerBox.Right)
                {
                    position.X = containerBox.Right - texture.Width * Scale;
                    velocity.X *= -1;
                }
                if (position.Y <= containerBox.Top)
                {
                    position.Y = containerBox.Top;
                    velocity.Y *= -1;
                }
                if (position.Y + texture.Height * Scale >= containerBox.Bottom)
                {
                    Fell = true;
                    launched = false;
                    return;
                }

                // Rebote contra la paleta
                if (Bounds.Intersects(paddleBounds))
                {
                    velocity.Y *= -1;
                    position.Y = paddleBounds.Y - texture.Height * Scale;
                    velocity *= SpeedIncrease;
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, position, null, Color.White, 0f, Vector2.Zero, Scale, SpriteEffects.None, 0f);
        }
    }
}
