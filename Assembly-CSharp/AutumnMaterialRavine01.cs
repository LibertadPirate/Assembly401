using System;
using UnityEngine;

// Token: 0x020007BB RID: 1979
[CreateAssetMenu(menuName = "Seasons/AutumnMaterialRavine01")]
[Serializable]
public class AutumnMaterialRavine01 : ScriptableObject, GInterface41, GInterface42
{
	// Token: 0x17000A3F RID: 2623
	// (get) Token: 0x060041EA RID: 16874 RVA: 0x001A3714 File Offset: 0x001A1914
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060041EB RID: 16875 RVA: 0x00374618 File Offset: 0x00372818
	public void Fix()
	{
		if (this.Material == null)
		{
			AutumnMaterialRavine01.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Base != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine01._base, this.Base);
		}
		else
		{
			AutumnMaterialRavine01.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.Gloss != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine01._gloss, this.Gloss);
		}
		else
		{
			AutumnMaterialRavine01.Logger.LogWarn("Gloss texture is null", new object[]
			{
				this
			});
		}
		if (this.Normal != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine01._normal, this.Normal);
			return;
		}
		AutumnMaterialRavine01.Logger.LogWarn("Normal texture is null", new object[]
		{
			this
		});
	}

	// Token: 0x04003582 RID: 13698
	private static readonly int _base = Shader.PropertyToID("_MainTex");

	// Token: 0x04003583 RID: 13699
	private static readonly int _gloss = Shader.PropertyToID("_SpecMap");

	// Token: 0x04003584 RID: 13700
	private static readonly int _normal = Shader.PropertyToID("_BumpMap");

	// Token: 0x04003585 RID: 13701
	public Material Material;

	// Token: 0x04003586 RID: 13702
	public Texture Base;

	// Token: 0x04003587 RID: 13703
	public Texture Gloss;

	// Token: 0x04003588 RID: 13704
	public Texture Normal;
}
