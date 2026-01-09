using System.Drawing;
using OpenTK.Graphics.OpenGL;

namespace OpenTK3_StandardTemplate_WinForms.objects
{
    public class Box
    {
        private int size = 20;
        private int height = 15;
        private float baseY = -2.0f;

        private float posX = 0;
        private float posY = 0;
        private float posZ = 0;
       
        
            

          

        public Box()
        {
        }

        public void Move(float x, float y, float z)
        {
            posX += x;
            posY += y;
            posZ += z;
        }

        public float GetMinX() { return posX - size; }
        public float GetMaxX() { return posX + size; }
        public float GetMinZ() { return posZ - size; }
        public float GetMaxZ() { return posZ + size; }

        public void Draw()
        {
            GL.PushMatrix();
            GL.Translate(posX, posY, posZ);

            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

            Color wallColor = Color.FromArgb(20, 100, 200, 255);
            Color floorColor = Color.FromArgb(150, 80, 80, 80);

            GL.Begin(PrimitiveType.Quads);

            // Floor
            GL.Vertex3(-size, baseY, -size);
            GL.Vertex3(size, baseY, -size);
            GL.Vertex3(size, baseY, size);
            GL.Vertex3(-size, baseY, size);


            // Walls
          
            GL.Vertex3(-size, baseY, -size);
            GL.Vertex3(size, baseY, -size);
            GL.Vertex3(size, baseY + height, -size);
            GL.Vertex3(-size, baseY + height, -size);


            // Back
            GL.Vertex3(-size, 0, -size);
            GL.Vertex3(size, 0, -size);
            GL.Vertex3(size, height, -size);
            GL.Vertex3(-size, height, -size);

            // Front
            GL.Vertex3(-size, 0, size);
            GL.Vertex3(size, 0, size);
            GL.Vertex3(size, height, size);
            GL.Vertex3(-size, height, size);

            // Left
            GL.Vertex3(-size, 0, -size);
            GL.Vertex3(-size, 0, size);
            GL.Vertex3(-size, height, size);
            GL.Vertex3(-size, height, -size);

            // Right
            GL.Vertex3(size, 0, -size);
            GL.Vertex3(size, 0, size);
            GL.Vertex3(size, height, size);
            GL.Vertex3(size, height, -size);

            GL.End();

            // Wireframe
            GL.LineWidth(2.0f);
            GL.Begin(PrimitiveType.Lines);
            GL.Color3(Color.White); 

            // Floor contour
            GL.Vertex3(-size, 0, -size); GL.Vertex3(size, 0, -size);
            GL.Vertex3(size, 0, -size); GL.Vertex3(size, 0, size);
            GL.Vertex3(size, 0, size); GL.Vertex3(-size, 0, size);
            GL.Vertex3(-size, 0, size); GL.Vertex3(-size, 0, -size);

            // Top contour
            GL.Vertex3(-size, height, -size); GL.Vertex3(size, height, -size);
            GL.Vertex3(size, height, -size); GL.Vertex3(size, height, size);
            GL.Vertex3(size, height, size); GL.Vertex3(-size, height, size);
            GL.Vertex3(-size, height, size); GL.Vertex3(-size, height, -size);

            // Vertical edges
            GL.Vertex3(-size, 0, -size); GL.Vertex3(-size, height, -size);
            GL.Vertex3(size, 0, -size); GL.Vertex3(size, height, -size);
            GL.Vertex3(size, 0, size); GL.Vertex3(size, height, size);
            GL.Vertex3(-size, 0, size); GL.Vertex3(-size, height, size);
            
            GL.End();

            // Grid
            GL.Begin(PrimitiveType.Lines);
            GL.Color3(Color.LightGray);
            int step = 10;
            for (int i = -size; i <= size; i += step)
            {
                GL.Vertex3(i, 0.1f, -size);
                GL.Vertex3(i, 0.1f, size);

                GL.Vertex3(-size, 0.1f, i);
                GL.Vertex3(size, 0.1f, i);
            }
            GL.End();

            GL.PopMatrix();

            GL.PolygonMode(MaterialFace.FrontAndBack, PolygonMode.Fill);
            GL.Disable(EnableCap.Blend);
        }
    }
}
