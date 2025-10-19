using System;
using UnityEngine;

// Token: 0x020007D8 RID: 2008
[CreateAssetMenu(menuName = "Seasons/SpringMaterialBD2S")]
[Serializable]
public class SpringMaterialBD2S : ScriptableObject, GInterface44, GInterface42
{
	// Token: 0x17000A50 RID: 2640
	// (get) Token: 0x0600428C RID: 17036 RVA: 0x001A3F5B File Offset: 0x001A215B
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x0600428D RID: 17037 RVA: 0x00375E24 File Offset: 0x00374024
	public void Fix()
	{
		if (this.Material == null)
		{
			SpringMaterialBD2S.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.MainTex != null)
		{
			this.Material.SetTexture(SpringMaterialBD2S._mainTex, this.MainTex);
		}
		else
		{
			SpringMaterialBD2S.Logger.LogWarn("MainTex texture is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap != null)
		{
			this.Material.SetTexture(SpringMaterialBD2S._bumpMap, this.BumpMap);
		}
		else
		{
			SpringMaterialBD2S.Logger.LogWarn("BumpMap texture is null", new object[]
			{
				this
			});
		}
		SpringMaterialBD2S.Logger.LogTrace("SpringMaterialBD2S material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x040035F8 RID: 13816
	private static readonly int _mainTex = Shader.PropertyToID("_MainTex");

	// Token: 0x040035F9 RID: 13817
	private static readonly int _bumpMap = Shader.PropertyToID("_BumpMap");

	// Token: 0x040035FA RID: 13818
	private static readonly int _color = Shader.PropertyToID("_Color");

	// Token: 0x040035FB RID: 13819
	public Material Material;

	// Token: 0x040035FC RID: 13820
	public Texture MainTex;

	// Token: 0x040035FD RID: 13821
	public Texture BumpMap;

	// Token: 0x040035FE RID: 13822
	public Color Color;
}
