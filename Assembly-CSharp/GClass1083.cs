using System;
using Bsg.GameSettings;
using UnityEngine;

// Token: 0x02001320 RID: 4896
public class GClass1083 : GClass1081<GClass1083>
{
	// Token: 0x06009D38 RID: 40248 RVA: 0x004D8BD0 File Offset: 0x004D6DD0
	public GClass1083()
	{
		this.EnablePostFx = base.method_2<bool>("Settings/PostFx/PostFx/EnablePostFx", false, null);
		this.Brightness = base.method_2<int>("Settings/PostFx/Brightness", 0, new Func<int, int>(GClass1083.smethod_0));
		this.Saturation = base.method_2<int>("Settings/PostFx/Saturation", 0, new Func<int, int>(GClass1083.smethod_0));
		this.Clarity = base.method_2<int>("Settings/PostFx/Clarity", 0, new Func<int, int>(GClass1083.smethod_0));
		this.Colorfulness = base.method_2<int>("Settings/PostFx/Colorfulness", 0, new Func<int, int>(GClass1083.smethod_1));
		this.LumaSharpen = base.method_2<int>("Settings/PostFx/LumaSharpen", 0, new Func<int, int>(GClass1083.smethod_1));
		this.AdaptiveSharpen = base.method_2<int>("Settings/PostFx/AdaptiveSharpen", 0, new Func<int, int>(GClass1083.smethod_1));
		this.ColorFilterType = base.method_4<CC_Vintage.Filter>("Settings/PostFx/ColorFilterType", CC_Vintage.Filter.None, null);
		this.Intensity = base.method_2<int>("Settings/PostFx/Intensity", 0, new Func<int, int>(GClass1083.smethod_1));
		this.ColorBlindnessType = base.method_4<GradingPostFX.ColorBlindMode>("Settings/PostFx/ColorBlindnessType", GradingPostFX.ColorBlindMode.None, null);
		this.ColorBlindnessIntensity = base.method_2<int>("Settings/PostFx/ColorBlindnessIntensity", 0, new Func<int, int>(GClass1083.smethod_1));
	}

	// Token: 0x06009D39 RID: 40249 RVA: 0x001E0685 File Offset: 0x001DE885
	public static int smethod_0(int value)
	{
		return Mathf.Clamp(value, -100, 100);
	}

	// Token: 0x06009D3A RID: 40250 RVA: 0x001E0691 File Offset: 0x001DE891
	public static int smethod_1(int value)
	{
		return Mathf.Clamp(value, 0, 100);
	}

	// Token: 0x06009D3B RID: 40251 RVA: 0x001E069C File Offset: 0x001DE89C
	public override GClass1083 Clone()
	{
		GClass1083 gclass = new GClass1083();
		gclass.TakeSettingsFrom(this);
		return gclass;
	}

	// Token: 0x04007F8C RID: 32652
	public readonly GameSetting<bool> EnablePostFx;

	// Token: 0x04007F8D RID: 32653
	public readonly GameSetting<int> Brightness;

	// Token: 0x04007F8E RID: 32654
	public readonly GameSetting<int> Saturation;

	// Token: 0x04007F8F RID: 32655
	public readonly GameSetting<int> Clarity;

	// Token: 0x04007F90 RID: 32656
	public readonly GameSetting<int> Colorfulness;

	// Token: 0x04007F91 RID: 32657
	public readonly GameSetting<int> LumaSharpen;

	// Token: 0x04007F92 RID: 32658
	public readonly GameSetting<int> AdaptiveSharpen;

	// Token: 0x04007F93 RID: 32659
	public readonly GameSetting<CC_Vintage.Filter> ColorFilterType;

	// Token: 0x04007F94 RID: 32660
	public readonly GameSetting<int> Intensity;

	// Token: 0x04007F95 RID: 32661
	public readonly GameSetting<GradingPostFX.ColorBlindMode> ColorBlindnessType;

	// Token: 0x04007F96 RID: 32662
	public readonly GameSetting<int> ColorBlindnessIntensity;
}
