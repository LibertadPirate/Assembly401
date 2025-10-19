using System;
using UnityEngine;

// Token: 0x020007EB RID: 2027
[CreateAssetMenu(menuName = "Seasons/WinterMaterialSwamp")]
public class WinterMaterialSwamp : ScriptableObject, GInterface46, GInterface42
{
	// Token: 0x17000A5C RID: 2652
	// (get) Token: 0x060042C8 RID: 17096 RVA: 0x001A4170 File Offset: 0x001A2370
	public static LoggerClass Logger
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060042C9 RID: 17097 RVA: 0x00376EA0 File Offset: 0x003750A0
	public void Fix()
	{
		if (this.Material == null)
		{
			WinterMaterialSwamp.Logger.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		this.Material.SetColor(WinterMaterialSwamp._color0, this.Color0);
		if (this.Main0 != null)
		{
			this.Material.SetTexture(WinterMaterialSwamp._mainTex0, this.Main0);
		}
		else
		{
			WinterMaterialSwamp.Logger.LogWarn("Main0 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap0 != null)
		{
			this.Material.SetTexture(WinterMaterialSwamp._bumpMap0, this.BumpMap0);
		}
		else
		{
			WinterMaterialSwamp.Logger.LogWarn("BumpMap0 is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(WinterMaterialSwamp._color1, this.Color1);
		if (this.Main1 != null)
		{
			this.Material.SetTexture(WinterMaterialSwamp._mainTex1, this.Main1);
		}
		else
		{
			WinterMaterialSwamp.Logger.LogWarn("Main1 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap1 != null)
		{
			this.Material.SetTexture(WinterMaterialSwamp._bumpMap1, this.BumpMap1);
		}
		else
		{
			WinterMaterialSwamp.Logger.LogWarn("BumpMap1 is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(WinterMaterialSwamp._color2, this.Color2);
		if (this.Main2 != null)
		{
			this.Material.SetTexture(WinterMaterialSwamp._mainTex2, this.Main2);
		}
		else
		{
			WinterMaterialSwamp.Logger.LogWarn("Main2 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap2 != null)
		{
			this.Material.SetTexture(WinterMaterialSwamp._bumpMap2, this.BumpMap2);
		}
		else
		{
			WinterMaterialSwamp.Logger.LogWarn("BumpMap2 is null", new object[]
			{
				this
			});
		}
		WinterMaterialSwamp.Logger.LogTrace("Swamp material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x0400367A RID: 13946
	private static readonly int _color0 = Shader.PropertyToID("_Color0");

	// Token: 0x0400367B RID: 13947
	private static readonly int _mainTex0 = Shader.PropertyToID("_MainTex0");

	// Token: 0x0400367C RID: 13948
	private static readonly int _bumpMap0 = Shader.PropertyToID("_BumpMap0");

	// Token: 0x0400367D RID: 13949
	private static readonly int _color1 = Shader.PropertyToID("_Color1");

	// Token: 0x0400367E RID: 13950
	private static readonly int _mainTex1 = Shader.PropertyToID("_MainTex1");

	// Token: 0x0400367F RID: 13951
	private static readonly int _bumpMap1 = Shader.PropertyToID("_BumpMap1");

	// Token: 0x04003680 RID: 13952
	private static readonly int _color2 = Shader.PropertyToID("_Color2");

	// Token: 0x04003681 RID: 13953
	private static readonly int _mainTex2 = Shader.PropertyToID("_MainTex2");

	// Token: 0x04003682 RID: 13954
	private static readonly int _bumpMap2 = Shader.PropertyToID("_BumpMap2");

	// Token: 0x04003683 RID: 13955
	public Material Material;

	// Token: 0x04003684 RID: 13956
	public Color Color0;

	// Token: 0x04003685 RID: 13957
	public Texture Main0;

	// Token: 0x04003686 RID: 13958
	public Texture BumpMap0;

	// Token: 0x04003687 RID: 13959
	public Color Color1;

	// Token: 0x04003688 RID: 13960
	public Texture Main1;

	// Token: 0x04003689 RID: 13961
	public Texture BumpMap1;

	// Token: 0x0400368A RID: 13962
	public Color Color2;

	// Token: 0x0400368B RID: 13963
	public Texture Main2;

	// Token: 0x0400368C RID: 13964
	public Texture BumpMap2;
}
