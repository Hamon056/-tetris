using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace tetris
{
    public partial class Form1 : Form
    {
        // Размер поля 
        private const int Cols = 10;
        private const int Rows = 20;
        private int cellSize;

        
        private int[,] grid = new int[Rows, Cols];

       
        private readonly Color[] colors =   
        [
            Color.Cyan, // I 
            Color.Yellow, // O
            Color.Purple, // T
            Color.Green, // S
            Color.Red, // Z
            Color.Blue, // J
            Color.Orange // L
        ];

        private readonly List<int[,]>[] pieces;

        private Random rand = new();
        private int currentPieceIndex; // текущая фигура
        private int currentRotation; // текущее вращение
        private int pieceX, pieceY; // позиция 

        private int nextPieceIndex; // следующая фигура

        private int score = 0; // очки
        private int baseInterval = 600; // интервал падения 

        public Form1()
        {
            InitializeComponent();

            // Вычисление размера клетки по размеру PictureBox
            cellSize = Math.Min(picBoard.Width / Cols, picBoard.Height / Rows);

            // Инициализация массива фигур
            pieces = new List<int[,]>[7];
            // I
            pieces[0] = [
                new int[,] {
                    {0,0,0,0},
                    {1,1,1,1},
                    {0,0,0,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {0,0,1,0},
                    {0,0,1,0},
                    {0,0,1,0},
                    {0,0,1,0}
                }
            ];
            // O
            pieces[1] = [ 
                new int[,] {
                    {0,1,1,0},
                    {0,1,1,0},
                    {0,0,0,0},
                    {0,0,0,0}
                }
            ];
            // T
            pieces[2] = [
                new int[,] {
                    {0,1,0,0},
                    {1,1,1,0},
                    {0,0,0,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {0,1,0,0},
                    {0,1,1,0},
                    {0,1,0,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {0,0,0,0},
                    {1,1,1,0},
                    {0,1,0,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {0,1,0,0},
                    {1,1,0,0},
                    {0,1,0,0},
                    {0,0,0,0}
                }
            ];
            // S
            pieces[3] = [
                new int[,] {
                    {0,1,1,0},
                    {1,1,0,0},
                    {0,0,0,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {1,0,0,0},
                    {1,1,0,0},
                    {0,1,0,0},
                    {0,0,0,0}
                }
            ];
            // Z
            pieces[4] = [
                new int[,] {
                    {1,1,0,0},
                    {0,1,1,0},
                    {0,0,0,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {0,1,0,0},
                    {1,1,0,0},
                    {1,0,0,0},
                    {0,0,0,0}
                }
            ];
            // J
            pieces[5] = [
                new int[,] {
                    {1,0,0,0},
                    {1,1,1,0},
                    {0,0,0,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {0,1,1,0},
                    {0,1,0,0},
                    {0,1,0,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {0,0,0,0},
                    {1,1,1,0},
                    {0,0,1,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {0,1,0,0},
                    {0,1,0,0},
                    {1,1,0,0},
                    {0,0,0,0}
                }
            ];
            // L
            pieces[6] = [
                new int[,] {
                    {0,0,1,0},
                    {1,1,1,0},
                    {0,0,0,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {0,1,0,0},
                    {0,1,0,0},
                    {0,1,1,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {0,0,0,0},
                    {1,1,1,0},
                    {1,0,0,0},
                    {0,0,0,0}
                },
                new int[,] {
                    {1,1,0,0},
                    {0,1,0,0},
                    {0,1,0,0},
                    {0,0,0,0}
                }
            ];
   
            StartNewGame();
        }

        // Запуск новой игры и сброс прогресса
        private void StartNewGame()
        {
            Array.Clear(grid, 0, grid.Length);
            score = 0;
            lblScore.Text = score.ToString();
            baseInterval = 600;
            nextPieceIndex = rand.Next(0, 7);
            SpawnPiece();
            gameTimer.Interval = baseInterval;
            gameTimer.Start();
            picBoard.Invalidate();
            picNext.Invalidate();
        }

        // Создание новой фигуры
        private void SpawnPiece()
        {
            currentPieceIndex = nextPieceIndex;
            nextPieceIndex = rand.Next(0, 7);
            currentRotation = 0;
            pieceX = (Cols / 2) - 2;
            pieceY = 0;
            if (IsCollision(pieceX, pieceY, currentPieceIndex, currentRotation))
            {
                gameTimer.Stop();
                MessageBox.Show($"Game Over\nСчет: {score}", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            picNext.Invalidate();
            picBoard.Invalidate();
        }

        // проверка столкновений 
        private bool IsCollision(int x, int y, int pieceIndex, int rotation)
        {
            var shape = pieces[pieceIndex][rotation % pieces[pieceIndex].Count];
            for (int r = 0; r < 4; r++)
            {
                for (int c = 0; c < 4; c++)
                {
                    if (shape[r, c] == 0) continue;
                    int gx = x + c;
                    int gy = y + r;
                    if (gx < 0 || gx >= Cols || gy >= Rows) return true;
                    if (gy >= 0 && grid[gy, gx] != 0) return true;
                }
            }
            return false;
        }

        // Фиксирует текущую фигуру в сетке
        private void LockPiece()
        {
            var shape = pieces[currentPieceIndex][currentRotation % pieces[currentPieceIndex].Count];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                {
                    if (shape[r, c] == 0) continue;
                    int gx = pieceX + c;
                    int gy = pieceY + r;
                    if (gy >= 0 && gy < Rows && gx >= 0 && gx < Cols)
                        grid[gy, gx] = currentPieceIndex + 1;
                }
            ClearLines();
            UpdateSpeed();
            SpawnPiece();
        }

        // Очистка полных линий 
        private void ClearLines()
        {
            int lines = 0;
            for (int r = Rows - 1; r >= 0; r--)
            {
                bool full = true;
                for (int c = 0; c < Cols; c++) 
                    if (grid[r, c] == 0) { full = false; break; }
                if (full)
                {
                    lines++;
                    for (int rr = r; rr > 0; rr--)
                        for (int cc = 0; cc < Cols; cc++)
                            grid[rr, cc] = grid[rr - 1, cc];
                    for (int cc = 0; cc < Cols; cc++) grid[0, cc] = 0;
                    r++; 
                }
            }
            if (lines > 0)
            {
                // получение очков

                if (lines == 1)
                {
                    score += lines * 100;
                }
                else if (lines == 2)
                {

                    score += lines * 150;
                }
                else
                {
                    score += lines * 200;
                }

                lblScore.Text = score.ToString();
            }
        }

        // ускорение игры 
        private void UpdateSpeed()
        {
            int levels = score / 200;
            int speedLevel = Math.Min(levels, 11);
            int newInterval = Math.Max(80, baseInterval - levels * 40);
            gameTimer.Interval = newInterval;


            lblLevel.Text = levels.ToString();
        }


        // перемещение фигуры по сетке
        private void MovePiece(int dx, int dy)
        {
            int nx = pieceX + dx;
            int ny = pieceY + dy;
            if (!IsCollision(nx, ny, currentPieceIndex, currentRotation))
            {
                pieceX = nx; pieceY = ny;
                picBoard.Invalidate();
            }
            else if (dy == 1) // фиксация фигуры
            {
                LockPiece();
            }
        }

        // вращение фигуры 
        private void RotatePiece()
        {
            int newRotation = (currentRotation + 1) % pieces[currentPieceIndex].Count;
            
            if (!IsCollision(pieceX, pieceY, currentPieceIndex, newRotation))
            {
                currentRotation = newRotation;
            }
            else if (!IsCollision(pieceX - 1, pieceY, currentPieceIndex, newRotation))
            {
                pieceX -= 1; currentRotation = newRotation;
            }
            else if (!IsCollision(pieceX + 1, pieceY, currentPieceIndex, newRotation))
            {
                pieceX += 1; currentRotation = newRotation;
            }
            picBoard.Invalidate();
        }

        // опустить фигуру вниз по таймеру
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            MovePiece(0, 1);
        }

        // Отрисовка игрового поля
        private void picBoard_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.DimGray);
            // сетка
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    int v = grid[r, c];
                    Rectangle rect = new(c * cellSize, r * cellSize, cellSize, cellSize);
                    if (v != 0)
                    {
                        using (var b = new SolidBrush(colors[v - 1]))
                            g.FillRectangle(b, rect);
                        g.DrawRectangle(Pens.Gray, rect);
                    }
                    else
                    {
                        g.DrawRectangle(Pens.DarkGray, rect);
                    }
                }
            }
            // отрисовка фигуры
            var shape = pieces[currentPieceIndex][currentRotation % pieces[currentPieceIndex].Count];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                {
                    if (shape[r, c] == 0) continue;
                    int gx = pieceX + c;
                    int gy = pieceY + r;
                    if (gy >= 0)
                    {
                        Rectangle rect = new(gx * cellSize, gy * cellSize, cellSize, cellSize);
                        using (var b = new SolidBrush(colors[currentPieceIndex]))
                            g.FillRectangle(b, rect);
                        g.DrawRectangle(Pens.White, rect);
                    }
                }
        }

        // предпросмотр следующей фигуры
        private void picNext_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.DimGray);
            int boxSize = picNext.Width; 
            int previewCell = Math.Min(boxSize / 4, boxSize / 4);
            var shape = pieces[nextPieceIndex][0];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                {
                    if (shape[r, c] == 0) continue;
                    int x = c * previewCell + (boxSize - previewCell * 4) / 2;
                    int y = r * previewCell + (boxSize - previewCell * 4) / 2;
                    Rectangle rect = new(x, y, previewCell, previewCell);
                    using (var b = new SolidBrush(colors[nextPieceIndex]))
                        g.FillRectangle(b, rect);
                    g.DrawRectangle(Pens.White, rect);
                }
        }



        // Обработка отпускания клавиш
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                UpdateSpeed();
            }

            if (e.KeyCode == Keys.S)
            {
                UpdateSpeed();
            }
        }
        

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left or Keys.A:
                    MovePiece(-1, 0);
                    return true;

                case Keys.Right or Keys.D:
                    MovePiece(1, 0);
                    return true;

                case Keys.Down or Keys.S:
                    gameTimer.Interval = 50;
                    return true;

                case Keys.Up or Keys.W:
                    RotatePiece();
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        // рестарт
        private void btnRestart_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        // выход
        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
