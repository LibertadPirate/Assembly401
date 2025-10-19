using System;
using UnityEngine.Audio;

// Token: 0x0200152E RID: 5422
public class GClass2590 : GClass2589
{
	// Token: 0x0600AC79 RID: 44153 RVA: 0x001EA9A7 File Offset: 0x001E8BA7
	public GClass2590(AudioMixer masterMixer, GInterface91 mixerFader, GClass1096.GClass1107 headphonesSettings) : base(masterMixer, mixerFader, headphonesSettings)
	{
	}

	// Token: 0x0600AC7A RID: 44154 RVA: 0x00502C48 File Offset: 0x00500E48
	public override void Configure(HeadphonesTemplateClass template)
	{
		float value;
		if (base.method_1("Tinnitus1", out value))
		{
			base.method_0("Tinnitus1", value, true);
		}
		float value2;
		if (base.method_1("Tinnitus2", out value2))
		{
			base.method_0("Tinnitus2", value2, true);
		}
		base.method_0("GunsCompressorSendLevel", template.GunsCompressorSendLevel, true);
		base.method_0("ClientPlayerCompressorSendLevel", template.ClientPlayerCompressorSendLevel, true);
		base.method_0("ObservedPlayerCompressorSendLevel", template.ObservedPlayerCompressorSendLevel, true);
		base.method_0("NpcCompressorSendLevel", template.NpcCompressorSendLevel, true);
		base.method_0("EnvTechnicalCompressorSendLevel", template.EnvTechnicalCompressorSendLevel, true);
		base.method_0("EnvNatureCompressorSendLevel", template.EnvNatureCompressorSendLevel, true);
		base.method_0("EnvCommonCompressorSendLevel", template.EnvCommonCompressorSendLevel, true);
		base.method_0("AmbientCompressorSendLevel", template.AmbientCompressorSendLevel, true);
		base.method_0("EffectsReturnsCompressorSendLevel", template.EffectsReturnsCompressorSendLevel, true);
		base.method_0("HeadphonesMixerVolume", template.HeadphonesMixerVolume, true);
		base.method_0("OcclusionVolume", template.DryVolume, true);
		base.method_0("EnvironmentVolume", template.DryVolume, true);
		base.method_0("AmbientVolume", template.AmbientVolume, true);
		base.method_0("AmbientOccluded", template.AmbientVolume - this.method_3(template), true);
		base.method_0("EffectsReturnsGroupVolume", template.EffectsReturnsGroupVolume, true);
		base.method_0("GunsVolume", template.DryVolume, true);
		base.method_0("OutEnvironmentVolume", template.DryVolume, true);
	}

	// Token: 0x0600AC7B RID: 44155 RVA: 0x001EA9B2 File Offset: 0x001E8BB2
	public float method_3(HeadphonesTemplateClass template)
	{
		if (!template.IsDefault())
		{
			return 20f;
		}
		return 5f;
	}

	// Token: 0x04008A92 RID: 35474
	[NonSerialized]
	public const float Float_0 = 20f;

	// Token: 0x04008A93 RID: 35475
	[NonSerialized]
	public const string String_0 = "GunsCompressorSendLevel";

	// Token: 0x04008A94 RID: 35476
	[NonSerialized]
	public const string String_1 = "ClientPlayerCompressorSendLevel";

	// Token: 0x04008A95 RID: 35477
	[NonSerialized]
	public const string String_2 = "ObservedPlayerCompressorSendLevel";

	// Token: 0x04008A96 RID: 35478
	[NonSerialized]
	public const string String_3 = "NpcCompressorSendLevel";

	// Token: 0x04008A97 RID: 35479
	[NonSerialized]
	public const string String_4 = "EnvTechnicalCompressorSendLevel";

	// Token: 0x04008A98 RID: 35480
	[NonSerialized]
	public const string String_5 = "EnvNatureCompressorSendLevel";

	// Token: 0x04008A99 RID: 35481
	[NonSerialized]
	public const string String_6 = "EnvCommonCompressorSendLevel";

	// Token: 0x04008A9A RID: 35482
	[NonSerialized]
	public const string String_7 = "AmbientCompressorSendLevel";

	// Token: 0x04008A9B RID: 35483
	[NonSerialized]
	public const string String_8 = "EffectsReturnsCompressorSendLevel";

	// Token: 0x04008A9C RID: 35484
	[NonSerialized]
	public const string String_9 = "HeadphonesMixerVolume";

	// Token: 0x04008A9D RID: 35485
	[NonSerialized]
	public const string String_10 = "Tinnitus1";

	// Token: 0x04008A9E RID: 35486
	[NonSerialized]
	public const string String_11 = "Tinnitus2";

	// Token: 0x04008A9F RID: 35487
	[NonSerialized]
	public const string String_12 = "OcclusionVolume";

	// Token: 0x04008AA0 RID: 35488
	[NonSerialized]
	public const string String_13 = "EnvironmentVolume";

	// Token: 0x04008AA1 RID: 35489
	[NonSerialized]
	public const string String_14 = "AmbientVolume";

	// Token: 0x04008AA2 RID: 35490
	[NonSerialized]
	public const string String_15 = "AmbientOccluded";

	// Token: 0x04008AA3 RID: 35491
	[NonSerialized]
	public const string String_16 = "EffectsReturnsGroupVolume";

	// Token: 0x04008AA4 RID: 35492
	[NonSerialized]
	public const string String_17 = "GunsVolume";

	// Token: 0x04008AA5 RID: 35493
	[NonSerialized]
	public const string String_18 = "OutEnvironmentVolume";
}
