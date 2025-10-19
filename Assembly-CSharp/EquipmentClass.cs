using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200071F RID: 1823
public class EquipmentClass : GClass888
{
	// Token: 0x06003C20 RID: 15392 RVA: 0x0019F610 File Offset: 0x0019D810
	public EquipmentClass(BetterSource[] audioSources) : base(audioSources)
	{
	}

	// Token: 0x06003C21 RID: 15393 RVA: 0x003612D8 File Offset: 0x0035F4D8
	public void Enqueue(AudioClip clip1, float startTime, float clipTime = 0f, float volume = 1f, float pitch = 1f)
	{
		double num = base.method_0((double)startTime);
		double end = base.method_1(clipTime, num);
		this.Queue_0.Enqueue(new GClass892(clip1, num, end)
		{
			Volume = volume,
			Pitch = pitch
		});
		if (this.Double_0 > num)
		{
			this.Double_0 = 0.0;
		}
	}

	// Token: 0x06003C22 RID: 15394 RVA: 0x00361334 File Offset: 0x0035F534
	public override void Update()
	{
		if (this.Double_0 > AudioSettings.dspTime)
		{
			return;
		}
		if (this.Queue_0.Count < 1)
		{
			return;
		}
		GClass892 gclass = this.Queue_0.Dequeue();
		if (!this.AudioSources[this.Int_0].source1.isPlaying)
		{
			this.Int_0 = ((this.Int_0 == 0) ? 1 : 0);
		}
		BetterSource betterSource = (SimpleSource)this.AudioSources[this.Int_0];
		this.Int_0 = ((this.Int_0 == 0) ? 1 : 0);
		SimpleSource simpleSource = (SimpleSource)this.AudioSources[this.Int_0];
		simpleSource.Loop = (gclass.End == 0.0);
		betterSource.SetScheduledEndTime(gclass.Start);
		gclass.PlayOn(simpleSource);
		this.Double_0 = gclass.Start;
		if (gclass.End != 0.0)
		{
			simpleSource.SetScheduledEndTime(gclass.End);
			return;
		}
		if (this.Queue_0.Count < 1)
		{
			return;
		}
		GClass892 gclass2 = this.Queue_0.Peek();
		if (gclass2 == null)
		{
			return;
		}
		simpleSource.SetScheduledEndTime(gclass2.Start);
	}

	// Token: 0x0400319B RID: 12699
	[NonSerialized]
	public Queue<GClass892> Queue_0 = new Queue<GClass892>();

	// Token: 0x0400319C RID: 12700
	[NonSerialized]
	public double Double_0;

	// Token: 0x0400319D RID: 12701
	[NonSerialized]
	public double Double_1;

	// Token: 0x0400319E RID: 12702
	[NonSerialized]
	public int Int_0;
}
