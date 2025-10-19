using System;
using UnityEngine;

// Token: 0x020007B5 RID: 1973
public class AbstractMaterialSpeedVertPaintShaderSolid : ScriptableObject
{
	// Token: 0x17000A3A RID: 2618
	// (get) Token: 0x060041D5 RID: 16853 RVA: 0x001A364F File Offset: 0x001A184F
	public static LoggerClass LoggerClass
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060041D6 RID: 16854 RVA: 0x00374068 File Offset: 0x00372268
	public void Fix()
	{
		if (this.Material == null)
		{
			AbstractMaterialSpeedVertPaintShaderSolid.LoggerClass.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.MainTex0 != null)
		{
			this.Material.SetTexture(AbstractMaterialSpeedVertPaintShaderSolid.int_0, this.MainTex0);
		}
		else
		{
			AbstractMaterialSpeedVertPaintShaderSolid.LoggerClass.LogTrace("MainTex0 is null", new object[]
			{
				this
			});
		}
		if (this.MainTex1 != null)
		{
			this.Material.SetTexture(AbstractMaterialSpeedVertPaintShaderSolid.int_1, this.MainTex1);
		}
		else
		{
			AbstractMaterialSpeedVertPaintShaderSolid.LoggerClass.LogTrace("MainTex1 is null", new object[]
			{
				this
			});
		}
		if (this.MainTex2 != null)
		{
			this.Material.SetTexture(AbstractMaterialSpeedVertPaintShaderSolid.int_2, this.MainTex2);
		}
		else
		{
			AbstractMaterialSpeedVertPaintShaderSolid.LoggerClass.LogTrace("MainTex2 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap0 != null)
		{
			this.Material.SetTexture(AbstractMaterialSpeedVertPaintShaderSolid.int_3, this.BumpMap0);
		}
		else
		{
			AbstractMaterialSpeedVertPaintShaderSolid.LoggerClass.LogTrace("BumpMap0 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap1 != null)
		{
			this.Material.SetTexture(AbstractMaterialSpeedVertPaintShaderSolid.int_4, this.BumpMap1);
		}
		else
		{
			AbstractMaterialSpeedVertPaintShaderSolid.LoggerClass.LogTrace("BumpMap1 is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap2 != null)
		{
			this.Material.SetTexture(AbstractMaterialSpeedVertPaintShaderSolid.int_5, this.BumpMap2);
		}
		else
		{
			AbstractMaterialSpeedVertPaintShaderSolid.LoggerClass.LogTrace("BumpMap2 is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(AbstractMaterialSpeedVertPaintShaderSolid.int_6, this.Color0);
		this.Material.SetColor(AbstractMaterialSpeedVertPaintShaderSolid.int_7, this.Color1);
		this.Material.SetColor(AbstractMaterialSpeedVertPaintShaderSolid.int_8, this.Color2);
		AbstractMaterialSpeedVertPaintShaderSolid.LoggerClass.LogTrace("name material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x04003557 RID: 13655
	private static readonly int int_0 = Shader.PropertyToID("_MainTex0");

	// Token: 0x04003558 RID: 13656
	private static readonly int int_1 = Shader.PropertyToID("_MainTex1");

	// Token: 0x04003559 RID: 13657
	private static readonly int int_2 = Shader.PropertyToID("_MainTex2");

	// Token: 0x0400355A RID: 13658
	private static readonly int int_3 = Shader.PropertyToID("_BumpMap0");

	// Token: 0x0400355B RID: 13659
	private static readonly int int_4 = Shader.PropertyToID("_BumpMap1");

	// Token: 0x0400355C RID: 13660
	private static readonly int int_5 = Shader.PropertyToID("_BumpMap2");

	// Token: 0x0400355D RID: 13661
	private static readonly int int_6 = Shader.PropertyToID("_Color0");

	// Token: 0x0400355E RID: 13662
	private static readonly int int_7 = Shader.PropertyToID("_Color1");

	// Token: 0x0400355F RID: 13663
	private static readonly int int_8 = Shader.PropertyToID("_Color2");

	// Token: 0x04003560 RID: 13664
	public Material Material;

	// Token: 0x04003561 RID: 13665
	public Color Color0 = Color.white;

	// Token: 0x04003562 RID: 13666
	public Texture MainTex0;

	// Token: 0x04003563 RID: 13667
	public Texture BumpMap0;

	// Token: 0x04003564 RID: 13668
	public Color Color1 = Color.white;

	// Token: 0x04003565 RID: 13669
	public Texture MainTex1;

	// Token: 0x04003566 RID: 13670
	public Texture BumpMap1;

	// Token: 0x04003567 RID: 13671
	public Color Color2 = Color.white;

	// Token: 0x04003568 RID: 13672
	public Texture MainTex2;

	// Token: 0x04003569 RID: 13673
	public Texture BumpMap2;
}
