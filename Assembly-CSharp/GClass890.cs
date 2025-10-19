using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000722 RID: 1826
public class GClass890 : GClass888
{
	// Token: 0x06003C2E RID: 15406 RVA: 0x0019F6D0 File Offset: 0x0019D8D0
	public GClass890()
	{
		this.AudioSources = new BetterSource[2];
	}

	// Token: 0x06003C2F RID: 15407 RVA: 0x0019F6EF File Offset: 0x0019D8EF
	public void Initialize(BetterSource source1, BetterSource source2)
	{
		this.AudioSources[0] = source1;
		this.AudioSources[1] = source2;
	}

	// Token: 0x06003C30 RID: 15408 RVA: 0x003616D8 File Offset: 0x0035F8D8
	public void SetPriority(int priority)
	{
		foreach (BetterSource betterSource in this.AudioSources)
		{
			if (betterSource != null)
			{
				betterSource.SetPriority(priority);
			}
		}
	}

	// Token: 0x06003C31 RID: 15409 RVA: 0x00361710 File Offset: 0x0035F910
	public void SetMixerGroup(AudioMixerGroup group)
	{
		foreach (BetterSource betterSource in this.AudioSources)
		{
			if (betterSource != null)
			{
				betterSource.SetMixerGroup(group);
			}
		}
	}

	// Token: 0x06003C32 RID: 15410 RVA: 0x00361748 File Offset: 0x0035F948
	public void SetRolloff(float distance)
	{
		foreach (BetterSource betterSource in this.AudioSources)
		{
			if (betterSource != null)
			{
				betterSource.SetRolloff(distance);
			}
		}
	}

	// Token: 0x06003C33 RID: 15411 RVA: 0x00361780 File Offset: 0x0035F980
	public void EnableStereo(bool stereo = false)
	{
		BetterSource[] audioSources = this.AudioSources;
		for (int i = 0; i < audioSources.Length; i++)
		{
			audioSources[i].EnableStereo(stereo);
		}
	}

	// Token: 0x06003C34 RID: 15412 RVA: 0x003617AC File Offset: 0x0035F9AC
	public void Enqueue(AudioClip clip1, AudioClip clip2, float balance, double startTime, float clipTime = 0f, float volume = 1f, float pitch = 1f)
	{
		double num = base.method_0(startTime);
		double end = base.method_1(clipTime, num);
		this.Queue_0.Enqueue(new GClass893(clip1, clip2, balance, num, end)
		{
			Volume = volume,
			Pitch = pitch
		});
		if (this.Double_0 > num)
		{
			this.Double_0 = 0.0;
		}
	}

	// Token: 0x06003C35 RID: 15413 RVA: 0x0036180C File Offset: 0x0035FA0C
	public void SetPitch(float pitch)
	{
		foreach (GClass893 gclass in this.Queue_0)
		{
			gclass.Pitch = pitch;
		}
		foreach (BetterSource betterSource in this.AudioSources)
		{
			if (betterSource != null)
			{
				betterSource.SetPitch(pitch);
			}
		}
	}

	// Token: 0x06003C36 RID: 15414 RVA: 0x00361888 File Offset: 0x0035FA88
	public void SetSpatialBlend(float spatialBlend)
	{
		BetterSource[] audioSources = this.AudioSources;
		for (int i = 0; i < audioSources.Length; i++)
		{
			audioSources[i].SetSpatialBlend(spatialBlend);
		}
	}

	// Token: 0x06003C37 RID: 15415 RVA: 0x003618B4 File Offset: 0x0035FAB4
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
		GClass893 gclass = this.Queue_0.Dequeue();
		if (!this.AudioSources[this.Int_0].source1.isPlaying)
		{
			this.Int_0 = ((this.Int_0 == 0) ? 1 : 0);
		}
		BetterSource betterSource = (SuperSource)this.AudioSources[this.Int_0];
		this.Int_0 = ((this.Int_0 == 0) ? 1 : 0);
		SuperSource superSource = (SuperSource)this.AudioSources[this.Int_0];
		superSource.Loop = (gclass.End == 0.0);
		betterSource.SetScheduledEndTime(gclass.Start);
		gclass.PlayOn(superSource);
		this.Double_0 = gclass.Start;
		if (gclass.End != 0.0)
		{
			superSource.SetScheduledEndTime(gclass.End);
			return;
		}
		if (this.Queue_0.Count < 1)
		{
			return;
		}
		GClass893 gclass2 = this.Queue_0.Peek();
		if (gclass2 == null)
		{
			return;
		}
		superSource.SetScheduledEndTime(gclass2.Start);
	}

	// Token: 0x040031AF RID: 12719
	[NonSerialized]
	public Queue<GClass893> Queue_0 = new Queue<GClass893>();

	// Token: 0x040031B0 RID: 12720
	[NonSerialized]
	public double Double_0;

	// Token: 0x040031B1 RID: 12721
	[NonSerialized]
	public double Double_1;

	// Token: 0x040031B2 RID: 12722
	[NonSerialized]
	public int Int_0;
}
