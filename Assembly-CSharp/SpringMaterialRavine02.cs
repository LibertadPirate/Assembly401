using System;
using UnityEngine;

// Token: 0x020007DC RID: 2012
[CreateAssetMenu(menuName = "Seasons/SpringMaterialRavine02")]
[Serializable]
public class SpringMaterialRavine02 : ScriptableObject, GInterface44, GInterface42
{
	// Token: 0x17000A53 RID: 2643
	// (get) Token: 0x06004299 RID: 17049 RVA: 0x001A3FEE File Offset: 0x001A21EE
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x0600429A RID: 17050 RVA: 0x00376108 File Offset: 0x00374308
	public void Fix()
	{
		if (this.Material == null)
		{
			SpringMaterialRavine02.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Base != null)
		{
			this.Material.SetTexture(SpringMaterialRavine02._base, this.Base);
		}
		else
		{
			SpringMaterialRavine02.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.Gloss != null)
		{
			this.Material.SetTexture(SpringMaterialRavine02._gloss, this.Gloss);
		}
		else
		{
			SpringMaterialRavine02.Logger.LogWarn("Gloss texture is null", new object[]
			{
				this
			});
		}
		if (this.Normal != null)
		{
			this.Material.SetTexture(SpringMaterialRavine02._normal, this.Normal);
		}
		else
		{
			SpringMaterialRavine02.Logger.LogWarn("Normal texture is null", new object[]
			{
				this
			});
		}
		if (this.Top != null)
		{
			this.Material.SetTexture(SpringMaterialRavine02._top, this.Top);
		}
		else
		{
			SpringMaterialRavine02.Logger.LogWarn("Top texture is null", new object[]
			{
				this
			});
		}
		if (this.TopNormal != null)
		{
			this.Material.SetTexture(SpringMaterialRavine02._topNormal, this.TopNormal);
		}
		else
		{
			SpringMaterialRavine02.Logger.LogWarn("TopNormal texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(SpringMaterialRavine02._topColor, this.TopColor);
	}

	// Token: 0x04003611 RID: 13841
	private static readonly int _base = Shader.PropertyToID("_BaseAlbedoASmoothness");

	// Token: 0x04003612 RID: 13842
	private static readonly int _gloss = Shader.PropertyToID("_SpecMap");

	// Token: 0x04003613 RID: 13843
	private static readonly int _normal = Shader.PropertyToID("_BaseNormalMap");

	// Token: 0x04003614 RID: 13844
	private static readonly int _top = Shader.PropertyToID("_TopAlbedoASmoothness");

	// Token: 0x04003615 RID: 13845
	private static readonly int _topNormal = Shader.PropertyToID("_TopNormalMap");

	// Token: 0x04003616 RID: 13846
	private static readonly int _topColor = Shader.PropertyToID("_TopColor");

	// Token: 0x04003617 RID: 13847
	public Material Material;

	// Token: 0x04003618 RID: 13848
	public Texture Base;

	// Token: 0x04003619 RID: 13849
	public Texture Gloss;

	// Token: 0x0400361A RID: 13850
	public Texture Normal;

	// Token: 0x0400361B RID: 13851
	public Texture Top;

	// Token: 0x0400361C RID: 13852
	public Texture TopNormal;

	// Token: 0x0400361D RID: 13853
	public Color TopColor = Color.white;
}
