using System;
using UnityEngine;

// Token: 0x020007BD RID: 1981
[CreateAssetMenu(menuName = "Seasons/AutumnMaterialRavine08")]
[Serializable]
public class AutumnMaterialRavine08 : ScriptableObject, GInterface41, GInterface42
{
	// Token: 0x17000A41 RID: 2625
	// (get) Token: 0x060041F2 RID: 16882 RVA: 0x001A376C File Offset: 0x001A196C
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060041F3 RID: 16883 RVA: 0x003748FC File Offset: 0x00372AFC
	public void Fix()
	{
		if (this.Material == null)
		{
			AutumnMaterialRavine08.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Base != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine08._base, this.Base);
		}
		else
		{
			AutumnMaterialRavine08.Logger.LogWarn("Base texture is null", new object[]
			{
				this
			});
		}
		if (this.Gloss != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine08._gloss, this.Gloss);
		}
		else
		{
			AutumnMaterialRavine08.Logger.LogWarn("Gloss texture is null", new object[]
			{
				this
			});
		}
		if (this.Normal != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine08._normal, this.Normal);
		}
		else
		{
			AutumnMaterialRavine08.Logger.LogWarn("Normal texture is null", new object[]
			{
				this
			});
		}
		if (this.Top != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine08._top, this.Top);
		}
		else
		{
			AutumnMaterialRavine08.Logger.LogWarn("Top texture is null", new object[]
			{
				this
			});
		}
		if (this.TopNormal != null)
		{
			this.Material.SetTexture(AutumnMaterialRavine08._topNormal, this.TopNormal);
		}
		else
		{
			AutumnMaterialRavine08.Logger.LogWarn("TopNormal texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(AutumnMaterialRavine08._topColor, this.TopColor);
	}

	// Token: 0x04003596 RID: 13718
	private static readonly int _base = Shader.PropertyToID("_BaseAlbedoASmoothness");

	// Token: 0x04003597 RID: 13719
	private static readonly int _gloss = Shader.PropertyToID("_SpecMap");

	// Token: 0x04003598 RID: 13720
	private static readonly int _normal = Shader.PropertyToID("_BaseNormalMap");

	// Token: 0x04003599 RID: 13721
	private static readonly int _top = Shader.PropertyToID("_TopAlbedoASmoothness");

	// Token: 0x0400359A RID: 13722
	private static readonly int _topNormal = Shader.PropertyToID("_TopNormalMap");

	// Token: 0x0400359B RID: 13723
	private static readonly int _topColor = Shader.PropertyToID("_TopColor");

	// Token: 0x0400359C RID: 13724
	public Material Material;

	// Token: 0x0400359D RID: 13725
	public Texture Base;

	// Token: 0x0400359E RID: 13726
	public Texture Gloss;

	// Token: 0x0400359F RID: 13727
	public Texture Normal;

	// Token: 0x040035A0 RID: 13728
	public Texture Top;

	// Token: 0x040035A1 RID: 13729
	public Texture TopNormal;

	// Token: 0x040035A2 RID: 13730
	public Color TopColor = Color.white;
}
