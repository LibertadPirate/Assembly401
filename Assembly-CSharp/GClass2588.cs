using System;
using UnityEngine.Audio;

// Token: 0x0200152D RID: 5421
public class GClass2588 : GInterface272
{
	// Token: 0x0600AC77 RID: 44151 RVA: 0x00502BFC File Offset: 0x00500DFC
	public GInterface271 CreateHeadphones(AudioMixer masterMixer, GInterface91 mixerFader, GClass1096.GClass1107 headphonesSettings)
	{
		GClass2590 gclass = new GClass2590(masterMixer, mixerFader, headphonesSettings);
		GClass2591 gclass2 = new GClass2591(masterMixer, mixerFader, headphonesSettings);
		GClass2592 gclass3 = new GClass2592(masterMixer, mixerFader, headphonesSettings);
		GClass2593 gclass4 = new GClass2593(masterMixer, mixerFader, headphonesSettings);
		return new GClass2586(new GInterface273[]
		{
			gclass,
			gclass2,
			gclass3,
			gclass4
		});
	}
}
