using System;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B31 RID: 2865
	[Serializable]
	public class RoomAmbientSoundPlayer : ISoundPlayer
	{
		// Token: 0x06005ADD RID: 23261 RVA: 0x001B4CD9 File Offset: 0x001B2ED9
		public RoomAmbientSoundPlayer(RoomAmbientData ambientData)
		{
			this.AmbientData = ambientData;
		}

		// Token: 0x14000113 RID: 275
		// (add) Token: 0x06005ADE RID: 23262 RVA: 0x003EF590 File Offset: 0x003ED790
		// (remove) Token: 0x06005ADF RID: 23263 RVA: 0x003EF5C8 File Offset: 0x003ED7C8
		public event Action Stopped;

		// Token: 0x14000114 RID: 276
		// (add) Token: 0x06005AE0 RID: 23264 RVA: 0x003EF600 File Offset: 0x003ED800
		// (remove) Token: 0x06005AE1 RID: 23265 RVA: 0x003EF638 File Offset: 0x003ED838
		public event Action Played;

		// Token: 0x14000115 RID: 277
		// (add) Token: 0x06005AE2 RID: 23266 RVA: 0x003EF670 File Offset: 0x003ED870
		// (remove) Token: 0x06005AE3 RID: 23267 RVA: 0x003EF6A8 File Offset: 0x003ED8A8
		public event Action StartPlay;

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06005AE4 RID: 23268 RVA: 0x001B4CE8 File Offset: 0x001B2EE8
		// (set) Token: 0x06005AE5 RID: 23269 RVA: 0x001B4CF5 File Offset: 0x001B2EF5
		public Vector3 Position
		{
			get
			{
				return this.Source.Position;
			}
			set
			{
				this.Source.Position = value;
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06005AE6 RID: 23270 RVA: 0x001B4D03 File Offset: 0x001B2F03
		// (set) Token: 0x06005AE7 RID: 23271 RVA: 0x001B4D0B File Offset: 0x001B2F0B
		public bool IsPlaying { get; set; }

		// Token: 0x06005AE8 RID: 23272 RVA: 0x003EF6E0 File Offset: 0x003ED8E0
		public void Play()
		{
			if (!MonoBehaviourSingleton<BetterAudio>.Instantiated)
			{
				return;
			}
			this.method_0();
			this.IsPlaying = true;
			Action played = this.Played;
			if (played != null)
			{
				played();
			}
			Action startPlay = this.StartPlay;
			if (startPlay != null)
			{
				startPlay();
			}
			this.Source = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Nonspatial, true, true);
			this.Source.EnabledEQ(false);
			this.Source.EnabledUpdate(false);
			this.Source.SetMixerGroup(MonoBehaviourSingleton<BetterAudio>.Instance.AmbientInMixer);
			this.Source.IncludeInOcclusionProcess(false);
			this.Source.SetSpatialBlend(0f);
			this.Source.Loop = true;
			this.Source.Play(this.AmbientData.RoomTone, null, 1f, this.AmbientData.RoomToneVolume, true, false);
			this.FadeIn(this.AmbientData.FadeInSeconds);
		}

		// Token: 0x06005AE9 RID: 23273 RVA: 0x001B4D14 File Offset: 0x001B2F14
		public void Stop(bool force = false)
		{
			if (this.Source == null)
			{
				return;
			}
			this.FadeOut(force ? 0f : this.AmbientData.FadeOutSeconds);
		}

		// Token: 0x06005AEA RID: 23274 RVA: 0x001B4D40 File Offset: 0x001B2F40
		public void FadeIn(float fadeInSec)
		{
			if (this.Source == null)
			{
				return;
			}
			this.Source.VolumeFadeIn(fadeInSec, null);
		}

		// Token: 0x06005AEB RID: 23275 RVA: 0x001B4D5F File Offset: 0x001B2F5F
		public void FadeOut(float fadeOutSec)
		{
			if (this.Source == null)
			{
				return;
			}
			this.Source.VolumeFadeOut(fadeOutSec, new Action(this.method_0));
		}

		// Token: 0x06005AEC RID: 23276 RVA: 0x003EF7C8 File Offset: 0x003ED9C8
		public void method_0()
		{
			if (this.Source != null)
			{
				this.Source.source1.Stop();
				this.Source.Release();
				this.Source = null;
			}
			this.IsPlaying = false;
			Action stopped = this.Stopped;
			if (stopped == null)
			{
				return;
			}
			stopped();
		}

		// Token: 0x04005046 RID: 20550
		[NonSerialized]
		public RoomAmbientData AmbientData;

		// Token: 0x04005047 RID: 20551
		[NonSerialized]
		public BetterSource Source;
	}
}
