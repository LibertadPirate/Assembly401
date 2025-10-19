using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B22 RID: 2850
	[RequireComponent(typeof(AudioSource))]
	public abstract class BaseAmbientSoundPlayer : MonoBehaviour, ISoundPlayer
	{
		// Token: 0x14000109 RID: 265
		// (add) Token: 0x06005A68 RID: 23144 RVA: 0x003EEA48 File Offset: 0x003ECC48
		// (remove) Token: 0x06005A69 RID: 23145 RVA: 0x003EEA80 File Offset: 0x003ECC80
		public event Action Stopped
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400010A RID: 266
		// (add) Token: 0x06005A6A RID: 23146 RVA: 0x003EEAB8 File Offset: 0x003ECCB8
		// (remove) Token: 0x06005A6B RID: 23147 RVA: 0x003EEAF0 File Offset: 0x003ECCF0
		public event Action Played
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400010B RID: 267
		// (add) Token: 0x06005A6C RID: 23148 RVA: 0x003EEB28 File Offset: 0x003ECD28
		// (remove) Token: 0x06005A6D RID: 23149 RVA: 0x003EEB60 File Offset: 0x003ECD60
		public event Action StartPlay
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06005A6E RID: 23150 RVA: 0x001B47DC File Offset: 0x001B29DC
		// (set) Token: 0x06005A6F RID: 23151 RVA: 0x001B47E9 File Offset: 0x001B29E9
		public Vector3 Position
		{
			get
			{
				return this.transform_0.position;
			}
			set
			{
				this.transform_0.position = value;
			}
		}

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06005A70 RID: 23152 RVA: 0x001B47F7 File Offset: 0x001B29F7
		// (set) Token: 0x06005A71 RID: 23153 RVA: 0x001B47FF File Offset: 0x001B29FF
		public bool IsPlaying { get; set; }

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06005A72 RID: 23154 RVA: 0x001B4808 File Offset: 0x001B2A08
		// (set) Token: 0x06005A73 RID: 23155 RVA: 0x001B4810 File Offset: 0x001B2A10
		public GClass1178 Fader { get; set; }

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06005A74 RID: 23156 RVA: 0x001B4819 File Offset: 0x001B2A19
		public AudioSource Source
		{
			get
			{
				if (this.audioSource_0 == null)
				{
					this.audioSource_0 = base.gameObject.GetOrAddComponent<AudioSource>();
				}
				return this.audioSource_0;
			}
		}

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06005A75 RID: 23157 RVA: 0x001B4840 File Offset: 0x001B2A40
		// (set) Token: 0x06005A76 RID: 23158 RVA: 0x001B4848 File Offset: 0x001B2A48
		public AudioClip EmptyClip { get; set; }

		// Token: 0x06005A77 RID: 23159
		public abstract AudioClip GetClip();

		// Token: 0x06005A78 RID: 23160 RVA: 0x001B4851 File Offset: 0x001B2A51
		public virtual float GetBaseVolume()
		{
			if (this._deltaVolume <= 0f)
			{
				return this._volume;
			}
			return this._volume + UnityEngine.Random.Range(-this._deltaVolume, 0f);
		}

		// Token: 0x06005A79 RID: 23161 RVA: 0x001B487F File Offset: 0x001B2A7F
		public virtual float GetPitch()
		{
			return UnityEngine.Random.Range(this._randomPitchRange.x, this._randomPitchRange.y);
		}

		// Token: 0x06005A7A RID: 23162 RVA: 0x001B489C File Offset: 0x001B2A9C
		public float method_0()
		{
			return UnityEngine.Random.Range(this._startPlayingDelay.x, this._startPlayingDelay.y);
		}

		// Token: 0x06005A7B RID: 23163 RVA: 0x001B48B9 File Offset: 0x001B2AB9
		public void SetMixerGroup(AudioMixerGroup group)
		{
			if (this.ForceSetMixerGroup && this._mixerGroup != null)
			{
				return;
			}
			this._mixerGroup = group;
			if (this.Source != null)
			{
				this.Source.outputAudioMixerGroup = group;
			}
		}

		// Token: 0x06005A7C RID: 23164 RVA: 0x003EEB98 File Offset: 0x003ECD98
		public virtual void Awake()
		{
			this.transform_0 = base.transform;
			this.IsPlaying = false;
			this.EmptyClip = GClass2313.CreateEmptyMonoClip();
			this.Fader = new GClass1178();
			this.Source.playOnAwake = false;
			this.Source.outputAudioMixerGroup = this._mixerGroup;
			this.Source.minDistance = this._minDistance;
			this.Source.maxDistance = this._maxDistance;
			this.Source.rolloffMode = AudioRolloffMode.Custom;
			this.Source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, this._rolloffCurve);
			this.UpdateSpread(this._spread);
			if (this._useCustomSpreadCurve)
			{
				this.Source.SetCustomCurve(AudioSourceCurveType.Spread, this._spreadCurve);
			}
			this.UpdateSpatialBlend(this._spatialBlend);
			this.bool_0 = true;
			if (this._playOnAwake)
			{
				this.Play();
			}
		}

		// Token: 0x06005A7D RID: 23165 RVA: 0x003EEC74 File Offset: 0x003ECE74
		public void Play()
		{
			this.TryStopCoroutine(ref this.coroutine_0);
			this.TryStopCoroutine(ref this.coroutine_1);
			if (!this.bool_0)
			{
				Debug.LogWarning(base.GetType().Name + " of object " + base.gameObject.name + " not initialized!");
				return;
			}
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			this.Fader.Reset();
			this.FadeIn(this._fadeInDurationSec);
			this.coroutine_0 = base.StartCoroutine(this.method_1());
			this.method_3();
		}

		// Token: 0x06005A7E RID: 23166 RVA: 0x001B48F3 File Offset: 0x001B2AF3
		public void FadeIn(float fadeInSec)
		{
			this.Fader.FadeTo(this.GetBaseVolume(), fadeInSec);
		}

		// Token: 0x06005A7F RID: 23167 RVA: 0x001B4907 File Offset: 0x001B2B07
		public void FadeOut(float fadeOutSec)
		{
			this.Fader.FadeTo(0f, fadeOutSec);
		}

		// Token: 0x06005A80 RID: 23168 RVA: 0x001B491A File Offset: 0x001B2B1A
		public IEnumerator method_1()
		{
			BaseAmbientSoundPlayer.Class815 @class = new BaseAmbientSoundPlayer.Class815(0);
			@class.baseAmbientSoundPlayer_0 = this;
			return @class;
		}

		// Token: 0x06005A81 RID: 23169 RVA: 0x001B4929 File Offset: 0x001B2B29
		public virtual void OnPlay(float dt)
		{
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06005A82 RID: 23170 RVA: 0x001B493B File Offset: 0x001B2B3B
		public virtual bool CanPlay()
		{
			return this.Source.enabled && this.Source.gameObject.activeInHierarchy;
		}

		// Token: 0x06005A83 RID: 23171 RVA: 0x001B495C File Offset: 0x001B2B5C
		public virtual void UpdateSpread(float value)
		{
			value = Mathf.Clamp01(value);
			if (this._useCustomSpreadCurve)
			{
				value = this._spreadCurve.Evaluate(value);
			}
			this.SetSpread(value);
		}

		// Token: 0x06005A84 RID: 23172 RVA: 0x003EED0C File Offset: 0x003ECF0C
		public virtual void SetSpread(float value)
		{
			this._spread = value;
			float spread = Mathf.Lerp(180f, 0f, value);
			this.Source.spread = spread;
		}

		// Token: 0x06005A85 RID: 23173 RVA: 0x001B4987 File Offset: 0x001B2B87
		public virtual void UpdateSpatialBlend(float value)
		{
			value = Mathf.Clamp01(value);
			this.Source.spatialBlend = value;
		}

		// Token: 0x06005A86 RID: 23174 RVA: 0x003EED40 File Offset: 0x003ECF40
		public virtual void Stop(bool force = false)
		{
			if (this.Source == null)
			{
				this.TryStopCoroutine(ref this.coroutine_0);
				this.TryStopCoroutine(ref this.coroutine_1);
				return;
			}
			this.FadeOut(this._fadeOutDurationSec);
			if (force)
			{
				this.OnStop();
				return;
			}
			this.TryStopCoroutine(ref this.coroutine_1);
			this.coroutine_1 = base.StartCoroutine(this.method_2(false));
		}

		// Token: 0x06005A87 RID: 23175 RVA: 0x001B499F File Offset: 0x001B2B9F
		public IEnumerator method_2(bool force = false)
		{
			while (this.Fader.Volume > this.Fader.EndVolume && !force)
			{
				yield return null;
			}
			this.OnStop();
			yield break;
		}

		// Token: 0x06005A88 RID: 23176 RVA: 0x003EEDAC File Offset: 0x003ECFAC
		public virtual void OnStop()
		{
			this.IsPlaying = false;
			this.TryStopCoroutine(ref this.coroutine_1);
			this.TryStopCoroutine(ref this.coroutine_0);
			this.Source.volume = this.Fader.EndVolume;
			this.Source.Stop();
			this.Source.clip = null;
			GClass1178 fader = this.Fader;
			if (fader != null)
			{
				fader.Reset();
			}
			this.method_4();
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06005A89 RID: 23177 RVA: 0x001B49B5 File Offset: 0x001B2BB5
		public void ScaleMaxDistance(float value)
		{
			this.Source.maxDistance = this._maxDistance + value;
		}

		// Token: 0x06005A8A RID: 23178 RVA: 0x001B49CA File Offset: 0x001B2BCA
		public void UpdateFadeOutTime(float value)
		{
			this._fadeOutDurationSec = Mathf.Clamp(value, 0f, value);
		}

		// Token: 0x06005A8B RID: 23179 RVA: 0x001B49DE File Offset: 0x001B2BDE
		public void method_3()
		{
			if (MonoBehaviourSingleton<AmbientAudioSystem>.Instantiated && this._spatialBlend > 0f)
			{
				MonoBehaviourSingleton<AmbientAudioSystem>.Instance.RegisterInAudioCulling(this.Source, this.Source.loop);
			}
		}

		// Token: 0x06005A8C RID: 23180 RVA: 0x001B4A0F File Offset: 0x001B2C0F
		public void method_4()
		{
			if (MonoBehaviourSingleton<AmbientAudioSystem>.Instantiated)
			{
				MonoBehaviourSingleton<AmbientAudioSystem>.Instance.RemoveFromAudioCulling(this.Source);
			}
		}

		// Token: 0x06005A8D RID: 23181 RVA: 0x001B4A28 File Offset: 0x001B2C28
		public virtual void OnDestroy()
		{
			this.Stop(true);
		}

		// Token: 0x06005A8E RID: 23182 RVA: 0x003EEE2C File Offset: 0x003ED02C
		public BaseAmbientSoundPlayer()
		{
		}

		// Token: 0x0400500C RID: 20492
		[Space]
		[SerializeField]
		[Range(0f, 1f)]
		private float _volume = 1f;

		// Token: 0x0400500D RID: 20493
		[SerializeField]
		[Range(0f, 1f)]
		private float _deltaVolume;

		// Token: 0x0400500E RID: 20494
		[SerializeField]
		private Vector2 _randomPitchRange = new Vector2(0.9f, 1.1f);

		// Token: 0x0400500F RID: 20495
		[SerializeField]
		private float _fadeInDurationSec;

		// Token: 0x04005010 RID: 20496
		[SerializeField]
		private float _fadeOutDurationSec;

		// Token: 0x04005011 RID: 20497
		[Space]
		[SerializeField]
		private AudioMixerGroup _mixerGroup;

		// Token: 0x04005012 RID: 20498
		[SerializeField]
		private bool ForceSetMixerGroup;

		// Token: 0x04005013 RID: 20499
		[Space]
		[SerializeField]
		private bool _playOnAwake;

		// Token: 0x04005014 RID: 20500
		[Header("Spatial Settings")]
		[Space]
		[SerializeField]
		[Range(0f, 1f)]
		private float _spread = 1f;

		// Token: 0x04005015 RID: 20501
		[SerializeField]
		[Range(0f, 1f)]
		private float _spatialBlend = 1f;

		// Token: 0x04005016 RID: 20502
		[SerializeField]
		private float _minDistance = 1f;

		// Token: 0x04005017 RID: 20503
		[SerializeField]
		private float _maxDistance = 30f;

		// Token: 0x04005018 RID: 20504
		[SerializeField]
		private AnimationCurve _rolloffCurve = AnimationCurve.Linear(1f, 1f, 0f, 0f);

		// Token: 0x04005019 RID: 20505
		[SerializeField]
		private Vector2 _startPlayingDelay = new Vector2(0f, 20f);

		// Token: 0x0400501A RID: 20506
		[SerializeField]
		private AnimationCurve _spreadCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		// Token: 0x0400501B RID: 20507
		[SerializeField]
		private bool _useCustomSpreadCurve;

		// Token: 0x0400501C RID: 20508
		private bool bool_0;

		// Token: 0x0400501D RID: 20509
		private Coroutine coroutine_0;

		// Token: 0x0400501E RID: 20510
		private Coroutine coroutine_1;

		// Token: 0x0400501F RID: 20511
		private AudioSource audioSource_0;

		// Token: 0x04005020 RID: 20512
		private Transform transform_0;

		// Token: 0x04005021 RID: 20513
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x04005022 RID: 20514
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x04005023 RID: 20515
		[CompilerGenerated]
		private Action action_2;

		// Token: 0x04005024 RID: 20516
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x04005025 RID: 20517
		[CompilerGenerated]
		private GClass1178 gclass1178_0;

		// Token: 0x04005026 RID: 20518
		[CompilerGenerated]
		private AudioClip audioClip_0;
	}
}
