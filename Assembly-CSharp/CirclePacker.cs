using System;
using UnityEngine;

// Token: 0x02000871 RID: 2161
public class CirclePacker : MonoBehaviour
{
	// Token: 0x060045D7 RID: 17879 RVA: 0x0038647C File Offset: 0x0038467C
	public void OnValidate()
	{
		if (this.Generate)
		{
			UnityEngine.Random.InitState(this.Seed);
			Vector2 vector = this.Radius / Mathf.Sqrt((float)this.Count);
			this.gclass959_0 = new CirclePacker.GClass959[this.Count];
			for (int i = 0; i < this.gclass959_0.Length; i++)
			{
				this.gclass959_0[i] = new CirclePacker.GClass959();
				this.gclass959_0[i].Pos = new Vector2(UnityEngine.Random.value, UnityEngine.Random.value);
				this.gclass959_0[i].Radius = UnityEngine.Random.Range(vector.x, vector.y);
			}
			CirclePacker.smethod_0(this.gclass959_0, this.Iterations);
			CirclePacker.smethod_3(this.gclass959_0, 1f);
			if (this.renderTexture_0 == null || this.TextureSize != this.renderTexture_0.width)
			{
				this.renderTexture_0 = new RenderTexture(this.TextureSize, this.TextureSize, 0, RenderTextureFormat.ARGB32)
				{
					name = "CirclePacker _outputTexture",
					wrapMode = TextureWrapMode.Repeat
				};
			}
		}
		if (this.gclass959_0 != null)
		{
			Graphics.SetRenderTarget(this.renderTexture_0);
			GL.Clear(true, true, new Color(0f, 0f, 0f, 0f));
			CirclePacker.smethod_4(this.gclass959_0, this.Material, 0, this.TuneSize);
			this.ViewMaterial.mainTexture = this.renderTexture_0;
		}
		if (this.ExportTexture)
		{
			Texture2D texture = CirclePacker.smethod_6(this.renderTexture_0, this.FadeMips);
			if (this.FadeMips)
			{
				CirclePacker.smethod_7(texture, this.FadeMinMax.x, this.FadeMinMax.y);
			}
			CirclePacker.smethod_8(texture, this.FadeMips);
			this.ExportTexture = false;
		}
	}

	// Token: 0x060045D8 RID: 17880 RVA: 0x0038663C File Offset: 0x0038483C
	public static void smethod_0(CirclePacker.GClass959[] circles, int iterationCount)
	{
		for (int i = 0; i < iterationCount; i++)
		{
			foreach (CirclePacker.GClass959 gclass in circles)
			{
				foreach (CirclePacker.GClass959 gclass2 in circles)
				{
					if (gclass != gclass2)
					{
						Vector2 vector = gclass2.Pos - gclass.Pos;
						vector = CirclePacker.smethod_2(vector);
						float num = gclass.Radius + gclass2.Radius;
						float num2 = vector.x * vector.x + vector.y * vector.y;
						if (num2 < num * num * 1.02f)
						{
							Vector2 vector2 = vector.normalized;
							vector2 *= (num - Mathf.Sqrt(num2)) * 0.5f;
							gclass2.Pos += vector2;
							gclass.Pos -= vector2;
							gclass2.Pos = CirclePacker.smethod_1(gclass2.Pos);
							gclass.Pos = CirclePacker.smethod_1(gclass.Pos);
						}
					}
				}
			}
		}
	}

	// Token: 0x060045D9 RID: 17881 RVA: 0x0038676C File Offset: 0x0038496C
	public static Vector2 smethod_1(Vector2 v)
	{
		if (v.x < 0f)
		{
			v.x += 1f;
		}
		if (v.y < 0f)
		{
			v.y += 1f;
		}
		if (v.x > 1f)
		{
			v.x -= 1f;
		}
		if (v.y > 1f)
		{
			v.y -= 1f;
		}
		return v;
	}

	// Token: 0x060045DA RID: 17882 RVA: 0x003867F0 File Offset: 0x003849F0
	public static Vector2 smethod_2(Vector2 v)
	{
		if (v.x < -0.5f)
		{
			v.x += 1f;
		}
		if (v.y < -0.5f)
		{
			v.y += 1f;
		}
		if (v.x > 0.5f)
		{
			v.x -= 1f;
		}
		if (v.y > 0.5f)
		{
			v.y -= 1f;
		}
		return v;
	}

	// Token: 0x060045DB RID: 17883 RVA: 0x00386874 File Offset: 0x00384A74
	public static void smethod_3(CirclePacker.GClass959[] circles, float randomness)
	{
		float[] array = new float[circles.Length];
		float num = 1f / (float)array.Length;
		float num2 = num * 0.5f;
		float num3 = num2 * randomness;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = num2 + (float)i * num + UnityEngine.Random.Range(-num3, num3);
		}
		for (int j = 0; j < array.Length; j++)
		{
			int num4 = UnityEngine.Random.Range(0, array.Length - 1);
			if (j != num4)
			{
				float num5 = array[j];
				array[j] = array[num4];
				array[num4] = num5;
			}
		}
		for (int k = 0; k < circles.Length; k++)
		{
			circles[k].Alpha = array[k];
		}
	}

	// Token: 0x060045DC RID: 17884 RVA: 0x00386920 File Offset: 0x00384B20
	public static void smethod_4(CirclePacker.GClass959[] circles, Material material, int pass, float tuneSize)
	{
		material.SetPass(pass);
		material.SetFloat(CirclePacker.int_0, tuneSize);
		GL.Begin(7);
		foreach (CirclePacker.GClass959 gclass in circles)
		{
			Vector2 pos = gclass.Pos;
			Vector2 vector;
			vector.x = ((pos.x < 0.5f) ? 1f : -1f);
			vector.y = ((pos.y < 0.5f) ? 1f : -1f);
			GL.Color(new Color(0f, 0f, 0f, gclass.Alpha));
			CirclePacker.smethod_5(pos, gclass.Radius);
			CirclePacker.smethod_5(pos + new Vector2(0f, vector.y), gclass.Radius);
			CirclePacker.smethod_5(pos + new Vector2(vector.x, 0f), gclass.Radius);
			CirclePacker.smethod_5(pos + new Vector2(vector.x, vector.y), gclass.Radius);
		}
		GL.End();
	}

	// Token: 0x060045DD RID: 17885 RVA: 0x00386A40 File Offset: 0x00384C40
	public static void smethod_5(Vector2 center, float size)
	{
		center = center * 2f - Vector2.one;
		size *= 2f;
		Vector2 vector = new Vector2(center.x - size, center.y - size);
		Vector2 vector2 = new Vector2(center.x + size, center.y + size);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(vector.x, vector.y, 0f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(vector.x, vector2.y, 0f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(vector2.x, vector2.y, 0f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(vector2.x, vector.y, 0f);
	}

	// Token: 0x060045DE RID: 17886 RVA: 0x00386B34 File Offset: 0x00384D34
	public static Texture2D smethod_6(RenderTexture renderTexture, bool mipMaps)
	{
		RenderTexture.active = renderTexture;
		Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.ARGB32, mipMaps);
		texture2D.name = "CirclePacker";
		texture2D.ReadPixels(new Rect(0f, 0f, (float)renderTexture.width, (float)renderTexture.height), 0, 0, mipMaps);
		texture2D.Apply(mipMaps, false);
		return texture2D;
	}

	// Token: 0x060045DF RID: 17887 RVA: 0x00386B94 File Offset: 0x00384D94
	public static void smethod_7(Texture2D texture, float a, float b)
	{
		int mipmapCount = texture.mipmapCount;
		for (int i = 0; i < mipmapCount; i++)
		{
			float value = (float)i / (float)(mipmapCount - 1);
			Color32[] pixels = texture.GetPixels32(i);
			float num = Mathf.InverseLerp(b, a, value);
			for (int j = 0; j < pixels.Length; j++)
			{
				pixels[j].r = (byte)((float)pixels[j].r * num);
			}
			texture.SetPixels32(pixels, i);
		}
		texture.Apply(false);
	}

	// Token: 0x060045E0 RID: 17888 RVA: 0x001A6283 File Offset: 0x001A4483
	public static void smethod_8(Texture2D texture, bool asAsset)
	{
	}

	// Token: 0x04003A4D RID: 14925
	public bool Generate;

	// Token: 0x04003A4E RID: 14926
	public int Seed;

	// Token: 0x04003A4F RID: 14927
	public int Count = 16;

	// Token: 0x04003A50 RID: 14928
	[GAttribute6(0f, 1f, -1f)]
	public Vector2 Radius;

	// Token: 0x04003A51 RID: 14929
	[Range(0.8f, 1.2f)]
	public float TuneSize = 1f;

	// Token: 0x04003A52 RID: 14930
	[Range(1f, 255f)]
	public int Iterations;

	// Token: 0x04003A53 RID: 14931
	[Range(0f, 1f)]
	public float AlphaRandomness = 1f;

	// Token: 0x04003A54 RID: 14932
	public int TextureSize = 128;

	// Token: 0x04003A55 RID: 14933
	public bool FadeMips;

	// Token: 0x04003A56 RID: 14934
	[GAttribute6(0f, 1f, -1f)]
	public Vector2 FadeMinMax;

	// Token: 0x04003A57 RID: 14935
	public Material Material;

	// Token: 0x04003A58 RID: 14936
	public Material ViewMaterial;

	// Token: 0x04003A59 RID: 14937
	public bool ExportTexture;

	// Token: 0x04003A5A RID: 14938
	private RenderTexture renderTexture_0;

	// Token: 0x04003A5B RID: 14939
	private CirclePacker.GClass959[] gclass959_0;

	// Token: 0x04003A5C RID: 14940
	private static readonly int int_0 = Shader.PropertyToID("_Size");

	// Token: 0x02002541 RID: 9537
	public class GClass959
	{
		// Token: 0x0400DBAB RID: 56235
		public Vector2 Pos;

		// Token: 0x0400DBAC RID: 56236
		public float Radius;

		// Token: 0x0400DBAD RID: 56237
		public float Alpha;
	}
}
