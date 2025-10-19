using System;

// Token: 0x0200131E RID: 4894
public class GClass1073 : GClass1071<GClass1083>
{
	// Token: 0x06009D1D RID: 40221 RVA: 0x001E045E File Offset: 0x001DE65E
	public GClass1073(GradingPostFX postFX)
	{
		this.GradingPostFX_0 = postFX;
	}

	// Token: 0x06009D1E RID: 40222 RVA: 0x001E046D File Offset: 0x001DE66D
	public override GClass1083 SettingsGroupFactory()
	{
		return new GClass1083();
	}

	// Token: 0x06009D1F RID: 40223 RVA: 0x004D8988 File Offset: 0x004D6B88
	public void TryForceUpdate()
	{
		if (this.Gparam_0.EnablePostFx.Value)
		{
			return;
		}
		this.method_5(this.Gparam_0.Brightness.Value);
		this.method_7(this.Gparam_0.Saturation.Value);
		this.method_9(this.Gparam_0.Clarity.Value);
		this.method_11(this.Gparam_0.Colorfulness.Value);
		this.method_13(this.Gparam_0.LumaSharpen.Value);
		this.method_15(this.Gparam_0.AdaptiveSharpen.Value);
		this.method_17(this.Gparam_0.ColorBlindnessType.Value);
		this.method_19(this.Gparam_0.ColorBlindnessIntensity.Value);
		this.method_21(this.Gparam_0.ColorFilterType.Value);
		this.method_23(this.Gparam_0.Intensity.Value);
	}

	// Token: 0x06009D20 RID: 40224 RVA: 0x004D8A84 File Offset: 0x004D6C84
	public override void CreateBindings()
	{
		base.method_0<bool>(this.Gparam_0.EnablePostFx, new Action<bool>(this.method_3));
		base.method_0<int>(this.Gparam_0.Brightness, new Action<int>(this.method_4));
		base.method_0<int>(this.Gparam_0.Saturation, new Action<int>(this.method_6));
		base.method_0<int>(this.Gparam_0.Clarity, new Action<int>(this.method_8));
		base.method_0<int>(this.Gparam_0.Colorfulness, new Action<int>(this.method_10));
		base.method_0<int>(this.Gparam_0.LumaSharpen, new Action<int>(this.method_12));
		base.method_0<int>(this.Gparam_0.AdaptiveSharpen, new Action<int>(this.method_14));
		base.method_0<GradingPostFX.ColorBlindMode>(this.Gparam_0.ColorBlindnessType, new Action<GradingPostFX.ColorBlindMode>(this.method_16));
		base.method_0<int>(this.Gparam_0.ColorBlindnessIntensity, new Action<int>(this.method_18));
		base.method_0<CC_Vintage.Filter>(this.Gparam_0.ColorFilterType, new Action<CC_Vintage.Filter>(this.method_20));
		base.method_0<int>(this.Gparam_0.Intensity, new Action<int>(this.method_22));
	}

	// Token: 0x06009D21 RID: 40225 RVA: 0x001E0474 File Offset: 0x001DE674
	public void method_3(bool value)
	{
		this.GradingPostFX_0.enabled = value;
	}

	// Token: 0x06009D22 RID: 40226 RVA: 0x001E0482 File Offset: 0x001DE682
	public void method_4(int value)
	{
		if (!this.Gparam_0.EnablePostFx)
		{
			return;
		}
		this.method_5(value);
	}

	// Token: 0x06009D23 RID: 40227 RVA: 0x001E049E File Offset: 0x001DE69E
	public void method_5(int value)
	{
		this.GradingPostFX_0.UpdateTechnicolorBrightness(((float)value / 100f + 1f) / 2f);
	}

	// Token: 0x06009D24 RID: 40228 RVA: 0x001E04BF File Offset: 0x001DE6BF
	public void method_6(int value)
	{
		if (!this.Gparam_0.EnablePostFx)
		{
			return;
		}
		this.method_7(value);
	}

	// Token: 0x06009D25 RID: 40229 RVA: 0x001E04DB File Offset: 0x001DE6DB
	public void method_7(int value)
	{
		this.GradingPostFX_0.UpdateTechnicolorSaturation(((float)value / 100f + 1f) / 2f);
	}

	// Token: 0x06009D26 RID: 40230 RVA: 0x001E04FC File Offset: 0x001DE6FC
	public void method_8(int value)
	{
		if (!this.Gparam_0.EnablePostFx)
		{
			return;
		}
		this.method_9(value);
	}

	// Token: 0x06009D27 RID: 40231 RVA: 0x001E0518 File Offset: 0x001DE718
	public void method_9(int value)
	{
		this.GradingPostFX_0.UpdateClarityStrength((float)value / 100f);
	}

	// Token: 0x06009D28 RID: 40232 RVA: 0x001E052D File Offset: 0x001DE72D
	public void method_10(int value)
	{
		if (!this.Gparam_0.EnablePostFx)
		{
			return;
		}
		this.method_11(value);
	}

	// Token: 0x06009D29 RID: 40233 RVA: 0x001E0549 File Offset: 0x001DE749
	public void method_11(int value)
	{
		this.GradingPostFX_0.UpdateColourfullness((float)value / 100f);
	}

	// Token: 0x06009D2A RID: 40234 RVA: 0x001E055E File Offset: 0x001DE75E
	public void method_12(int value)
	{
		if (!this.Gparam_0.EnablePostFx)
		{
			return;
		}
		this.method_13(value);
	}

	// Token: 0x06009D2B RID: 40235 RVA: 0x001E057A File Offset: 0x001DE77A
	public void method_13(int value)
	{
		this.GradingPostFX_0.UpdateLumaSharpenStrength((float)value / 100f);
	}

	// Token: 0x06009D2C RID: 40236 RVA: 0x001E058F File Offset: 0x001DE78F
	public void method_14(int value)
	{
		if (!this.Gparam_0.EnablePostFx)
		{
			return;
		}
		this.method_15(value);
	}

	// Token: 0x06009D2D RID: 40237 RVA: 0x001E05AB File Offset: 0x001DE7AB
	public void method_15(int value)
	{
		this.GradingPostFX_0.UpdateAdaptiveSharpenStrength((float)value / 100f);
	}

	// Token: 0x06009D2E RID: 40238 RVA: 0x001E05C0 File Offset: 0x001DE7C0
	public void method_16(GradingPostFX.ColorBlindMode value)
	{
		if (!this.Gparam_0.EnablePostFx)
		{
			return;
		}
		this.method_17(value);
	}

	// Token: 0x06009D2F RID: 40239 RVA: 0x001E05DC File Offset: 0x001DE7DC
	public void method_17(GradingPostFX.ColorBlindMode value)
	{
		this.GradingPostFX_0.SetColorBlindMode(value);
	}

	// Token: 0x06009D30 RID: 40240 RVA: 0x001E05EA File Offset: 0x001DE7EA
	public void method_18(int value)
	{
		if (!this.Gparam_0.EnablePostFx)
		{
			return;
		}
		this.method_19(value);
	}

	// Token: 0x06009D31 RID: 40241 RVA: 0x001E0606 File Offset: 0x001DE806
	public void method_19(int value)
	{
		this.GradingPostFX_0.UpdateColorBlindAmount((float)value / 100f);
	}

	// Token: 0x06009D32 RID: 40242 RVA: 0x001E061B File Offset: 0x001DE81B
	public void method_20(CC_Vintage.Filter value)
	{
		if (!this.Gparam_0.EnablePostFx)
		{
			return;
		}
		this.method_21(value);
	}

	// Token: 0x06009D33 RID: 40243 RVA: 0x001E0637 File Offset: 0x001DE837
	public void method_21(CC_Vintage.Filter value)
	{
		this.GradingPostFX_0.SetFilter(value);
	}

	// Token: 0x06009D34 RID: 40244 RVA: 0x001E0645 File Offset: 0x001DE845
	public void method_22(int value)
	{
		if (!this.Gparam_0.EnablePostFx)
		{
			return;
		}
		this.method_23(value);
	}

	// Token: 0x06009D35 RID: 40245 RVA: 0x001E0661 File Offset: 0x001DE861
	public void method_23(int value)
	{
		this.GradingPostFX_0.UpdateFilterAmount((float)value / 100f);
	}

	// Token: 0x04007F8B RID: 32651
	[NonSerialized]
	public GradingPostFX GradingPostFX_0;
}
