using System;
using UnityEngine;

// Token: 0x020007DB RID: 2011
[CreateAssetMenu(menuName = "Seasons/SpringMaterialRavine01")]
[Serializable]
public class SpringMaterialRavine01 : ScriptableObject, GInterface44, GInterface42
{
	// Token: 0x17000A52 RID: 2642
	// (get) Token: 0x06004295 RID: 17045 RVA: 0x001A3FB0 File Offset: 0x001A21B0
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x06004296 RID: 17046 RVA: 0x00376014 File Offset: 0x00374214
	public void Fix()
	{
		if (this.Material == null)
		{
			SpringMaterialRavine01.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Base != null)
		{
			this.Material.SetTexture(SpringMaterialRavine01._base, this.Base);
		}
		else
		{
			SpringMaterialRavine01.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.Gloss != null)
		{
			this.Material.SetTexture(SpringMaterialRavine01._gloss, this.Gloss);
		}
		else
		{
			SpringMaterialRavine01.Logger.LogWarn("Gloss texture is null", new object[]
			{
				this
			});
		}
		if (this.Normal != null)
		{
			this.Material.SetTexture(SpringMaterialRavine01._normal, this.Normal);
			return;
		}
		SpringMaterialRavine01.Logger.LogWarn("Normal texture is null", new object[]
		{
			this
		});
	}

	// Token: 0x0400360A RID: 13834
	private static readonly int _base = Shader.PropertyToID("_MainTex");

	// Token: 0x0400360B RID: 13835
	private static readonly int _gloss = Shader.PropertyToID("_SpecMap");

	// Token: 0x0400360C RID: 13836
	private static readonly int _normal = Shader.PropertyToID("_BumpMap");

	// Token: 0x0400360D RID: 13837
	public Material Material;

	// Token: 0x0400360E RID: 13838
	public Texture Base;

	// Token: 0x0400360F RID: 13839
	public Texture Gloss;

	// Token: 0x04003610 RID: 13840
	public Texture Normal;
}
