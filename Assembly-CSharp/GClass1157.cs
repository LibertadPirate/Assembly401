using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000ABC RID: 2748
public abstract class GClass1157
{
	// Token: 0x17000CDC RID: 3292
	// (get) Token: 0x060058B7 RID: 22711 RVA: 0x001B361C File Offset: 0x001B181C
	public static Material Material_0
	{
		get
		{
			if (GClass1157.Material_0_1 == null)
			{
				GClass1157.Material_0_1 = GClass1157.smethod_0();
			}
			return GClass1157.Material_0_1;
		}
	}

	// Token: 0x060058B8 RID: 22712 RVA: 0x003E7E68 File Offset: 0x003E6068
	public static void DrawLineWorld(List<Vector3> lineVertices, Color color)
	{
		if (lineVertices.Count <= 1)
		{
			return;
		}
		GClass1157.Material_0.SetPass(0);
		GL.Begin(1);
		GL.Color(color);
		for (int i = 0; i < lineVertices.Count - 1; i++)
		{
			Vector3 vector = lineVertices[i];
			Vector3 vector2 = lineVertices[i + 1];
			GL.Vertex3(vector.x, vector.y, vector.z);
			GL.Vertex3(vector2.x, vector2.y, vector2.z);
		}
		GL.End();
	}

	// Token: 0x060058B9 RID: 22713 RVA: 0x003E7EF0 File Offset: 0x003E60F0
	public static void DrawLineWorld(Vector3 startPoint, Vector3 endPoint, Color color)
	{
		GClass1157.Material_0.SetPass(0);
		GL.Begin(1);
		GL.Color(color);
		GL.Vertex3(startPoint.x, startPoint.y, startPoint.z);
		GL.Vertex3(endPoint.x, endPoint.y, endPoint.z);
		GL.End();
	}

	// Token: 0x060058BA RID: 22714 RVA: 0x003E7F48 File Offset: 0x003E6148
	public static void DrawWiredSphere(Vector3 position, float radius, Color color, int segments = 20)
	{
		GClass1157.Material_0.SetPass(0);
		GL.PushMatrix();
		GL.MultMatrix(Matrix4x4.Translate(position));
		GL.Begin(1);
		GL.Color(color);
		if (radius > 0f && segments > 0)
		{
			for (int i = 0; i <= segments; i++)
			{
				float f = 6.2831855f * (float)i / (float)segments;
				float num = Mathf.Cos(f);
				float num2 = Mathf.Sin(f);
				for (int j = 0; j < segments; j++)
				{
					float f2 = 3.1415927f * (float)j / (float)segments - 1.5707964f;
					float f3 = 3.1415927f * (float)(j + 1) / (float)segments - 1.5707964f;
					float num3 = Mathf.Cos(f2);
					float y = Mathf.Sin(f2);
					float num4 = Mathf.Cos(f3);
					float y2 = Mathf.Sin(f3);
					Vector3 v = new Vector3(num3 * num, y, num3 * num2) * radius;
					Vector3 v2 = new Vector3(num4 * num, y2, num4 * num2) * radius;
					GL.Vertex(v);
					GL.Vertex(v2);
				}
			}
			for (int k = 0; k <= segments; k++)
			{
				float f4 = 3.1415927f * (float)k / (float)segments - 1.5707964f;
				float num5 = Mathf.Cos(f4);
				float y3 = Mathf.Sin(f4);
				for (int l = 0; l < segments; l++)
				{
					float f5 = 6.2831855f * (float)l / (float)segments;
					float f6 = 6.2831855f * (float)(l + 1) / (float)segments;
					float num6 = Mathf.Cos(f5);
					float num7 = Mathf.Sin(f5);
					float num8 = Mathf.Cos(f6);
					float num9 = Mathf.Sin(f6);
					Vector3 v3 = new Vector3(num5 * num6, y3, num5 * num7) * radius;
					Vector3 v4 = new Vector3(num5 * num8, y3, num5 * num9) * radius;
					GL.Vertex(v3);
					GL.Vertex(v4);
				}
			}
			GL.End();
			GL.PopMatrix();
			return;
		}
		GL.End();
		GL.PopMatrix();
		Debug.LogError(string.Format("Invalid params! Radius : {0}, Segments : {1}", radius, segments));
	}

	// Token: 0x060058BB RID: 22715 RVA: 0x001B363A File Offset: 0x001B183A
	public static Material smethod_0()
	{
		return new Material(Shader.Find("Hidden/Internal-Colored"))
		{
			color = Color.white
		};
	}

	// Token: 0x04004D88 RID: 19848
	[NonSerialized]
	public static Material Material_0_1;
}
