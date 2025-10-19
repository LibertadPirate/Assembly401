using System;
using UnityEngine;

// Token: 0x020007B4 RID: 1972
public class AbstractMaterialBumpedSpecularSMap : ScriptableObject
{
	// Token: 0x17000A39 RID: 2617
	// (get) Token: 0x060041D1 RID: 16849 RVA: 0x001A35EC File Offset: 0x001A17EC
	public static LoggerClass LoggerClass
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x060041D2 RID: 16850 RVA: 0x00373F70 File Offset: 0x00372170
	public void Fix()
	{
		if (this.Material == null)
		{
			AbstractMaterialBumpedSpecularSMap.LoggerClass.LogError("Material is null", new object[]
			{
				this
			});
			return;
		}
		if (this.MainTex != null)
		{
			this.Material.SetTexture(AbstractMaterialBumpedSpecularSMap.int_0, this.MainTex);
		}
		else
		{
			AbstractMaterialBumpedSpecularSMap.LoggerClass.LogWarn("MainTex texture is null", new object[]
			{
				this
			});
		}
		if (this.BumpMap != null)
		{
			this.Material.SetTexture(AbstractMaterialBumpedSpecularSMap.int_1, this.BumpMap);
		}
		else
		{
			AbstractMaterialBumpedSpecularSMap.LoggerClass.LogWarn("BumpMap texture is null", new object[]
			{
				this
			});
		}
		this.Material.SetColor(AbstractMaterialBumpedSpecularSMap.int_2, this.Color);
		this.Material.SetColor(AbstractMaterialBumpedSpecularSMap.int_3, this.BaseTintColor);
		AbstractMaterialBumpedSpecularSMap.LoggerClass.LogTrace("name material fixed", new object[]
		{
			this
		});
	}

	// Token: 0x0400354E RID: 13646
	private static readonly int int_0 = Shader.PropertyToID("_MainTex");

	// Token: 0x0400354F RID: 13647
	private static readonly int int_1 = Shader.PropertyToID("_BumpMap");

	// Token: 0x04003550 RID: 13648
	private static readonly int int_2 = Shader.PropertyToID("_Color");

	// Token: 0x04003551 RID: 13649
	private static readonly int int_3 = Shader.PropertyToID("_BaseTintColor");

	// Token: 0x04003552 RID: 13650
	public Material Material;

	// Token: 0x04003553 RID: 13651
	public Texture MainTex;

	// Token: 0x04003554 RID: 13652
	public Texture BumpMap;

	// Token: 0x04003555 RID: 13653
	public Color Color = Color.white;

	// Token: 0x04003556 RID: 13654
	public Color BaseTintColor = Color.white;
}
