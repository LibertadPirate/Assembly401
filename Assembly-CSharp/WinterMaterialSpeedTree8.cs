using System;
using UnityEngine;

// Token: 0x020007E7 RID: 2023
[CreateAssetMenu(menuName = "Seasons/WinterMaterialSpeedTree8")]
[Serializable]
public class WinterMaterialSpeedTree8 : ScriptableObject, GInterface46, GInterface42
{
	// Token: 0x17000A5A RID: 2650
	// (get) Token: 0x060042BC RID: 17084 RVA: 0x001A4100 File Offset: 0x001A2300
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060042BD RID: 17085 RVA: 0x00376C18 File Offset: 0x00374E18
	public void Fix()
	{
		if (this.Material == null)
		{
			WinterMaterialSpeedTree8.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.MainTex != null)
		{
			this.Material.SetTexture(WinterMaterialSpeedTree8._mainTex, this.MainTex);
		}
		else
		{
			WinterMaterialSpeedTree8.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.NormalMap != null)
		{
			this.Material.SetTexture(WinterMaterialSpeedTree8._normalMap, this.NormalMap);
		}
		else
		{
			WinterMaterialSpeedTree8.Logger.LogWarn("NormalMap texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(WinterMaterialSpeedTree8._hueVariationColor, this.HueVariation);
		this.Material.SetColor(WinterMaterialSpeedTree8._color, this.Color);
		WinterMaterialSpeedTree8.Logger.LogTrace("WinterMaterialSpeedTree8 material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x060042BE RID: 17086 RVA: 0x001A4107 File Offset: 0x001A2307
	public void Unload()
	{
	}

	// Token: 0x04003666 RID: 13926
	private static readonly int _mainTex = Shader.PropertyToID("_MainTex");

	// Token: 0x04003667 RID: 13927
	private static readonly int _normalMap = Shader.PropertyToID("_BumpMap");

	// Token: 0x04003668 RID: 13928
	private static readonly int _hueVariationColor = Shader.PropertyToID("_HueVariationColor");

	// Token: 0x04003669 RID: 13929
	private static readonly int _color = Shader.PropertyToID("_Color");

	// Token: 0x0400366A RID: 13930
	public Material Material;

	// Token: 0x0400366B RID: 13931
	public Texture MainTex;

	// Token: 0x0400366C RID: 13932
	public Texture NormalMap;

	// Token: 0x0400366D RID: 13933
	public Color HueVariation;

	// Token: 0x0400366E RID: 13934
	public Color Color;
}
