using System;
using UnityEngine;

// Token: 0x020007DE RID: 2014
[CreateAssetMenu(menuName = "Seasons/SpringMaterialSpeedTree8")]
[Serializable]
public class SpringMaterialSpeedTree8 : ScriptableObject, GInterface44, GInterface42
{
	// Token: 0x17000A55 RID: 2645
	// (get) Token: 0x060042A1 RID: 17057 RVA: 0x001A4022 File Offset: 0x001A2222
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060042A2 RID: 17058 RVA: 0x003764E8 File Offset: 0x003746E8
	public void Fix()
	{
		if (this.Material == null)
		{
			SpringMaterialSpeedTree8.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.MainTex != null)
		{
			this.Material.SetTexture(SpringMaterialSpeedTree8._mainTex, this.MainTex);
		}
		else
		{
			SpringMaterialSpeedTree8.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.NormalMap != null)
		{
			this.Material.SetTexture(SpringMaterialSpeedTree8._normalMap, this.NormalMap);
		}
		else
		{
			SpringMaterialSpeedTree8.Logger.LogWarn("NormalMap texture is null", new object[]
			{
				this
			});
		}
		SpringMaterialSpeedTree8.Logger.LogTrace("SpringMaterialSpeedTree8 material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x060042A3 RID: 17059 RVA: 0x001A4029 File Offset: 0x001A2229
	public void Unload()
	{
	}

	// Token: 0x0400362B RID: 13867
	private static readonly int _mainTex = Shader.PropertyToID("_MainTex");

	// Token: 0x0400362C RID: 13868
	private static readonly int _normalMap = Shader.PropertyToID("_BumpMap");

	// Token: 0x0400362D RID: 13869
	private static readonly int _hueVariationColor = Shader.PropertyToID("_HueVariationColor");

	// Token: 0x0400362E RID: 13870
	private static readonly int _color = Shader.PropertyToID("_Color");

	// Token: 0x0400362F RID: 13871
	public Material Material;

	// Token: 0x04003630 RID: 13872
	public Texture MainTex;

	// Token: 0x04003631 RID: 13873
	public Texture NormalMap;

	// Token: 0x04003632 RID: 13874
	public Color HueVariation;

	// Token: 0x04003633 RID: 13875
	public Color Color;
}
