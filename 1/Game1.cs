using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _1
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Texture2D backgroundTexture;
        private Texture2D paddleTexture;
        private Texture2D ballTexture;
        private Texture2D explosionSheet;
        private Texture2D containerTexture;

        private Paddle paddle;
        private Ball ball;

        private ExplosionSheet currentExplosion;
        private Rectangle containerBox;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = 1920;
            _graphics.PreferredBackBufferHeight = 1080;
            _graphics.ApplyChanges();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            backgroundTexture = Content.Load<Texture2D>("fondo_pixel");
            paddleTexture = Content.Load<Texture2D>("paleta_1");
            ballTexture = Content.Load<Texture2D>("ball_1");
            explosionSheet = Content.Load<Texture2D>("explosion");
            containerTexture = Content.Load<Texture2D>("caja_contenedora");

            //  Caja larga y baja, tipo franja azul
            containerBox = new Rectangle(
                100,   // X: margen izquierdo
                250,   // Y: posición vertical
                1720,  // Width: casi todo el ancho
                500    // Height: franja jugable
            );

            paddle = new Paddle(paddleTexture, containerBox);
            ball = new Ball(ballTexture, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
            ball.Reset(paddle.Position, paddle.Width);
        }

        protected override void Update(GameTime gameTime)
        {
            var keyboard = Keyboard.GetState();

            if (keyboard.IsKeyDown(Keys.Escape))
                Exit();

            paddle.Update(keyboard);

            if (ball.Fell)
            {
                currentExplosion = new ExplosionSheet(explosionSheet, ball.Position, 8, 0.6f, 80);
                ball.Reset(paddle.Position, paddle.Width);
            }

            ball.Update(gameTime, paddle.Bounds, paddle.Position, paddle.Width, containerBox);

            if (currentExplosion != null)
            {
                currentExplosion.Update(gameTime);

                if (currentExplosion.Finished)
                    currentExplosion = null;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            _spriteBatch.Draw(
                backgroundTexture,
                new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight),
                Color.White
            );

            _spriteBatch.Draw(containerTexture, containerBox, Color.White);

            paddle.Draw(_spriteBatch);
            ball.Draw(_spriteBatch);

            if (currentExplosion != null)
                currentExplosion.Draw(_spriteBatch);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
