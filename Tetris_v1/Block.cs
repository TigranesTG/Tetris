using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Diagnostics;
using System.Linq.Expressions;

namespace Tetris_v1
{
    public class Block
    {
        private int blockgridpositionX;
        private int blockgridpositionY;
        private Color blockcolor;

        //textures
        private Texture2D blocktexture;
        private int blocksize = 40;

        //Spritebatch
        private SpriteBatch spritebatch;

        private KeyboardState currentstate;

        private Color[,] blockgrid;

        private static Random r = new Random();

        //Class
        private Grid grid;

        private TetrisMain main;

        //time
        private float Nextinterval = 1;
        private float interval = 1;

        

        public Block(Texture2D _texture, SpriteBatch _spritebatch, Grid g, TetrisMain m, int Seconds)
        {
            blocktexture = _texture;
            spritebatch = _spritebatch;
            grid = g;
            main = m;

            Nextinterval = Seconds;
            main.Score = 0;

            ResetBlock();
        }

        private void SetStartPosition(int x, int y)
        {
            blockgridpositionX = x;
            blockgridpositionY = y;
        }

        public void UpdateBlock(GameTime time) //update voor block (60fps)
        {
            KeyboardState previousstate = currentstate;
            currentstate = Keyboard.GetState();

            if (previousstate.IsKeyUp(Keys.D) && currentstate.IsKeyDown(Keys.D))
            {
                MoveRight();
            }
            if (previousstate.IsKeyUp(Keys.A) && currentstate.IsKeyDown(Keys.A))
            {
                MoveLeft();
            }
            if (previousstate.IsKeyUp(Keys.Space) && currentstate.IsKeyDown(Keys.Space))
            {
                MoveToBottom(time);
            }

            if (previousstate.IsKeyUp(Keys.Left) && currentstate.IsKeyDown(Keys.Left))
            {
                RotateLeft();
            }
            if (previousstate.IsKeyUp(Keys.Right) && currentstate.IsKeyDown(Keys.Right))
            {
                RotateRight();
            }

            //Auto move down
            if (time.TotalGameTime.TotalSeconds >= Nextinterval)
            {
                MoveDown();
                Nextinterval += interval - 0.1f * main.Level;
            }
        }

        public void DrawBlock()
        {
            for (int x = blockgridpositionX; x < (blockgridpositionX + blockgrid.GetLength(0)); x++)
            {
                for (int y = blockgridpositionY; y < (blockgridpositionY + blockgrid.GetLength(1)); y++)
                {
                    if (x < 10 && y < 20)
                    {
                        if (blockgrid[x - blockgridpositionX, y - blockgridpositionY] != Color.White)
                        {
                            spritebatch.Draw(blocktexture, new Rectangle(x * blocksize, y * blocksize, blocksize, blocksize), blockgrid[x - blockgridpositionX, y - blockgridpositionY]);
                        }
                    }
                }
            }
        }

        private void MakeBlockGrid()
        {
            int random = r.Next(0, 7);
            switch (random)
            {
                case 0: // Vierkant
                    SetStartPosition(4, 0);
                    blockgrid = new Color[2, 2];
                    for (int x = 0; x < blockgrid.GetLength(0); x++)
                    {
                        for (int y = 0; y < blockgrid.GetLength(1); y++)
                        {
                            blockgrid[x, y] = blockcolor;
                        }
                    }
                    break;
                case 1: //Balk
                    SetStartPosition(3, -1);
                    blockgrid = new Color[4, 4]
                    {
                        {Color.White, blockcolor, Color.White,Color.White },
                        {Color.White, blockcolor, Color.White, Color.White },
                        {Color.White, blockcolor, Color.White,Color.White },
                        {Color.White, blockcolor, Color.White,Color.White },
                    };
                    break;
                case 2: //T-blokje
                    SetStartPosition(4, -1);
                    blockgrid = new Color[3, 3]
                    {
                        {Color.White, blockcolor, Color.White },
                        {Color.White, blockcolor, blockcolor},
                        {Color.White, blockcolor, Color.White },
                    };
                    break;
                case 3: //L-links
                    SetStartPosition(4, -1);
                    blockgrid = new Color[3, 3]
                    {
                        {Color.White, blockcolor, blockcolor },
                        {Color.White, blockcolor, Color.White},
                        {Color.White, blockcolor, Color.White },
                    };
                    break;
                case 4: //L-rechts
                    SetStartPosition(4, -1);
                    blockgrid = new Color[3, 3]
                    {
                        {Color.White, blockcolor, Color.White },
                        {Color.White, blockcolor, Color.White},
                        {Color.White, blockcolor, blockcolor },
                    };
                    break;
                case 5: //S-links
                    SetStartPosition(4, 0);
                    blockgrid = new Color[3, 3]
                    {
                        {Color.White, blockcolor, Color.White },
                        {blockcolor, blockcolor, Color.White},
                        {blockcolor, Color.White, Color.White },
                    };
                    break;
                case 6://S-rechts
                    SetStartPosition(4, 0);
                    blockgrid = new Color[3, 3]
                    {
                        {blockcolor, Color.White, Color.White },
                        {blockcolor, blockcolor, Color.White},
                        {Color.White, blockcolor, Color.White },
                    };
                    break;
                default:

                    break;

            }
        }

        private void MoveDown()
        {
            if (Past(0, 1, blockgrid) == Checkstatus.Past)
            {
                blockgridpositionY += 1;
            }
            else if (Past(0, 1, blockgrid) == Checkstatus.PastNiet)
            {
                Debug.Write("PastNiet");
                UpdateGrid();
                ResetBlock();
                CheckFullRows();
            }
            else
            {
                Debug.Write("OutsideBounds!!!");
            }
        }

        private void MoveLeft()
        {
            if (Past(-1, 0, blockgrid) == Checkstatus.Past)
            {
                blockgridpositionX -= 1;
            }
            else if (Past(-1, 0, blockgrid) == Checkstatus.PastNiet)
            {
                Debug.Write("PastNiet");
            }
            else
            {
                Debug.Write("OutsideBounds!!!");
            }
        }

        private void MoveRight()
        {
            if (Past(1, 0, blockgrid) == Checkstatus.Past)
            {
                blockgridpositionX += 1;
            }
            else if (Past(1, 0, blockgrid) == Checkstatus.PastNiet)
            {
                Debug.Write("PastNiet");
            }
            else
            {
                Debug.Write("OutsideBounds!!!");
            }
        }
        private void MoveToBottom(GameTime t)
        {
            int counter = 0;

            for (int y = 1; y < 20; y++)
            {
                if (Past(0, y, blockgrid) == Checkstatus.Past)
                {
                    counter++;
                }
                else
                {
                    break;
                }
            }

            blockgridpositionY += counter;
            Nextinterval = (float)t.TotalGameTime.TotalSeconds + 1;
            UpdateGrid();
            ResetBlock();
            CheckFullRows();

            main.Score += counter;
        }

        private void RotateRight()
        {
            int p = blockgrid.GetLength(0);
            Color[,] NewMatrix = new Color[p, p];

            for (int x = 0; x < p; x++)
            {
                for (int y = 0; y < p; y++)
                {
                    NewMatrix[x, y] = blockgrid[y, p - x - 1];
                }
            }

            if (Past(0, 0, NewMatrix) == Checkstatus.Past)
            {
                blockgrid = NewMatrix;
            }
        }

        private void RotateLeft()
        {
            int p = blockgrid.GetLength(0);
            Color[,] NewMatrix = new Color[p, p];

            for (int x = 0; x < p; x++)
            {
                for (int y = 0; y < p; y++)
                {
                    NewMatrix[x, y] = blockgrid[p - y - 1, x];
                }
            }

            if (Past(0, 0, NewMatrix) == Checkstatus.Past)
            {
                blockgrid = NewMatrix;
            }
        }

        private void MakeRandomBlockColor()
        {
            int random = r.Next(0, 7);
            switch (random)
            {
                case 0:
                    blockcolor = Color.Red;
                    break;
                case 1:
                    blockcolor = Color.Orange;
                    break;
                case 2:
                    blockcolor = Color.Yellow;
                    break;
                case 3:
                    blockcolor = Color.Green;
                    break;
                case 4:
                    blockcolor = Color.LightBlue;
                    break;
                case 5:
                    blockcolor = Color.DarkBlue;
                    break;
                case 6:
                    blockcolor = Color.Purple;
                    break;
                default:
                    blockcolor = Color.White;
                    break;
            }
        }

        private Checkstatus Past(int AddX, int AddY, Color[,] blockmatrix)
        {
            int NewXPos = blockgridpositionX + AddX;
            int NewYPos = blockgridpositionY + AddY;

            for (int x = NewXPos; x < (NewXPos + blockmatrix.GetLength(0)); x++)
            {
                for (int y = NewYPos; y < (NewYPos + blockmatrix.GetLength(1)); y++)
                {
                    if (blockmatrix[x - NewXPos, y - NewYPos] != Color.White)
                    {
                        if (x >= 0 && x < 10 && y >= 0)
                        {
                            if (y < 20)
                            {
                                if (grid.gridarray[x, y] != Color.White && blockmatrix[x - NewXPos, y - NewYPos] != Color.White)
                                {
                                    return Checkstatus.PastNiet;
                                }
                            }
                            else
                            {
                                return Checkstatus.PastNiet;
                            }
                        }
                        else
                        {
                            return Checkstatus.OutsideBounds;
                        }
                    }
                }
            }

            return Checkstatus.Past;
        }

        private void UpdateGrid()
        {
            for (int x = blockgridpositionX; x < blockgridpositionX + blockgrid.GetLength(0); x++)
            {
                for (int y = blockgridpositionY; y < blockgridpositionY + blockgrid.GetLength(1); y++)
                {
                    if (blockgrid[x - blockgridpositionX, y - blockgridpositionY] != Color.White)
                    {
                        if (y > 2)
                        {
                            grid.gridarray[x, y] = blockgrid[x - blockgridpositionX, y - blockgridpositionY];
                        }
                        else
                        {
                            main.SetGameState = TetrisMain.Gamestate.EndScreen;
                        }
                    }
                }
            }
        }

        private void CheckFullRows()
        {
            int counter = 0;

            for (int y = 0; y < grid.gridarray.GetLength(1); y++)
            {
                for (int x = 0; x < grid.gridarray.GetLength(0); x++)
                {
                    if (grid.gridarray[x, y] != Color.White)
                    {
                        counter++;
                    }
                }

                if (counter == 10)
                {
                    DeleteRow(y);
                    main.Score += 10;
                }

                counter = 0;
            }
        }

        private void DeleteRow(int RowY)
        {
            for (int x = 0; x < grid.gridarray.GetLength(0); x++)
            {
                grid.gridarray[x, RowY] = Color.White;
            }

            for (int y = RowY; y > 0; y--)
            {
                for (int x = 0; x < grid.gridarray.GetLength(0); x++)
                {
                    grid.gridarray[x, y] = grid.gridarray[x, y - 1];
                }
            }
        }

        private void ResetBlock()
        {
            MakeRandomBlockColor();
            MakeBlockGrid();
            Nextinterval++;
        }

        private enum Checkstatus
        {
            Past, 
            PastNiet,
            OutsideBounds,
        }

        

    }
}
