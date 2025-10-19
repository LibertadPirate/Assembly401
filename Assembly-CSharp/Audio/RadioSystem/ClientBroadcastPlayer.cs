using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Audio.AudioCulling;
using CommonAssets.Scripts.Audio.RadioSystem;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.RadioSystem
{
	// Token: 0x02000A63 RID: 2659
	public class ClientBroadcastPlayer : MonoBehaviour, GInterface80, GInterface94
	{
		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x0600558F RID: 21903 RVA: 0x001B152D File Offset: 0x001AF72D
		public ERadioStation RadioStation
		{
			get
			{
				return this._radioStation;
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06005590 RID: 21904 RVA: 0x001B1535 File Offset: 0x001AF735
		// (set) Token: 0x06005591 RID: 21905 RVA: 0x001B153D File Offset: 0x001AF73D
		public EAudibleState CurrentAudibleState { get; set; } = EAudibleState.Unmute;

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06005592 RID: 21906 RVA: 0x001B1546 File Offset: 0x001AF746
		public Vector3 CurrentPosition
		{
			get
			{
				return this.transform_0.position;
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06005593 RID: 21907 RVA: 0x001B1553 File Offset: 0x001AF753
		// (set) Token: 0x06005594 RID: 21908 RVA: 0x001B155B File Offset: 0x001AF75B
		public float SqrMaxDistance { get; set; }

		// Token: 0x14000100 RID: 256
		// (add) Token: 0x06005595 RID: 21909 RVA: 0x003DCE84 File Offset: 0x003DB084
		// (remove) Token: 0x06005596 RID: 21910 RVA: 0x003DCEBC File Offset: 0x003DB0BC
		public event Action<EAudibleState> AudibleStateChanged
		{
			[CompilerGenerated]
			add
			{
				Action<EAudibleState> action = this.action_0;
				Action<EAudibleState> action2;
				do
				{
					action2 = action;
					Action<EAudibleState> value2 = (Action<EAudibleState>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EAudibleState>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EAudibleState> action = this.action_0;
				Action<EAudibleState> action2;
				do
				{
					action2 = action;
					Action<EAudibleState> value2 = (Action<EAudibleState>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EAudibleState>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06005597 RID: 21911 RVA: 0x003DCEF4 File Offset: 0x003DB0F4
		public virtual void Initialize()
		{
			if (this.bool_0)
			{
				return;
			}
			this.SetupSource(this._sourceA);
			this.SetupSource(this._sourceB);
			this.gclass1186_0 = new GClass1186(this._sourceA, this._sourceB);
			this.transform_0 = base.transform;
			this.SqrMaxDistance = this._maxDistance * this._maxDistance;
			this.bool_0 = true;
		}

		// Token: 0x06005598 RID: 21912 RVA: 0x001B1564 File Offset: 0x001AF764
		public void OnEnable()
		{
			Action<EAudibleState> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.CurrentAudibleState);
		}

		// Token: 0x06005599 RID: 21913 RVA: 0x001B157C File Offset: 0x001AF77C
		public void OnDisable()
		{
			Action<EAudibleState> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.CurrentAudibleState);
		}

		// Token: 0x0600559A RID: 21914 RVA: 0x003DCF60 File Offset: 0x003DB160
		public void SyncBroadcast(AudioClip clip, double time = 0.0, float crossfadeDuration = 1f)
		{
			if (!this.bool_0 || this.CurrentAudibleState == EAudibleState.Mute || !base.gameObject.activeInHierarchy)
			{
				return;
			}
			if (!this.method_0(clip.GetHashCode(), (float)time))
			{
				return;
			}
			crossfadeDuration = this.method_1(clip, crossfadeDuration);
			this.gclass1186_0.Stop();
			this.gclass1186_0.MixSource.Stop();
			this.gclass1186_0.MixSource.clip = clip;
			this.gclass1186_0.MixSource.time = (float)time;
			this.gclass1186_0.MixSource.Play();
			this.gclass1186_0.StartCrossfade(crossfadeDuration, 1f, this.gclass1186_0.CurrentSource.volume, this._volume, false, null);
		}

		// Token: 0x0600559B RID: 21915 RVA: 0x003DD028 File Offset: 0x003DB228
		public bool method_0(int newClipHashcode, float time)
		{
			AudioClip clip = this.gclass1186_0.CurrentSource.clip;
			return this.gclass1186_0.IsCrossfadeStarted || clip == null || clip.GetHashCode() != newClipHashcode || Mathf.Abs(this.gclass1186_0.CurrentSource.time - time) >= 0.05f;
		}

		// Token: 0x0600559C RID: 21916 RVA: 0x001B1594 File Offset: 0x001AF794
		public void Stop()
		{
			this.gclass1186_0.Stop();
			this._sourceA.Stop();
			this._sourceB.Stop();
		}

		// Token: 0x0600559D RID: 21917 RVA: 0x003DD08C File Offset: 0x003DB28C
		public void Mute(bool value)
		{
			AudioSource sourceB = this._sourceB;
			this._sourceA.mute = value;
			sourceB.mute = value;
		}

		// Token: 0x0600559E RID: 21918 RVA: 0x001B15B7 File Offset: 0x001AF7B7
		public void ChangeStation(ERadioStation station)
		{
			this._radioStation = station;
		}

		// Token: 0x0600559F RID: 21919 RVA: 0x003DD0B4 File Offset: 0x003DB2B4
		public virtual void ChangeAudibleState(EAudibleState state)
		{
			if (this.CurrentAudibleState == state)
			{
				return;
			}
			if (state == EAudibleState.Mute)
			{
				this.Stop();
				this._sourceA.enabled = false;
				this._sourceB.enabled = false;
			}
			else if (state == EAudibleState.Unmute)
			{
				this._sourceA.enabled = true;
				this._sourceB.enabled = true;
			}
			this.CurrentAudibleState = state;
			Action<EAudibleState> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(state);
		}

		// Token: 0x060055A0 RID: 21920 RVA: 0x003DD124 File Offset: 0x003DB324
		public virtual void SetupSource(AudioSource source)
		{
			source.playOnAwake = false;
			source.loop = false;
			source.outputAudioMixerGroup = this._mixerGroup;
			source.rolloffMode = AudioRolloffMode.Custom;
			source.SetCustomCurve(AudioSourceCurveType.Spread, this._spreadCurve);
			source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, this._rolloffCurve);
			source.minDistance = this._minDistance;
			source.maxDistance = this._maxDistance;
		}

		// Token: 0x060055A1 RID: 21921 RVA: 0x001B15C0 File Offset: 0x001AF7C0
		public float method_1(AudioClip clip, float targetCrossfadeDuration)
		{
			if (clip.length >= targetCrossfadeDuration)
			{
				return targetCrossfadeDuration;
			}
			return clip.length / 3f;
		}

		// Token: 0x04004B78 RID: 19320
		private const float float_0 = 0.05f;

		// Token: 0x04004B79 RID: 19321
		[Space]
		[SerializeField]
		private ERadioStation _radioStation;

		// Token: 0x04004B7A RID: 19322
		[SerializeField]
		protected AudioSource _sourceA;

		// Token: 0x04004B7B RID: 19323
		[SerializeField]
		protected AudioSource _sourceB;

		// Token: 0x04004B7C RID: 19324
		[SerializeField]
		private AudioMixerGroup _mixerGroup;

		// Token: 0x04004B7D RID: 19325
		[SerializeField]
		private AnimationCurve _spreadCurve;

		// Token: 0x04004B7E RID: 19326
		[SerializeField]
		private AnimationCurve _rolloffCurve;

		// Token: 0x04004B7F RID: 19327
		[SerializeField]
		private float _volume = 1f;

		// Token: 0x04004B80 RID: 19328
		[SerializeField]
		private float _minDistance = 3f;

		// Token: 0x04004B81 RID: 19329
		[SerializeField]
		private float _maxDistance = 30f;

		// Token: 0x04004B82 RID: 19330
		private GClass1186 gclass1186_0;

		// Token: 0x04004B83 RID: 19331
		private Transform transform_0;

		// Token: 0x04004B84 RID: 19332
		private bool bool_0;

		// Token: 0x04004B85 RID: 19333
		[CompilerGenerated]
		private EAudibleState eaudibleState_0;

		// Token: 0x04004B86 RID: 19334
		[CompilerGenerated]
		private float float_1;

		// Token: 0x04004B87 RID: 19335
		[CompilerGenerated]
		private Action<EAudibleState> action_0;
	}
}
