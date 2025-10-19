using System;
using System.Collections;
using Comfort.Common;
using EFT;
using EFT.ClientItems.ClientSpecItems;
using UnityEngine;

// Token: 0x0200136C RID: 4972
public class GClass2403
{
	// Token: 0x06009F46 RID: 40774 RVA: 0x004DE774 File Offset: 0x004DC974
	public GClass2403(RadioTransmitterView radioTransmitterView, Transform itemTransform, AudioClip greenSoundSignal, AudioClip yellowSoundSignal, AudioClip redSoundSignal)
	{
		this.RadioTransmitterView_0 = radioTransmitterView;
		this.Transform_0 = itemTransform;
		this.AudioClip_1 = greenSoundSignal;
		this.AudioClip_2 = yellowSoundSignal;
		this.AudioClip_3 = redSoundSignal;
		this.BetterSource_0 = Singleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Environment, true, true);
		this.BetterSource_0.source1.volume = 1f;
		this.BetterSource_0.SetSpatialBlend(1f);
		this.BetterSource_0.SetRolloff(5f);
		this.BetterSource_0.SetParent(itemTransform, false);
		this.WaitForSecondsRealtime_0 = new WaitForSecondsRealtime(3f);
		this.WaitForSecondsRealtime_1 = new WaitForSecondsRealtime(2f);
		this.WaitForSecondsRealtime_2 = new WaitForSecondsRealtime(1f);
	}

	// Token: 0x06009F47 RID: 40775 RVA: 0x004DE834 File Offset: 0x004DCA34
	public void SetSoundSignal(RadioTransmitterStatus status)
	{
		if (status == RadioTransmitterStatus.Green)
		{
			this.AudioClip_0 = this.AudioClip_1;
		}
		if (status == RadioTransmitterStatus.Yellow)
		{
			this.AudioClip_0 = this.AudioClip_2;
		}
		if (status == RadioTransmitterStatus.Red)
		{
			this.AudioClip_0 = this.AudioClip_3;
		}
		if (!this.RadioTransmitterView_0.isActiveAndEnabled)
		{
			return;
		}
		this.RadioTransmitterView_0.StopAllCoroutines();
		this.RadioTransmitterView_0.StartCoroutine(this.method_1());
	}

	// Token: 0x06009F48 RID: 40776 RVA: 0x001E1EA3 File Offset: 0x001E00A3
	public void StopProcessingSoundSignal()
	{
		this.RadioTransmitterView_0.StopAllCoroutines();
		this.method_0();
	}

	// Token: 0x06009F49 RID: 40777 RVA: 0x001E1EB6 File Offset: 0x001E00B6
	public void OnDestroy()
	{
		this.method_0();
	}

	// Token: 0x06009F4A RID: 40778 RVA: 0x001E1EBE File Offset: 0x001E00BE
	public void method_0()
	{
		if (this.BetterSource_0 == null)
		{
			return;
		}
		this.BetterSource_0.Release();
		this.BetterSource_0 = null;
	}

	// Token: 0x06009F4B RID: 40779 RVA: 0x001E1EE1 File Offset: 0x001E00E1
	public IEnumerator method_1()
	{
		GClass2403.Class1860 @class = new GClass2403.Class1860(0);
		@class.gclass2403_0 = this;
		return @class;
	}

	// Token: 0x0400812F RID: 33071
	[NonSerialized]
	public AudioClip AudioClip_0;

	// Token: 0x04008130 RID: 33072
	[NonSerialized]
	public AudioClip AudioClip_1;

	// Token: 0x04008131 RID: 33073
	[NonSerialized]
	public AudioClip AudioClip_2;

	// Token: 0x04008132 RID: 33074
	[NonSerialized]
	public AudioClip AudioClip_3;

	// Token: 0x04008133 RID: 33075
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04008134 RID: 33076
	[NonSerialized]
	public RadioTransmitterView RadioTransmitterView_0;

	// Token: 0x04008135 RID: 33077
	[NonSerialized]
	public BetterSource BetterSource_0;

	// Token: 0x04008136 RID: 33078
	[NonSerialized]
	public WaitForSecondsRealtime WaitForSecondsRealtime_0;

	// Token: 0x04008137 RID: 33079
	[NonSerialized]
	public WaitForSecondsRealtime WaitForSecondsRealtime_1;

	// Token: 0x04008138 RID: 33080
	[NonSerialized]
	public WaitForSecondsRealtime WaitForSecondsRealtime_2;
}
