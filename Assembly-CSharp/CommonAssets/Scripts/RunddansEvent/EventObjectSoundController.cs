using System;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using EFT;
using UnityEngine;

namespace CommonAssets.Scripts.RunddansEvent
{
	// Token: 0x02000E38 RID: 3640
	public class EventObjectSoundController : MonoBehaviour
	{
		// Token: 0x06007117 RID: 28951 RVA: 0x0044BB6C File Offset: 0x00449D6C
		public void Awake()
		{
			this._eventObject.OnStateChanged += this.method_3;
			this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3576>(new Action<GClass3576>(this.method_2));
			this.betterSource_0 = this.method_0();
			this.betterSource_1 = this.method_0();
		}

		// Token: 0x06007118 RID: 28952 RVA: 0x001C3DAE File Offset: 0x001C1FAE
		public void Start()
		{
			this.method_3(this._eventObject.State);
		}

		// Token: 0x06007119 RID: 28953 RVA: 0x001C3DC1 File Offset: 0x001C1FC1
		public BetterSource method_0()
		{
			BetterSource source = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.InteractiveObjects, true, true);
			source.SetParent(base.transform, false);
			return source;
		}

		// Token: 0x0600711A RID: 28954 RVA: 0x0044BBC4 File Offset: 0x00449DC4
		public void method_1(BetterSource source)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(base.gameObject, source, EOcclusionTest.ContinuousPropagated, 30000f, default(Vector3), true);
		}

		// Token: 0x0600711B RID: 28955 RVA: 0x001C3DDE File Offset: 0x001C1FDE
		public void method_2(GClass3576 initializedEvent)
		{
			this.method_1(this.betterSource_0);
			this.method_1(this.betterSource_1);
		}

		// Token: 0x0600711C RID: 28956 RVA: 0x001C3DF8 File Offset: 0x001C1FF8
		public void method_3(EventObject.EState state)
		{
			if (this.estate_0 == state)
			{
				return;
			}
			if (state == EventObject.EState.Ready)
			{
				this.method_4();
			}
			else if (state == EventObject.EState.Running)
			{
				this.method_5();
			}
			else if (this.estate_0 == EventObject.EState.Running)
			{
				this.method_6();
			}
			this.estate_0 = state;
		}

		// Token: 0x0600711D RID: 28957 RVA: 0x001C3E32 File Offset: 0x001C2032
		public void method_4()
		{
			if (this._readySound != null)
			{
				this.method_7(this.betterSource_0, this._readySound, true, false);
			}
		}

		// Token: 0x0600711E RID: 28958 RVA: 0x0044BBF4 File Offset: 0x00449DF4
		public void method_5()
		{
			if (this._runningStartSound != null)
			{
				this.method_7(this.betterSource_0, this._runningStartSound, true, false);
			}
			if (this._runningLoopSound != null)
			{
				this.betterSource_1.WaitSeconds(this.method_8(this._runningStartSound), new Action(this.method_10));
			}
		}

		// Token: 0x0600711F RID: 28959 RVA: 0x0044BC4C File Offset: 0x00449E4C
		public void method_6()
		{
			if (this._stopSound == null)
			{
				this.betterSource_1.VolumeFadeOut(this._loopFadeTime, new Action(this.method_11));
				return;
			}
			if (this.betterSource_1.PlayBackState == BetterSource.EPlayBackState.Playing && this.betterSource_1.Loop)
			{
				this.betterSource_1.VolumeFadeOut(this._loopFadeTime, new Action(this.betterSource_1.source1.Stop));
			}
			this.method_7(this.betterSource_0, this._stopSound, true, false);
		}

		// Token: 0x06007120 RID: 28960 RVA: 0x0044BCD8 File Offset: 0x00449ED8
		public void method_7(BetterSource source, IAudioClipContainer container, bool oneShot = false, bool loop = false)
		{
			float volume = container.GetVolume();
			source.Loop = loop;
			source.SetRolloff((float)container.GetMaxDistance());
			source.SetBaseVolume(volume);
			source.Play(container.GetClip(), null, 1f, volume, !this._spatialize, oneShot);
		}

		// Token: 0x06007121 RID: 28961 RVA: 0x001C3E50 File Offset: 0x001C2050
		public float method_8(IAudioClipContainer container)
		{
			if (container == null)
			{
				return 0f;
			}
			return container.GetClip().length - 0.1f;
		}

		// Token: 0x06007122 RID: 28962 RVA: 0x0044BD28 File Offset: 0x00449F28
		public void OnDestroy()
		{
			this.method_9(ref this.betterSource_0);
			this.method_9(ref this.betterSource_1);
			if (this._eventObject != null)
			{
				this._eventObject.OnStateChanged -= this.method_3;
			}
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
		}

		// Token: 0x06007123 RID: 28963 RVA: 0x001C3E6C File Offset: 0x001C206C
		public void method_9(ref BetterSource source)
		{
			if (source == null)
			{
				return;
			}
			source.Stop(0f);
			source.StopAllCoroutines();
			source.SetParent(null, true);
			source.Release();
			source = null;
		}

		// Token: 0x06007125 RID: 28965 RVA: 0x001C3EB2 File Offset: 0x001C20B2
		[CompilerGenerated]
		public void method_10()
		{
			this.method_7(this.betterSource_1, this._runningLoopSound, false, true);
		}

		// Token: 0x06007126 RID: 28966 RVA: 0x001C3EC8 File Offset: 0x001C20C8
		[CompilerGenerated]
		public void method_11()
		{
			this.betterSource_1.source1.Stop();
		}

		// Token: 0x04006223 RID: 25123
		private const float float_0 = 0.1f;

		// Token: 0x04006224 RID: 25124
		[SerializeField]
		private EventObject _eventObject;

		// Token: 0x04006225 RID: 25125
		[SerializeField]
		private AudioSingleClipContainer _readySound;

		// Token: 0x04006226 RID: 25126
		[SerializeField]
		private AudioSingleClipContainer _runningStartSound;

		// Token: 0x04006227 RID: 25127
		[SerializeField]
		private AudioSingleClipContainer _runningLoopSound;

		// Token: 0x04006228 RID: 25128
		[SerializeField]
		private AudioSingleClipContainer _stopSound;

		// Token: 0x04006229 RID: 25129
		[SerializeField]
		private bool _spatialize;

		// Token: 0x0400622A RID: 25130
		[SerializeField]
		private float _loopFadeTime = 0.5f;

		// Token: 0x0400622B RID: 25131
		private BetterSource betterSource_0;

		// Token: 0x0400622C RID: 25132
		private BetterSource betterSource_1;

		// Token: 0x0400622D RID: 25133
		private EventObject.EState estate_0;

		// Token: 0x0400622E RID: 25134
		private Action action_0;
	}
}
