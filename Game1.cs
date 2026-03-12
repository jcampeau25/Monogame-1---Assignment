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

        Rectangle window;
        Texture2D backgroundTexture, kanyeTexture, eminemTexture, jayzTexture, snoopTexture, pleasantTexture, tiltedTexture, durrTexture;
        Random generator = new Random();
        int background;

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
            backgroundTextures.Add(Content.Load<Texture2D>("Images/pleasant"));
            backgroundTextures.Add(Content.Load<Texture2D>("Images/tilted"));
            backgroundTextures.Add(Content.Load<Texture2D>("Images/durrburger"));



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

            _spriteBatch.Draw(backgroundTextures[2], window, Color.White);
            _spriteBatch.Draw(kanyeTexture, kanyeRects[2], Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
