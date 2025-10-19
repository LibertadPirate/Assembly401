using System;
using UnityEngine;

// Token: 0x020007BC RID: 1980
[CreateAssetMenu(menuName = "Seasons/AutumnMaterialRavine02")]
[Serializable]
public class AutumnMaterialRavine02 : ScriptableObject, GInterface41, GInterface42
{
	// Token: 0x17000A40 RID: 2624
	// (get) Token: 0x060041EE RID: 16878 RVA: 0x001A3752 File Offset: 0x001A1952
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060041EF RID: 16879 RVA: 0x0037470C File Offset: 0x0037290C
	public void Fix()
	{
		if (this.Material == null)
		{
			AutumnMaterialRavine02.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Base != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine02._base, this.Base);
		}
		else
		{
			AutumnMaterialRavine02.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.Gloss != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine02._gloss, this.Gloss);
		}
		else
		{
			AutumnMaterialRavine02.Logger.LogWarn("Gloss texture is null", new object[]
			{
				this
			});
		}
		if (this.Normal != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine02._normal, this.Normal);
		}
		else
		{
			AutumnMaterialRavine02.Logger.LogWarn("Normal texture is null", new object[]
			{
				this
			});
		}
		if (this.Top != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine02._top, this.Top);
		}
		else
		{
			AutumnMaterialRavine02.Logger.LogWarn("Top texture is null", new object[]
			{
				this
			});
		}
		if (this.TopNormal != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine02._topNormal, this.TopNormal);
		}
		else
		{
			AutumnMaterialRavine02.Logger.LogWarn("TopNormal texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(AutumnMaterialRavine02._topColor, this.TopColor);
	}

	// Token: 0x04003589 RID: 13705
	private static readonly int _base = Shader.PropertyToID("_BaseAlbedoASmoothness");

	// Token: 0x0400358A RID: 13706
	private static readonly int _gloss = Shader.PropertyToID("_SpecMap");

	// Token: 0x0400358B RID: 13707
	private static readonly int _normal = Shader.PropertyToID("_BaseNormalMap");

	// Token: 0x0400358C RID: 13708
	private static readonly int _top = Shader.PropertyToID("_TopAlbedoASmoothness");

	// Token: 0x0400358D RID: 13709
	private static readonly int _topNormal = Shader.PropertyToID("_TopNormalMap");

	// Token: 0x0400358E RID: 13710
	private static readonly int _topColor = Shader.PropertyToID("_TopColor");

	// Token: 0x0400358F RID: 13711
	public Material Material;

	// Token: 0x04003590 RID: 13712
	public Texture Base;

	// Token: 0x04003591 RID: 13713
	public Texture Gloss;

	// Token: 0x04003592 RID: 13714
	public Texture Normal;

	// Token: 0x04003593 RID: 13715
	public Texture Top;

	// Token: 0x04003594 RID: 13716
	public Texture TopNormal;

	// Token: 0x04003595 RID: 13717
	public Color TopColor = Color.white;
}
