using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT.GameTriggers
{
	// Token: 0x02001BF3 RID: 7155
	public class HandlerPlaySoundAdvanced : MonoBehaviour, GInterface457
	{
		// Token: 0x0600D8F6 RID: 55542 RVA: 0x00207BF2 File Offset: 0x00205DF2
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._playTriggerId, delegate(TriggerEvent _)
			{
				this.PlaySound();
			});
			GClass3592.Instance.Subscribe(this._stopTriggerId, delegate(TriggerEvent _)
			{
				this.StopSound();
			});
		}

		// Token: 0x0600D8F7 RID: 55543 RVA: 0x0057C4F4 File Offset: 0x0057A6F4
		public void PlaySound()
		{
			if (this._soundsPool.Length < 1)
			{
				return;
			}
			if (this._playOnce && this._isPlayed)
			{
				return;
			}
			HandlerPlaySoundAdvanced.PlaySoundConfig soundConfig = this._soundsPool[UnityEngine.Random.Range(0, this._soundsPool.Length)];
			this.PlaySound(soundConfig);
			this._isPlayed = true;
		}

		// Token: 0x0600D8F8 RID: 55544 RVA: 0x0057C548 File Offset: 0x0057A748
		public void PlaySound(HandlerPlaySoundAdvanced.PlaySoundConfig soundConfig)
		{
			AudioClip audioClip = soundConfig.AudioClip;
			if (audioClip == null)
			{
				return;
			}
			Vector3 position = base.transform.position;
			bool loop = soundConfig.Loop;
			if (this._overrideSoundPosition != null)
			{
				position = this._overrideSoundPosition.position;
			}
			BetterSource betterSource;
			if (MonoBehaviourSingleton<BetterAudio>.Instance.TryPlayAtPoint(out betterSource, position, audioClip, soundConfig.GroupType, soundConfig.RollOff, soundConfig.Volume, soundConfig.OcclusionTest, soundConfig.MixerGroup, !soundConfig.IsForceStereo, !loop, !loop, true))
			{
				this._betterSource = betterSource;
				this._betterSource.Loop = loop;
				this._betterSource.SetPitch(soundConfig.Pitch);
				this._betterSource.SetBaseVolume(soundConfig.Volume);
				if (soundConfig.SpreadCurve != null && soundConfig.SpreadCurve.length > 0)
				{
					this._betterSource.source1.SetCustomCurve(AudioSourceCurveType.Spread, soundConfig.SpreadCurve);
				}
			}
		}

		// Token: 0x0600D8F9 RID: 55545 RVA: 0x0057C638 File Offset: 0x0057A838
		public void StopSound()
		{
			if (this._betterSource == null)
			{
				return;
			}
			this._betterSource.Stop(0f);
			this._betterSource.Loop = false;
			this._betterSource.Release();
			if (!this._playOnce)
			{
				this._isPlayed = false;
			}
		}

		// Token: 0x17002536 RID: 9526
		// (get) Token: 0x0600D8FA RID: 55546 RVA: 0x00207C2C File Offset: 0x00205E2C
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield return this._playTriggerId;
				yield return this._stopTriggerId;
				yield break;
			}
		}

		// Token: 0x0600D8FB RID: 55547 RVA: 0x0057C68C File Offset: 0x0057A88C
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

		// Token: 0x17002537 RID: 9527
		// (get) Token: 0x0600D8FC RID: 55548 RVA: 0x00207C3C File Offset: 0x00205E3C
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x17002538 RID: 9528
		// (get) Token: 0x0600D8FD RID: 55549 RVA: 0x00207C45 File Offset: 0x00205E45
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002539 RID: 9529
		// (get) Token: 0x0600D8FE RID: 55550 RVA: 0x00207C4D File Offset: 0x00205E4D
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400A63A RID: 42554
		[SerializeField]
		private string _playTriggerId;

		// Token: 0x0400A63B RID: 42555
		[SerializeField]
		private string _stopTriggerId;

		// Token: 0x0400A63C RID: 42556
		[SerializeField]
		private HandlerPlaySoundAdvanced.PlaySoundConfig[] _soundsPool;

		// Token: 0x0400A63D RID: 42557
		[SerializeField]
		private bool _playOnce;

		// Token: 0x0400A63E RID: 42558
		[SerializeField]
		private Transform _overrideSoundPosition;

		// Token: 0x0400A63F RID: 42559
		private BetterSource _betterSource;

		// Token: 0x0400A640 RID: 42560
		private bool _isPlayed;

		// Token: 0x020032C3 RID: 12995
		[Serializable]
		public struct PlaySoundConfig
		{
			// Token: 0x0401100C RID: 69644
			public AudioClip AudioClip;

			// Token: 0x0401100D RID: 69645
			[Range(0f, 1f)]
			public float Volume;

			// Token: 0x0401100E RID: 69646
			public BetterAudio.AudioSourceGroupType GroupType;

			// Token: 0x0401100F RID: 69647
			public int RollOff;

			// Token: 0x04011010 RID: 69648
			public float Pitch;

			// Token: 0x04011011 RID: 69649
			public bool IsForceStereo;

			// Token: 0x04011012 RID: 69650
			public bool Loop;

			// Token: 0x04011013 RID: 69651
			public EOcclusionTest OcclusionTest;

			// Token: 0x04011014 RID: 69652
			public AudioMixerGroup MixerGroup;

			// Token: 0x04011015 RID: 69653
			public AnimationCurve SpreadCurve;
		}
	}
}
