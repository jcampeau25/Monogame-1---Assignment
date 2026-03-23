using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Monogame_1___Assignment
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Rectangle window, planeRect;
        Texture2D backgroundTexture, kanyeTexture, eminemTexture, jayzTexture, snoopTexture, pleasantTexture, tiltedTexture, durrTexture, planeTexture;
        Random generator = new Random();
        int background;
        SpriteFont badaboomFont;

        List<Texture2D> backgroundTextures = new List<Texture2D>();
        List<Rectangle> kanyeRects = new List<Rectangle>();
        List<Rectangle> eminemRects = new List<Rectangle>();
        List<Rectangle> jayzRects = new List<Rectangle>();
        List<Rectangle> snoopRects = new List<Rectangle>();


        MouseState mouseState;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;



        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            background = generator.Next(0, 3);


            window = new Rectangle(0, 0, 1000, 500);

            kanyeRects.Add(new Rectangle(640, 200, 50, 80));
            kanyeRects.Add(new Rectangle(160, 240, 100, 160));
            kanyeRects.Add(new Rectangle(490, 80, 25, 40));


            eminemRects.Add(new Rectangle(160, 230, 160, 320));
            eminemRects.Add(new Rectangle(600, 240, 100, 200));
            eminemRects.Add(new Rectangle(150, 280, 100, 200));

            jayzRects.Add(new Rectangle(340, 200, 60, 100));
            jayzRects.Add(new Rectangle(275, 250, 90, 160));
            jayzRects.Add(new Rectangle(370, 240, 40, 60));

            snoopRects.Add(new Rectangle(500, 190, 75, 150));
            snoopRects.Add(new Rectangle(430, 240, 75, 150));
            snoopRects.Add(new Rectangle(570, 270, 80, 160));

            planeRect = new Rectangle(620, 100, 100, 60);

            base.Initialize();

        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            kanyeTexture = Content.Load<Texture2D>("Images/kanye_omari_west");
            eminemTexture = Content.Load<Texture2D>("Images/eminem");
            jayzTexture = Content.Load<Texture2D>("Images/jayz");
            snoopTexture = Content.Load<Texture2D>("Images/snoop");
            planeTexture = Content.Load<Texture2D>("Images/fort_plane");
            backgroundTextures.Add(Content.Load<Texture2D>("Images/pleasant"));
            backgroundTextures.Add(Content.Load<Texture2D>("Images/tilted"));
            backgroundTextures.Add(Content.Load<Texture2D>("Images/durrburger"));
            badaboomFont = Content.Load<SpriteFont>("badaboomFont");


        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here


            mouseState = Mouse.GetState();
            this.Window.Title = $"x = {mouseState.X}, y = {mouseState.Y}";

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            _spriteBatch.Draw(backgroundTextures[background], window, Color.White);

            _spriteBatch.Draw(planeTexture, planeRect, null, Color.White, MathHelper.Pi, Vector2.Zero, SpriteEffects.None, 1f);

            _spriteBatch.Draw(kanyeTexture, kanyeRects[background], Color.White);
            _spriteBatch.Draw(eminemTexture, eminemRects[background], Color.White);
            _spriteBatch.Draw(jayzTexture, jayzRects[background], Color.White * 0.5f);
            _spriteBatch.Draw(snoopTexture, snoopRects[background], null, Color.White, 0f, Vector2.Zero, SpriteEffects.FlipHorizontally, 1f);


            if (background == 0)
            {
                _spriteBatch.DrawString(badaboomFont, "Pleasant Park", new Vector2(10, 10), Color.White);

            }

            else if (background == 1)
            {
                _spriteBatch.DrawString(badaboomFont, "Tilted Towers", new Vector2(10, 10), Color.White);

            }

            else if (background == 2)
            {
                _spriteBatch.DrawString(badaboomFont, "Greasy Grove", new Vector2(10, 10), Color.White);

            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
