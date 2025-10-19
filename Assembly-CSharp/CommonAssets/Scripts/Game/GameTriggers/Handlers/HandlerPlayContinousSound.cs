using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT;
using EFT.GameTriggers;
using UnityEngine;
using UnityEngine.Audio;

namespace CommonAssets.Scripts.Game.GameTriggers.Handlers
{
	// Token: 0x02000E47 RID: 3655
	public class HandlerPlayContinousSound : MonoBehaviour, GInterface457
	{
		// Token: 0x0600719E RID: 29086 RVA: 0x0044D584 File Offset: 0x0044B784
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._playTriggerId, new Action<TriggerEvent>(this.method_4));
			GClass3592.Instance.Subscribe(this._stopTriggerId, new Action<TriggerEvent>(this.method_5));
			this.transform_0 = Singleton<AudioListenerConsistencyManager>.Instance.transform;
			this.vector3_0 = this.transform_0.position;
		}

		// Token: 0x0600719F RID: 29087 RVA: 0x001C442E File Offset: 0x001C262E
		public IEnumerator method_0()
		{
			HandlerPlayContinousSound.Class997 @class = new HandlerPlayContinousSound.Class997(0);
			@class.handlerPlayContinousSound_0 = this;
			return @class;
		}

		// Token: 0x060071A0 RID: 29088 RVA: 0x001C443D File Offset: 0x001C263D
		public void method_1()
		{
			this.method_3();
			this.bool_0 = true;
			this.coroutine_0 = base.StartCoroutine(this.method_0());
		}

		// Token: 0x060071A1 RID: 29089 RVA: 0x0044D5EC File Offset: 0x0044B7EC
		public void method_2(HandlerPlayContinousSound.PlaySoundBankConfig soundBankConfig)
		{
			AudioClip audioClip = soundBankConfig.SoundBank.PickSingleClip(0);
			if (audioClip == null)
			{
				return;
			}
			Vector3 position = base.transform.position;
			if (this._overrideSoundPosition != null)
			{
				position = this._overrideSoundPosition.position;
			}
			BetterSource source;
			if (MonoBehaviourSingleton<BetterAudio>.Instance.TryPlayAtPoint(out source, position, audioClip, soundBankConfig.GroupType, soundBankConfig.RollOff, soundBankConfig.Volume, EOcclusionTest.None, soundBankConfig.MixerGroup, !soundBankConfig.IsForceStereo, true, true, true))
			{
				this.betterSource_0 = source;
				this.betterSource_0.SetPitch(soundBankConfig.Pitch);
				this.betterSource_0.SetBaseVolume(soundBankConfig.Volume);
				if (soundBankConfig.OcclusionTest != EOcclusionTest.None && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
				{
					MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(base.gameObject, source, soundBankConfig.OcclusionTest, 30000f, Vector3.up, true);
				}
			}
		}

		// Token: 0x060071A2 RID: 29090 RVA: 0x0044D6C8 File Offset: 0x0044B8C8
		public void method_3()
		{
			this.bool_0 = false;
			this.TryStopCoroutine(ref this.coroutine_0);
			if (this.betterSource_0 == null)
			{
				return;
			}
			this.betterSource_0.Stop(0f);
			this.betterSource_0.Loop = false;
			this.betterSource_0.Release();
		}

		// Token: 0x060071A3 RID: 29091 RVA: 0x001C445E File Offset: 0x001C265E
		public void OnDisable()
		{
			this.method_3();
		}

		// Token: 0x060071A4 RID: 29092 RVA: 0x001C4466 File Offset: 0x001C2666
		public void OnDestroy()
		{
			this.method_3();
		}

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x060071A5 RID: 29093 RVA: 0x001C446E File Offset: 0x001C266E
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield return this._playTriggerId;
				yield return this._stopTriggerId;
				yield break;
			}
		}

		// Token: 0x060071A6 RID: 29094 RVA: 0x0044D720 File Offset: 0x0044B920
		public bool TryRenameId(string oldId, string newId)
		{
			if (string.IsNullOrEmpty(oldId))
			{
				return false;
			}
			if (string.IsNullOrEmpty(newId))
			{
				return false;
			}
			if (this._playTriggerId.Equals(oldId))
			{
				this._playTriggerId = newId;
				return true;
			}
			if (this._stopTriggerId.Equals(oldId))
			{
				this._stopTriggerId = newId;
				return true;
			}
			return false;
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x060071A7 RID: 29095 RVA: 0x001C447E File Offset: 0x001C267E
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x060071A8 RID: 29096 RVA: 0x001C4487 File Offset: 0x001C2687
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x060071A9 RID: 29097 RVA: 0x001C448F File Offset: 0x001C268F
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060071AB RID: 29099 RVA: 0x001C44AC File Offset: 0x001C26AC
		[CompilerGenerated]
		public void method_4(TriggerEvent _)
		{
			this.method_1();
		}

		// Token: 0x060071AC RID: 29100 RVA: 0x001C44B4 File Offset: 0x001C26B4
		[CompilerGenerated]
		public void method_5(TriggerEvent _)
		{
			this.method_3();
		}

		// Token: 0x04006259 RID: 25177
		[SerializeField]
		private string _playTriggerId;

		// Token: 0x0400625A RID: 25178
		[SerializeField]
		private string _stopTriggerId;

		// Token: 0x0400625B RID: 25179
		[SerializeField]
		private HandlerPlayContinousSound.PlaySoundBankConfig _soundsConfig;

		// Token: 0x0400625C RID: 25180
		[SerializeField]
		private Transform _overrideSoundPosition;

		// Token: 0x0400625D RID: 25181
		[SerializeField]
		private float _playingCooldown = 1f;

		// Token: 0x0400625E RID: 25182
		[SerializeField]
		private bool _trackListenerPosChange = true;

		// Token: 0x0400625F RID: 25183
		private BetterSource betterSource_0;

		// Token: 0x04006260 RID: 25184
		private float float_0;

		// Token: 0x04006261 RID: 25185
		private Coroutine coroutine_0;

		// Token: 0x04006262 RID: 25186
		private bool bool_0;

		// Token: 0x04006263 RID: 25187
		private Transform transform_0;

		// Token: 0x04006264 RID: 25188
		private Vector3 vector3_0;

		// Token: 0x0200281E RID: 10270
		[Serializable]
		public struct PlaySoundBankConfig
		{
			// Token: 0x0400E746 RID: 59206
			public SoundBank SoundBank;

			// Token: 0x0400E747 RID: 59207
			[Range(0f, 1f)]
			public float Volume;

			// Token: 0x0400E748 RID: 59208
			public BetterAudio.AudioSourceGroupType GroupType;

			// Token: 0x0400E749 RID: 59209
			public int RollOff;

			// Token: 0x0400E74A RID: 59210
			public float Pitch;

			// Token: 0x0400E74B RID: 59211
			public bool IsForceStereo;

			// Token: 0x0400E74C RID: 59212
			public EOcclusionTest OcclusionTest;

			// Token: 0x0400E74D RID: 59213
			public AudioMixerGroup MixerGroup;
		}
	}
}
