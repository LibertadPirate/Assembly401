using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000894 RID: 2196
public abstract class GClass972
{
	// Token: 0x17000ABB RID: 2747
	// (get) Token: 0x06004788 RID: 18312 RVA: 0x001A754B File Offset: 0x001A574B
	public static Material Material_0
	{
		get
		{
			if (GClass972.Material_0_1 == null)
			{
				GClass972.Material_0_1 = new Material(GClass872.Find("Hidden/Blur"));
			}
			return GClass972.Material_0_1;
		}
	}

	// Token: 0x17000ABC RID: 2748
	// (get) Token: 0x06004789 RID: 18313 RVA: 0x001A7573 File Offset: 0x001A5773
	public static Material Material_1
	{
		get
		{
			if (GClass972.Material_1_1 == null)
			{
				GClass972.Material_1_1 = new Material(GClass872.Find("Hidden/Lerp"));
			}
			return GClass972.Material_1_1;
		}
	}

	// Token: 0x17000ABD RID: 2749
	// (get) Token: 0x0600478A RID: 18314 RVA: 0x001A759B File Offset: 0x001A579B
	public static Material Material_2
	{
		get
		{
			if (GClass972.Material_2_1 == null)
			{
				GClass972.Material_2_1 = new Material(GClass872.Find("Hidden/Transform"));
			}
			return GClass972.Material_2_1;
		}
	}

	// Token: 0x17000ABE RID: 2750
	// (get) Token: 0x0600478B RID: 18315 RVA: 0x001A75C3 File Offset: 0x001A57C3
	public static Material Material_3
	{
		get
		{
			if (GClass972.Material_3_1 == null)
			{
				GClass972.Material_3_1 = new Material(GClass872.Find("Hidden/ColorBlend"));
			}
			return GClass972.Material_3_1;
		}
	}

	// Token: 0x17000ABF RID: 2751
	// (get) Token: 0x0600478C RID: 18316 RVA: 0x001A75EB File Offset: 0x001A57EB
	public static Material Material_4
	{
		get
		{
			if (GClass972.Material_4_1 == null)
			{
				GClass972.Material_4_1 = new Material(GClass872.Find("Hidden/Outline"));
			}
			return GClass972.Material_4_1;
		}
	}

	// Token: 0x17000AC0 RID: 2752
	// (get) Token: 0x0600478D RID: 18317 RVA: 0x001A7613 File Offset: 0x001A5813
	public static Material Material_5
	{
		get
		{
			if (GClass972.Material_5_1 == null)
			{
				GClass972.Material_5_1 = new Material(GClass872.Find("Hidden/GetChannel"));
			}
			return GClass972.Material_5_1;
		}
	}

	// Token: 0x0600478E RID: 18318 RVA: 0x00392564 File Offset: 0x00390764
	public static void smethod_0()
	{
		if (GClass972.Bool_0)
		{
			return;
		}
		GClass972.Int_0 = Shader.PropertyToID("_Color");
		GClass972.Int_1 = Shader.PropertyToID("_SrcFactor");
		GClass972.Int_2 = Shader.PropertyToID("_DstFactor");
		GClass972.Int_3 = Shader.PropertyToID("_Operation");
		GClass972.Int_4 = Shader.PropertyToID("_Intensity");
		GClass972.Int_5 = Shader.PropertyToID("_BlurOffsets0");
		GClass972.Int_6 = Shader.PropertyToID("_TexA");
		GClass972.Int_7 = Shader.PropertyToID("_TexB");
		GClass972.Int_8 = Shader.PropertyToID("_T");
		GClass972.Int_9 = Shader.PropertyToID("_MaskColor");
		GClass972.Int_10 = Shader.PropertyToID("_AddColor");
		GClass972.Int_11 = Shader.PropertyToID("_MultColor");
		GClass972.Int_12 = Shader.PropertyToID("_Mask");
		GClass972.Int_13 = Shader.PropertyToID("_Offsets");
		GClass972.Bool_0 = true;
	}

	// Token: 0x0600478F RID: 18319 RVA: 0x001A763B File Offset: 0x001A583B
	public static void MakeBlur(RenderTexture source, RenderTexture temp, float blurInPixels, float intensity = 1f)
	{
		GClass972.MakeBlur(source, temp, new Vector2(blurInPixels / (float)source.width, blurInPixels / (float)source.height), intensity);
	}

	// Token: 0x06004790 RID: 18320 RVA: 0x00392654 File Offset: 0x00390854
	public static void MakeBlur(RenderTexture source, RenderTexture temp, Vector2 blur, float intensity = 1f)
	{
		GClass972.smethod_0();
		Material material_ = GClass972.Material_0;
		material_.SetFloat(GClass972.Int_4, intensity);
		material_.mainTexture = source;
		material_.SetVector(GClass972.Int_5, new Vector2(blur.x, 0f));
		GClass972.DrawQuad(material_, temp, 0);
		material_.mainTexture = temp;
		material_.SetVector(GClass972.Int_5, new Vector2(0f, blur.y));
		GClass972.DrawQuad(material_, source, 0);
	}

	// Token: 0x06004791 RID: 18321 RVA: 0x001A765C File Offset: 0x001A585C
	public static void LerpTextures(Texture textureA, Texture textureB, float t, RenderTexture destination)
	{
		GClass972.smethod_0();
		Material material_ = GClass972.Material_1;
		material_.SetTexture(GClass972.Int_6, textureA);
		material_.SetTexture(GClass972.Int_7, textureB);
		material_.SetFloat(GClass972.Int_8, t);
		GClass972.DrawQuad(material_, destination, 0);
	}

	// Token: 0x06004792 RID: 18322 RVA: 0x003926D4 File Offset: 0x003908D4
	public static void GetChannel(Texture texture, int channel, RenderTexture destination)
	{
		Color mask = default(Color);
		if (channel < 0 || channel > 3)
		{
			throw new IndexOutOfRangeException("Invalid channel");
		}
		mask[channel] = 1f;
		GClass972.GetChannel(texture, mask, destination);
	}

	// Token: 0x06004793 RID: 18323 RVA: 0x001A7693 File Offset: 0x001A5893
	public static void GetChannel(Texture texture, Color mask, RenderTexture destination)
	{
		GClass972.smethod_0();
		Material material_ = GClass972.Material_5;
		material_.mainTexture = texture;
		material_.SetColor(GClass972.Int_9, mask);
		GClass972.DrawQuad(material_, destination, 0);
	}

	// Token: 0x06004794 RID: 18324 RVA: 0x001A76B9 File Offset: 0x001A58B9
	public static void TransformTexture(Texture texture, Color add, Color multiply, RenderTexture destination)
	{
		GClass972.smethod_0();
		Material material_ = GClass972.Material_2;
		material_.mainTexture = texture;
		material_.SetColor(GClass972.Int_10, add);
		material_.SetColor(GClass972.Int_11, multiply);
		GClass972.DrawQuad(material_, destination, 0);
	}

	// Token: 0x06004795 RID: 18325 RVA: 0x00392714 File Offset: 0x00390914
	public static void Treshold(Texture texture, float min, float max, RenderTexture destination)
	{
		float num = 1f / (max - min);
		float num2 = -min * num;
		GClass972.TransformTexture(texture, new Color(num2, num2, num2, num2), new Color(num, num, num, num), destination);
	}

	// Token: 0x06004796 RID: 18326 RVA: 0x0039274C File Offset: 0x0039094C
	public static void ColorBlend(Color color, RenderTexture destination, BlendMode srcFactor = BlendMode.SrcAlpha, BlendMode dstFactor = BlendMode.OneMinusSrcAlpha, BlendOp operation = BlendOp.Add)
	{
		GClass972.smethod_0();
		Material material_ = GClass972.Material_3;
		material_.SetColor(GClass972.Int_0, color);
		material_.SetInt(GClass972.Int_1, (int)srcFactor);
		material_.SetInt(GClass972.Int_2, (int)dstFactor);
		material_.SetInt(GClass972.Int_3, (int)operation);
		GClass972.DrawQuad(material_, destination, 0);
	}

	// Token: 0x06004797 RID: 18327 RVA: 0x0039279C File Offset: 0x0039099C
	public static void ColorBlend(CommandBuffer commandBuffer, Color color, RenderTexture destination, BlendMode srcFactor = BlendMode.SrcAlpha, BlendMode dstFactor = BlendMode.OneMinusSrcAlpha, BlendOp operation = BlendOp.Add)
	{
		GClass972.smethod_0();
		Material material_ = GClass972.Material_3;
		material_.SetColor(GClass972.Int_0, color);
		material_.SetInt(GClass972.Int_1, (int)srcFactor);
		material_.SetInt(GClass972.Int_2, (int)dstFactor);
		material_.SetInt(GClass972.Int_3, (int)operation);
		GClass972.DrawFullscreenTriangle(commandBuffer, material_, destination, 0);
	}

	// Token: 0x06004798 RID: 18328 RVA: 0x003927F0 File Offset: 0x003909F0
	public static void TextureBlend(Texture texture, Color multiply, RenderTexture destination, BlendMode srcFactor = BlendMode.SrcAlpha, BlendMode dstFactor = BlendMode.OneMinusSrcAlpha, BlendOp operation = BlendOp.Add)
	{
		GClass972.smethod_0();
		Material material_ = GClass972.Material_3;
		material_.mainTexture = texture;
		material_.SetColor(GClass972.Int_0, multiply);
		material_.SetInt(GClass972.Int_1, (int)srcFactor);
		material_.SetInt(GClass972.Int_2, (int)dstFactor);
		material_.SetInt(GClass972.Int_3, (int)operation);
		GClass972.DrawQuad(material_, destination, 1);
	}

	// Token: 0x06004799 RID: 18329 RVA: 0x00392848 File Offset: 0x00390A48
	public static void Outline(Texture texture, Color mask, Color color, float outlineWidthInPixels, RenderTexture destination)
	{
		GClass972.smethod_0();
		Material material_ = GClass972.Material_4;
		material_.mainTexture = texture;
		material_.SetColor(GClass972.Int_12, mask);
		material_.SetColor(GClass972.Int_0, color);
		material_.SetVector(GClass972.Int_13, new Vector4(outlineWidthInPixels / (float)texture.width, outlineWidthInPixels / (float)texture.height));
		GClass972.DrawQuad(material_, destination, 0);
	}

	// Token: 0x0600479A RID: 18330 RVA: 0x003928A8 File Offset: 0x00390AA8
	public static void DrawQuad(Material material, RenderTexture destination, int pass = 0)
	{
		if (destination != null)
		{
			Graphics.SetRenderTarget(destination);
		}
		material.SetPass(pass);
		GL.Begin(7);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(-1f, -1f, 0f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(-1f, 1f, 0f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(1f, 1f, 0f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(1f, -1f, 0f);
		GL.End();
	}

	// Token: 0x0600479B RID: 18331 RVA: 0x001A76EB File Offset: 0x001A58EB
	public static void DrawFullscreenTriangle(CommandBuffer commandBuffer, Material material, RenderTexture destination, int pass = 0)
	{
		if (destination != null)
		{
			commandBuffer.SetRenderTarget(destination);
		}
		commandBuffer.DrawMesh(RuntimeUtilities.fullscreenTriangle, Matrix4x4.identity, material, 0, pass);
	}

	// Token: 0x0600479C RID: 18332 RVA: 0x001A7715 File Offset: 0x001A5915
	public static void SafeDestroy(UnityEngine.Object obj)
	{
		if (!(obj == null) && obj)
		{
			UnityEngine.Object.Destroy(obj);
			return;
		}
	}

	// Token: 0x04003CB2 RID: 15538
	[NonSerialized]
	public static Material Material_0_1;

	// Token: 0x04003CB3 RID: 15539
	[NonSerialized]
	public static Material Material_1_1;

	// Token: 0x04003CB4 RID: 15540
	[NonSerialized]
	public static Material Material_2_1;

	// Token: 0x04003CB5 RID: 15541
	[NonSerialized]
	public static Material Material_3_1;

	// Token: 0x04003CB6 RID: 15542
	[NonSerialized]
	public static Material Material_4_1;

	// Token: 0x04003CB7 RID: 15543
	[NonSerialized]
	public static Material Material_5_1;

	// Token: 0x04003CB8 RID: 15544
	[NonSerialized]
	public static int Int_0;

	// Token: 0x04003CB9 RID: 15545
	[NonSerialized]
	public static int Int_1;

	// Token: 0x04003CBA RID: 15546
	[NonSerialized]
	public static int Int_2;

	// Token: 0x04003CBB RID: 15547
	[NonSerialized]
	public static int Int_3;

	// Token: 0x04003CBC RID: 15548
	[NonSerialized]
	public static int Int_4;

	// Token: 0x04003CBD RID: 15549
	[NonSerialized]
	public static int Int_5;

	// Token: 0x04003CBE RID: 15550
	[NonSerialized]
	public static int Int_6;

	// Token: 0x04003CBF RID: 15551
	[NonSerialized]
	public static int Int_7;

	// Token: 0x04003CC0 RID: 15552
	[NonSerialized]
	public static int Int_8;

	// Token: 0x04003CC1 RID: 15553
	[NonSerialized]
	public static int Int_9;

	// Token: 0x04003CC2 RID: 15554
	[NonSerialized]
	public static int Int_10;

	// Token: 0x04003CC3 RID: 15555
	[NonSerialized]
	public static int Int_11;

	// Token: 0x04003CC4 RID: 15556
	[NonSerialized]
	public static int Int_12;

	// Token: 0x04003CC5 RID: 15557
	[NonSerialized]
	public static int Int_13;

	// Token: 0x04003CC6 RID: 15558
	[NonSerialized]
	public static bool Bool_0;
}
