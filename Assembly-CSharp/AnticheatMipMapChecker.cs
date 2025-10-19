using System;
using UnityEngine;

// Token: 0x02000864 RID: 2148
public class AnticheatMipMapChecker : MonoBehaviour
{
	// Token: 0x06004579 RID: 17785 RVA: 0x001A5D81 File Offset: 0x001A3F81
	public void Awake()
	{
		AnticheatMipMapChecker.Instance = this;
	}

	// Token: 0x0600457A RID: 17786 RVA: 0x001A5D89 File Offset: 0x001A3F89
	public void Start()
	{
		this.method_0();
		this.IsMipMapCorrect = this.method_1();
		this.method_2(this.IsMipMapCorrect);
		this.method_4();
	}

	// Token: 0x0600457B RID: 17787 RVA: 0x00383E4C File Offset: 0x0038204C
	public void method_0()
	{
		this.renderTexture_0 = new RenderTexture(512, 512, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default)
		{
			name = "CheckerRT",
			autoGenerateMips = true,
			useMipMap = true
		};
		RenderTexture active = RenderTexture.active;
		Graphics.SetRenderTarget(this.renderTexture_0);
		GL.Clear(true, true, Color.clear);
		Material material = this.method_3();
		material.SetTexture(AnticheatMipMapChecker.int_0, this.textureChecker.CheckTexture);
		material.SetPass(0);
		float x = -1f;
		float x2 = 1f;
		float y = -1f;
		float y2 = 1f;
		GL.Begin(7);
		material.SetPass(0);
		GL.Begin(7);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(x, y, 0f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(x2, y, 0f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(x2, y2, 0f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(x, y2, 0f);
		GL.End();
		this.texture2D_0 = new Texture2D(512, 512, TextureFormat.RGBAFloat, true);
		this.texture2D_0.name = "CheckerTexture";
		this.texture2D_0.ReadPixels(new Rect(0f, 0f, 512f, 512f), 0, 0);
		this.texture2D_0.Apply();
		RenderTexture.active = active;
	}

	// Token: 0x0600457C RID: 17788 RVA: 0x00383FC4 File Offset: 0x003821C4
	public bool method_1()
	{
		Color[] pixels = this.texture2D_0.GetPixels();
		float num = 0f;
		for (int i = 0; i < pixels.Length; i++)
		{
			num += pixels[i].a;
		}
		return Math.Abs(this.textureChecker.CheckValue - num) < 20f;
	}

	// Token: 0x0600457D RID: 17789 RVA: 0x001A5DAF File Offset: 0x001A3FAF
	public void method_2(bool isMipMapCorrect)
	{
		Shader.SetGlobalFloat(AnticheatMipMapChecker.int_1, (float)(isMipMapCorrect ? 0 : 1));
	}

	// Token: 0x0600457E RID: 17790 RVA: 0x0038401C File Offset: 0x0038221C
	public Material method_3()
	{
		if (this.material_0 != null)
		{
			return this.material_0;
		}
		return this.material_0 = new Material(this._mipMapChecker);
	}

	// Token: 0x0600457F RID: 17791 RVA: 0x001A5DC3 File Offset: 0x001A3FC3
	public void method_4()
	{
		UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
		this.renderTexture_0 = null;
		UnityEngine.Object.DestroyImmediate(this.texture2D_0);
		this.texture2D_0 = null;
		UnityEngine.Object.DestroyImmediate(this.material_0);
	}

	// Token: 0x0400398A RID: 14730
	public static AnticheatMipMapChecker Instance;

	// Token: 0x0400398B RID: 14731
	[HideInInspector]
	public bool IsMipMapCorrect = true;

	// Token: 0x0400398C RID: 14732
	[SerializeField]
	private Shader _mipMapChecker;

	// Token: 0x0400398D RID: 14733
	[SerializeField]
	private AnticheatMipMapChecker.TextureChecker textureChecker;

	// Token: 0x0400398E RID: 14734
	private Material material_0;

	// Token: 0x0400398F RID: 14735
	private RenderTexture renderTexture_0;

	// Token: 0x04003990 RID: 14736
	private Texture2D texture2D_0;

	// Token: 0x04003991 RID: 14737
	private Material material_1;

	// Token: 0x04003992 RID: 14738
	private static readonly int int_0 = Shader.PropertyToID("_MainTex");

	// Token: 0x04003993 RID: 14739
	private static readonly int int_1 = Shader.PropertyToID("_MipMapChecker");

	// Token: 0x0200253F RID: 9535
	[Serializable]
	public class TextureChecker
	{
		// Token: 0x0400DBA7 RID: 56231
		[SerializeField]
		public Texture2D CheckTexture;

		// Token: 0x0400DBA8 RID: 56232
		[SerializeField]
		public float CheckValue;
	}
}
