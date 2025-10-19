using System;
using System.Diagnostics;
using Audio.SpatialSystem;
using EFT;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000725 RID: 1829
public abstract class BetterSource : MonoBehaviour, GClass952.GInterface48, GInterface88, GInterface78
{
	// Token: 0x17000981 RID: 2433
	// (get) Token: 0x06003C3F RID: 15423 RVA: 0x0019F78B File Offset: 0x0019D98B
	// (set) Token: 0x06003C40 RID: 15424 RVA: 0x0019F793 File Offset: 0x0019D993
	public float OcclusionVolumeFactor { get; set; } = 1f;

	// Token: 0x17000982 RID: 2434
	// (get) Token: 0x06003C41 RID: 15425 RVA: 0x0019F79C File Offset: 0x0019D99C
	// (set) Token: 0x06003C42 RID: 15426 RVA: 0x0019F7A4 File Offset: 0x0019D9A4
	public AudioGroupOcclusionSettings SpatialSettings { get; set; }

	// Token: 0x17000983 RID: 2435
	// (get) Token: 0x06003C43 RID: 15427 RVA: 0x0019F7AD File Offset: 0x0019D9AD
	// (set) Token: 0x06003C44 RID: 15428 RVA: 0x0019F7B5 File Offset: 0x0019D9B5
	public float OcclusionRolloffScale { get; set; } = 1f;

	// Token: 0x17000984 RID: 2436
	// (get) Token: 0x06003C45 RID: 15429 RVA: 0x0019F7BE File Offset: 0x0019D9BE
	// (set) Token: 0x06003C46 RID: 15430 RVA: 0x0019F7C6 File Offset: 0x0019D9C6
	public bool IsActive { get; set; }

	// Token: 0x17000985 RID: 2437
	// (get) Token: 0x06003C47 RID: 15431 RVA: 0x0019F7CF File Offset: 0x0019D9CF
	// (set) Token: 0x06003C48 RID: 15432 RVA: 0x0019F7D7 File Offset: 0x0019D9D7
	public float FadeFactor { get; set; } = 1f;

	// Token: 0x17000986 RID: 2438
	// (get) Token: 0x06003C49 RID: 15433 RVA: 0x0019F7E0 File Offset: 0x0019D9E0
	// (set) Token: 0x06003C4A RID: 15434 RVA: 0x0019F7ED File Offset: 0x0019D9ED
	public Vector3 Position
	{
		get
		{
			return this._transform.position;
		}
		set
		{
			this._transform.position = value;
		}
	}

	// Token: 0x17000987 RID: 2439
	// (get) Token: 0x06003C4B RID: 15435 RVA: 0x0019F7FB File Offset: 0x0019D9FB
	// (set) Token: 0x06003C4C RID: 15436 RVA: 0x0019F808 File Offset: 0x0019DA08
	public Vector3 LocalPosition
	{
		get
		{
			return this._transform.localPosition;
		}
		set
		{
			this._transform.localPosition = value;
		}
	}

	// Token: 0x17000988 RID: 2440
	// (get) Token: 0x06003C4D RID: 15437 RVA: 0x0019F816 File Offset: 0x0019DA16
	// (set) Token: 0x06003C4E RID: 15438 RVA: 0x0019F81E File Offset: 0x0019DA1E
	public float MaxDistance { get; set; }

	// Token: 0x17000989 RID: 2441
	// (get) Token: 0x06003C4F RID: 15439 RVA: 0x0019F827 File Offset: 0x0019DA27
	// (set) Token: 0x06003C50 RID: 15440 RVA: 0x0019F82F File Offset: 0x0019DA2F
	public bool UpdateVolume { get; set; } = true;

	// Token: 0x140000BB RID: 187
	// (add) Token: 0x06003C51 RID: 15441 RVA: 0x00361B78 File Offset: 0x0035FD78
	// (remove) Token: 0x06003C52 RID: 15442 RVA: 0x00361BB0 File Offset: 0x0035FDB0
	public event Action<BetterSource> OnReleased;

	// Token: 0x140000BC RID: 188
	// (add) Token: 0x06003C53 RID: 15443 RVA: 0x00361BE8 File Offset: 0x0035FDE8
	// (remove) Token: 0x06003C54 RID: 15444 RVA: 0x00361C20 File Offset: 0x0035FE20
	public event Action OnPlayed;

	// Token: 0x1700098A RID: 2442
	// (get) Token: 0x06003C55 RID: 15445 RVA: 0x0019F838 File Offset: 0x0019DA38
	// (set) Token: 0x06003C56 RID: 15446 RVA: 0x0019F845 File Offset: 0x0019DA45
	public virtual bool EnableSpatialization
	{
		get
		{
			return this.Spatializer.EnableSpatialization;
		}
		set
		{
			this.Spatializer.EnableSpatialization = value;
		}
	}

	// Token: 0x1700098B RID: 2443
	// (get) Token: 0x06003C57 RID: 15447 RVA: 0x0019F853 File Offset: 0x0019DA53
	// (set) Token: 0x06003C58 RID: 15448 RVA: 0x0019F860 File Offset: 0x0019DA60
	public virtual float HrtfIntensity
	{
		get
		{
			return this.Spatializer.HrtfIntensity;
		}
		set
		{
			this.Spatializer.HrtfIntensity = value;
		}
	}

	// Token: 0x1700098C RID: 2444
	// (get) Token: 0x06003C59 RID: 15449 RVA: 0x0019F86E File Offset: 0x0019DA6E
	// (set) Token: 0x06003C5A RID: 15450 RVA: 0x0019F87B File Offset: 0x0019DA7B
	public virtual float DirectivityIntensity
	{
		get
		{
			return this.Spatializer.DirectivityIntensity;
		}
		set
		{
			this.Spatializer.DirectivityIntensity = value;
		}
	}

	// Token: 0x1700098D RID: 2445
	// (get) Token: 0x06003C5B RID: 15451 RVA: 0x0019F889 File Offset: 0x0019DA89
	public bool CanPlay
	{
		get
		{
			return this.source1.enabled && base.gameObject.activeInHierarchy && !this.source1.mute;
		}
	}

	// Token: 0x1700098E RID: 2446
	// (get) Token: 0x06003C5C RID: 15452 RVA: 0x0019F8B5 File Offset: 0x0019DAB5
	// (set) Token: 0x06003C5D RID: 15453 RVA: 0x0019F8BD File Offset: 0x0019DABD
	public float BaseVolume { get; set; }

	// Token: 0x1700098F RID: 2447
	// (get) Token: 0x06003C5E RID: 15454 RVA: 0x0019F8C6 File Offset: 0x0019DAC6
	// (set) Token: 0x06003C5F RID: 15455 RVA: 0x0019F8D3 File Offset: 0x0019DAD3
	public virtual bool EnableReverb
	{
		get
		{
			return this.Spatializer.EnableReverb;
		}
		set
		{
			this.Spatializer.EnableReverb = value;
		}
	}

	// Token: 0x17000990 RID: 2448
	// (get) Token: 0x06003C60 RID: 15456 RVA: 0x0019F8E1 File Offset: 0x0019DAE1
	// (set) Token: 0x06003C61 RID: 15457 RVA: 0x0019F8EE File Offset: 0x0019DAEE
	public bool EnableDirectSound
	{
		get
		{
			return this.Spatializer.EnableDirectSound;
		}
		set
		{
			this.Spatializer.EnableDirectSound = value;
		}
	}

	// Token: 0x17000991 RID: 2449
	// (get) Token: 0x06003C62 RID: 15458 RVA: 0x0019F8FC File Offset: 0x0019DAFC
	// (set) Token: 0x06003C63 RID: 15459 RVA: 0x0019F909 File Offset: 0x0019DB09
	public virtual float ReverbSendDB
	{
		get
		{
			return this.Spatializer.ReverbSendDB;
		}
		set
		{
			this.Spatializer.ReverbSendDB = value;
		}
	}

	// Token: 0x17000992 RID: 2450
	// (get) Token: 0x06003C64 RID: 15460 RVA: 0x0019F917 File Offset: 0x0019DB17
	// (set) Token: 0x06003C65 RID: 15461 RVA: 0x0019F924 File Offset: 0x0019DB24
	public virtual float EarlyReflectionsSendDB
	{
		get
		{
			return this.Spatializer.EarlyReflectionsSendDB;
		}
		set
		{
			this.Spatializer.EarlyReflectionsSendDB = value;
		}
	}

	// Token: 0x17000993 RID: 2451
	// (get) Token: 0x06003C66 RID: 15462 RVA: 0x0019F932 File Offset: 0x0019DB32
	// (set) Token: 0x06003C67 RID: 15463 RVA: 0x0019F93F File Offset: 0x0019DB3F
	public virtual float ReverbReach
	{
		get
		{
			return this.Spatializer.ReverbReach;
		}
		set
		{
			this.Spatializer.ReverbReach = value;
		}
	}

	// Token: 0x06003C68 RID: 15464
	public abstract AudioClip GetClip(int id);

	// Token: 0x06003C69 RID: 15465
	public abstract void SetClip(int id, AudioClip clip);

	// Token: 0x06003C6A RID: 15466 RVA: 0x0019F94D File Offset: 0x0019DB4D
	public virtual void UpdateParameters()
	{
		this.Spatializer.UpdateParameters();
	}

	// Token: 0x06003C6B RID: 15467 RVA: 0x00361C58 File Offset: 0x0035FE58
	public virtual void ResetFilters()
	{
		GInterface84[] audioFilters = this._audioFilters;
		for (int i = 0; i < audioFilters.Length; i++)
		{
			audioFilters[i].ResetValues();
		}
	}

	// Token: 0x06003C6C RID: 15468 RVA: 0x00361C84 File Offset: 0x0035FE84
	public void EnabledEQ(bool targetState)
	{
		GInterface84[] audioFilters = this._audioFilters;
		for (int i = 0; i < audioFilters.Length; i++)
		{
			audioFilters[i].SetActive(targetState);
		}
	}

	// Token: 0x06003C6D RID: 15469 RVA: 0x00361CB0 File Offset: 0x0035FEB0
	public virtual void SetLowPassFilterParameters(float cutoffFreq = 1600f, float targetQ = 1f, bool applyImmediately = false)
	{
		if (!this.IncludedInOcclusionProcess)
		{
			return;
		}
		GInterface84[] audioFilters = this._audioFilters;
		for (int i = 0; i < audioFilters.Length; i++)
		{
			audioFilters[i].SetTargetLowPassSettings(cutoffFreq, targetQ, applyImmediately);
		}
	}

	// Token: 0x06003C6E RID: 15470 RVA: 0x00361CE8 File Offset: 0x0035FEE8
	public virtual void SetHighPassFilterParameters(float cutoffFreq = 100f, float targetQ = 1f, bool applyImmediately = false)
	{
		if (!this.IncludedInOcclusionProcess)
		{
			return;
		}
		GInterface84[] audioFilters = this._audioFilters;
		for (int i = 0; i < audioFilters.Length; i++)
		{
			audioFilters[i].SetTargetHighPassSettings(cutoffFreq, targetQ, applyImmediately);
		}
	}

	// Token: 0x06003C6F RID: 15471 RVA: 0x00361D20 File Offset: 0x0035FF20
	public virtual void EnableStereo(bool stereo = false)
	{
		this._forceStereo = stereo;
		float spatialBlend = stereo ? 0f : this.Preset.SpatialBlend;
		bool enabledSpat = !stereo && this.Preset.DirectBinaural && this.Preset.SteamSpatialize;
		this.SetSpatialBlend(spatialBlend);
		this.RefreshSpatialization(enabledSpat);
	}

	// Token: 0x06003C70 RID: 15472
	public abstract void SetSpatialBlend(float spatialBlend = 1f);

	// Token: 0x06003C71 RID: 15473
	public abstract void Mute(bool muted);

	// Token: 0x06003C72 RID: 15474 RVA: 0x0019F95A File Offset: 0x0019DB5A
	public void IncludeInOcclusionProcess(bool included)
	{
		this.IncludedInOcclusionProcess = included;
	}

	// Token: 0x06003C73 RID: 15475 RVA: 0x0019F963 File Offset: 0x0019DB63
	public virtual void SetOcclusionVolumeFactor(float value)
	{
		if (!this.IncludedInOcclusionProcess)
		{
			return;
		}
		this.OcclusionVolumeFactor = Mathf.Clamp01(value);
	}

	// Token: 0x06003C74 RID: 15476 RVA: 0x0019F97A File Offset: 0x0019DB7A
	public void SetOcclusionRolloffScale(float value)
	{
		if (!this.IncludedInOcclusionProcess)
		{
			this.OcclusionRolloffScale = 1f;
			return;
		}
		this.OcclusionRolloffScale = Mathf.Clamp01(value);
		this.SetRolloff(this.MaxDistance);
	}

	// Token: 0x06003C75 RID: 15477 RVA: 0x0019F9A8 File Offset: 0x0019DBA8
	public void ResetOcclusion()
	{
		this.SetOcclusionVolumeFactor(1f);
		this.ResetFilters();
	}

	// Token: 0x06003C76 RID: 15478 RVA: 0x00361D78 File Offset: 0x0035FF78
	public virtual void Release()
	{
		this.Stop(0f);
		this.SetBaseVolume(1f);
		this.PlayBackState = BetterSource.EPlayBackState.Released;
		Action<BetterSource> onReleased = this.OnReleased;
		if (onReleased != null)
		{
			onReleased(this);
		}
		this.IncludeInOcclusionProcess(true);
		this.ResetOcclusion();
		this._forceStereo = false;
		this.Mute(false);
		this.RefreshSpatialization(this.Preset.SteamSpatialize && this.Preset.DirectBinaural);
		this.StopTrackingPosition();
		this.UpdateVolume = true;
		this.FadeFactor = 1f;
		this._lastPlayingClipName = "";
		BetterSource.GInterface35 releaseListener = this.ReleaseListener;
		if (releaseListener == null)
		{
			return;
		}
		releaseListener.Release(this);
	}

	// Token: 0x06003C77 RID: 15479 RVA: 0x0019F9BB File Offset: 0x0019DBBB
	public void Awake()
	{
		this.PlayBackState = BetterSource.EPlayBackState.Stopped;
		this._transform = base.transform;
		this.OnAwake();
	}

	// Token: 0x06003C78 RID: 15480 RVA: 0x0019F9D6 File Offset: 0x0019DBD6
	public virtual void OnAwake()
	{
		this._unsubOnDestroy = (Action)Delegate.Combine(this._unsubOnDestroy, GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3572>(new Action<GClass3572>(this.method_9)));
	}

	// Token: 0x06003C79 RID: 15481 RVA: 0x0019FA04 File Offset: 0x0019DC04
	public void OnEnable()
	{
		if (this.Initialized)
		{
			this.method_6();
		}
	}

	// Token: 0x06003C7A RID: 15482 RVA: 0x0019FA14 File Offset: 0x0019DC14
	public virtual void PlayScheduled(double time)
	{
		this.method_8();
		this.CheckBinauralAllowed();
		this.RefreshSpatialization(this.Preset.SteamSpatialize && this.Preset.DirectBinaural);
		this.PlayBackState = BetterSource.EPlayBackState.Playing;
	}

	// Token: 0x06003C7B RID: 15483
	public abstract void SetScheduledEndTime(double time);

	// Token: 0x17000994 RID: 2452
	// (get) Token: 0x06003C7D RID: 15485
	// (set) Token: 0x06003C7C RID: 15484
	public abstract bool Loop { get; set; }

	// Token: 0x06003C7E RID: 15486
	public abstract void SetPitch(float p);

	// Token: 0x06003C7F RID: 15487 RVA: 0x00361E24 File Offset: 0x00360024
	public virtual void Init()
	{
		this._transform = base.transform;
		this._audioFilters = base.GetComponentsInChildren<GInterface84>();
		this._updatedComps = base.GetComponentsInChildren<GInterface69>();
		BaseSpatialAudioSource baseSpatialAudioSource;
		this.Spatializer = (base.gameObject.TryGetComponent<BaseSpatialAudioSource>(out baseSpatialAudioSource) ? baseSpatialAudioSource : base.gameObject.AddComponent<FakeSpatialAudioSource>());
		this.Initialized = true;
	}

	// Token: 0x06003C80 RID: 15488 RVA: 0x00361E80 File Offset: 0x00360080
	public virtual void SetActive(bool active)
	{
		if (this.IsActive == active)
		{
			return;
		}
		this.source1.enabled = active;
		GInterface69[] updatedComps = this._updatedComps;
		for (int i = 0; i < updatedComps.Length; i++)
		{
			updatedComps[i].SetActive(active);
		}
		base.enabled = active;
		if (active)
		{
			this.method_6();
			this.ManualUpdate();
		}
		else
		{
			this.Stop(0f);
			this.method_7();
			this.ResetOcclusion();
			this.PlayBackState = BetterSource.EPlayBackState.Stopped;
		}
		this.IsActive = active;
	}

	// Token: 0x06003C81 RID: 15489 RVA: 0x0019FA4A File Offset: 0x0019DC4A
	public void EnabledUpdate(bool targetState)
	{
		if (this._needUpdate == targetState)
		{
			return;
		}
		this._needUpdate = targetState;
		if (this.IsActive)
		{
			if (targetState)
			{
				this.method_6();
				return;
			}
			this.method_7();
		}
	}

	// Token: 0x06003C82 RID: 15490 RVA: 0x00361F00 File Offset: 0x00360100
	public virtual void Play(AudioClip clip1, AudioClip clip2, float balance, float volume = 1f, bool forceStereo = false, bool oneShot = true)
	{
		this._lastPlayingClipName = ((clip1 == null) ? "" : clip1.name);
		this.EndPlaybackTime = this.CalculateEndPlaybackTime(clip1, clip2, 0.0);
		this.PlayBackState = BetterSource.EPlayBackState.Playing;
		Action onPlayed = this.OnPlayed;
		if (onPlayed != null)
		{
			onPlayed();
		}
		this._forceStereo = forceStereo;
		this.method_8();
		this.CheckBinauralAllowed();
	}

	// Token: 0x06003C83 RID: 15491
	public abstract void Clear(float spatial = 1f, float pitch = 1f);

	// Token: 0x06003C84 RID: 15492
	public abstract void Balance(float p);

	// Token: 0x06003C85 RID: 15493
	public abstract void Enable(bool p0);

	// Token: 0x06003C86 RID: 15494
	public abstract void SetRolloff(float distance);

	// Token: 0x06003C87 RID: 15495
	public abstract void SetMixerGroup(AudioMixerGroup mixerGroup);

	// Token: 0x06003C88 RID: 15496 RVA: 0x00361F6C File Offset: 0x0036016C
	public bool VolumeFadeOut(float time, Action onDone = null)
	{
		if (!this.Initialized)
		{
			GClass722.Instance.LogWarn(base.gameObject.name + " is not initialized, can't start fade out", Array.Empty<object>());
			return false;
		}
		if (!this.IsActive || !base.gameObject.activeInHierarchy)
		{
			this.method_3();
			return false;
		}
		if (this._isFading)
		{
			return false;
		}
		this._isFading = true;
		this._audioFader.Reset();
		this._audioFader.FadeTo(1f, 0f);
		this._audioFader.FadeTo(0f, time);
		this.FadeFactor = 1f;
		this._fadeOnDone = onDone;
		this.method_4();
		return true;
	}

	// Token: 0x06003C89 RID: 15497 RVA: 0x00362020 File Offset: 0x00360220
	public bool VolumeFadeIn(float time, Action onDone = null)
	{
		if (!this.Initialized)
		{
			GClass722.Instance.LogWarn(base.gameObject.name + " is not initialized, can't start fade in", Array.Empty<object>());
			return false;
		}
		if (!this.IsActive || !base.gameObject.activeInHierarchy)
		{
			this.method_3();
			return false;
		}
		if (this._isFading)
		{
			return false;
		}
		this._isFading = true;
		this._audioFader.Reset();
		this._audioFader.FadeTo(1f, time);
		this.FadeFactor = 0f;
		this.UpdateSourceVolume(1f);
		this._fadeOnDone = onDone;
		this.method_4();
		return true;
	}

	// Token: 0x06003C8A RID: 15498 RVA: 0x003620CC File Offset: 0x003602CC
	public virtual void UpdateSourceVolume(float speed = 1f)
	{
		float b = this.PreOcclusionVolume * this.OcclusionVolumeFactor * this.FadeFactor;
		this.source1.volume = Mathf.Clamp01(Mathf.Lerp(this.source1.volume, b, speed));
	}

	// Token: 0x06003C8B RID: 15499 RVA: 0x00362110 File Offset: 0x00360310
	public virtual void EnabledHighPassFilter(bool enabledFilter)
	{
		GInterface84[] audioFilters = this._audioFilters;
		for (int i = 0; i < audioFilters.Length; i++)
		{
			audioFilters[i].SetActiveHighPass(enabledFilter);
		}
	}

	// Token: 0x06003C8C RID: 15500 RVA: 0x0036213C File Offset: 0x0036033C
	public virtual void EnabledLowPassFilter(bool enabledFilter)
	{
		GInterface84[] audioFilters = this._audioFilters;
		for (int i = 0; i < audioFilters.Length; i++)
		{
			audioFilters[i].SetActiveLowPass(enabledFilter);
		}
	}

	// Token: 0x06003C8D RID: 15501 RVA: 0x0019FA75 File Offset: 0x0019DC75
	public virtual void SetBaseVolume(float volume)
	{
		volume *= this.Preset.OverallVolume;
		this.BaseVolume = volume;
	}

	// Token: 0x06003C8E RID: 15502 RVA: 0x0019FA8F File Offset: 0x0019DC8F
	public virtual void SetPriority(int priority)
	{
		this.source1.priority = priority;
	}

	// Token: 0x06003C8F RID: 15503 RVA: 0x00362168 File Offset: 0x00360368
	public virtual void SetPreset(AudioGroupPreset preset)
	{
		this.Preset = preset;
		this.SpatialSettings = preset.occlusionSettings;
		GInterface84[] audioFilters = this._audioFilters;
		for (int i = 0; i < audioFilters.Length; i++)
		{
			audioFilters[i].Init();
		}
		this._sqrEnableBinauralDist = preset.EnableBinauralDist * preset.EnableBinauralDist;
	}

	// Token: 0x06003C90 RID: 15504 RVA: 0x0019FA9D File Offset: 0x0019DC9D
	public void SetParent(Transform parent, bool worldPositionStay = true)
	{
		base.gameObject.transform.SetParent(parent, worldPositionStay);
	}

	// Token: 0x06003C91 RID: 15505 RVA: 0x0019FAB1 File Offset: 0x0019DCB1
	public void StartTrackingPosition(Transform tracker, Vector3 positionOffset = default(Vector3))
	{
		this._transformTracker.StartTracking(tracker, positionOffset);
		this.method_0();
	}

	// Token: 0x06003C92 RID: 15506 RVA: 0x0019FAC6 File Offset: 0x0019DCC6
	public void StopTrackingPosition()
	{
		this._transformTracker.StopTracking();
	}

	// Token: 0x06003C93 RID: 15507 RVA: 0x0019FAD3 File Offset: 0x0019DCD3
	public void Stop(float fadeSec = 0f)
	{
		if (fadeSec > 0f && this.VolumeFadeOut(fadeSec, new Action(this.OnStop)))
		{
			return;
		}
		this.OnStop();
	}

	// Token: 0x06003C94 RID: 15508 RVA: 0x0019FAFA File Offset: 0x0019DCFA
	public virtual void OnStop()
	{
		this.method_3();
		this.source1.Stop();
		this.source1.clip = null;
		this.PlayBackState = BetterSource.EPlayBackState.Stopped;
	}

	// Token: 0x06003C95 RID: 15509 RVA: 0x0019FB20 File Offset: 0x0019DD20
	public virtual void RefreshSpatialization(bool enabledSpat)
	{
		this.EnableSpatialization = enabledSpat;
	}

	// Token: 0x06003C96 RID: 15510 RVA: 0x003621B8 File Offset: 0x003603B8
	[Conditional("UNITY_EDITOR")]
	public void CheckIfClipLoaded(AudioClip clip)
	{
		if (clip != null && clip.loadState != AudioDataLoadState.Loaded && clip.preloadAudioData)
		{
			UnityEngine.Debug.LogWarning("Clip " + clip.name + " trying to load during AudioSource.Play with state " + clip.loadState.ToString());
		}
	}

	// Token: 0x06003C97 RID: 15511 RVA: 0x0019FB29 File Offset: 0x0019DD29
	public virtual float GetPitch(int clipIndex)
	{
		return this.source1.pitch;
	}

	// Token: 0x06003C98 RID: 15512 RVA: 0x00362210 File Offset: 0x00360410
	public virtual double CalculateEndPlaybackTime(AudioClip clip1, AudioClip clip2, double delay = 0.0)
	{
		float pitch = this.GetPitch(0);
		float pitch2 = this.GetPitch(1);
		float a = (clip1 != null) ? (clip1.length / pitch) : 0f;
		float b = (clip2 != null) ? (clip2.length / pitch2) : 0f;
		float num = Mathf.Max(a, b);
		return AudioSettings.dspTime + (double)num + delay;
	}

	// Token: 0x06003C99 RID: 15513 RVA: 0x00362270 File Offset: 0x00360470
	public void ManualUpdate()
	{
		if (this.source1.enabled && base.gameObject.activeInHierarchy)
		{
			this.method_0();
			GInterface69[] updatedComps = this._updatedComps;
			for (int i = 0; i < updatedComps.Length; i++)
			{
				updatedComps[i].ManualUpdate();
			}
			if (this.checkEveryFrame || this.PlayBackState == BetterSource.EPlayBackState.Playing)
			{
				this.CheckBinauralAllowed();
				if (this.UpdateVolume && this.IncludedInOcclusionProcess && !this._forceStereo)
				{
					this.UpdateSourceVolume(10f * Time.deltaTime);
				}
			}
			this.method_1();
			if (this.PlayBackState != BetterSource.EPlayBackState.Playing)
			{
				this._lastPlayingClipName = string.Empty;
			}
			return;
		}
	}

	// Token: 0x06003C9A RID: 15514 RVA: 0x0019FB36 File Offset: 0x0019DD36
	public void method_0()
	{
		if (this._transformTracker.IsPositionTracked)
		{
			this._transformTracker.UpdatePosition();
			this.Position = this._transformTracker.Position;
		}
	}

	// Token: 0x06003C9B RID: 15515 RVA: 0x00362318 File Offset: 0x00360518
	public void method_1()
	{
		if (this.PlayBackState == BetterSource.EPlayBackState.Playing && AudioSettings.dspTime > this.EndPlaybackTime && !this.source1.isPlaying)
		{
			this.PlayBackState = BetterSource.EPlayBackState.Stopped;
			return;
		}
		if (this.PlayBackState != BetterSource.EPlayBackState.Playing && this.source1.isPlaying)
		{
			this.PlayBackState = BetterSource.EPlayBackState.Playing;
		}
	}

	// Token: 0x06003C9C RID: 15516 RVA: 0x0036236C File Offset: 0x0036056C
	public virtual void CheckBinauralAllowed()
	{
		if (this._forceStereo)
		{
			if (this.EnableSpatialization)
			{
				this.RefreshSpatialization(false);
			}
			return;
		}
		if (this.Preset.DirectBinaural && this.Preset.DisableBinauralByDist)
		{
			CameraClass instance = CameraClass.Instance;
			float num = instance.SqrDistance(this.Position);
			bool enabledSpat = num > this._sqrEnableBinauralDist;
			bool flag = num < 2.25f;
			if (flag)
			{
				enabledSpat = false;
			}
			if (!flag && instance.Camera != null)
			{
				Transform transform = instance.Camera.transform;
				Vector3 forward = transform.forward;
				Vector3 vector = this.Position - transform.position;
				float num2 = Vector2.SignedAngle(new Vector2(forward.x, forward.z), new Vector2(vector.x, vector.z));
				if (num2 > 90f || num2 < -90f)
				{
					enabledSpat = true;
				}
				if (Mathf.Abs(num2) < this.Preset.AngleToAllowBinaural)
				{
					enabledSpat = false;
				}
				if (Mathf.Abs(transform.position.y - this.Position.y) > this.Preset.HeightDiffToAllowBinaural)
				{
					enabledSpat = true;
				}
			}
			this.RefreshSpatialization(enabledSpat);
			return;
		}
	}

	// Token: 0x06003C9D RID: 15517 RVA: 0x003624A0 File Offset: 0x003606A0
	public void method_2()
	{
		this._audioFader.Tick(Time.deltaTime);
		this.FadeFactor = this._audioFader.Volume;
		this.UpdateSourceVolume(1f);
		if (Mathf.Abs(this.FadeFactor - this._audioFader.EndVolume) < 0.001f)
		{
			this.method_3();
		}
	}

	// Token: 0x06003C9E RID: 15518 RVA: 0x0019FB61 File Offset: 0x0019DD61
	public void method_3()
	{
		if (this._isFading)
		{
			this.method_5();
			this._isFading = false;
			Action fadeOnDone = this._fadeOnDone;
			if (fadeOnDone != null)
			{
				fadeOnDone();
			}
			this.FadeFactor = 1f;
		}
		this._fadeOnDone = null;
	}

	// Token: 0x06003C9F RID: 15519 RVA: 0x00362500 File Offset: 0x00360700
	public void method_4()
	{
		if (this._isFadingSubscribe)
		{
			return;
		}
		StaticManager instance = StaticManager.Instance;
		if (instance != null)
		{
			instance.StaticUpdate += this.method_2;
			this._isFadingSubscribe = true;
		}
	}

	// Token: 0x06003CA0 RID: 15520 RVA: 0x00362540 File Offset: 0x00360740
	public void method_5()
	{
		if (!this._isFadingSubscribe)
		{
			return;
		}
		StaticManager instance = StaticManager.Instance;
		if (instance != null)
		{
			instance.StaticUpdate -= this.method_2;
		}
		this._isFadingSubscribe = false;
	}

	// Token: 0x06003CA1 RID: 15521 RVA: 0x0019FB9B File Offset: 0x0019DD9B
	public void OnDisable()
	{
		this.method_7();
		this.method_3();
	}

	// Token: 0x06003CA2 RID: 15522 RVA: 0x0019FBA9 File Offset: 0x0019DDA9
	public void OnDestroy()
	{
		this.StopTrackingPosition();
		this.SetActive(false);
		Action unsubOnDestroy = this._unsubOnDestroy;
		if (unsubOnDestroy != null)
		{
			unsubOnDestroy();
		}
		this._unsubOnDestroy = null;
	}

	// Token: 0x06003CA3 RID: 15523 RVA: 0x00362580 File Offset: 0x00360780
	public void method_6()
	{
		if (this._needUpdate && !this._isSubscribed)
		{
			StaticManager instance = StaticManager.Instance;
			if (instance != null)
			{
				instance.StaticUpdate += this.ManualUpdate;
			}
			this._isSubscribed = true;
			return;
		}
	}

	// Token: 0x06003CA4 RID: 15524 RVA: 0x003625C8 File Offset: 0x003607C8
	public void method_7()
	{
		if (!this._isSubscribed)
		{
			return;
		}
		StaticManager instance = StaticManager.Instance;
		if (instance != null)
		{
			instance.StaticUpdate -= this.ManualUpdate;
		}
		this._isSubscribed = false;
	}

	// Token: 0x06003CA5 RID: 15525 RVA: 0x0019FBD0 File Offset: 0x0019DDD0
	public void method_8()
	{
	}

	// Token: 0x06003CA6 RID: 15526 RVA: 0x0019FBD2 File Offset: 0x0019DDD2
	public void method_9(GClass3572 metaXRPluginErrorEvent)
	{
		if (string.IsNullOrEmpty(this._lastPlayingClipName))
		{
			return;
		}
		GClass722.Instance.LogWarn("reverb plugin error playing sound: " + this._lastPlayingClipName, Array.Empty<object>());
	}

	// Token: 0x06003CA7 RID: 15527 RVA: 0x00362608 File Offset: 0x00360808
	public BetterSource()
	{
	}

	// Token: 0x040031BB RID: 12731
	private const float SQR_TOO_CLOSE_FOR_BINAURAL = 2.25f;

	// Token: 0x040031BC RID: 12732
	private const float VOLUME_UPDATE_SPEED = 10f;

	// Token: 0x040031BD RID: 12733
	public AudioSource source1;

	// Token: 0x040031BE RID: 12734
	protected double EndPlaybackTime;

	// Token: 0x040031BF RID: 12735
	protected AudioGroupPreset Preset;

	// Token: 0x040031C0 RID: 12736
	private Transform _transform;

	// Token: 0x040031C1 RID: 12737
	private bool _forceStereo;

	// Token: 0x040031C2 RID: 12738
	protected bool IncludedInOcclusionProcess = true;

	// Token: 0x040031C3 RID: 12739
	protected BaseSpatialAudioSource Spatializer;

	// Token: 0x040031C4 RID: 12740
	protected float PreOcclusionVolume = 1f;

	// Token: 0x040031C5 RID: 12741
	protected bool Initialized;

	// Token: 0x040031C6 RID: 12742
	public bool checkEveryFrame;

	// Token: 0x040031C7 RID: 12743
	private readonly GInterface72 _transformTracker = new GClass1111();

	// Token: 0x040031C8 RID: 12744
	private Action _unsubOnDestroy;

	// Token: 0x040031C9 RID: 12745
	private string _lastPlayingClipName = string.Empty;

	// Token: 0x040031CA RID: 12746
	private GInterface84[] _audioFilters = Array.Empty<GInterface84>();

	// Token: 0x040031CB RID: 12747
	private GInterface69[] _updatedComps = Array.Empty<GInterface69>();

	// Token: 0x040031CC RID: 12748
	private bool _needUpdate = true;

	// Token: 0x040031CD RID: 12749
	private bool _isSubscribed;

	// Token: 0x040031CE RID: 12750
	private float _sqrEnableBinauralDist;

	// Token: 0x040031CF RID: 12751
	private readonly GClass1178 _audioFader = new GClass1178();

	// Token: 0x040031D0 RID: 12752
	private bool _isFading;

	// Token: 0x040031D1 RID: 12753
	private bool _isFadingSubscribe;

	// Token: 0x040031D2 RID: 12754
	private Action _fadeOnDone;

	// Token: 0x040031D3 RID: 12755
	public BetterSource.EPlayBackState PlayBackState = BetterSource.EPlayBackState.Released;

	// Token: 0x040031D4 RID: 12756
	public BetterSource.GInterface35 ReleaseListener;

	// Token: 0x0200247E RID: 9342
	public enum EPlayBackState
	{
		// Token: 0x0400D822 RID: 55330
		Playing,
		// Token: 0x0400D823 RID: 55331
		Stopped,
		// Token: 0x0400D824 RID: 55332
		Released
	}

	// Token: 0x0200247F RID: 9343
	public interface GInterface35
	{
		// Token: 0x0601144D RID: 70733
		void Release(BetterSource source);
	}
}
