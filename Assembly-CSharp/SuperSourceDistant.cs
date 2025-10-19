using System;
using Audio.SpatialSystem;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x0200073A RID: 1850
public class SuperSourceDistant : BetterSource
{
	// Token: 0x170009AB RID: 2475
	// (get) Token: 0x06003D4F RID: 15695 RVA: 0x001A0357 File Offset: 0x0019E557
	// (set) Token: 0x06003D50 RID: 15696 RVA: 0x00364158 File Offset: 0x00362358
	public override bool Loop
	{
		get
		{
			return this.source1.loop;
		}
		set
		{
			AudioSource source = this.source1;
			this.audioSource_0.loop = value;
			source.loop = value;
		}
	}

	// Token: 0x170009AC RID: 2476
	// (get) Token: 0x06003D51 RID: 15697 RVA: 0x001A0364 File Offset: 0x0019E564
	// (set) Token: 0x06003D52 RID: 15698 RVA: 0x001A036C File Offset: 0x0019E56C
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

	// Token: 0x170009AD RID: 2477
	// (get) Token: 0x06003D53 RID: 15699 RVA: 0x001A038F File Offset: 0x0019E58F
	// (set) Token: 0x06003D54 RID: 15700 RVA: 0x001A039C File Offset: 0x0019E59C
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

	// Token: 0x170009AE RID: 2478
	// (get) Token: 0x06003D55 RID: 15701 RVA: 0x001A03C0 File Offset: 0x0019E5C0
	// (set) Token: 0x06003D56 RID: 15702 RVA: 0x001A03C8 File Offset: 0x0019E5C8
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

	// Token: 0x170009AF RID: 2479
	// (get) Token: 0x06003D57 RID: 15703 RVA: 0x001A03EC File Offset: 0x0019E5EC
	// (set) Token: 0x06003D58 RID: 15704 RVA: 0x001A03F9 File Offset: 0x0019E5F9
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

	// Token: 0x170009B0 RID: 2480
	// (get) Token: 0x06003D59 RID: 15705 RVA: 0x001A041D File Offset: 0x0019E61D
	// (set) Token: 0x06003D5A RID: 15706 RVA: 0x001A042A File Offset: 0x0019E62A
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

	// Token: 0x06003D5B RID: 15707 RVA: 0x001A044E File Offset: 0x0019E64E
	public override void PlayScheduled(double time)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003D5C RID: 15708 RVA: 0x001A0455 File Offset: 0x0019E655
	public override void SetScheduledEndTime(double time)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003D5D RID: 15709 RVA: 0x001A045C File Offset: 0x0019E65C
	public override AudioClip GetClip(int id)
	{
		if (id != 0)
		{
			return this.audioSource_0.clip;
		}
		return this.source1.clip;
	}

	// Token: 0x06003D5E RID: 15710 RVA: 0x00364180 File Offset: 0x00362380
	public override void SetClip(int id, AudioClip clip)
	{
		AudioSource audioSource = (id == 0) ? this.source1 : this.audioSource_0;
		if (audioSource.isPlaying)
		{
			return;
		}
		audioSource.clip = clip;
	}

	// Token: 0x06003D5F RID: 15711 RVA: 0x001A0478 File Offset: 0x0019E678
	public void Start()
	{
		this.Init();
	}

	// Token: 0x06003D60 RID: 15712 RVA: 0x003641B0 File Offset: 0x003623B0
	public override void Init()
	{
		this.source1 = base.GetComponent<AudioSource>();
		this.audioSource_0 = this.method_12();
		this.audioSource_0.spatialBlend = this.source1.spatialBlend;
		this.audioSource_0.spread = this.source1.spread;
		this.audioSource_0.rolloffMode = this.source1.rolloffMode;
		this.audioSource_0.maxDistance = this.source1.maxDistance;
		this.audioSource_0.minDistance = this.source1.minDistance;
		this.audioSource_0.outputAudioMixerGroup = this.source1.outputAudioMixerGroup;
		this.baseSpatialAudioSource_0 = this.method_11();
		base.Init();
	}

	// Token: 0x06003D61 RID: 15713 RVA: 0x001A0480 File Offset: 0x0019E680
	public override void SetActive(bool active)
	{
		this.audioSource_0.enabled = active;
		base.SetActive(active);
	}

	// Token: 0x06003D62 RID: 15714 RVA: 0x0036426C File Offset: 0x0036246C
	public override void SetPitch(float p)
	{
		AudioSource source = this.source1;
		this.audioSource_0.pitch = p;
		source.pitch = p;
	}

	// Token: 0x06003D63 RID: 15715 RVA: 0x00364294 File Offset: 0x00362494
	public override void SetSpatialBlend(float spatialBlend = 1f)
	{
		AudioSource source = this.source1;
		this.audioSource_0.spatialBlend = spatialBlend;
		source.spatialBlend = spatialBlend;
	}

	// Token: 0x06003D64 RID: 15716 RVA: 0x003642BC File Offset: 0x003624BC
	public override void Mute(bool muted)
	{
		AudioSource source = this.source1;
		this.audioSource_0.mute = muted;
		source.mute = muted;
	}

	// Token: 0x06003D65 RID: 15717 RVA: 0x003642E4 File Offset: 0x003624E4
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
		this.method_10(this.source1, clip1);
		this.method_10(this.audioSource_0, clip2);
		this.EndPlaybackTime = this.CalculateEndPlaybackTime(clip1, clip2, (double)this.Delay);
	}

	// Token: 0x06003D66 RID: 15718 RVA: 0x001A0495 File Offset: 0x0019E695
	public void method_10(AudioSource source, AudioClip clip)
	{
		if (clip == null)
		{
			return;
		}
		source.enabled = true;
		source.clip = clip;
		source.spatialBlend = this.SpatialBlend;
		source.PlayDelayed(this.Delay);
	}

	// Token: 0x06003D67 RID: 15719 RVA: 0x001A04C1 File Offset: 0x0019E6C1
	public override void OnStop()
	{
		this.EndPlaybackTime = AudioSettings.dspTime;
		if (this.audioSource_0 != null)
		{
			this.audioSource_0.Stop();
			this.audioSource_0.clip = null;
		}
		base.OnStop();
	}

	// Token: 0x06003D68 RID: 15720 RVA: 0x00364368 File Offset: 0x00362568
	public override void Clear(float spatial = 1f, float pitch = 1f)
	{
		this.Loop = false;
		this.source1.clip = (this.audioSource_0.clip = null);
		this.SetPitch(pitch);
		AudioSource source = this.source1;
		this.audioSource_0.spatialBlend = spatial;
		source.spatialBlend = spatial;
	}

	// Token: 0x06003D69 RID: 15721 RVA: 0x001A04F9 File Offset: 0x0019E6F9
	public override void Balance(float p)
	{
		this.PreOcclusionVolume = p;
		this.float_0 = 1f - p;
	}

	// Token: 0x06003D6A RID: 15722 RVA: 0x003643B8 File Offset: 0x003625B8
	public override void Enable(bool p0)
	{
		Behaviour source = this.source1;
		this.audioSource_0.enabled = p0;
		source.enabled = p0;
	}

	// Token: 0x06003D6B RID: 15723 RVA: 0x003643E0 File Offset: 0x003625E0
	public override void SetRolloff(float distance)
	{
		base.MaxDistance = distance;
		this.source1.maxDistance = (this.audioSource_0.maxDistance = base.MaxDistance * base.OcclusionRolloffScale);
	}

	// Token: 0x06003D6C RID: 15724 RVA: 0x0036441C File Offset: 0x0036261C
	public override void SetMixerGroup(AudioMixerGroup mixerGroup)
	{
		AudioSource source = this.source1;
		this.audioSource_0.outputAudioMixerGroup = mixerGroup;
		source.outputAudioMixerGroup = mixerGroup;
	}

	// Token: 0x06003D6D RID: 15725 RVA: 0x001A050F File Offset: 0x0019E70F
	public override void SetBaseVolume(float volume)
	{
		base.SetBaseVolume(volume);
		this.Balance(base.BaseVolume);
		this.UpdateSourceVolume(1f);
	}

	// Token: 0x06003D6E RID: 15726 RVA: 0x00364444 File Offset: 0x00362644
	public override void UpdateSourceVolume(float speed = 1f)
	{
		base.UpdateSourceVolume(speed);
		float b = this.float_0 * base.OcclusionVolumeFactor * base.FadeFactor;
		this.audioSource_0.volume = Mathf.Clamp01(Mathf.Lerp(this.audioSource_0.volume, b, speed));
	}

	// Token: 0x06003D6F RID: 15727 RVA: 0x001A052F File Offset: 0x0019E72F
	public override float GetPitch(int clipIndex)
	{
		if (clipIndex != 0)
		{
			return this.audioSource_0.pitch;
		}
		return this.source1.pitch;
	}

	// Token: 0x06003D70 RID: 15728 RVA: 0x001A054B File Offset: 0x0019E74B
	public BaseSpatialAudioSource method_11()
	{
		return base.transform.GetChild(0).GetComponent<BaseSpatialAudioSource>();
	}

	// Token: 0x06003D71 RID: 15729 RVA: 0x001A055E File Offset: 0x0019E75E
	public AudioSource method_12()
	{
		return base.transform.GetChild(0).GetComponent<AudioSource>();
	}

	// Token: 0x04003242 RID: 12866
	public float Delay;

	// Token: 0x04003243 RID: 12867
	public float SpatialBlend = 1f;

	// Token: 0x04003244 RID: 12868
	private AudioSource audioSource_0;

	// Token: 0x04003245 RID: 12869
	private BaseSpatialAudioSource baseSpatialAudioSource_0;

	// Token: 0x04003246 RID: 12870
	private double double_0;

	// Token: 0x04003247 RID: 12871
	private float float_0;
}
