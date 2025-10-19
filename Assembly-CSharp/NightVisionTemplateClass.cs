using System;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020019DC RID: 6620
public class NightVisionTemplateClass : SpecialScopeTemplateClass, GInterface401
{
	// Token: 0x170021E1 RID: 8673
	// (get) Token: 0x0600CB22 RID: 52002 RVA: 0x001FE1AC File Offset: 0x001FC3AC
	public float Intensity
	{
		get
		{
			return this.Intensity;
		}
	}

	// Token: 0x170021E2 RID: 8674
	// (get) Token: 0x0600CB23 RID: 52003 RVA: 0x001FE1B4 File Offset: 0x001FC3B4
	public NightVisionComponent.EMask Mask
	{
		get
		{
			return this.Mask;
		}
	}

	// Token: 0x170021E3 RID: 8675
	// (get) Token: 0x0600CB24 RID: 52004 RVA: 0x001FE1BC File Offset: 0x001FC3BC
	public float MaskSize
	{
		get
		{
			return this.MaskSize;
		}
	}

	// Token: 0x170021E4 RID: 8676
	// (get) Token: 0x0600CB25 RID: 52005 RVA: 0x001FE1C4 File Offset: 0x001FC3C4
	public float NoiseIntensity
	{
		get
		{
			return this.NoiseIntensity;
		}
	}

	// Token: 0x170021E5 RID: 8677
	// (get) Token: 0x0600CB26 RID: 52006 RVA: 0x001FE1CC File Offset: 0x001FC3CC
	public float NoiseScale
	{
		get
		{
			return this.NoiseScale;
		}
	}

	// Token: 0x170021E6 RID: 8678
	// (get) Token: 0x0600CB27 RID: 52007 RVA: 0x001FE1D4 File Offset: 0x001FC3D4
	public Color32 Color
	{
		get
		{
			return this.Color;
		}
	}

	// Token: 0x170021E7 RID: 8679
	// (get) Token: 0x0600CB28 RID: 52008 RVA: 0x001FE1DC File Offset: 0x001FC3DC
	public float DiffuseIntensity
	{
		get
		{
			return this.DiffuseIntensity;
		}
	}

	// Token: 0x04009EAC RID: 40620
	public float Intensity;

	// Token: 0x04009EAD RID: 40621
	public NightVisionComponent.EMask Mask;

	// Token: 0x04009EAE RID: 40622
	public float MaskSize;

	// Token: 0x04009EAF RID: 40623
	public float NoiseIntensity;

	// Token: 0x04009EB0 RID: 40624
	public float NoiseScale;

	// Token: 0x04009EB1 RID: 40625
	public Color32 Color;

	// Token: 0x04009EB2 RID: 40626
	public float DiffuseIntensity;
}
