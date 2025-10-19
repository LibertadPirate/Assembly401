using System;
using UnityEngine;

// Token: 0x020007BA RID: 1978
[CreateAssetMenu(menuName = "Seasons/AutumnMaterialFoliage")]
[Serializable]
public class AutumnMaterialFoliage : ScriptableObject, GInterface41, GInterface42
{
	// Token: 0x17000A3E RID: 2622
	// (get) Token: 0x060041E6 RID: 16870 RVA: 0x001A3705 File Offset: 0x001A1905
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060041E7 RID: 16871 RVA: 0x003744F4 File Offset: 0x003726F4
	public void Fix()
	{
		if (this.Material == null)
		{
			AutumnMaterialFoliage.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.MainTexArray != null)
		{
			this.Material.SetTexture(AutumnMaterialFoliage._mainTexArray, this.MainTexArray);
		}
		else
		{
			AutumnMaterialFoliage.Logger.LogWarn("MainTexArray texture is null", new object[]
			{
				this
			});
		}
		if (this.NormalMapArray != null)
		{
			this.Material.SetTexture(AutumnMaterialFoliage._normalMapArray, this.NormalMapArray);
		}
		else
		{
			AutumnMaterialFoliage.Logger.LogWarn("NormalMapArray texture is null", new object[]
			{
				this
			});
		}
		AutumnMaterialFoliage.Logger.LogTrace("AutumnMaterialFoliage material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x04003577 RID: 13687
	private static readonly int _mainTexArray = Shader.PropertyToID("_MainTexArray");

	// Token: 0x04003578 RID: 13688
	private static readonly int _normalMapArray = Shader.PropertyToID("_NormalMapArray");

	// Token: 0x04003579 RID: 13689
	private static readonly int _dryColor = Shader.PropertyToID("_DryColor");

	// Token: 0x0400357A RID: 13690
	private static readonly int _healthyColor = Shader.PropertyToID("_HealthyColor");

	// Token: 0x0400357B RID: 13691
	private static readonly int _windWaveTintColor = Shader.PropertyToID("_WindWaveTintColor");

	// Token: 0x0400357C RID: 13692
	public Material Material;

	// Token: 0x0400357D RID: 13693
	public Texture2DArray MainTexArray;

	// Token: 0x0400357E RID: 13694
	public Texture2DArray NormalMapArray;

	// Token: 0x0400357F RID: 13695
	public Color DryColor;

	// Token: 0x04003580 RID: 13696
	public Color HealthyColor;

	// Token: 0x04003581 RID: 13697
	public Color WindWaveTintColor;
}
