using System;
using System.Collections;
using System.Drawing;

using OpenTK.Graphics.OpenGL;

using OpenTK3_StandardTemplate_WinForms.helpers;

namespace OpenTK3_StandardTemplate_WinForms.objects
{
    public class Rectangles
    {
        private ArrayList coordonates;
        private ArrayList colors;
        private PolygonMode currentPolygonState = PolygonMode.Fill;
        private bool visibility;

        private float offsetX = 0;
        private float offsetY = 0;
        private float offsetZ = 0;

        public Rectangles()
        {
            visibility = true;
            coordonates = new ArrayList();
            colors = new ArrayList();

            int size = 5;
            int offset = 0;

            // Front
            coordonates.Add(new Coords(0, offset, size));
            coordonates.Add(new Coords(size, offset, size));
            coordonates.Add(new Coords(size, offset + size, size));
            coordonates.Add(new Coords(0, offset + size, size));

            // Back
            coordonates.Add(new Coords(size, offset, 0));
            coordonates.Add(new Coords(0, offset, 0));
            coordonates.Add(new Coords(0, offset + size, 0));
            coordonates.Add(new Coords(size, offset + size, 0));

            // Left
            coordonates.Add(new Coords(0, offset, 0));
            coordonates.Add(new Coords(0, offset, size));
            coordonates.Add(new Coords(0, offset + size, size));
            coordonates.Add(new Coords(0, offset + size, 0));

            // Right
            coordonates.Add(new Coords(size, offset, size));
            coordonates.Add(new Coords(size, offset, 0));
            coordonates.Add(new Coords(size, offset + size, 0));
            coordonates.Add(new Coords(size, offset + size, size));

            // Top
            coordonates.Add(new Coords(0, offset + size, size));
            coordonates.Add(new Coords(size, offset + size, size));
            coordonates.Add(new Coords(size, offset + size, 0));
            coordonates.Add(new Coords(0, offset + size, 0));

            // Bottom
            coordonates.Add(new Coords(0, offset, 0));
            coordonates.Add(new Coords(size, offset, 0));
            coordonates.Add(new Coords(size, offset, size));
            coordonates.Add(new Coords(0, offset, size));

            for (int i = 0; i < coordonates.Count; i++)
            {
                colors.Add(Randomizer.GetRandomColor());
            }
        }

        public bool GetVisibility()
        {
            return visibility;
        }

        public void SetVisibility(bool _visibility)
        {
            visibility = _visibility;
        }

        public void Show()
        {
            visibility = true;
        }

        public void Hide()
        {
            visibility = false;
        }

        public void ToggleVisibility()
        {
            visibility = !visibility;
        }

        public void PolygonDrawingStyle(String style)
        {
            if (style == "line")
            {
                currentPolygonState = PolygonMode.Line;
                return;
            }

            if (style == "surface")
            {
                currentPolygonState = PolygonMode.Fill;
                return;
            }

        }

        public void Move(float x, float y, float z, float minLimitX, float maxLimitX, float minLimitZ, float maxLimitZ)
        {
            float newX = offsetX + x;
            float newY = offsetY + y;
            float newZ = offsetZ + z;

            float adjustedMaxX = maxLimitX - 10;
            float adjustedMaxZ = maxLimitZ - 10;

            if (newX >= minLimitX && newX <= adjustedMaxX)
            {
                offsetX = newX;
            }

            if (newZ >= minLimitZ && newZ <= adjustedMaxZ)
            {
                offsetZ = newZ;
            }

            if (newY >= 0)
            {
                offsetY = newY;
            }
        }

        public void Draw()
        {
            if (!visibility)
            {
                return;
            }

            GL.PolygonMode(MaterialFace.FrontAndBack, currentPolygonState);

            GL.PushMatrix();
            GL.Translate(offsetX, offsetY, offsetZ);

            GL.Begin(PrimitiveType.Quads);
            
            for (int i = 0; i < coordonates.Count; i++)
            {
                GL.Color3((Color)colors[i]);
                Coords aux = (Coords)coordonates[i];
                GL.Vertex3(aux.X, aux.Y, aux.Z);
            }
            GL.End();

            GL.PopMatrix();
        }

        public float GetX() { return offsetX; }
        public float GetZ() { return offsetZ; }
        public int GetSize() { return 10; }
    }
}