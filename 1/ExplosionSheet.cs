using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _1
{
    public class ExplosionSheet
    {
        private Texture2D sheet;
        private Vector2 position;
        private int frameCount;
        private int currentFrame;
        private double frameTimer;
        private double frameInterval;
        private float scale;

        private int frameWidth;
        private int frameHeight;

        public bool Finished { get; private set; } = false;

        public ExplosionSheet(Texture2D sheet, Vector2 position, int frameCount, float scale = 0.5f, double frameInterval = 100)
        {
            this.sheet = sheet;
            this.position = new Vector2(position.X, MathHelper.Clamp(position.Y, 0, 1080 - sheet.Height * scale));
            this.frameCount = frameCount;
            this.scale = scale;
            this.frameInterval = frameInterval;

            frameWidth = sheet.Width / frameCount; // divide el ancho total en partes iguales
            frameHeight = sheet.Height;

            currentFrame = 0;
            frameTimer = 0;
        }

        public void Update(GameTime gameTime)
        {
            if (Finished)
                return;

            frameTimer += gameTime.ElapsedGameTime.TotalMilliseconds;

            if (frameTimer >= frameInterval)
            {
                currentFrame++;
                frameTimer = 0;

                if (currentFrame >= frameCount)
                    Finished = true;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (!Finished)
            {
                Rectangle sourceRect = new Rectangle(currentFrame * frameWidth, 0, frameWidth, frameHeight);

                spriteBatch.Draw(
                    sheet,
                    position,
                    sourceRect,
                    Color.White,
                    0f,
                    Vector2.Zero,
                    scale,
                    SpriteEffects.None,
                    0f
                );
            }
        }
    }
}
