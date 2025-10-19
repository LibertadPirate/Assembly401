using System;
using UnityEngine;

// Token: 0x020007DF RID: 2015
[CreateAssetMenu(menuName = "Seasons/SpringMaterialSpeedTreeEft")]
[Serializable]
public class SpringMaterialSpeedTreeEft : ScriptableObject, GInterface44, GInterface42
{
	// Token: 0x17000A56 RID: 2646
	// (get) Token: 0x060042A6 RID: 17062 RVA: 0x001A4071 File Offset: 0x001A2271
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060042A7 RID: 17063 RVA: 0x003765B4 File Offset: 0x003747B4
	public void Fix()
	{
		if (this.Material == null)
		{
			SpringMaterialSpeedTreeEft.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Base != null)
		{
			this.Material.SetTexture(SpringMaterialSpeedTreeEft._base, this.Base);
		}
		else
		{
			SpringMaterialSpeedTreeEft.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.NormalMap != null)
		{
			this.Material.SetTexture(SpringMaterialSpeedTreeEft._normalMap, this.NormalMap);
		}
		else
		{
			SpringMaterialSpeedTreeEft.Logger.LogWarn("NormalMap texture is null", new object[]
			{
				this
			});
		}
		if (this.Detail != null)
		{
			this.Material.SetTexture(SpringMaterialSpeedTreeEft._detail, this.Detail);
		}
		else
		{
			SpringMaterialSpeedTreeEft.Logger.LogWarn("Detail texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(SpringMaterialSpeedTreeEft._color, this.Color);
		this.Material.SetKeyword(SpringMaterialSpeedTreeEft._hueVariationEffect, this.HueVariationEnabled);
		if (this.HueVariationEnabled)
		{
			this.Material.SetColor(SpringMaterialSpeedTreeEft._hueVariation, this.HueVariation);
		}
		SpringMaterialSpeedTreeEft.Logger.LogTrace("SpringMaterialSpeedTreeEft material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x04003634 RID: 13876
	private static readonly int _base = Shader.PropertyToID("_MainTex");

	// Token: 0x04003635 RID: 13877
	private static readonly int _normalMap = Shader.PropertyToID("_BumpMap");

	// Token: 0x04003636 RID: 13878
	private static readonly int _detail = Shader.PropertyToID("_DetailTex");

	// Token: 0x04003637 RID: 13879
	private static readonly string _hueVariationEffect = "EFFECT_HUE_VARIATION";

	// Token: 0x04003638 RID: 13880
	private static readonly int _hueVariation = Shader.PropertyToID("_HueVariation");

	// Token: 0x04003639 RID: 13881
	private static readonly int _color = Shader.PropertyToID("_Color");

	// Token: 0x0400363A RID: 13882
	public Material Material;

	// Token: 0x0400363B RID: 13883
	public Texture Base;

	// Token: 0x0400363C RID: 13884
	public Texture NormalMap;

	// Token: 0x0400363D RID: 13885
	public Texture Detail;

	// Token: 0x0400363E RID: 13886
	public Color Color;

	// Token: 0x0400363F RID: 13887
	public bool HueVariationEnabled;

	// Token: 0x04003640 RID: 13888
	public Color HueVariation;
}
