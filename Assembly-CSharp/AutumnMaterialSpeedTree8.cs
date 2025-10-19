using System;
using UnityEngine;

// Token: 0x020007BE RID: 1982
[CreateAssetMenu(menuName = "Seasons/AutumnMaterialSpeedTree8")]
[Serializable]
public class AutumnMaterialSpeedTree8 : ScriptableObject, GInterface41, GInterface42
{
	// Token: 0x17000A42 RID: 2626
	// (get) Token: 0x060041F6 RID: 16886 RVA: 0x001A3786 File Offset: 0x001A1986
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060041F7 RID: 16887 RVA: 0x00374AEC File Offset: 0x00372CEC
	public void Fix()
	{
		if (this.Material == null)
		{
			AutumnMaterialSpeedTree8.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.MainTex != null)
		{
			this.Material.SetTexture(AutumnMaterialSpeedTree8._mainTex, this.MainTex);
		}
		else
		{
			AutumnMaterialSpeedTree8.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.NormalMap != null)
		{
			this.Material.SetTexture(AutumnMaterialSpeedTree8._normalMap, this.NormalMap);
		}
		else
		{
			AutumnMaterialSpeedTree8.Logger.LogWarn("NormalMap texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(AutumnMaterialSpeedTree8._color, this.Color);
		this.Material.UpdateHueVariation(this.HueVariationEnabledState, "EFFECT_HUE_VARIATION", AutumnMaterialSpeedTree8._hueVariationColor, this.HueVariation);
		AutumnMaterialSpeedTree8.Logger.LogTrace("AutumnMaterialSpeedTree8 material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x060041F8 RID: 16888 RVA: 0x001A378D File Offset: 0x001A198D
	public void Unload()
	{
	}

	// Token: 0x040035A3 RID: 13731
	private static readonly int _mainTex = Shader.PropertyToID("_MainTex");

	// Token: 0x040035A4 RID: 13732
	private static readonly int _normalMap = Shader.PropertyToID("_BumpMap");

	// Token: 0x040035A5 RID: 13733
	private static readonly int _color = Shader.PropertyToID("_Color");

	// Token: 0x040035A6 RID: 13734
	private const string HUE_VARIATION_EFFECT = "EFFECT_HUE_VARIATION";

	// Token: 0x040035A7 RID: 13735
	private static readonly int _hueVariationColor = Shader.PropertyToID("_HueVariationColor");

	// Token: 0x040035A8 RID: 13736
	public Material Material;

	// Token: 0x040035A9 RID: 13737
	public Texture MainTex;

	// Token: 0x040035AA RID: 13738
	public Texture NormalMap;

	// Token: 0x040035AB RID: 13739
	public Color Color;

	// Token: 0x040035AC RID: 13740
	public EHueVariationEnabledState HueVariationEnabledState;

	// Token: 0x040035AD RID: 13741
	public Color HueVariation;
}
