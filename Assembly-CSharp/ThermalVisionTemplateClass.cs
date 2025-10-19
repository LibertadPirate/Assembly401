using System;
using EFT.InventoryLogic;

// Token: 0x02001A28 RID: 6696
public class ThermalVisionTemplateClass : SpecialScopeTemplateClass, GInterface406
{
	// Token: 0x1700223F RID: 8767
	// (get) Token: 0x0600CBE9 RID: 52201 RVA: 0x001FE8E2 File Offset: 0x001FCAE2
	public ThermalVisionComponent.SelectablePalette RampPalette
	{
		get
		{
			return this.RampPalette;
		}
	}

	// Token: 0x17002240 RID: 8768
	// (get) Token: 0x0600CBEA RID: 52202 RVA: 0x001FE8EA File Offset: 0x001FCAEA
	public float DepthFade
	{
		get
		{
			return this.DepthFade;
		}
	}

	// Token: 0x17002241 RID: 8769
	// (get) Token: 0x0600CBEB RID: 52203 RVA: 0x001FE8F2 File Offset: 0x001FCAF2
	public float MainTexColorCoef
	{
		get
		{
			return this.MainTexColorCoef;
		}
	}

	// Token: 0x17002242 RID: 8770
	// (get) Token: 0x0600CBEC RID: 52204 RVA: 0x001FE8FA File Offset: 0x001FCAFA
	public float MinimumTemperatureValue
	{
		get
		{
			return this.MinimumTemperatureValue;
		}
	}

	// Token: 0x17002243 RID: 8771
	// (get) Token: 0x0600CBED RID: 52205 RVA: 0x001FE902 File Offset: 0x001FCB02
	public float RampShift
	{
		get
		{
			return this.RampShift;
		}
	}

	// Token: 0x17002244 RID: 8772
	// (get) Token: 0x0600CBEE RID: 52206 RVA: 0x001FE90A File Offset: 0x001FCB0A
	public float HeatMin
	{
		get
		{
			return this.HeatMin;
		}
	}

	// Token: 0x17002245 RID: 8773
	// (get) Token: 0x0600CBEF RID: 52207 RVA: 0x001FE912 File Offset: 0x001FCB12
	public float ColdMax
	{
		get
		{
			return this.ColdMax;
		}
	}

	// Token: 0x17002246 RID: 8774
	// (get) Token: 0x0600CBF0 RID: 52208 RVA: 0x001FE91A File Offset: 0x001FCB1A
	public bool IsNoisy
	{
		get
		{
			return this.IsNoisy;
		}
	}

	// Token: 0x17002247 RID: 8775
	// (get) Token: 0x0600CBF1 RID: 52209 RVA: 0x001FE922 File Offset: 0x001FCB22
	public float NoiseInstensity
	{
		get
		{
			return this.NoiseIntensity;
		}
	}

	// Token: 0x17002248 RID: 8776
	// (get) Token: 0x0600CBF2 RID: 52210 RVA: 0x001FE92A File Offset: 0x001FCB2A
	public bool IsFpsStuck
	{
		get
		{
			return this.IsFpsStuck;
		}
	}

	// Token: 0x17002249 RID: 8777
	// (get) Token: 0x0600CBF3 RID: 52211 RVA: 0x001FE932 File Offset: 0x001FCB32
	public bool IsGlitch
	{
		get
		{
			return this.IsGlitch;
		}
	}

	// Token: 0x1700224A RID: 8778
	// (get) Token: 0x0600CBF4 RID: 52212 RVA: 0x001FE93A File Offset: 0x001FCB3A
	public bool IsMotionBlurred
	{
		get
		{
			return this.IsMotionBlurred;
		}
	}

	// Token: 0x1700224B RID: 8779
	// (get) Token: 0x0600CBF5 RID: 52213 RVA: 0x001FE942 File Offset: 0x001FCB42
	public NightVisionComponent.EMask Mask
	{
		get
		{
			return this.Mask;
		}
	}

	// Token: 0x1700224C RID: 8780
	// (get) Token: 0x0600CBF6 RID: 52214 RVA: 0x001FE94A File Offset: 0x001FCB4A
	public float MaskSize
	{
		get
		{
			return this.MaskSize;
		}
	}

	// Token: 0x1700224D RID: 8781
	// (get) Token: 0x0600CBF7 RID: 52215 RVA: 0x001FE952 File Offset: 0x001FCB52
	public bool IsPixelated
	{
		get
		{
			return this.IsPixelated;
		}
	}

	// Token: 0x1700224E RID: 8782
	// (get) Token: 0x0600CBF8 RID: 52216 RVA: 0x001FE95A File Offset: 0x001FCB5A
	public int PixelationBlockCount
	{
		get
		{
			return this.PixelationBlockCount;
		}
	}

	// Token: 0x04009EFE RID: 40702
	public ThermalVisionComponent.SelectablePalette RampPalette;

	// Token: 0x04009EFF RID: 40703
	public float DepthFade;

	// Token: 0x04009F00 RID: 40704
	public float MainTexColorCoef;

	// Token: 0x04009F01 RID: 40705
	public float MinimumTemperatureValue;

	// Token: 0x04009F02 RID: 40706
	public float RampShift;

	// Token: 0x04009F03 RID: 40707
	public float HeatMin;

	// Token: 0x04009F04 RID: 40708
	public float ColdMax;

	// Token: 0x04009F05 RID: 40709
	public bool IsNoisy;

	// Token: 0x04009F06 RID: 40710
	public float NoiseIntensity;

	// Token: 0x04009F07 RID: 40711
	public bool IsFpsStuck;

	// Token: 0x04009F08 RID: 40712
	public bool IsGlitch;

	// Token: 0x04009F09 RID: 40713
	public bool IsMotionBlurred;

	// Token: 0x04009F0A RID: 40714
	public NightVisionComponent.EMask Mask;

	// Token: 0x04009F0B RID: 40715
	public float MaskSize;

	// Token: 0x04009F0C RID: 40716
	public bool IsPixelated;

	// Token: 0x04009F0D RID: 40717
	public int PixelationBlockCount;
}
