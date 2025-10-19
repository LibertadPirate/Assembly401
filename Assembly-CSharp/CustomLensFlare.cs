using System;
using UnityEngine;

// Token: 0x020008E9 RID: 2281
[Serializable]
public class CustomLensFlare
{
	// Token: 0x060049DE RID: 18910 RVA: 0x003A2CA4 File Offset: 0x003A0EA4
	public void Initialize()
	{
		if (!(this.FlareMaterial == null) && this.Elements.Length != 0)
		{
			Vector2 texScale = new Vector2((float)this.GridSize / (float)this.FlareMaterial.mainTexture.width, (float)this.GridSize / (float)this.FlareMaterial.mainTexture.height);
			float screenAspect = (float)Screen.width / (float)Screen.height;
			this.Center = new Vector2(0.5f, 0.5f);
			CustomLensFlare.Element[] elements = this.Elements;
			for (int i = 0; i < elements.Length; i++)
			{
				elements[i].Calc(texScale, screenAspect);
			}
			return;
		}
	}

	// Token: 0x060049DF RID: 18911 RVA: 0x003A2D48 File Offset: 0x003A0F48
	public void Draw(Vector2 positionOnScreen)
	{
		if (!(this.FlareMaterial == null) && this.Elements.Length != 0)
		{
			Vector2 a = this.Center - positionOnScreen;
			float num = a.magnitude;
			float alpha = 1f - num * 0.65f;
			num = Mathf.Sqrt(num * 0.333333f);
			GL.PushMatrix();
			this.FlareMaterial.SetPass(0);
			GL.LoadOrtho();
			GL.Begin(7);
			foreach (CustomLensFlare.Element element in this.Elements)
			{
				Vector2 pos = this.Center + a * element.Position;
				element.Draw(pos, num, alpha);
			}
			GL.End();
			GL.PopMatrix();
			return;
		}
	}

	// Token: 0x04003FB9 RID: 16313
	public Material FlareMaterial;

	// Token: 0x04003FBA RID: 16314
	public int GridSize = 64;

	// Token: 0x04003FBB RID: 16315
	public CustomLensFlare.Element[] Elements;

	// Token: 0x04003FBC RID: 16316
	[NonSerialized]
	public Vector2 Center;

	// Token: 0x0200259E RID: 9630
	[Serializable]
	public class Element
	{
		// Token: 0x06011768 RID: 71528 RVA: 0x00663240 File Offset: 0x00661440
		public void Calc(Vector2 texScale, float screenAspect)
		{
			float x = (float)this.X * texScale.x;
			float y = (float)this.Y * texScale.y;
			float x2 = (float)(this.X + this.Width) * texScale.x;
			float y2 = (float)(this.Y + this.Heigth) * texScale.y;
			this.TexCoords = new Vector3[]
			{
				new Vector3(x, y, 0f),
				new Vector3(x, y2, 0f),
				new Vector3(x2, y2, 0f),
				new Vector3(x2, y, 0f)
			};
			this.ScreenAspect = screenAspect;
			this.HalfSize = new Vector2(1f, screenAspect) * this.Size * 0.5f;
		}

		// Token: 0x06011769 RID: 71529 RVA: 0x0066331C File Offset: 0x0066151C
		public void Draw(Vector2 pos, float distance, float alpha)
		{
			GL.Color(this.Color * alpha);
			if (this.Rotation == 0f)
			{
				GL.TexCoord(this.TexCoords[0]);
				GL.Vertex3(pos.x - this.HalfSize.x, pos.y - this.HalfSize.y, 0f);
				GL.TexCoord(this.TexCoords[1]);
				GL.Vertex3(pos.x - this.HalfSize.x, pos.y + this.HalfSize.y, 0f);
				GL.TexCoord(this.TexCoords[2]);
				GL.Vertex3(pos.x + this.HalfSize.x, pos.y + this.HalfSize.y, 0f);
				GL.TexCoord(this.TexCoords[3]);
				GL.Vertex3(pos.x + this.HalfSize.x, pos.y - this.HalfSize.y, 0f);
				return;
			}
			float f = distance * this.Rotation;
			float num = Mathf.Cos(f);
			float num2 = Mathf.Sin(f);
			float num3 = (num - num2) * this.HalfSize.x;
			float num4 = (num + num2) * this.HalfSize.x;
			float num5 = num3 * this.ScreenAspect;
			float num6 = num4 * this.ScreenAspect;
			GL.TexCoord(this.TexCoords[0]);
			GL.Vertex3(pos.x - num3, pos.y - num6, 0f);
			GL.TexCoord(this.TexCoords[1]);
			GL.Vertex3(pos.x - num4, pos.y + num5, 0f);
			GL.TexCoord(this.TexCoords[2]);
			GL.Vertex3(pos.x + num3, pos.y + num6, 0f);
			GL.TexCoord(this.TexCoords[3]);
			GL.Vertex3(pos.x + num4, pos.y - num5, 0f);
		}

		// Token: 0x0400DD76 RID: 56694
		public float Position;

		// Token: 0x0400DD77 RID: 56695
		public float Size;

		// Token: 0x0400DD78 RID: 56696
		public float Rotation;

		// Token: 0x0400DD79 RID: 56697
		public Color Color;

		// Token: 0x0400DD7A RID: 56698
		public int X;

		// Token: 0x0400DD7B RID: 56699
		public int Y;

		// Token: 0x0400DD7C RID: 56700
		public int Width;

		// Token: 0x0400DD7D RID: 56701
		public int Heigth;

		// Token: 0x0400DD7E RID: 56702
		[NonSerialized]
		public Vector3[] TexCoords;

		// Token: 0x0400DD7F RID: 56703
		[NonSerialized]
		public Vector2 HalfSize;

		// Token: 0x0400DD80 RID: 56704
		[NonSerialized]
		public float ScreenAspect;
	}
}
