using System;
using UnityEngine;

// Token: 0x020007E6 RID: 2022
[CreateAssetMenu(menuName = "Seasons/WinterMaterialFoliage")]
[Serializable]
public class WinterMaterialFoliage : ScriptableObject, GInterface46, GInterface42
{
	// Token: 0x17000A59 RID: 2649
	// (get) Token: 0x060042B8 RID: 17080 RVA: 0x001A40F1 File Offset: 0x001A22F1
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060042B9 RID: 17081 RVA: 0x00376AB0 File Offset: 0x00374CB0
	public void Fix()
	{
		if (this.Material == null)
		{
			WinterMaterialFoliage.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.MainTexArray != null)
		{
			this.Material.SetTexture(WinterMaterialFoliage._mainTexArray, this.MainTexArray);
		}
		else
		{
			WinterMaterialFoliage.Logger.LogWarn("MainTexArray texture is null", new object[]
			{
				this
			});
		}
		if (this.NormalMapArray != null)
		{
			this.Material.SetTexture(WinterMaterialFoliage._normalMapArray, this.NormalMapArray);
		}
		else
		{
			WinterMaterialFoliage.Logger.LogWarn("NormalMapArray texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(WinterMaterialFoliage._dryColor, this.DryColor);
		this.Material.SetColor(WinterMaterialFoliage._healthyColor, this.HealthyColor);
		this.Material.SetColor(WinterMaterialFoliage._windWaveTintColor, this.WindWaveTintColor);
		WinterMaterialFoliage.Logger.LogTrace("WinterMaterialFoliage material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x0400365B RID: 13915
	private static readonly int _mainTexArray = Shader.PropertyToID("_MainTexArray");

	// Token: 0x0400365C RID: 13916
	private static readonly int _normalMapArray = Shader.PropertyToID("_NormalMapArray");

	// Token: 0x0400365D RID: 13917
	private static readonly int _dryColor = Shader.PropertyToID("_DryColor");

	// Token: 0x0400365E RID: 13918
	private static readonly int _healthyColor = Shader.PropertyToID("_HealthyColor");

	// Token: 0x0400365F RID: 13919
	private static readonly int _windWaveTintColor = Shader.PropertyToID("_WindWaveTintColor");

	// Token: 0x04003660 RID: 13920
	public Material Material;

	// Token: 0x04003661 RID: 13921
	public Texture2DArray MainTexArray;

	// Token: 0x04003662 RID: 13922
	public Texture2DArray NormalMapArray;

	// Token: 0x04003663 RID: 13923
	public Color DryColor;

	// Token: 0x04003664 RID: 13924
	public Color HealthyColor;

	// Token: 0x04003665 RID: 13925
	public Color WindWaveTintColor;
}
