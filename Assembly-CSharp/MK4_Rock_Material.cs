using System;
using UnityEngine;

// Token: 0x020007B7 RID: 1975
[CreateAssetMenu(menuName = "Seasons/MK4_Rock_Material")]
[Serializable]
public class MK4_Rock_Material : ScriptableObject, GInterface41, GInterface42, GInterface44, GInterface46
{
	// Token: 0x17000A3C RID: 2620
	// (get) Token: 0x060041DD RID: 16861 RVA: 0x001A369F File Offset: 0x001A189F
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060041DE RID: 16862 RVA: 0x00374398 File Offset: 0x00372598
	public void Fix()
	{
		if (this.Material == null)
		{
			MK4_Rock_Material.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Texture != null)
		{
			this.Material.SetTexture(MK4_Rock_Material._MaskRGBA, this.Texture);
		}
		else
		{
			MK4_Rock_Material.Logger.LogWarn("Texture texture is null", new object[]
			{
				this
			});
		}
		MK4_Rock_Material.Logger.LogTrace("MK4_Rock_Material material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x0400356D RID: 13677
	private static readonly int _MaskRGBA = Shader.PropertyToID("_MaskRGBA");

	// Token: 0x0400356E RID: 13678
	public Material Material;

	// Token: 0x0400356F RID: 13679
	public Texture Texture;
}
