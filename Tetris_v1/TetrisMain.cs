using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Tetris_v1
{
    public class TetrisMain : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        //textures
        private Texture2D blocktexture;
        
        //Text
        private SpriteFont _font;

        //Classes
        private Grid grid;
        private Block block;

        //Gamestate
        private Gamestate state;

        //Keyboard
        private KeyboardState currentstate;

        //Stats
        public int Score = 0;
        public int Level = 0;


        public TetrisMain()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            state = Gamestate.Game;
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 800;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            blocktexture = Content.Load<Texture2D>("block3");
            _font = Content.Load<SpriteFont>("File");

            grid = new Grid(blocktexture, _spriteBatch);
            block = new Block(blocktexture, _spriteBatch, grid, this, 1);


            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState previousstate = currentstate;
            currentstate = Keyboard.GetState();

            int TotalSeconds = (int)gameTime.TotalGameTime.TotalSeconds;
            Level = Score / 100;
            if (Level > 9)
            {
                Level = 9;
            }

            // TODO: Add your update logic here

            if (state == Gamestate.Game)
            {
                block.UpdateBlock(gameTime);
            }
            if (state == Gamestate.EndScreen)
            {
                block = null;
                grid = null;

                if (previousstate.IsKeyUp(Keys.Enter) && currentstate.IsKeyDown(Keys.Enter))
                {
                    state = Gamestate.Game;
                    grid = new Grid(blocktexture, _spriteBatch);
                    block = new Block(blocktexture, _spriteBatch, grid, this, TotalSeconds);
                }
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);

            if (state == Gamestate.Game)
            {
                _spriteBatch.Begin();
                grid.DrawGrid();
                block.DrawBlock();
                DrawStats();
                _spriteBatch.End();
            }

            if (state == Gamestate.EndScreen)
            {
                _spriteBatch.Begin();
                _spriteBatch.DrawString(_font, "Helaas! Verloren! Druk op <ENTER> om opnieuw te spelen...", new Vector2(160, 400), Color.Black);
                _spriteBatch.End();
            }

            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }

        public enum Gamestate
        {
            Game,
            EndScreen
        }

        public Gamestate SetGameState
        {
            set
            {
                state = value;
            }
        }

        private void DrawStats()
        {
            _spriteBatch.DrawString(_font, "Score: " + Score, new Vector2(450, 350), Color.Black);
        }
    }
}