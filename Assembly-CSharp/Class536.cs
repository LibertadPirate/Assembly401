using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200074F RID: 1871
public class Class536
{
	// Token: 0x170009C9 RID: 2505
	// (get) Token: 0x06003E36 RID: 15926 RVA: 0x001A0E4C File Offset: 0x0019F04C
	public int Count
	{
		get
		{
			return this.LinkedList_0.Count;
		}
	}

	// Token: 0x06003E37 RID: 15927 RVA: 0x001A0E59 File Offset: 0x0019F059
	public Class536(AudioSource source0, AudioSource source1)
	{
		this.AudioSource_0 = new AudioSource[]
		{
			source0,
			source1
		};
	}

	// Token: 0x06003E38 RID: 15928 RVA: 0x00365D54 File Offset: 0x00363F54
	public void AddClipFTime(AudioClip clip, float start, float end = 0f)
	{
		float time = Time.time;
		double dspTime = AudioSettings.dspTime;
		if (end == 0f)
		{
			this.AddClip(clip, (double)(start - time) + dspTime, 0.0);
			return;
		}
		this.AddClip(clip, (double)(start - time) + dspTime, (double)(end - time) + dspTime);
	}

	// Token: 0x06003E39 RID: 15929 RVA: 0x00365DA0 File Offset: 0x00363FA0
	public void AddClip(AudioClip clip, double start, double end = 0.0)
	{
		if (end != 0.0 && end <= start)
		{
			Debug.LogError("AudioQueue: clip end time is to small, clip wasn't added to queue =(\nstart time:" + start.ToString() + "  end time:" + end.ToString());
			return;
		}
		this.LinkedList_0.AddLast(new Class536.Class537(clip, start, end));
		if (this.Double_0 > start)
		{
			this.Double_0 = 0.0;
		}
	}

	// Token: 0x06003E3A RID: 15930 RVA: 0x00365E0C File Offset: 0x0036400C
	public void Update()
	{
		double dspTime = AudioSettings.dspTime;
		if (this.Double_0 > dspTime)
		{
			return;
		}
		if (this.LinkedList_0.First == null)
		{
			return;
		}
		Class536.Class537 value = this.LinkedList_0.First.Value;
		this.LinkedList_0.RemoveFirst();
		if (!this.AudioSource_0[this.Int_0].isPlaying)
		{
			this.Int_0 = ((this.Int_0 == 0) ? 1 : 0);
		}
		AudioSource audioSource = this.AudioSource_0[this.Int_0];
		this.Int_0 = ((this.Int_0 == 0) ? 1 : 0);
		AudioSource audioSource2 = this.AudioSource_0[this.Int_0];
		audioSource2.loop = false;
		audioSource.SetScheduledEndTime(value.Start);
		audioSource2.clip = value.Clip;
		audioSource2.PlayScheduled(value.Start);
		if (value.End != 0.0)
		{
			audioSource2.SetScheduledEndTime(value.End);
		}
		else if (this.LinkedList_0.First != null)
		{
			audioSource2.SetScheduledEndTime(this.LinkedList_0.First.Value.Start);
		}
		this.Double_0 = value.Start;
	}

	// Token: 0x04003294 RID: 12948
	[NonSerialized]
	public AudioSource[] AudioSource_0;

	// Token: 0x04003295 RID: 12949
	[NonSerialized]
	public int Int_0;

	// Token: 0x04003296 RID: 12950
	[NonSerialized]
	public LinkedList<Class536.Class537> LinkedList_0 = new LinkedList<Class536.Class537>();

	// Token: 0x04003297 RID: 12951
	[NonSerialized]
	public double Double_0;

	// Token: 0x0200249A RID: 9370
	public class Class537
	{
		// Token: 0x060114A7 RID: 70823 RVA: 0x00233B0A File Offset: 0x00231D0A
		public Class537(AudioClip clip, double start, double end)
		{
			this.Clip = clip;
			this.Start = start;
			this.End = end;
		}

		// Token: 0x0400D89E RID: 55454
		public AudioClip Clip;

		// Token: 0x0400D89F RID: 55455
		public double Start;

		// Token: 0x0400D8A0 RID: 55456
		public double End;
	}
}
