using System;
using EFT.ActiveHeadphones;
using UnityEngine.Audio;

// Token: 0x02001531 RID: 5425
public class GClass2593 : GClass2589
{
	// Token: 0x0600AC80 RID: 44160 RVA: 0x00502E98 File Offset: 0x00501098
	public GClass2593(AudioMixer masterMixer, GInterface91 mixerFader, GClass1096.GClass1107 headphonesSettings) : base(masterMixer, mixerFader, headphonesSettings)
	{
		this.Gclass2594_0 = new GClass2594("HeadphonesBand1Gain", "HeadphonesBand1Freq", "HeadphonesBand1Q");
		this.Gclass2594_1 = new GClass2594("HeadphonesBand2Gain", "HeadphonesBand2Freq", "HeadphonesBand2Q");
		this.Gclass2594_2 = new GClass2594("HeadphonesBand3Gain", "HeadphonesBand3Freq", "HeadphonesBand3Q");
	}

	// Token: 0x0600AC81 RID: 44161 RVA: 0x00502EFC File Offset: 0x005010FC
	public override void Configure(HeadphonesTemplateClass template)
	{
		this.method_3((float)template.LowpassFreq);
		this.method_4((float)template.HighpassFreq, template.HighpassResonance);
		this.method_5(template.GetEQBand1(), this.Gclass2594_0);
		this.method_5(template.GetEQBand2(), this.Gclass2594_1);
		this.method_5(template.GetEQBand3(), this.Gclass2594_2);
	}

	// Token: 0x0600AC82 RID: 44162 RVA: 0x001EA9DD File Offset: 0x001E8BDD
	public void method_3(float freq)
	{
		base.method_0("HeadphonesLowpassFreq", freq, true);
	}

	// Token: 0x0600AC83 RID: 44163 RVA: 0x001EA9EC File Offset: 0x001E8BEC
	public void method_4(float freq, float resonance)
	{
		base.method_0("HeadphonesHighpassFreq", freq, true);
		base.method_0("HeadphonesHighpassResonance", resonance, true);
	}

	// Token: 0x0600AC84 RID: 44164 RVA: 0x001EAA08 File Offset: 0x001E8C08
	public void method_5(EQBand band, GClass2594 exposedParameters)
	{
		base.method_0(exposedParameters.frequencyParameter, band.Frequency, true);
		base.method_0(exposedParameters.QParameter, band.Q, true);
		base.method_0(exposedParameters.gainParameter, band.Gain, true);
	}

	// Token: 0x04008AB0 RID: 35504
	[NonSerialized]
	public const string String_0 = "HeadphonesBand1Gain";

	// Token: 0x04008AB1 RID: 35505
	[NonSerialized]
	public const string String_1 = "HeadphonesBand1Freq";

	// Token: 0x04008AB2 RID: 35506
	[NonSerialized]
	public const string String_2 = "HeadphonesBand1Q";

	// Token: 0x04008AB3 RID: 35507
	[NonSerialized]
	public const string String_3 = "HeadphonesBand2Gain";

	// Token: 0x04008AB4 RID: 35508
	[NonSerialized]
	public const string String_4 = "HeadphonesBand2Freq";

	// Token: 0x04008AB5 RID: 35509
	[NonSerialized]
	public const string String_5 = "HeadphonesBand2Q";

	// Token: 0x04008AB6 RID: 35510
	[NonSerialized]
	public const string String_6 = "HeadphonesBand3Gain";

	// Token: 0x04008AB7 RID: 35511
	[NonSerialized]
	public const string String_7 = "HeadphonesBand3Freq";

	// Token: 0x04008AB8 RID: 35512
	[NonSerialized]
	public const string String_8 = "HeadphonesBand3Q";

	// Token: 0x04008AB9 RID: 35513
	[NonSerialized]
	public const string String_9 = "HeadphonesHighpassFreq";

	// Token: 0x04008ABA RID: 35514
	[NonSerialized]
	public const string String_10 = "HeadphonesHighpassResonance";

	// Token: 0x04008ABB RID: 35515
	[NonSerialized]
	public const string String_11 = "HeadphonesLowpassFreq";

	// Token: 0x04008ABC RID: 35516
	[NonSerialized]
	public GClass2594 Gclass2594_0;

	// Token: 0x04008ABD RID: 35517
	[NonSerialized]
	public GClass2594 Gclass2594_1;

	// Token: 0x04008ABE RID: 35518
	[NonSerialized]
	public GClass2594 Gclass2594_2;
}
