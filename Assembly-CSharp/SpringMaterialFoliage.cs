using System;
using UnityEngine;

// Token: 0x020007DA RID: 2010
[CreateAssetMenu(menuName = "Seasons/SpringMaterialFoliage")]
[Serializable]
public class SpringMaterialFoliage : ScriptableObject, GInterface44, GInterface42
{
	// Token: 0x17000A51 RID: 2641
	// (get) Token: 0x06004291 RID: 17041 RVA: 0x001A3FA1 File Offset: 0x001A21A1
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x06004292 RID: 17042 RVA: 0x00375EF0 File Offset: 0x003740F0
	public void Fix()
	{
		if (this.Material == null)
		{
			SpringMaterialFoliage.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.MainTexArray != null)
		{
			this.Material.SetTexture(SpringMaterialFoliage._mainTexArray, this.MainTexArray);
		}
		else
		{
			SpringMaterialFoliage.Logger.LogWarn("MainTexArray texture is null", new object[]
			{
				this
			});
		}
		if (this.NormalMapArray != null)
		{
			this.Material.SetTexture(SpringMaterialFoliage._normalMapArray, this.NormalMapArray);
		}
		else
		{
			SpringMaterialFoliage.Logger.LogWarn("NormalMapArray texture is null", new object[]
			{
				this
			});
		}
		SpringMaterialFoliage.Logger.LogTrace("SpringMaterialFoliage material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x040035FF RID: 13823
	private static readonly int _mainTexArray = Shader.PropertyToID("_MainTexArray");

	// Token: 0x04003600 RID: 13824
	private static readonly int _normalMapArray = Shader.PropertyToID("_NormalMapArray");

	// Token: 0x04003601 RID: 13825
	private static readonly int _dryColor = Shader.PropertyToID("_DryColor");

	// Token: 0x04003602 RID: 13826
	private static readonly int _healthyColor = Shader.PropertyToID("_HealthyColor");

	// Token: 0x04003603 RID: 13827
	private static readonly int _windWaveTintColor = Shader.PropertyToID("_WindWaveTintColor");

	// Token: 0x04003604 RID: 13828
	public Material Material;

	// Token: 0x04003605 RID: 13829
	public Texture2DArray MainTexArray;

	// Token: 0x04003606 RID: 13830
	public Texture2DArray NormalMapArray;

	// Token: 0x04003607 RID: 13831
	public Color DryColor;

	// Token: 0x04003608 RID: 13832
	public Color HealthyColor;

	// Token: 0x04003609 RID: 13833
	public Color WindWaveTintColor;
}
