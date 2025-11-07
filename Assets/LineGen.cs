using JetBrains.Annotations;
using UnityEngine;

public class LineGen : MonoBehaviour
{
    public Material material;
    public float cubeSize = 1f;
    public float height = 1.5f;
    public int segments = 12;
    public Vector2 cubePos;
    public float zPos;
    public Shape shape = Shape.Cube;

    public enum Shape
    {
        Cube,
        Pyramid,
        Cylinder,
        RectColumn,
        Sphere
    }

    private void OnPostRender()
    {
        if (material == null)
        {
            Debug.LogError("Material not assigned!");
            return;
        }

        GL.PushMatrix();
        material.SetPass(0);
        GL.Begin(GL.LINES);

        switch (shape)
        {
            case Shape.Cube:
                DrawCube();
                break;
            case Shape.Pyramid:
                DrawPyramid();
                break;
            case Shape.Cylinder:
                DrawCylinder();
                break;
            case Shape.RectColumn:
                DrawRectColumn();
                break;
            case Shape.Sphere:
                DrawSphere();
                break;
        }

        GL.End();
        GL.PopMatrix();
    }

    //SHAPES
    private void DrawCube()
    {
        float half = cubeSize * 0.5f;
        Vector3[] front = new Vector3[]
        {
            new Vector3(-half, -half, half),
            new Vector3(half, -half, half),
            new Vector3(half, half, half),
            new Vector3(-half, half, half)
        };
        Vector3[] back = new Vector3[]
        {
            new Vector3(-half, -half, -half),
            new Vector3(half, -half, -half),
            new Vector3(half, half, -half),
            new Vector3(-half, half, -half)
        };

        for (int i = 0; i < 4; i++)
        {
            DrawLine(front[i], front[(i + 1) % 4]);
            DrawLine(back[i], back[(i + 1) % 4]);
            DrawLine(front[i], back[i]);
        }
    }

    private void DrawPyramid()
    {
        float half = cubeSize * 0.5f;
        Vector3 top = new Vector3(0, height, 0);

        Vector3[] baseVerts = new Vector3[]
        {
            new Vector3(-half, 0, -half),
            new Vector3(half, 0, -half),
            new Vector3(half, 0, half),
            new Vector3(-half, 0, half)
        };

        for (int i = 0; i < 4; i++)
        {
            DrawLine(baseVerts[i], baseVerts[(i + 1) % 4]);
            DrawLine(baseVerts[i], top);
        }
    }

    private void DrawCylinder()
    {
        int seg = Mathf.Max(segments, 6);
        float radius = cubeSize * 0.5f;
        float halfHeight = height * 0.5f;

        Vector3[] top = new Vector3[seg];
        Vector3[] bottom = new Vector3[seg];

        for (int i = 0; i < seg; i++)
        {
            float angle = i * Mathf.PI * 2f / seg;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            top[i] = new Vector3(x, halfHeight, z);
            bottom[i] = new Vector3(x, -halfHeight, z);
        }

        for (int i = 0; i < seg; i++)
        {
            int next = (i + 1) % seg;
            DrawLine(top[i], top[next]);
            DrawLine(bottom[i], bottom[next]);
            DrawLine(top[i], bottom[i]);
        }
    }

    private void DrawRectColumn()
    {
        float halfX = cubeSize * 0.5f;
        float halfY = height * 0.5f;
        float halfZ = cubeSize * 0.5f;

        Vector3[] top = new Vector3[]
        {
            new Vector3(-halfX, halfY, -halfZ),
            new Vector3(halfX, halfY, -halfZ),
            new Vector3(halfX, halfY, halfZ),
            new Vector3(-halfX, halfY, halfZ)
        };

        Vector3[] bottom = new Vector3[]
        {
            new Vector3(-halfX, -halfY, -halfZ),
            new Vector3(halfX, -halfY, -halfZ),
            new Vector3(halfX, -halfY, halfZ),
            new Vector3(-halfX, -halfY, halfZ)
        };

        for (int i = 0; i < 4; i++)
        {
            DrawLine(top[i], top[(i + 1) % 4]);
            DrawLine(bottom[i], bottom[(i + 1) % 4]);
            DrawLine(top[i], bottom[i]);
        }
    }

    private void DrawSphere()
    {
        int lat = Mathf.Max(segments, 6);
        int lon = Mathf.Max(segments, 6);
        float radius = cubeSize * 0.5f;

        for (int i = 0; i < lat; i++)
        {
            float theta1 = Mathf.PI * i / lat;
            float theta2 = Mathf.PI * (i + 1) / lat;

            for (int j = 0; j < lon; j++)
            {
                float phi1 = 2 * Mathf.PI * j / lon;
                float phi2 = 2 * Mathf.PI * (j + 1) / lon;

                Vector3 p1 = SpherePoint(radius, theta1, phi1);
                Vector3 p2 = SpherePoint(radius, theta1, phi2);
                Vector3 p3 = SpherePoint(radius, theta2, phi1);

                DrawLine(p1, p2);
                DrawLine(p1, p3);
            }
        }
    }

    private Vector3 SpherePoint(float r, float theta, float phi)
    {
        float x = r * Mathf.Sin(theta) * Mathf.Cos(phi);
        float y = r * Mathf.Cos(theta);
        float z = r * Mathf.Sin(theta) * Mathf.Sin(phi);
        return new Vector3(x, y, z);
    }

    private void DrawLine(Vector3 a, Vector3 b)
    {
        GL.Vertex(a + new Vector3(cubePos.x, cubePos.y, zPos));
        GL.Vertex(b + new Vector3(cubePos.x, cubePos.y, zPos));
    }
}
