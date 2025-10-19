using System;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x0200072F RID: 1839
public class SimpleSource : BetterSource
{
	// Token: 0x17000995 RID: 2453
	// (get) Token: 0x06003CEC RID: 15596 RVA: 0x0019FE61 File Offset: 0x0019E061
	// (set) Token: 0x06003CED RID: 15597 RVA: 0x0019FE6E File Offset: 0x0019E06E
	public override bool Loop
	{
		get
		{
			return this.source1.loop;
		}
		set
		{
			this.source1.loop = value;
		}
	}

	// Token: 0x06003CEE RID: 15598 RVA: 0x0019FE7C File Offset: 0x0019E07C
	public override void Init()
	{
		this.source1 = base.GetComponent<AudioSource>();
		base.Init();
	}

	// Token: 0x06003CEF RID: 15599 RVA: 0x0019FE90 File Offset: 0x0019E090
	public override AudioClip GetClip(int id)
	{
		return this.source1.clip;
	}

	// Token: 0x06003CF0 RID: 15600 RVA: 0x0019FE9D File Offset: 0x0019E09D
	public override void SetClip(int id, AudioClip clip)
	{
		if (this.source1.isPlaying)
		{
			return;
		}
		this.source1.clip = clip;
	}

	// Token: 0x06003CF1 RID: 15601 RVA: 0x0019FEB9 File Offset: 0x0019E0B9
	public override void SetSpatialBlend(float spatialBlend = 1f)
	{
		this.source1.spatialBlend = spatialBlend;
	}

	// Token: 0x06003CF2 RID: 15602 RVA: 0x0019FEC7 File Offset: 0x0019E0C7
	public override void Mute(bool muted)
	{
		this.source1.mute = muted;
	}

	// Token: 0x06003CF3 RID: 15603 RVA: 0x0019FED5 File Offset: 0x0019E0D5
	public override void SetMixerGroup(AudioMixerGroup mixerGroup)
	{
		this.source1.outputAudioMixerGroup = mixerGroup;
	}

	// Token: 0x06003CF4 RID: 15604 RVA: 0x003634B4 File Offset: 0x003616B4
	public override void PlayScheduled(double time)
	{
		base.PlayScheduled(time);
		this.PreOcclusionVolume = this.source1.volume;
		this.EndPlaybackTime = this.CalculateEndPlaybackTime(this.source1.clip, null, time - AudioSettings.dspTime);
		float volume = this.PreOcclusionVolume * base.OcclusionVolumeFactor;
		this.source1.volume = volume;
		this.source1.PlayScheduled(time);
	}

	// Token: 0x06003CF5 RID: 15605 RVA: 0x0019FEE3 File Offset: 0x0019E0E3
	public override void SetScheduledEndTime(double time)
	{
		this.source1.SetScheduledEndTime(time);
	}

	// Token: 0x06003CF6 RID: 15606 RVA: 0x0019FEF1 File Offset: 0x0019E0F1
	public override void SetPitch(float p)
	{
		this.source1.pitch = p;
	}

	// Token: 0x06003CF7 RID: 15607 RVA: 0x00363520 File Offset: 0x00361720
	public override void Play(AudioClip clip1, AudioClip clip2, float balance, float volume = 1f, bool forceStereo = false, bool oneShot = true)
	{
		if (!base.CanPlay)
		{
			return;
		}
		base.Play(clip1, clip2, balance, volume, forceStereo, oneShot);
		if (!oneShot && clip1 != null)
		{
			this.PreOcclusionVolume = base.BaseVolume * volume;
			this.UpdateSourceVolume(1f);
			this.source1.clip = clip1;
			this.source1.Play();
			return;
		}
		this.PreOcclusionVolume = base.BaseVolume;
		this.UpdateSourceVolume(1f);
		if (clip2 != null && clip1 != null)
		{
			this.source1.PlayOneShot(clip1, volume * balance);
			this.source1.PlayOneShot(clip2, volume * (1f - balance));
			return;
		}
		if (clip1 != null)
		{
			this.source1.PlayOneShot(clip1, volume);
			return;
		}
		if (clip2 != null)
		{
			this.source1.PlayOneShot(clip2, volume);
		}
	}

	// Token: 0x06003CF8 RID: 15608 RVA: 0x0019FEFF File Offset: 0x0019E0FF
	public override void Clear(float spatial = 1f, float pitch = 1f)
	{
		this.Loop = false;
		this.source1.clip = null;
		this.source1.spatialBlend = spatial;
		this.source1.pitch = pitch;
	}

	// Token: 0x06003CF9 RID: 15609 RVA: 0x0019FF2C File Offset: 0x0019E12C
	public override void Balance(float p)
	{
		Debug.LogWarning(string.Format("You can't balance SingleSource, cause it's single", Array.Empty<object>()));
	}

	// Token: 0x06003CFA RID: 15610 RVA: 0x0019FF42 File Offset: 0x0019E142
	public override void Enable(bool p0)
	{
		this.source1.enabled = p0;
	}

	// Token: 0x06003CFB RID: 15611 RVA: 0x0019FF50 File Offset: 0x0019E150
	public override void SetRolloff(float distance)
	{
		base.MaxDistance = distance;
		this.source1.maxDistance = base.MaxDistance * base.OcclusionRolloffScale;
	}

	// Token: 0x06003CFC RID: 15612 RVA: 0x0019FF71 File Offset: 0x0019E171
	public override void SetBaseVolume(float volume)
	{
		base.SetBaseVolume(volume);
		this.PreOcclusionVolume = base.BaseVolume;
		this.UpdateSourceVolume(1f);
	}
}
