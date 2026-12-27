using System.Diagnostics;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;


namespace Minesweeper
{
    public partial class Form1 : Form
    {
        const int fsize = 32;
        const int cnt1 = 16;
        const int cnt2 = 16;
        const int d1 = 10;
        const int d2 = 100;
        const int bombs = 39;
        const int rx = 20;
        const int ry = 20;
        const int rl1 = 2 * d1 + cnt1 * fsize;
        const int rl2 = d1 + d2 + cnt2 * fsize;
        int b1x = rx + d1 + cnt1 / 2 * fsize - fsize;
        int b1y = ry + fsize;
        int b1w = 2 * fsize;
        int b1h = fsize;
        int l1x = d1 + rx + fsize;
        int l1y = ry + fsize;
        int t1x = rx + fsize * cnt1 - fsize;
        int t1y = ry + fsize;
        int l2x = rx + d1;
        int l2y = ry + rl2;
        bool[,] b = new bool[cnt2 + 5, cnt1 + 5];
        bool[,] vis = new bool[cnt2 + 5, cnt1 + 5];
        int[,] mat = new int[cnt2 + 5, cnt1 + 5];
        bool[,] flag = new bool[cnt2 + 5, cnt1 + 5];
        bool playing = true;
        bool win = false;
        bool firstclick = false;
        int minecount = bombs;
        int dx = -1;
        int dy = -1;
        int time = 0;
        Brush[] brushes = { Brushes.LightSlateGray, Brushes.Blue, Brushes.Green, Brushes.Red, Brushes.DarkBlue, Brushes.DarkRed, Brushes.Turquoise, Brushes.Black, Brushes.Gray};


        Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
        }
        bool f(int i, int j)
        {
            int[] a = { -1, -1, -1, 0, 1, 1, 1, 0 };
            int[] b1 = { -1, 0, 1, 1, 1, 0, -1, -1 };

            int cnt = 0;

            for (int p = 0; p < 8; p++)
            {
                if (b[i + a[p], j + b1[p]]) cnt++;
            }


            mat[i, j] = cnt;

            return (cnt == 0);
        }

        public void dfs(int i, int j)
        {
            if (i < 1 || i > cnt2 || j < 1 || j > cnt1) return;
            if (flag[i, j]) return;
            if (vis[i, j]) return;
            vis[i, j] = true;
            if (!f(i, j)) return;

            mat[i, j] = 0;

            int[] a = { -1, -1, -1, 0, 1, 1, 1, 0 };
            int[] b = { -1, 0, 1, 1, 1, 0, -1, -1 };

            for (int p = 0; p < 8; p++)
            {
                dfs(i + a[p], j + b[p]);
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen p = new Pen(Color.Black);
            Brush brush1 = new SolidBrush(Color.LightGray);
            Brush brush2 = new SolidBrush(Color.Black);
            Brush brush3 = new SolidBrush(Color.Yellow);
            Brush brush4 = new SolidBrush(Color.Red);
            Brush brush5 = new SolidBrush(Color.Green);
            Pen p1 = new Pen(Color.Red);


            g.FillRectangle(brush1, new Rectangle(rx, ry, rl1, rl2));
            g.FillRectangle(brush3, new Rectangle(b1x, b1y, b1w, b1h));
            g.DrawString(minecount.ToString(), new Font(FontFamily.GenericMonospace, 12), Brushes.Blue, l1x, l1y);
            g.DrawString(time.ToString(), new Font(FontFamily.GenericMonospace, 12), Brushes.Blue, t1x, t1y);


            for (int i = 0; i <= cnt1; i++)
            {
                g.DrawLine(p, rx + d1 + i * fsize, ry + d2, rx + d1 + i * fsize, ry + d2 + cnt2 * fsize);
            }

            for (int i = 0; i <= cnt2; i++)
            {
                g.DrawLine(p, rx + d1, ry + d2 + i * fsize, rx + d1 + cnt1 * fsize, ry + d2 + i * fsize);
            }

            if (playing)
            {
                g.FillRectangle(brush3, new Rectangle(b1x, b1y, b1w, b1h));

            }
            else
            {
                if (win)
                {
                    g.FillRectangle(brush5, new Rectangle(b1x, b1y, b1w, b1h));
                    g.DrawString("Great job, you win!!!", new Font(FontFamily.GenericMonospace, 12), Brushes.Blue, l2x, l2y);
                }
                else
                {
                    g.FillRectangle(brush4, new Rectangle(b1x, b1y, b1w, b1h));
                    g.DrawString("You lose, better luck next time!!!", new Font(FontFamily.GenericMonospace, 12), Brushes.Red, l2x, l2y);
                }
            }

            for(int i = 1; i <= cnt2; i++)
            {
                for(int j = 1; j <= cnt1; j++)
                {
                    if (vis[i, j])
                    {
                        if (mat[i, j] != 0)
                        {
                            g.DrawString(mat[i, j].ToString(), new Font(FontFamily.GenericMonospace, 12), brushes[mat[i, j]], rx + d1 + fsize * (j - 1) + fsize / 4, ry + d2 + fsize * (i - 1) + fsize / 4);
                        }
                        else
                        {
                            g.FillRectangle(Brushes.LightSlateGray, new Rectangle(rx + d1 + (j - 1) * fsize + 1, ry + d2 + (i - 1) * fsize + 1, fsize - 1, fsize - 1));
                        }
                    }
                    else
                    {
                        if((playing && flag[i, j]) || win)
                        {
                            g.DrawString("f", new Font(FontFamily.GenericMonospace, 12), Brushes.IndianRed, rx + d1 + fsize * (j - 1) + fsize / 4, ry + d2 + fsize * (i - 1) + fsize / 4);
                        }
                    }

                    if (!playing && !win)
                    {
                        if (flag[i, j])
                        {
                            if (!b[i, j])
                            {
                                g.FillRectangle(brush2, new Rectangle(rx + d1 + (j - 1) * fsize, ry + d2 + (i - 1) * fsize, fsize, fsize));
                                g.DrawLine(p1, rx + d1 + (j - 1) * fsize, ry + d2 + (i - 1) * fsize, rx + d1 + j * fsize, ry + d2 + i * fsize);
                                g.DrawLine(p1, rx + d1 + (j - 1) * fsize, ry + d2 + i * fsize, rx + d1 + j * fsize, ry + d2 + (i - 1) * fsize);

                            }
                            else
                            {
                                g.DrawString("f", new Font(FontFamily.GenericMonospace, 12), Brushes.IndianRed, rx + d1 + fsize * (j - 1) + fsize / 4, ry + d2 + fsize * (i - 1) + fsize / 4);
                            }
                        }
                        else
                        {
                            if (b[i, j])
                            {
                                g.FillRectangle(brush2, new Rectangle(rx + d1 + (j - 1) * fsize, ry + d2 + (i - 1) * fsize, fsize, fsize));
                                if (i == dy && j == dx)
                                {
                                    g.FillRectangle(brush4, new Rectangle(rx + d1 + (j - 1) * fsize, ry + d2 + (i - 1) * fsize, fsize, fsize));
                                    g.FillRectangle(brush2, new Rectangle(rx + d1 + (j - 1) * fsize + fsize / 8, ry + d2 + (i - 1) * fsize + fsize / 8, fsize * 3 / 4, fsize * 3 / 4));
                                }
                            }
                        }
                    }
                }
            }
        }


        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            int x = e.X;
            int y = e.Y;
            if (playing)
            {
                if (x <= rx + d1 + cnt1 * fsize && x >= rx + d1 && y <= ry + d2 + cnt2 * fsize && y >= ry + d2)
                {
                    x -= (rx + d1);
                    y -= (ry + d2);

                    x /= fsize; x++;
                    y /= fsize; y++;

                    if (!firstclick)
                    {
                        int cnt = 0;
                        while (cnt < bombs)
                        {
                            int r = rand.Next(1, cnt2 + 1);
                            int c = rand.Next(1, cnt1 + 1);

                            if (!b[r, c] && (r <= y - 1 || r >= y + 1) && (c <= x - 1 || c >= x + 1))
                            {
                                b[r, c] = true;
                                cnt++;
                            }
                        }
                    }
                    firstclick = true;
                    if (e.Button == MouseButtons.Left)
                    {
                        if (!b[y, x])
                        {
                            dfs(y, x);
                        }
                        else
                        {
                            if (!flag[y, x])
                            {
                                playing = false;
                                dx = x;
                                dy = y;
                            }
                        }
                    }
                    if (e.Button == MouseButtons.Right)
                    {
                        if (!flag[y, x])
                        {
                            if (!vis[y, x])
                            {
                                minecount--;
                                flag[y, x] = true;
                            }
                        }
                        else
                        {
                            minecount++;
                            flag[y, x] = false;
                        }
                    }
                }
            }
            if (x >= b1x && y >= b1y && x <= b1x + b1w && y <= b1y + b1h && e.Button == MouseButtons.Left)
            {
                x -= (rx + d1);
                y -= (ry + d2);

                x /= fsize; x++;
                y /= fsize; y++;
                for (int i = 1; i <= cnt2; i++)
                {
                    for (int j = 1; j <= cnt1; j++)
                    {
                        b[i, j] = false;
                        flag[i, j] = false;
                        vis[i, j] = false;
                        mat[i, j] = 0;
                    }
                }
                playing = true;
                firstclick = false;
                win = false;
                minecount = bombs;
                time = 0;
                dx = -1;
                dy = -1;
            }
            Invalidate();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ClientSize = new System.Drawing.Size(d1 + rx + fsize * cnt1 + 100, d2 + ry + fsize * cnt2 + 100);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int cnt = 0;

            for (int i = 1; i <= cnt2; i++)
            {
                for (int j = 1; j <= cnt1; j++)
                {
                    if (vis[i, j]) cnt++;
                }
            }

            if (cnt == cnt1 * cnt2 - bombs)
            {
                firstclick = false;
                playing = false;
                win = true;
                minecount = 0;
                time = 0;
            }

            if (playing && firstclick) time++;
            Invalidate();

        }
    }
}