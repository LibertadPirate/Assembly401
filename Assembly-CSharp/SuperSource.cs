using System;
using Audio.SpatialSystem;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000739 RID: 1849
public class SuperSource : BetterSource
{
	// Token: 0x170009A5 RID: 2469
	// (get) Token: 0x06003D2C RID: 15660 RVA: 0x001A013D File Offset: 0x0019E33D
	// (set) Token: 0x06003D2D RID: 15661 RVA: 0x00363D54 File Offset: 0x00361F54
	public override bool Loop
	{
		get
		{
			return this.source1.loop;
		}
		set
		{
			AudioSource source = this.source1;
			this.source2.loop = value;
			source.loop = value;
		}
	}

	// Token: 0x170009A6 RID: 2470
	// (get) Token: 0x06003D2E RID: 15662 RVA: 0x001A014A File Offset: 0x0019E34A
	// (set) Token: 0x06003D2F RID: 15663 RVA: 0x001A0152 File Offset: 0x0019E352
	public override bool EnableSpatialization
	{
		get
		{
			return base.EnableSpatialization;
		}
		set
		{
			if (this.baseSpatialAudioSource_0 != null)
			{
				this.baseSpatialAudioSource_0.EnableSpatialization = value;
			}
			base.EnableSpatialization = value;
		}
	}

	// Token: 0x170009A7 RID: 2471
	// (get) Token: 0x06003D30 RID: 15664 RVA: 0x001A0175 File Offset: 0x0019E375
	// (set) Token: 0x06003D31 RID: 15665 RVA: 0x001A0182 File Offset: 0x0019E382
	public override bool EnableReverb
	{
		get
		{
			return this.Spatializer.EnableReverb;
		}
		set
		{
			if (this.Spatializer == null)
			{
				return;
			}
			base.EnableReverb = value;
			this.baseSpatialAudioSource_0.EnableReverb = value;
		}
	}

	// Token: 0x170009A8 RID: 2472
	// (get) Token: 0x06003D32 RID: 15666 RVA: 0x001A01A6 File Offset: 0x0019E3A6
	// (set) Token: 0x06003D33 RID: 15667 RVA: 0x001A01AE File Offset: 0x0019E3AE
	public override float ReverbSendDB
	{
		get
		{
			return base.ReverbSendDB;
		}
		set
		{
			if (this.Spatializer == null)
			{
				return;
			}
			base.ReverbSendDB = value;
			this.baseSpatialAudioSource_0.ReverbSendDB = value;
		}
	}

	// Token: 0x170009A9 RID: 2473
	// (get) Token: 0x06003D34 RID: 15668 RVA: 0x001A01D2 File Offset: 0x0019E3D2
	// (set) Token: 0x06003D35 RID: 15669 RVA: 0x001A01DF File Offset: 0x0019E3DF
	public override float EarlyReflectionsSendDB
	{
		get
		{
			return this.Spatializer.EarlyReflectionsSendDB;
		}
		set
		{
			if (this.Spatializer == null)
			{
				return;
			}
			base.EarlyReflectionsSendDB = value;
			this.baseSpatialAudioSource_0.EarlyReflectionsSendDB = value;
		}
	}

	// Token: 0x170009AA RID: 2474
	// (get) Token: 0x06003D36 RID: 15670 RVA: 0x001A0203 File Offset: 0x0019E403
	// (set) Token: 0x06003D37 RID: 15671 RVA: 0x001A0210 File Offset: 0x0019E410
	public override float ReverbReach
	{
		get
		{
			return this.Spatializer.ReverbReach;
		}
		set
		{
			if (this.Spatializer == null)
			{
				return;
			}
			base.ReverbReach = value;
			this.baseSpatialAudioSource_0.ReverbReach = value;
		}
	}

	// Token: 0x06003D38 RID: 15672 RVA: 0x001A0234 File Offset: 0x0019E434
	public override AudioClip GetClip(int id)
	{
		if (id != 0)
		{
			return this.source2.clip;
		}
		return this.source1.clip;
	}

	// Token: 0x06003D39 RID: 15673 RVA: 0x00363D7C File Offset: 0x00361F7C
	public override void SetClip(int id, AudioClip clip)
	{
		AudioSource audioSource = (id == 0) ? this.source1 : this.source2;
		if (audioSource.isPlaying)
		{
			return;
		}
		audioSource.clip = clip;
	}

	// Token: 0x06003D3A RID: 15674 RVA: 0x00363DAC File Offset: 0x00361FAC
	public override void SetMixerGroup(AudioMixerGroup mixerGroup)
	{
		AudioSource source = this.source1;
		this.source2.outputAudioMixerGroup = mixerGroup;
		source.outputAudioMixerGroup = mixerGroup;
	}

	// Token: 0x06003D3B RID: 15675 RVA: 0x001A0250 File Offset: 0x0019E450
	public override void SetBaseVolume(float volume)
	{
		base.SetBaseVolume(volume);
		this.Balance(base.BaseVolume);
		this.UpdateSourceVolume(1f);
	}

	// Token: 0x06003D3C RID: 15676 RVA: 0x00363DD4 File Offset: 0x00361FD4
	public override void UpdateSourceVolume(float speed = 1f)
	{
		base.UpdateSourceVolume(speed);
		float b = this.float_0 * base.OcclusionVolumeFactor * base.FadeFactor;
		this.source2.volume = Mathf.Clamp01(Mathf.Lerp(this.source2.volume, b, speed));
	}

	// Token: 0x06003D3D RID: 15677 RVA: 0x00363E20 File Offset: 0x00362020
	public override void Init()
	{
		this.source1 = base.GetComponent<AudioSource>();
		this.source2 = this.method_11();
		this.source2.spatialBlend = this.source1.spatialBlend;
		this.source2.SetCustomCurve(AudioSourceCurveType.Spread, this.source1.GetCustomCurve(AudioSourceCurveType.Spread));
		this.source2.rolloffMode = this.source1.rolloffMode;
		this.source2.SetCustomCurve(AudioSourceCurveType.CustomRolloff, this.source1.GetCustomCurve(AudioSourceCurveType.CustomRolloff));
		this.source2.maxDistance = this.source1.maxDistance;
		this.source2.minDistance = this.source1.minDistance;
		this.source2.outputAudioMixerGroup = this.source1.outputAudioMixerGroup;
		this.baseSpatialAudioSource_0 = this.method_10();
		base.Init();
	}

	// Token: 0x06003D3E RID: 15678 RVA: 0x001A0270 File Offset: 0x0019E470
	public override void SetActive(bool active)
	{
		this.source2.enabled = active;
		base.SetActive(active);
	}

	// Token: 0x06003D3F RID: 15679 RVA: 0x00363EF8 File Offset: 0x003620F8
	public override void SetSpatialBlend(float spatialBlend = 1f)
	{
		AudioSource source = this.source1;
		this.source2.spatialBlend = spatialBlend;
		source.spatialBlend = spatialBlend;
	}

	// Token: 0x06003D40 RID: 15680 RVA: 0x00363F20 File Offset: 0x00362120
	public override void Mute(bool muted)
	{
		AudioSource source = this.source1;
		this.source2.mute = muted;
		source.mute = muted;
	}

	// Token: 0x06003D41 RID: 15681 RVA: 0x00363F48 File Offset: 0x00362148
	public override void PlayScheduled(double time)
	{
		base.PlayScheduled(time);
		this.EndPlaybackTime = this.CalculateEndPlaybackTime(this.source1.clip, this.source2.clip, time - AudioSettings.dspTime);
		this.PreOcclusionVolume = this.source1.volume;
		this.float_0 = this.source2.volume;
		this.UpdateSourceVolume(1f);
		if (this.source1.clip != null)
		{
			this.source1.PlayScheduled(time);
		}
		if (this.source2.clip != null)
		{
			this.source2.PlayScheduled(time);
		}
	}

	// Token: 0x06003D42 RID: 15682 RVA: 0x001A0285 File Offset: 0x0019E485
	public override void SetScheduledEndTime(double time)
	{
		this.source1.SetScheduledEndTime(time);
		this.source2.SetScheduledEndTime(time);
	}

	// Token: 0x06003D43 RID: 15683 RVA: 0x00363FF0 File Offset: 0x003621F0
	public override void SetPitch(float p)
	{
		AudioSource source = this.source1;
		this.source2.pitch = p;
		source.pitch = p;
	}

	// Token: 0x06003D44 RID: 15684 RVA: 0x001A029F File Offset: 0x0019E49F
	public override float GetPitch(int clipIndex)
	{
		if (clipIndex != 0)
		{
			return this.source2.pitch;
		}
		return this.source1.pitch;
	}

	// Token: 0x06003D45 RID: 15685 RVA: 0x00364018 File Offset: 0x00362218
	public override void Play(AudioClip clip1, AudioClip clip2, float balance, float volume = 1f, bool forceStereo = false, bool oneShot = true)
	{
		if (!base.CanPlay)
		{
			return;
		}
		base.Play(clip1, clip2, balance, volume, forceStereo, oneShot);
		float num = base.BaseVolume * volume;
		this.PreOcclusionVolume = num * balance;
		this.float_0 = num * (1f - balance);
		this.UpdateSourceVolume(1f);
		this.source1.clip = clip1;
		this.source1.Play();
		if (clip2 != null)
		{
			this.source2.clip = clip2;
			this.source2.Play();
		}
	}

	// Token: 0x06003D46 RID: 15686 RVA: 0x001A02BB File Offset: 0x0019E4BB
	public override void OnStop()
	{
		this.EndPlaybackTime = AudioSettings.dspTime;
		if (this.source2 != null)
		{
			this.source2.Stop();
			this.source2.clip = null;
		}
		base.OnStop();
	}

	// Token: 0x06003D47 RID: 15687 RVA: 0x003640A4 File Offset: 0x003622A4
	public override void Clear(float spatial = 1f, float pitch = 1f)
	{
		this.Loop = false;
		this.source1.clip = (this.source2.clip = null);
		AudioSource source = this.source1;
		this.source2.spatialBlend = spatial;
		source.spatialBlend = spatial;
		this.SetPitch(pitch);
	}

	// Token: 0x06003D48 RID: 15688 RVA: 0x001A02F3 File Offset: 0x0019E4F3
	public override void SetPriority(int priority)
	{
		base.SetPriority(priority);
		this.source2.priority = priority;
	}

	// Token: 0x06003D49 RID: 15689 RVA: 0x001A0308 File Offset: 0x0019E508
	public override void Balance(float p)
	{
		this.PreOcclusionVolume = p;
		this.float_0 = 1f - p;
	}

	// Token: 0x06003D4A RID: 15690 RVA: 0x003640F4 File Offset: 0x003622F4
	public override void Enable(bool p0)
	{
		Behaviour source = this.source1;
		this.source2.enabled = p0;
		source.enabled = p0;
	}

	// Token: 0x06003D4B RID: 15691 RVA: 0x0036411C File Offset: 0x0036231C
	public override void SetRolloff(float distance)
	{
		base.MaxDistance = distance;
		this.source1.maxDistance = (this.source2.maxDistance = base.MaxDistance * base.OcclusionRolloffScale);
	}

	// Token: 0x06003D4C RID: 15692 RVA: 0x001A031E File Offset: 0x0019E51E
	public BaseSpatialAudioSource method_10()
	{
		return base.transform.GetChild(0).GetComponent<BaseSpatialAudioSource>();
	}

	// Token: 0x06003D4D RID: 15693 RVA: 0x001A0331 File Offset: 0x0019E531
	public AudioSource method_11()
	{
		return base.transform.GetChild(0).GetComponent<AudioSource>();
	}

	// Token: 0x0400323F RID: 12863
	public AudioSource source2;

	// Token: 0x04003240 RID: 12864
	private BaseSpatialAudioSource baseSpatialAudioSource_0;

	// Token: 0x04003241 RID: 12865
	private float float_0 = 1f;
}
