using System;
using UnityEngine;

// Token: 0x020007E2 RID: 2018
[CreateAssetMenu(menuName = "Seasons/SpringMaterialSwamp")]
public class SpringMaterialSwamp : ScriptableObject, GInterface44, GInterface42
{
	// Token: 0x17000A57 RID: 2647
	// (get) Token: 0x060042AD RID: 17069 RVA: 0x001A4092 File Offset: 0x001A2292
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060042AE RID: 17070 RVA: 0x00376770 File Offset: 0x00374970
	public void Fix()
	{
		if (this.Material == null)
		{
			SpringMaterialSwamp.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.Main0 != null)
		{
			this.Material.SetTexture(SpringMaterialSwamp._mainTex0, this.Main0);
		}
		else
		{
			SpringMaterialSwamp.Logger.LogWarn("Main0 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap0 != null)
		{
			this.Material.SetTexture(SpringMaterialSwamp._bumpMap0, this.BumpMap0);
		}
		else
		{
			SpringMaterialSwamp.Logger.LogWarn("BumpMap0 is null", new object[]
			{
				this
			});
		}
		if (this.Main1 != null)
		{
			this.Material.SetTexture(SpringMaterialSwamp._mainTex1, this.Main1);
		}
		else
		{
			SpringMaterialSwamp.Logger.LogWarn("Main1 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap1 != null)
		{
			this.Material.SetTexture(SpringMaterialSwamp._bumpMap1, this.BumpMap1);
		}
		else
		{
			SpringMaterialSwamp.Logger.LogWarn("BumpMap1 is null", new object[]
			{
				this
			});
		}
		if (this.Main2 != null)
		{
			this.Material.SetTexture(SpringMaterialSwamp._mainTex2, this.Main2);
		}
		else
		{
			SpringMaterialSwamp.Logger.LogWarn("Main2 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap2 != null)
		{
			this.Material.SetTexture(SpringMaterialSwamp._bumpMap2, this.BumpMap2);
		}
		else
		{
			SpringMaterialSwamp.Logger.LogWarn("BumpMap2 is null", new object[]
			{
				this
			});
		}
		SpringMaterialSwamp.Logger.LogTrace("SpringMaterialSwamp material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x04003641 RID: 13889
	private static readonly int _color0 = Shader.PropertyToID("_Color0");

	// Token: 0x04003642 RID: 13890
	private static readonly int _mainTex0 = Shader.PropertyToID("_MainTex0");

	// Token: 0x04003643 RID: 13891
	private static readonly int _bumpMap0 = Shader.PropertyToID("_BumpMap0");

	// Token: 0x04003644 RID: 13892
	private static readonly int _color1 = Shader.PropertyToID("_Color1");

	// Token: 0x04003645 RID: 13893
	private static readonly int _mainTex1 = Shader.PropertyToID("_MainTex1");

	// Token: 0x04003646 RID: 13894
	private static readonly int _bumpMap1 = Shader.PropertyToID("_BumpMap1");

	// Token: 0x04003647 RID: 13895
	private static readonly int _color2 = Shader.PropertyToID("_Color2");

	// Token: 0x04003648 RID: 13896
	private static readonly int _mainTex2 = Shader.PropertyToID("_MainTex2");

	// Token: 0x04003649 RID: 13897
	private static readonly int _bumpMap2 = Shader.PropertyToID("_BumpMap2");

	// Token: 0x0400364A RID: 13898
	public Material Material;

	// Token: 0x0400364B RID: 13899
	public Color Color0;

	// Token: 0x0400364C RID: 13900
	public Texture Main0;

	// Token: 0x0400364D RID: 13901
	public Texture BumpMap0;

	// Token: 0x0400364E RID: 13902
	public Color Color1;

	// Token: 0x0400364F RID: 13903
	public Texture Main1;

	// Token: 0x04003650 RID: 13904
	public Texture BumpMap1;

	// Token: 0x04003651 RID: 13905
	public Color Color2;

	// Token: 0x04003652 RID: 13906
	public Texture Main2;

	// Token: 0x04003653 RID: 13907
	public Texture BumpMap2;
}
