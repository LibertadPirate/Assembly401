using System;
using UnityEngine.Audio;

// Token: 0x0200152F RID: 5423
public class GClass2591 : GClass2589
{
	// Token: 0x0600AC7C RID: 44156 RVA: 0x001EA9C7 File Offset: 0x001E8BC7
	public GClass2591(AudioMixer masterMixer, GInterface91 mixerFader, GClass1096.GClass1107 headphonesSettings) : base(masterMixer, mixerFader, headphonesSettings)
	{
	}

	// Token: 0x0600AC7D RID: 44157 RVA: 0x00502DC8 File Offset: 0x00500FC8
	public override void Configure(HeadphonesTemplateClass template)
	{
		base.method_0("CompressorAttack", template.CompressorAttack, true);
		base.method_0("CompressorGain", template.CompressorGain, true);
		base.method_0("CompressorRelease", template.CompressorRelease, true);
		base.method_0("CompressorThreshold", template.CompressorThreshold, true);
		base.method_0("CompressorDistortion", template.Distortion, true);
	}

	// Token: 0x04008AA6 RID: 35494
	[NonSerialized]
	public const string String_0 = "CompressorAttack";

	// Token: 0x04008AA7 RID: 35495
	[NonSerialized]
	public const string String_1 = "CompressorGain";

	// Token: 0x04008AA8 RID: 35496
	[NonSerialized]
	public const string String_2 = "CompressorRelease";

	// Token: 0x04008AA9 RID: 35497
	[NonSerialized]
	public const string String_3 = "CompressorThreshold";

	// Token: 0x04008AAA RID: 35498
	[NonSerialized]
	public const string String_4 = "CompressorDistortion";
}
