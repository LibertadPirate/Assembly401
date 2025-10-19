using System;
using UnityEngine.Audio;

// Token: 0x02001530 RID: 5424
public class GClass2592 : GClass2589
{
	// Token: 0x0600AC7E RID: 44158 RVA: 0x001EA9D2 File Offset: 0x001E8BD2
	public GClass2592(AudioMixer masterMixer, GInterface91 mixerFader, GClass1096.GClass1107 headphonesSettings) : base(masterMixer, mixerFader, headphonesSettings)
	{
	}

	// Token: 0x0600AC7F RID: 44159 RVA: 0x00502E30 File Offset: 0x00501030
	public override void Configure(HeadphonesTemplateClass template)
	{
		base.method_0("GunCompressorAttack", template.CompressorAttack, true);
		base.method_0("GunCompressorGain", template.CompressorGain, true);
		base.method_0("GunCompressorRelease", template.CompressorRelease, true);
		base.method_0("GunCompressorThreshold", template.CompressorThreshold, true);
		base.method_0("GunCompressorDistortion", template.Distortion, true);
	}

	// Token: 0x04008AAB RID: 35499
	[NonSerialized]
	public const string String_0 = "GunCompressorAttack";

	// Token: 0x04008AAC RID: 35500
	[NonSerialized]
	public const string String_1 = "GunCompressorGain";

	// Token: 0x04008AAD RID: 35501
	[NonSerialized]
	public const string String_2 = "GunCompressorRelease";

	// Token: 0x04008AAE RID: 35502
	[NonSerialized]
	public const string String_3 = "GunCompressorThreshold";

	// Token: 0x04008AAF RID: 35503
	[NonSerialized]
	public const string String_4 = "GunCompressorDistortion";
}
