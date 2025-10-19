using System;
using UnityEngine;

// Token: 0x020007B8 RID: 1976
[CreateAssetMenu(menuName = "Seasons/AutumnMaterialBD2S")]
[Serializable]
public class AutumnMaterialBD2S : ScriptableObject, GInterface41, GInterface42
{
	// Token: 0x17000A3D RID: 2621
	// (get) Token: 0x060041E1 RID: 16865 RVA: 0x001A36BF File Offset: 0x001A18BF
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060041E2 RID: 16866 RVA: 0x00374428 File Offset: 0x00372628
	public void Fix()
	{
		if (this.Material == null)
		{
			AutumnMaterialBD2S.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.MainTex != null)
		{
			this.Material.SetTexture(AutumnMaterialBD2S._mainTex, this.MainTex);
		}
		else
		{
			AutumnMaterialBD2S.Logger.LogWarn("MainTex texture is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap != null)
		{
			this.Material.SetTexture(AutumnMaterialBD2S._bumpMap, this.BumpMap);
		}
		else
		{
			AutumnMaterialBD2S.Logger.LogWarn("BumpMap texture is null", new object[]
			{
				this
			});
		}
		AutumnMaterialBD2S.Logger.LogTrace("AutumnMaterialBD2S material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x04003570 RID: 13680
	private static readonly int _mainTex = Shader.PropertyToID("_MainTex");

	// Token: 0x04003571 RID: 13681
	private static readonly int _bumpMap = Shader.PropertyToID("_BumpMap");

	// Token: 0x04003572 RID: 13682
	private static readonly int _color = Shader.PropertyToID("_Color");

	// Token: 0x04003573 RID: 13683
	public Material Material;

	// Token: 0x04003574 RID: 13684
	public Texture MainTex;

	// Token: 0x04003575 RID: 13685
	public Texture BumpMap;

	// Token: 0x04003576 RID: 13686
	public Color Color;
}
