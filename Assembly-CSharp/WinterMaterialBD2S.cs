using System;
using UnityEngine;

// Token: 0x020007E4 RID: 2020
[CreateAssetMenu(menuName = "Seasons/WinterMaterialBD2S")]
[Serializable]
public class WinterMaterialBD2S : ScriptableObject, GInterface46, GInterface42
{
	// Token: 0x17000A58 RID: 2648
	// (get) Token: 0x060042B3 RID: 17075 RVA: 0x001A40AB File Offset: 0x001A22AB
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060042B4 RID: 17076 RVA: 0x003769CC File Offset: 0x00374BCC
	public void Fix()
	{
		if (this.Material == null)
		{
			WinterMaterialBD2S.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.MainTex != null)
		{
			this.Material.SetTexture(WinterMaterialBD2S._mainTex, this.MainTex);
		}
		else
		{
			WinterMaterialBD2S.Logger.LogWarn("MainTex texture is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap != null)
		{
			this.Material.SetTexture(WinterMaterialBD2S._bumpMap, this.BumpMap);
		}
		else
		{
			WinterMaterialBD2S.Logger.LogWarn("BumpMap texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(WinterMaterialBD2S._color, this.Color);
		WinterMaterialBD2S.Logger.LogTrace("WinterMaterialLeaves material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x04003654 RID: 13908
	private static readonly int _mainTex = Shader.PropertyToID("_MainTex");

	// Token: 0x04003655 RID: 13909
	private static readonly int _bumpMap = Shader.PropertyToID("_BumpMap");

	// Token: 0x04003656 RID: 13910
	private static readonly int _color = Shader.PropertyToID("_Color");

	// Token: 0x04003657 RID: 13911
	public Material Material;

	// Token: 0x04003658 RID: 13912
	public Texture MainTex;

	// Token: 0x04003659 RID: 13913
	public Texture BumpMap;

	// Token: 0x0400365A RID: 13914
	public Color Color;
}
