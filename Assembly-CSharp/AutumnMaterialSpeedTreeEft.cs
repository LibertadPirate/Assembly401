using System;
using UnityEngine;

// Token: 0x020007BF RID: 1983
[CreateAssetMenu(menuName = "Seasons/AutumnMaterialSpeedTreeEft")]
[Serializable]
public class AutumnMaterialSpeedTreeEft : ScriptableObject, GInterface41, GInterface42
{
	// Token: 0x17000A43 RID: 2627
	// (get) Token: 0x060041FB RID: 16891 RVA: 0x001A37D5 File Offset: 0x001A19D5
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060041FC RID: 16892 RVA: 0x00374BF0 File Offset: 0x00372DF0
	public void Fix()
	{
		if (this.Material == null)
		{
			AutumnMaterialSpeedTreeEft.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Base != null)
		{
			this.Material.SetTexture(AutumnMaterialSpeedTreeEft._base, this.Base);
		}
		else
		{
			AutumnMaterialSpeedTreeEft.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.NormalMap != null)
		{
			this.Material.SetTexture(AutumnMaterialSpeedTreeEft._normalMap, this.NormalMap);
		}
		else
		{
			AutumnMaterialSpeedTreeEft.Logger.LogWarn("NormalMap texture is null", new object[]
			{
				this
			});
		}
		if (this.Detail != null)
		{
			this.Material.SetTexture(AutumnMaterialSpeedTreeEft._detail, this.Detail);
		}
		else
		{
			AutumnMaterialSpeedTreeEft.Logger.LogWarn("Detail texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(AutumnMaterialSpeedTreeEft._color, this.Color);
		this.Material.UpdateHueVariation(this.HueVariationEnabledState, "EFFECT_HUE_VARIATION", AutumnMaterialSpeedTreeEft._hueVariation, this.HueVariation);
		AutumnMaterialSpeedTreeEft.Logger.LogTrace("AutumnMaterialSpeedTreeEft material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x040035AE RID: 13742
	private static readonly int _base = Shader.PropertyToID("_MainTex");

	// Token: 0x040035AF RID: 13743
	private static readonly int _normalMap = Shader.PropertyToID("_BumpMap");

	// Token: 0x040035B0 RID: 13744
	private static readonly int _detail = Shader.PropertyToID("_DetailTex");

	// Token: 0x040035B1 RID: 13745
	private const string HUE_VARIATION_EFFECT = "EFFECT_HUE_VARIATION";

	// Token: 0x040035B2 RID: 13746
	private static readonly int _hueVariation = Shader.PropertyToID("_HueVariation");

	// Token: 0x040035B3 RID: 13747
	private static readonly int _color = Shader.PropertyToID("_Color");

	// Token: 0x040035B4 RID: 13748
	public Material Material;

	// Token: 0x040035B5 RID: 13749
	public Texture Base;

	// Token: 0x040035B6 RID: 13750
	public Texture NormalMap;

	// Token: 0x040035B7 RID: 13751
	public Texture Detail;

	// Token: 0x040035B8 RID: 13752
	public Color Color;

	// Token: 0x040035B9 RID: 13753
	public EHueVariationEnabledState HueVariationEnabledState;

	// Token: 0x040035BA RID: 13754
	public Color HueVariation;
}
