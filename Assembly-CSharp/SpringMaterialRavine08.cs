using System;
using UnityEngine;

// Token: 0x020007DD RID: 2013
[CreateAssetMenu(menuName = "Seasons/SpringMaterialRavine08")]
[Serializable]
public class SpringMaterialRavine08 : ScriptableObject, GInterface44, GInterface42
{
	// Token: 0x17000A54 RID: 2644
	// (get) Token: 0x0600429D RID: 17053 RVA: 0x001A4008 File Offset: 0x001A2208
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x0600429E RID: 17054 RVA: 0x003762F8 File Offset: 0x003744F8
	public void Fix()
	{
		if (this.Material == null)
		{
			SpringMaterialRavine08.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Base != null)
		{
			this.Material.SetTexture(SpringMaterialRavine08._base, this.Base);
		}
		else
		{
			SpringMaterialRavine08.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.Gloss != null)
		{
			this.Material.SetTexture(SpringMaterialRavine08._gloss, this.Gloss);
		}
		else
		{
			SpringMaterialRavine08.Logger.LogWarn("Gloss texture is null", new object[]
			{
				this
			});
		}
		if (this.Normal != null)
		{
			this.Material.SetTexture(SpringMaterialRavine08._normal, this.Normal);
		}
		else
		{
			SpringMaterialRavine08.Logger.LogWarn("Normal texture is null", new object[]
			{
				this
			});
		}
		if (this.Top != null)
		{
			this.Material.SetTexture(SpringMaterialRavine08._top, this.Top);
		}
		else
		{
			SpringMaterialRavine08.Logger.LogWarn("Top texture is null", new object[]
			{
				this
			});
		}
		if (this.TopNormal != null)
		{
			this.Material.SetTexture(SpringMaterialRavine08._topNormal, this.TopNormal);
		}
		else
		{
			SpringMaterialRavine08.Logger.LogWarn("TopNormal texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(SpringMaterialRavine08._topColor, this.TopColor);
	}

	// Token: 0x0400361E RID: 13854
	private static readonly int _base = Shader.PropertyToID("_BaseAlbedoASmoothness");

	// Token: 0x0400361F RID: 13855
	private static readonly int _gloss = Shader.PropertyToID("_SpecMap");

	// Token: 0x04003620 RID: 13856
	private static readonly int _normal = Shader.PropertyToID("_BaseNormalMap");

	// Token: 0x04003621 RID: 13857
	private static readonly int _top = Shader.PropertyToID("_TopAlbedoASmoothness");

	// Token: 0x04003622 RID: 13858
	private static readonly int _topNormal = Shader.PropertyToID("_TopNormalMap");

	// Token: 0x04003623 RID: 13859
	private static readonly int _topColor = Shader.PropertyToID("_TopColor");

	// Token: 0x04003624 RID: 13860
	public Material Material;

	// Token: 0x04003625 RID: 13861
	public Texture Base;

	// Token: 0x04003626 RID: 13862
	public Texture Gloss;

	// Token: 0x04003627 RID: 13863
	public Texture Normal;

	// Token: 0x04003628 RID: 13864
	public Texture Top;

	// Token: 0x04003629 RID: 13865
	public Texture TopNormal;

	// Token: 0x0400362A RID: 13866
	public Color TopColor = Color.white;
}
