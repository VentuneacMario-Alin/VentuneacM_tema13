using System;
using System.Drawing;
using System.Windows.Forms;

using OpenTK.Graphics.OpenGL;

using OpenTK3_StandardTemplate_WinForms.helpers;
using OpenTK3_StandardTemplate_WinForms.objects;

namespace OpenTK3_StandardTemplate_WinForms
{
    public partial class MainForm : Form
    {
        private Axes mainAxis;
        private Rectangles re;
        private Box box;
        private Camera cam;
        private Scene scene;

        private Point mousePosition;

        public MainForm()
        {
            InitializeComponent();

            Randomizer.Init();

            re = new Rectangles();
            box = new Box();

            Button btnUp = new Button();
            btnUp.Text = "Cub SUS (Y+)";
            btnUp.Location = new Point(837, 184);
            btnUp.Size = new Size(200, 32);
            btnUp.Click += (s, e) => { 
                re.Move(0, 1.0f, 0, box.GetMinX(), box.GetMaxX(), box.GetMinZ(), box.GetMaxZ()); 
                scene.Invalidate(); 
            };
            this.Controls.Add(btnUp);

            Button btnDown = new Button();
            btnDown.Text = "Cub JOS (Y-)";
            btnDown.Location = new Point(837, 222);
            btnDown.Size = new Size(200, 32);
            btnDown.Click += (s, e) => { 
                re.Move(0, -1.0f, 0, box.GetMinX(), box.GetMaxX(), box.GetMinZ(), box.GetMaxZ()); 
                scene.Invalidate(); 
            };
            this.Controls.Add(btnDown);

            Label lblInstructions = new Label();
            lblInstructions.Text = "Controale Cub:\n" +
                                   "W / S: Față / Spate (Z)\n" +
                                   "A / D: Stânga / Dreapta (X)\n" +
                                   "Controale Cutie (Butoane jos)";
            lblInstructions.Location = new Point(837, 270);
            lblInstructions.Size = new Size(200, 60);
            lblInstructions.ForeColor = Color.Black;
            this.Controls.Add(lblInstructions);

            int startY = 340;
            
            Button btnBoxLeft = new Button();
            btnBoxLeft.Text = "Cutie STANGA";
            btnBoxLeft.Location = new Point(837, startY);
            btnBoxLeft.Size = new Size(95, 32);
            btnBoxLeft.Click += (s, e) => { TryMoveBox(-2.0f, 0, 0); };
            this.Controls.Add(btnBoxLeft);

            Button btnBoxRight = new Button();
            btnBoxRight.Text = "Cutie DREAPTA";
            btnBoxRight.Location = new Point(942, startY);
            btnBoxRight.Size = new Size(95, 32);
            btnBoxRight.Click += (s, e) => { TryMoveBox(2.0f, 0, 0); };
            this.Controls.Add(btnBoxRight);

            Button btnBoxBack = new Button();
            btnBoxBack.Text = "Cutie FATA (Z+)";
            btnBoxBack.Location = new Point(837, startY + 40);
            btnBoxBack.Size = new Size(95, 32);
            btnBoxBack.Click += (s, e) => { TryMoveBox(0, 0, 2.0f); };
            this.Controls.Add(btnBoxBack);

            Button btnBoxFront = new Button();
            btnBoxFront.Text = "Cutie SPATE (Z-)";
            btnBoxFront.Location = new Point(942, startY + 40);
            btnBoxFront.Size = new Size(95, 32);
            btnBoxFront.Click += (s, e) => { TryMoveBox(0, 0, -2.0f); };
            this.Controls.Add(btnBoxFront);

            scene = new Scene();

            scene.GetViewport().Load += new EventHandler(this.mainViewport_Load);
            scene.GetViewport().Paint += new PaintEventHandler(this.mainViewport_Paint);
            scene.GetViewport().MouseMove += new MouseEventHandler(this.mainViewport_MouseMove);

            this.Controls.Add(scene.GetViewport());

            cam = new Camera(scene.GetViewport());
            mainAxis = new Axes(showAxes.Checked);
        }

        private void TryMoveBox(float dx, float dy, float dz)
        {
            float proposedMinX = box.GetMinX() + dx;
            float proposedMaxX = box.GetMaxX() + dx;
            float proposedMinZ = box.GetMinZ() + dz;
            float proposedMaxZ = box.GetMaxZ() + dz;

            float cubeX = re.GetX();
            float cubeZ = re.GetZ();
            int cubeSize = re.GetSize();

            bool insideX = (cubeX >= proposedMinX) && (cubeX + cubeSize <= proposedMaxX);
            bool insideZ = (cubeZ >= proposedMinZ) && (cubeZ + cubeSize <= proposedMaxZ);

            if (insideX && insideZ)
            {
                box.Move(dx, dy, dz);
                scene.Invalidate();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            float moveSpeed = 1.0f;

            float minX = box.GetMinX();
            float maxX = box.GetMaxX();
            float minZ = box.GetMinZ();
            float maxZ = box.GetMaxZ();

            switch (keyData)
            {
                case Keys.W:
                    re.Move(0, 0, -moveSpeed, minX, maxX, minZ, maxZ);
                    break;
                case Keys.S:
                    re.Move(0, 0, moveSpeed, minX, maxX, minZ, maxZ);
                    break;
                case Keys.A:
                    re.Move(-moveSpeed, 0, 0, minX, maxX, minZ, maxZ);
                    break;
                case Keys.D:
                    re.Move(moveSpeed, 0, 0, minX, maxX, minZ, maxZ);
                    break;
            }

            scene.Invalidate();
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void showAxes_CheckedChanged(object sender, EventArgs e)
        {
            mainAxis.SetVisibility(showAxes.Checked);

            scene.Invalidate();
        }

        private void changeBackground_Click(object sender, EventArgs e)
        {
            GL.ClearColor(Randomizer.GetRandomColor());

            scene.Invalidate();
        }

        private void resetScene_Click(object sender, EventArgs e)
        {
            showAxes.Checked = true;
            mainAxis.SetVisibility(showAxes.Checked);
            scene.Reset();
            cam.Reset();

            scene.Invalidate();
        }

        private void mainViewport_Load(object sender, EventArgs e)
        {
            scene.Reset();
        }

        private void mainViewport_MouseMove(object sender, MouseEventArgs e)
        {
            mousePosition = new Point(e.X, e.Y);
            scene.Invalidate();
        }

        private void mainViewport_Paint(object sender, PaintEventArgs e)
        {
            GL.Clear(ClearBufferMask.ColorBufferBit);
            GL.Clear(ClearBufferMask.DepthBufferBit);

            cam.SetView();

            if (enableRotation.Checked == true)
            {
                GL.Rotate(Math.Max(mousePosition.X, mousePosition.Y), 1, 1, 1);
            }

            mainAxis.Draw();

            if (enableObjectRotation.Checked == true)
            {
                GL.PushMatrix();
                GL.Rotate(Math.Max(mousePosition.X, mousePosition.Y), 1, 1, 1);
                re.Draw();
                GL.PopMatrix();
            } else
            {
                re.Draw();
            }

            box.Draw();

            scene.GetViewport().SwapBuffers();
        }


    }
}