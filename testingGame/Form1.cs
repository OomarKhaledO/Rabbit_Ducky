using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace testingGame
{
	class hero
	{
		//============================
		public List<Bitmap> walkIH;
		public List<Bitmap> idelIH;
		public List<Bitmap> runIH;
		public List<Bitmap> attkIH;
		public int walkFH;
		public int idelFH;
		public int attkFH;
		public int runFH;
		public int xh;
		public int yh;
		public bool isWalkH;
		public bool isRunH;
		public bool isIdelH;
		public bool isAttkH;
		public bool isRightH;
		public bool isLeftH;
		//============================
		public List<Bitmap> walkIR;
		public List<Bitmap> idelIR;
		public List<Bitmap> runIR;

		public List<Bitmap> walkIRL;
		public List<Bitmap> idelIRL;
		public List<Bitmap> runIRL;

		public int walkFR;
		public int idelFR;
		public int runFR;

		public int walkFRL;
		public int idelFRL;
		public int runFRL;

		public int xr;
		public int yr;
		public bool isWalkR;
		public bool isRunR;
		public bool isIdelR;
		public bool isWalkRL;
		public bool isRunRL;
		public bool isIdelRL;

		public bool isRightR;
		public bool isLeftR;
		public bool facingLeftR;
		//============================
		public bool isRat;
	}

	class ground
	{
		public int x;
		public int y;
		public int w;
		public int h;
		public Color clr;
	}

	public partial class Form1 : Form
	{
		List<hero> heros = new List<hero>();
		List<ground> grounds = new List<ground>();
		Bitmap off;
		Timer gameTimer = new Timer();

		public Form1()
		{
			this.WindowState = FormWindowState.Maximized;

			Load += Form1_Load;
			Paint += Form1_Paint;
			KeyDown += Form1_KeyDown;
			KeyUp += Form1_KeyUp;

			gameTimer.Interval = 16;   // ← 60fps instead of 10fps
			gameTimer.Tick += GameTimer_Tick;
			gameTimer.Start();
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			ground g = new ground();
			g.x = 0;
			g.y = 620;
			g.w = this.ClientSize.Width;
			g.h = this.ClientSize.Height;
			g.clr = Color.BlueViolet;
			grounds.Add(g);

			hero pnn = new hero();

			//   === < HUMAN ===
			pnn.xh = 500;
			pnn.yh = 500;
			pnn.walkIH = new List<Bitmap>();
			pnn.idelIH = new List<Bitmap>();
			pnn.runIH = new List<Bitmap>();
			pnn.attkIH = new List<Bitmap>();

			for (int i = 0; i < 6; i++) pnn.idelIH.Add(new Bitmap("hFrames\\idel\\Idle" + (i + 1) + ".png"));
			for (int i = 0; i < 10; i++) pnn.walkIH.Add(new Bitmap("hFrames\\walk\\Walk" + (i + 1) + ".png"));
			for (int i = 0; i < 10; i++) pnn.runIH.Add(new Bitmap("hFrames\\run\\Run" + (i + 1) + ".png"));
			for (int i = 0; i < 4; i++) pnn.attkIH.Add(new Bitmap("hFrames\\attack\\Attack" + (i + 1) + ".png"));
			//   === HUMAN /> ===

			//   === < RAT ===
			pnn.xr = 500;
			pnn.yr = pnn.yh + 50;
			pnn.walkIR = new List<Bitmap>();
			pnn.idelIR = new List<Bitmap>();
			pnn.runIR = new List<Bitmap>();
			pnn.walkIRL = new List<Bitmap>();
			pnn.idelIRL = new List<Bitmap>();
			pnn.runIRL = new List<Bitmap>();

			for (int i = 0; i < 6; i++) pnn.idelIR.Add(new Bitmap("rFrames\\idel\\idle" + (i + 1) + ".png"));
			for (int i = 0; i < 8; i++) pnn.walkIR.Add(new Bitmap("rFrames\\walk\\walk" + (i + 1) + ".png"));
			for (int i = 0; i < 8; i++) pnn.runIR.Add(new Bitmap("rFrames\\run\\run" + (i + 1) + ".png"));
			for (int i = 0; i < 6; i++) pnn.idelIRL.Add(new Bitmap("rFrames\\idel\\idleB" + (i + 1) + ".png"));
			for (int i = 0; i < 8; i++) pnn.walkIRL.Add(new Bitmap("rFrames\\walk\\walkB" + (i + 1) + ".png"));
			for (int i = 0; i < 8; i++) pnn.runIRL.Add(new Bitmap("rFrames\\run\\runB" + (i + 1) + ".png"));
			//   === RAT /> ===

			heros.Add(pnn);
			off = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
		}

		private void GameTimer_Tick(object sender, EventArgs e)
		{
			if (heros[0].isRat)
			{
				// --- RIGHT ---
				if (heros[0].isRightR && heros[0].isRunR)
				{
					heros[0].idelFR = 0;
					heros[0].runFR = (heros[0].runFR + 1) % heros[0].runIR.Count;
					heros[0].xr += 8;  
					heros[0].facingLeftR = false;
				}
				else if (heros[0].isRightR && heros[0].isWalkR)
				{
					heros[0].idelFR = 0;
					heros[0].walkFR = (heros[0].walkFR + 1) % heros[0].walkIR.Count;
					heros[0].xr += 3;   
					heros[0].facingLeftR = false;
				}
				// --- LEFT ---
				else if (heros[0].isLeftR && heros[0].isRunRL)
				{
					heros[0].idelFRL = 0;
					heros[0].runFRL = (heros[0].runFRL + 1) % heros[0].runIRL.Count;
					heros[0].xr -= 8;   
					heros[0].facingLeftR = true;
				}
				else if (heros[0].isLeftR && heros[0].isWalkR)
				{
					heros[0].idelFRL = 0;
					heros[0].walkFRL = (heros[0].walkFRL + 1) % heros[0].walkIRL.Count;
					heros[0].xr -= 3;  
					heros[0].facingLeftR = true;
				}
				// --- IDLE ---
				else if (heros[0].facingLeftR)
				{
					heros[0].idelFRL = (heros[0].idelFRL + 1) % heros[0].idelIRL.Count;
				}
				else
				{
					heros[0].idelFR = (heros[0].idelFR + 1) % heros[0].idelIR.Count;
				}
			}
			else
			{
				if (heros[0].isWalkH)
				{
					heros[0].idelFH = 0;
					heros[0].walkFH = (heros[0].walkFH + 1) % heros[0].walkIH.Count;
					if (heros[0].isRightH) heros[0].xh += 3;   
					else if (heros[0].isLeftH) heros[0].xh -= 3;   
				}
				else if (heros[0].isRunH && (heros[0].isRightH || heros[0].isLeftH))
				{
					heros[0].idelFH = 0;
					heros[0].runFH = (heros[0].runFH + 1) % heros[0].runIH.Count;
					if (heros[0].isRightH) heros[0].xh += 8;  
					else if (heros[0].isLeftH) heros[0].xh -= 8;   
				}
				else if (heros[0].isAttkH)
				{
					heros[0].idelFH = 0;
					heros[0].attkFH++;
					if (heros[0].attkFH >= heros[0].attkIH.Count)
					{
						heros[0].attkFH = 0;
						heros[0].isAttkH = false;
					}
				}
				else
				{
					heros[0].idelFH = (heros[0].idelFH + 1) % heros[0].idelIH.Count;
				}
			}
			drawDb(CreateGraphics());
		}

		private void Form1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.T)
				heros[0].isRat = true;

			if (e.KeyCode == Keys.Right)
			{
				if (heros[0].isRat)
				{
					heros[0].isRightR = true;
					heros[0].isLeftR = false;
					heros[0].isRunRL = false;
					heros[0].isWalkR = !heros[0].isRunR;
					heros[0].isIdelR = false;
				}
				else
				{
					heros[0].isRightH = true;
					heros[0].isWalkH = true;
					heros[0].isIdelH = false;
					if (heros[0].isRunH) heros[0].isWalkH = false;
				}
			}

			if (e.KeyCode == Keys.Left)
			{
				if (heros[0].isRat)
				{
					heros[0].isLeftR = true;
					heros[0].isRightR = false;
					heros[0].isRunR = false;
					heros[0].isWalkR = !heros[0].isRunRL;
					heros[0].isIdelR = false;
				}
				else
				{
					heros[0].isLeftH = true;
					heros[0].isWalkH = true;
					heros[0].isIdelH = false;
					if (heros[0].isRunH) heros[0].isWalkH = false;
				}
			}

			if (e.KeyCode == Keys.Space)
			{
				if (heros[0].isRat)
				{
					if (heros[0].isLeftR)
					{
						heros[0].isRunRL = true;
						heros[0].isWalkR = false;
					}
					else
					{
						heros[0].isRunR = true;
						heros[0].isWalkR = false;
					}
				}
				else
				{
					heros[0].isRunH = true;
				}
			}

			if (e.KeyCode == Keys.F)
			{
				if (!heros[0].isRat && !heros[0].isAttkH)
				{
					heros[0].isAttkH = true;
					heros[0].attkFH = 0;
				}
			}
		}

		private void Form1_KeyUp(object sender, KeyEventArgs e)
		{
			if (heros[0].isRat)
			{
				if (e.KeyCode == Keys.Right)
				{
					heros[0].isWalkR = false;
					heros[0].isRunR = false;
					heros[0].isRightR = false;
				}
				if (e.KeyCode == Keys.Left)
				{
					heros[0].isWalkR = false;
					heros[0].isWalkRL = false;
					heros[0].isRunRL = false;
					heros[0].isLeftR = false;
				}
				if (e.KeyCode == Keys.Space)
				{
					heros[0].isRunR = false;
					heros[0].isRunRL = false;
					if (heros[0].isRightR || heros[0].isLeftR)
						heros[0].isWalkR = true;
				}
			}
			else
			{
				if (e.KeyCode == Keys.Right)
				{
					heros[0].isWalkH = false;
					heros[0].isRightH = false;
				}
				if (e.KeyCode == Keys.Left)
				{
					heros[0].isWalkH = false;
					heros[0].isLeftH = false;
				}
				if (e.KeyCode == Keys.Space)
				{
					heros[0].isRunH = false;
					if (heros[0].isRightH || heros[0].isLeftH)
						heros[0].isWalkH = true;
				}
			}
		}

		private void Form1_Paint(object sender, PaintEventArgs e)
		{
			drawDb(CreateGraphics());
		}

		void drawDb(Graphics g)
		{
			Graphics g2 = Graphics.FromImage(off);
			drawScene(g2);
			g.DrawImage(off, 0, 0);
		}

		void DrawSharp(Graphics g, Bitmap bmp, int x, int y, int w, int h)
		{
			g.InterpolationMode = InterpolationMode.NearestNeighbor;
			g.PixelOffsetMode = PixelOffsetMode.Half;
			g.SmoothingMode = SmoothingMode.None;
			g.DrawImage(bmp, x, y, w, h);
		}

		void drawScene(Graphics g2)
		{
			g2.Clear(Color.Black);

			for (int i = 0; i < grounds.Count; i++)
			{
				ground ptrv = grounds[i];
				Pen pn = new Pen(Color.BlueViolet, 5);
				g2.DrawRectangle(pn, ptrv.x, ptrv.y, ptrv.w, ptrv.h);
			}

			for (int i = 0; i < heros.Count; i++)
			{
				hero ptrv = heros[i];

				if (ptrv.isRat)
				{
					int ratY = (ptrv.yh + ptrv.idelIH[0].Height) - 100;

					if (ptrv.isRightR)
					{
						if (ptrv.isRunR)
							DrawSharp(g2, ptrv.runIR[ptrv.runFR], ptrv.xr, ratY, 100, 100);
						else if (ptrv.isWalkR)
							DrawSharp(g2, ptrv.walkIR[ptrv.walkFR], ptrv.xr, ratY, 100, 100);
						else
							DrawSharp(g2, ptrv.idelIR[ptrv.idelFR], ptrv.xr, ratY, 100, 100);
					}
					else if (ptrv.isLeftR)
					{
						if (ptrv.isRunRL)
							DrawSharp(g2, ptrv.runIRL[ptrv.runFRL], ptrv.xr, ratY, 100, 100);
						else if (ptrv.isWalkR)
							DrawSharp(g2, ptrv.walkIRL[ptrv.walkFRL], ptrv.xr, ratY, 100, 100);
						else
							DrawSharp(g2, ptrv.idelIRL[ptrv.idelFRL], ptrv.xr, ratY, 100, 100);
					}
					else
					{
						if (ptrv.facingLeftR)
							DrawSharp(g2, ptrv.idelIRL[ptrv.idelFRL], ptrv.xr, ratY, 100, 100);
						else
							DrawSharp(g2, ptrv.idelIR[ptrv.idelFR], ptrv.xr, ratY, 100, 100);
					}
				}
				else
				{
					if (ptrv.isWalkH)
						DrawSharp(g2, ptrv.walkIH[ptrv.walkFH], ptrv.xh, ptrv.yh, 150, 150);
					else if (ptrv.isRunH)
						DrawSharp(g2, ptrv.runIH[ptrv.runFH], ptrv.xh, ptrv.yh, 150, 150);
					else if (ptrv.isAttkH)
						DrawSharp(g2, ptrv.attkIH[ptrv.attkFH], ptrv.xh, ptrv.yh, 150, 150);
					else
						DrawSharp(g2, ptrv.idelIH[ptrv.idelFH], ptrv.xh, ptrv.yh, 150, 150);
				}
			}
		}
	}
}