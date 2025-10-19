using System;
using System.Collections.Generic;
using CommonAssets.Scripts.Audio;
using UnityEngine.Audio;

// Token: 0x02001532 RID: 5426
public abstract class GClass2589 : GInterface273
{
	// Token: 0x0600AC85 RID: 44165 RVA: 0x001EAA43 File Offset: 0x001E8C43
	public GClass2589(AudioMixer masterMixer, GInterface91 mixerFader, GClass1096.GClass1107 headphonesSettings)
	{
		this.AudioMixer_0 = masterMixer;
		this.Ginterface91_0 = mixerFader;
		this.Gclass1107_0 = headphonesSettings;
	}

	// Token: 0x0600AC86 RID: 44166
	public abstract void Configure(HeadphonesTemplateClass template);

	// Token: 0x0600AC87 RID: 44167 RVA: 0x00502F60 File Offset: 0x00501160
	public void method_0(string paramName, float value, bool doFade = true)
	{
		if (doFade)
		{
			this.Ginterface91_0.StartFade(paramName, value, this.method_2(paramName, value), this.Gclass1107_0.FadeDuration);
		}
		else
		{
			this.AudioMixer_0.SetFloat(paramName, value);
		}
		this.Dictionary_0[paramName] = value;
	}

	// Token: 0x0600AC88 RID: 44168 RVA: 0x001EAA6B File Offset: 0x001E8C6B
	public bool method_1(string paramName, out float value)
	{
		return this.AudioMixer_0.GetFloat(paramName, out value);
	}

	// Token: 0x0600AC89 RID: 44169 RVA: 0x00502FB0 File Offset: 0x005011B0
	public EAudioFadeType method_2(string paramName, float value)
	{
		float num;
		if (!this.Dictionary_0.TryGetValue(paramName, out num))
		{
			return this.Gclass1107_0.FadeOut;
		}
		if (value <= num)
		{
			return this.Gclass1107_0.FadeOut;
		}
		return this.Gclass1107_0.FadeIn;
	}

	// Token: 0x04008ABF RID: 35519
	[NonSerialized]
	public Dictionary<string, float> Dictionary_0 = new Dictionary<string, float>();

	// Token: 0x04008AC0 RID: 35520
	[NonSerialized]
	public GClass1096.GClass1107 Gclass1107_0;

	// Token: 0x04008AC1 RID: 35521
	[NonSerialized]
	public AudioMixer AudioMixer_0;

	// Token: 0x04008AC2 RID: 35522
	[NonSerialized]
	public GInterface91 Ginterface91_0;
}
