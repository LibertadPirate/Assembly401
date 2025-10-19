using System;
using UnityEngine;

// Token: 0x020007E8 RID: 2024
[CreateAssetMenu(menuName = "Seasons/WinterMaterialSpeedTreeEft")]
[Serializable]
public class WinterMaterialSpeedTreeEft : ScriptableObject, GInterface46, GInterface42
{
	// Token: 0x17000A5B RID: 2651
	// (get) Token: 0x060042C1 RID: 17089 RVA: 0x001A414F File Offset: 0x001A234F
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060042C2 RID: 17090 RVA: 0x00376D10 File Offset: 0x00374F10
	public void Fix()
	{
		if (this.Material == null)
		{
			WinterMaterialSpeedTreeEft.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Base != null)
		{
			this.Material.SetTexture(WinterMaterialSpeedTreeEft._base, this.Base);
		}
		else
		{
			WinterMaterialSpeedTreeEft.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.NormalMap != null)
		{
			this.Material.SetTexture(WinterMaterialSpeedTreeEft._normalMap, this.NormalMap);
		}
		else
		{
			WinterMaterialSpeedTreeEft.Logger.LogWarn("NormalMap texture is null", new object[]
			{
				this
			});
		}
		if (this.Detail != null)
		{
			this.Material.SetTexture(WinterMaterialSpeedTreeEft._detail, this.Detail);
		}
		else
		{
			WinterMaterialSpeedTreeEft.Logger.LogWarn("Detail texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(WinterMaterialSpeedTreeEft._hueVariation, this.HueVariation);
		this.Material.SetColor(WinterMaterialSpeedTreeEft._color, this.Color);
		WinterMaterialSpeedTreeEft.Logger.LogTrace("SpeedTreeEFTMaterial material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x0400366F RID: 13935
	private static readonly int _base = Shader.PropertyToID("_MainTex");

	// Token: 0x04003670 RID: 13936
	private static readonly int _normalMap = Shader.PropertyToID("_BumpMap");

	// Token: 0x04003671 RID: 13937
	private static readonly int _detail = Shader.PropertyToID("_DetailTex");

	// Token: 0x04003672 RID: 13938
	private static readonly int _hueVariation = Shader.PropertyToID("_HueVariation");

	// Token: 0x04003673 RID: 13939
	private static readonly int _color = Shader.PropertyToID("_Color");

	// Token: 0x04003674 RID: 13940
	public Material Material;

	// Token: 0x04003675 RID: 13941
	public Texture Base;

	// Token: 0x04003676 RID: 13942
	public Texture NormalMap;

	// Token: 0x04003677 RID: 13943
	public Texture Detail;

	// Token: 0x04003678 RID: 13944
	public Color HueVariation;

	// Token: 0x04003679 RID: 13945
	public Color Color;
}
