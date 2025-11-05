using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Diagnostics;

namespace Tetris_v1
{
    public class Grid
    {
        //textures
        private Texture2D blocktexture;
        private int blocksize = 40;

        //Colors
        private Color emptycolor = Color.White;

        //array
        public Color[,] gridarray;
        
        //Spirebatch
        private SpriteBatch spriteBatch;

        public Grid(Texture2D b, SpriteBatch batch)
        {
            blocktexture = b;
            spriteBatch = batch;

            MakeGrid();
        }
        public void DrawGrid() //Draw van de Grid (60fps)
        {
            for (int x = 0; x < gridarray.GetLength(0); x++)
            {
                for (int y = 0; y < gridarray.GetLength(1); y++)
                {
                    spriteBatch.Draw(blocktexture, new Rectangle(x * blocksize, y * blocksize, blocksize, blocksize), gridarray[x,y]);
                    spriteBatch.Draw(blocktexture, new Rectangle(x * blocksize, 2 * blocksize, blocksize, blocksize), new Color(255, 0, 0, 2));
                }
            }
        }

        

        private void MakeGrid()
        {
            gridarray = new Color[10, 20];

            for (int x = 0; x < 10; x++)
            {
                for (int y = 0; y < 20; y++)
                {
                    gridarray[x, y] = emptycolor;
                }
            }
        }
    }
}
