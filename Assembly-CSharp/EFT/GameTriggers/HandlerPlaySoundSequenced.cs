using System;
using System.Collections;
using System.Collections.Generic;
using Audio.SpatialSystem;
using CommonAssets.Scripts.Game.GameTriggers.Handlers;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BF4 RID: 7156
	public class HandlerPlaySoundSequenced : HandlerStateBase, GInterface457
	{
		// Token: 0x14000393 RID: 915
		// (add) Token: 0x0600D902 RID: 55554 RVA: 0x0057C6DC File Offset: 0x0057A8DC
		// (remove) Token: 0x0600D903 RID: 55555 RVA: 0x0057C714 File Offset: 0x0057A914
		public override event Action<bool> StateChanged;

		// Token: 0x0600D904 RID: 55556 RVA: 0x00207C68 File Offset: 0x00205E68
		public void Awake()
		{
			if (this._playOnSoundSystemInit)
			{
				this._unsubOnDestroy = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3566>(new Action<GClass3566>(this.OnAudioSystemInit));
			}
		}

		// Token: 0x0600D905 RID: 55557 RVA: 0x00207C8E File Offset: 0x00205E8E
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

		// Token: 0x0600D906 RID: 55558 RVA: 0x0057C74C File Offset: 0x0057A94C
		public void InitSources()
		{
			this.ReleaseSource(ref this._oneShotSource);
			this.ReleaseSource(ref this._loopSource);
			this._oneShotSource = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(this._startSound.GroupType, true, true);
			this._loopSource = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(this._loopSound.GroupType, true, true);
		}

		// Token: 0x0600D907 RID: 55559 RVA: 0x00207CC8 File Offset: 0x00205EC8
		public void OnAudioSystemInit(GClass3566 initializedEvent)
		{
			this.PlaySound();
		}

		// Token: 0x0600D908 RID: 55560 RVA: 0x0057C7AC File Offset: 0x0057A9AC
		public void PlaySound()
		{
			if (this._playOnce && this._isPlayed)
			{
				return;
			}
			this._isPlayed = false;
			this.InitSources();
			this.StopBehaviourTimer(ref this._endSoundWaitCoroutine);
			this.TryStopCoroutine(ref this._playCoroutine);
			this._playCoroutine = base.StartCoroutine(this.PlayCoroutine());
			Action<bool> stateChanged = this.StateChanged;
			if (stateChanged == null)
			{
				return;
			}
			stateChanged(true);
		}

		// Token: 0x0600D909 RID: 55561 RVA: 0x00207CD0 File Offset: 0x00205ED0
		public IEnumerator PlayCoroutine()
		{
			if (this._startSound.AudioClip != null)
			{
				this.PlaySound(this._oneShotSource, this._startSound, false);
				float length = this._startSound.AudioClip.length;
				float seconds = Math.Max(0f, length - this._endFade);
				yield return new WaitForSeconds(seconds);
			}
			this.PlaySound(this._loopSource, this._loopSound, true);
			yield break;
		}

		// Token: 0x0600D90A RID: 55562 RVA: 0x0057C814 File Offset: 0x0057AA14
		public void PlaySound(BetterSource source, HandlerPlaySoundAdvanced.PlaySoundConfig soundConfig, bool loop = false)
		{
			AudioClip audioClip = soundConfig.AudioClip;
			if (!(audioClip == null) && !(source == null))
			{
				Vector3 position = base.transform.position;
				GameObject gameObject = base.gameObject;
				if (this._overrideSoundPosition != null)
				{
					position = this._overrideSoundPosition.position;
					gameObject = this._overrideSoundPosition.gameObject;
				}
				if (soundConfig.OcclusionTest != EOcclusionTest.None && SpatialAudioSystem.Initialized)
				{
					MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(gameObject, source, soundConfig.OcclusionTest, 30000f, default(Vector3), true);
				}
				if (soundConfig.SpreadCurve != null && soundConfig.SpreadCurve.length > 0)
				{
					source.source1.SetCustomCurve(AudioSourceCurveType.Spread, soundConfig.SpreadCurve);
				}
				source.Position = position;
				source.Loop = loop;
				source.SetPitch(soundConfig.Pitch);
				source.SetRolloff((float)soundConfig.RollOff);
				source.SetMixerGroup(soundConfig.MixerGroup);
				source.SetBaseVolume(soundConfig.Volume);
				source.Play(audioClip, null, 1f, soundConfig.Volume, soundConfig.IsForceStereo, !loop);
				return;
			}
		}

		// Token: 0x0600D90B RID: 55563 RVA: 0x0057C930 File Offset: 0x0057AB30
		public void StopSound()
		{
			if (this._isPlayed)
			{
				return;
			}
			if (this._loopSource != null)
			{
				this._loopSource.VolumeFadeOut(this._endFade, new Action(this.OnLoopSourceFadeOut));
			}
			this.PlayEndSound();
			this._isPlayed = true;
			Action<bool> stateChanged = this.StateChanged;
			if (stateChanged == null)
			{
				return;
			}
			stateChanged(false);
		}

		// Token: 0x0600D90C RID: 55564 RVA: 0x00207CDF File Offset: 0x00205EDF
		public void OnLoopSourceFadeOut()
		{
			if (this._loopSource == null)
			{
				return;
			}
			this.ReleaseSource(ref this._loopSource);
		}

		// Token: 0x0600D90D RID: 55565 RVA: 0x0057C990 File Offset: 0x0057AB90
		public void PlayEndSound()
		{
			if (!(this._oneShotSource == null) && !(this._endSound.AudioClip == null))
			{
				this.PlaySound(this._oneShotSource, this._endSound, false);
				this._endSoundWaitCoroutine = this.StartBehaviourTimer(this._endSound.AudioClip.length + 0.1f, new Action(this.OnEndSoundPlayed));
				return;
			}
		}

		// Token: 0x0600D90E RID: 55566 RVA: 0x00207CFC File Offset: 0x00205EFC
		public void OnEndSoundPlayed()
		{
			if (this._oneShotSource == null)
			{
				return;
			}
			this.ReleaseSource(ref this._oneShotSource);
		}

		// Token: 0x0600D90F RID: 55567 RVA: 0x00207D19 File Offset: 0x00205F19
		public void ReleaseSource(ref BetterSource source)
		{
			if (source == null)
			{
				return;
			}
			source.Stop(0f);
			source.Loop = false;
			source.Release();
			source = null;
		}

		// Token: 0x0600D910 RID: 55568 RVA: 0x0057CA00 File Offset: 0x0057AC00
		public void OnDestroy()
		{
			this.StopBehaviourTimer(ref this._endSoundWaitCoroutine);
			this.TryStopCoroutine(ref this._playCoroutine);
			this.ReleaseSource(ref this._loopSource);
			this.ReleaseSource(ref this._oneShotSource);
			Action unsubOnDestroy = this._unsubOnDestroy;
			if (unsubOnDestroy == null)
			{
				return;
			}
			unsubOnDestroy();
		}

		// Token: 0x0600D911 RID: 55569 RVA: 0x00207D44 File Offset: 0x00205F44
		public override void ApplyState(bool state)
		{
			if (state)
			{
				this.PlaySound();
				return;
			}
			this.StopSound();
		}

		// Token: 0x1700253A RID: 9530
		// (get) Token: 0x0600D912 RID: 55570 RVA: 0x00207D56 File Offset: 0x00205F56
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield return this._playTriggerId;
				yield return this._stopTriggerId;
				yield break;
			}
		}

		// Token: 0x0600D913 RID: 55571 RVA: 0x0057CA50 File Offset: 0x0057AC50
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

		// Token: 0x1700253B RID: 9531
		// (get) Token: 0x0600D914 RID: 55572 RVA: 0x00207D66 File Offset: 0x00205F66
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x1700253C RID: 9532
		// (get) Token: 0x0600D915 RID: 55573 RVA: 0x00207D6F File Offset: 0x00205F6F
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x1700253D RID: 9533
		// (get) Token: 0x0600D916 RID: 55574 RVA: 0x00207D77 File Offset: 0x00205F77
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400A641 RID: 42561
		[SerializeField]
		private string _playTriggerId;

		// Token: 0x0400A642 RID: 42562
		[SerializeField]
		private string _stopTriggerId;

		// Token: 0x0400A643 RID: 42563
		[SerializeField]
		private bool _playOnSoundSystemInit;

		// Token: 0x0400A644 RID: 42564
		[SerializeField]
		private bool _playOnce = true;

		// Token: 0x0400A645 RID: 42565
		[SerializeField]
		private float _startFade = 0.1f;

		// Token: 0x0400A646 RID: 42566
		[SerializeField]
		private float _endFade = 0.1f;

		// Token: 0x0400A647 RID: 42567
		[SerializeField]
		private HandlerPlaySoundAdvanced.PlaySoundConfig _startSound;

		// Token: 0x0400A648 RID: 42568
		[SerializeField]
		private HandlerPlaySoundAdvanced.PlaySoundConfig _loopSound;

		// Token: 0x0400A649 RID: 42569
		[SerializeField]
		private HandlerPlaySoundAdvanced.PlaySoundConfig _endSound;

		// Token: 0x0400A64A RID: 42570
		[SerializeField]
		private Transform _overrideSoundPosition;

		// Token: 0x0400A64B RID: 42571
		private BetterSource _loopSource;

		// Token: 0x0400A64C RID: 42572
		private BetterSource _oneShotSource;

		// Token: 0x0400A64D RID: 42573
		private Coroutine _playCoroutine;

		// Token: 0x0400A64E RID: 42574
		private IEnumerator _endSoundWaitCoroutine;

		// Token: 0x0400A64F RID: 42575
		private bool _isPlayed;

		// Token: 0x0400A650 RID: 42576
		private Action _unsubOnDestroy;
	}
}
