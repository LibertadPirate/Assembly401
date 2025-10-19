using System;
using UnityEngine;

// Token: 0x020007C2 RID: 1986
[CreateAssetMenu(menuName = "Seasons/AutumnMaterialSwamp")]
public class AutumnMaterialSwamp : ScriptableObject, GInterface41, GInterface42
{
	// Token: 0x17000A44 RID: 2628
	// (get) Token: 0x06004202 RID: 16898 RVA: 0x001A37F6 File Offset: 0x001A19F6
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x06004203 RID: 16899 RVA: 0x00374D8C File Offset: 0x00372F8C
	public void Fix()
	{
		if (this.Material == null)
		{
			AutumnMaterialSwamp.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Main0 != null)
		{
			this.Material.SetTexture(AutumnMaterialSwamp._mainTex0, this.Main0);
		}
		else
		{
			AutumnMaterialSwamp.Logger.LogWarn("Main0 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap0 != null)
		{
			this.Material.SetTexture(AutumnMaterialSwamp._bumpMap0, this.BumpMap0);
		}
		else
		{
			AutumnMaterialSwamp.Logger.LogWarn("BumpMap0 is null", new object[]
			{
				this
			});
		}
		if (this.Main1 != null)
		{
			this.Material.SetTexture(AutumnMaterialSwamp._mainTex1, this.Main1);
		}
		else
		{
			AutumnMaterialSwamp.Logger.LogWarn("Main1 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap1 != null)
		{
			this.Material.SetTexture(AutumnMaterialSwamp._bumpMap1, this.BumpMap1);
		}
		else
		{
			AutumnMaterialSwamp.Logger.LogWarn("BumpMap1 is null", new object[]
			{
				this
			});
		}
		if (this.Main2 != null)
		{
			this.Material.SetTexture(AutumnMaterialSwamp._mainTex2, this.Main2);
		}
		else
		{
			AutumnMaterialSwamp.Logger.LogWarn("Main2 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap2 != null)
		{
			this.Material.SetTexture(AutumnMaterialSwamp._bumpMap2, this.BumpMap2);
		}
		else
		{
			AutumnMaterialSwamp.Logger.LogWarn("BumpMap2 is null", new object[]
			{
				this
			});
		}
		AutumnMaterialSwamp.Logger.LogTrace("AutumnMaterialSwamp material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x040035BB RID: 13755
	private static readonly int _color0 = Shader.PropertyToID("_Color0");

	// Token: 0x040035BC RID: 13756
	private static readonly int _mainTex0 = Shader.PropertyToID("_MainTex0");

	// Token: 0x040035BD RID: 13757
	private static readonly int _bumpMap0 = Shader.PropertyToID("_BumpMap0");

	// Token: 0x040035BE RID: 13758
	private static readonly int _color1 = Shader.PropertyToID("_Color1");

	// Token: 0x040035BF RID: 13759
	private static readonly int _mainTex1 = Shader.PropertyToID("_MainTex1");

	// Token: 0x040035C0 RID: 13760
	private static readonly int _bumpMap1 = Shader.PropertyToID("_BumpMap1");

	// Token: 0x040035C1 RID: 13761
	private static readonly int _color2 = Shader.PropertyToID("_Color2");

	// Token: 0x040035C2 RID: 13762
	private static readonly int _mainTex2 = Shader.PropertyToID("_MainTex2");

	// Token: 0x040035C3 RID: 13763
	private static readonly int _bumpMap2 = Shader.PropertyToID("_BumpMap2");

	// Token: 0x040035C4 RID: 13764
	public Material Material;

	// Token: 0x040035C5 RID: 13765
	public Color Color0;

	// Token: 0x040035C6 RID: 13766
	public Texture Main0;

	// Token: 0x040035C7 RID: 13767
	public Texture BumpMap0;

	// Token: 0x040035C8 RID: 13768
	public Color Color1;

	// Token: 0x040035C9 RID: 13769
	public Texture Main1;

	// Token: 0x040035CA RID: 13770
	public Texture BumpMap1;

	// Token: 0x040035CB RID: 13771
	public Color Color2;

	// Token: 0x040035CC RID: 13772
	public Texture Main2;

	// Token: 0x040035CD RID: 13773
	public Texture BumpMap2;
}
