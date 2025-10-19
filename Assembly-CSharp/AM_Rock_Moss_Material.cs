using System;
using UnityEngine;

// Token: 0x020007B6 RID: 1974
[CreateAssetMenu(menuName = "Seasons/AM_Rock_Moss_Material")]
[Serializable]
public class AM_Rock_Moss_Material : ScriptableObject, GInterface41, GInterface42, GInterface44, GInterface46
{
	// Token: 0x17000A3B RID: 2619
	// (get) Token: 0x060041D9 RID: 16857 RVA: 0x001A367F File Offset: 0x001A187F
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060041DA RID: 16858 RVA: 0x00374308 File Offset: 0x00372508
	public void Fix()
	{
		if (this.Material == null)
		{
			AM_Rock_Moss_Material.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Texture != null)
		{
			this.Material.SetTexture(AM_Rock_Moss_Material._TopAlbedoASmoothness, this.Texture);
		}
		else
		{
			AM_Rock_Moss_Material.Logger.LogWarn("Texture texture is null", new object[]
			{
				this
			});
		}
		AM_Rock_Moss_Material.Logger.LogTrace("AM_Rock_Moss_Material material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x0400356A RID: 13674
	private static readonly int _TopAlbedoASmoothness = Shader.PropertyToID("_TopAlbedoASmoothness");

	// Token: 0x0400356B RID: 13675
	public Material Material;

	// Token: 0x0400356C RID: 13676
	public Texture Texture;
}
