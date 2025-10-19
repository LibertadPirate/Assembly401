using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001392 RID: 5010
	[RequireComponent(typeof(AudioArray))]
	public class AudioAmbiance : InteractiveAmbianceObject<IAudioPlaybackSettings>
	{
		// Token: 0x0600A01A RID: 40986 RVA: 0x004E1050 File Offset: 0x004DF250
		public void Awake()
		{
			this.audioArray_0 = base.GetComponent<AudioArray>();
			this.audioArray_0.Init(null);
			this.OnEnable();
		}

		// Token: 0x0600A01B RID: 40987 RVA: 0x001E275F File Offset: 0x001E095F
		public override void OnEnable()
		{
			if (this.audioArray_0 != null)
			{
				base.OnEnable();
			}
		}

		// Token: 0x0600A01C RID: 40988 RVA: 0x004E1084 File Offset: 0x004DF284
		public override Task<bool> PerformInteraction(ELightStatus status)
		{
			AudioAmbiance.Struct603 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.audioAmbiance_0 = this;
			@struct.status = status;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AudioAmbiance.Struct603>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A01D RID: 40989 RVA: 0x001E2775 File Offset: 0x001E0975
		public void OnDestroy()
		{
			if (this.audioArray_0 == null)
			{
				return;
			}
			this.audioArray_0.Stop(true);
			this.audioArray_0.Stop(false);
		}

		// Token: 0x0600A01F RID: 40991 RVA: 0x001E27A6 File Offset: 0x001E09A6
		[CompilerGenerated]
		[DebuggerHidden]
		public Task<bool> method_1(ELightStatus status)
		{
			return base.PerformInteraction(status);
		}

		// Token: 0x040082D7 RID: 33495
		private AudioArray audioArray_0;

		// Token: 0x02002D2B RID: 11563
		[Serializable]
		public class MuteSettings : IAudioPlaybackSettings
		{
			// Token: 0x060132D4 RID: 78548 RVA: 0x00248356 File Offset: 0x00246556
			public void Play(AudioArray audioArray, ELightStatus status, bool firstStart)
			{
				audioArray.Stop(true);
			}

			// Token: 0x060132D5 RID: 78549 RVA: 0x0024835F File Offset: 0x0024655F
			public void Pause(AudioArray audioArray)
			{
			}
		}

		// Token: 0x02002D2C RID: 11564
		[Serializable]
		public class SimpleAudioSettings : IAudioPlaybackSettings
		{
			// Token: 0x060132D7 RID: 78551 RVA: 0x00248369 File Offset: 0x00246569
			public void Play(AudioArray audioArray, ELightStatus status, bool firstStart)
			{
				audioArray.Stop(true);
				if (this._loop)
				{
					audioArray.PlayLoop(this._audioClip, true);
					return;
				}
				audioArray.PlayOneShot(this._audioClip, true, null);
			}

			// Token: 0x060132D8 RID: 78552 RVA: 0x00248396 File Offset: 0x00246596
			public void Pause(AudioArray audioArray)
			{
			}

			// Token: 0x0400FCB2 RID: 64690
			[SerializeField]
			public AudioClip _audioClip;

			// Token: 0x0400FCB3 RID: 64691
			[SerializeField]
			public bool _loop;
		}

		// Token: 0x02002D2D RID: 11565
		[Serializable]
		public class PlaybackSettings : IAudioPlaybackSettings
		{
			// Token: 0x17003095 RID: 12437
			// (get) Token: 0x060132DA RID: 78554 RVA: 0x002483A0 File Offset: 0x002465A0
			public AudioSequence AudioSequence
			{
				get
				{
					return this._audioSequence;
				}
			}

			// Token: 0x060132DB RID: 78555 RVA: 0x006B73D8 File Offset: 0x006B55D8
			public void Play(AudioArray audioArray, ELightStatus status, bool firstStart)
			{
				audioArray.Stop(true);
				EAudioSequenceType sequenceType;
				if (status != ELightStatus.Working)
				{
					if (status != ELightStatus.OutOfFuel)
					{
						return;
					}
					sequenceType = (firstStart ? EAudioSequenceType.Disabled : EAudioSequenceType.OffDisabled);
				}
				else
				{
					sequenceType = (firstStart ? EAudioSequenceType.Working : EAudioSequenceType.OnWorking);
				}
				audioArray.PlaySequence(this.AudioSequence, sequenceType, true, null);
			}

			// Token: 0x060132DC RID: 78556 RVA: 0x002483A8 File Offset: 0x002465A8
			public void Pause(AudioArray audioArray)
			{
			}

			// Token: 0x0400FCB4 RID: 64692
			[SerializeField]
			public AudioSequence _audioSequence;
		}

		// Token: 0x02002D2E RID: 11566
		[Serializable]
		public class ContinuingPlaybackSettings : IAudioPlaybackSettings
		{
			// Token: 0x060132DE RID: 78558 RVA: 0x006B7418 File Offset: 0x006B5618
			public void Pause(AudioArray audioArray)
			{
				float currentTime = this.CurrentTime;
				Stopwatch stopwatch = this.Stopwatch;
				long? num = (stopwatch != null) ? new long?(stopwatch.ElapsedMilliseconds) : null;
				this.CurrentTime = currentTime + ((num != null) ? new float?((float)num.GetValueOrDefault() / 1000f) : null).GetValueOrDefault();
			}

			// Token: 0x060132DF RID: 78559 RVA: 0x006B7484 File Offset: 0x006B5684
			public void Play(AudioArray audioArray, ELightStatus status, bool firstStart)
			{
				AudioAmbiance.ContinuingPlaybackSettings.Class1888 @class = new AudioAmbiance.ContinuingPlaybackSettings.Class1888();
				@class.continuingPlaybackSettings_0 = this;
				@class.audioArray = audioArray;
				@class.status = status;
				@class.audioArray.Stop(true);
				this.Stopwatch = Stopwatch.StartNew();
				if (this.CurrentClip == null || firstStart)
				{
					this.CurrentTime = 0f;
					this.CurrentClip = this.TrackList.GetRandomItem<AudioClip>();
				}
				if (this.TrackList.Count > 0)
				{
					@class.audioArray.PlayWithOffset(this.CurrentClip, true, this.CurrentTime, new Action(@class.method_0), null);
				}
			}

			// Token: 0x0400FCB5 RID: 64693
			public List<AudioClip> TrackList = new List<AudioClip>();

			// Token: 0x0400FCB6 RID: 64694
			[NonSerialized]
			public float CurrentTime;

			// Token: 0x0400FCB7 RID: 64695
			[NonSerialized]
			public Stopwatch Stopwatch = Stopwatch.StartNew();

			// Token: 0x0400FCB8 RID: 64696
			[NonSerialized]
			public AudioClip CurrentClip;

			// Token: 0x02003A85 RID: 14981
			[CompilerGenerated]
			public class Class1888
			{
				// Token: 0x060160EC RID: 90348 RVA: 0x00737BE0 File Offset: 0x00735DE0
				public void method_0()
				{
					this.continuingPlaybackSettings_0.CurrentTime = 0f;
					this.continuingPlaybackSettings_0.CurrentClip = this.continuingPlaybackSettings_0.TrackList.GetRandomItem(this.continuingPlaybackSettings_0.CurrentClip);
					this.continuingPlaybackSettings_0.Play(this.audioArray, this.status, false);
				}

				// Token: 0x04012B5D RID: 76637
				public AudioAmbiance.ContinuingPlaybackSettings continuingPlaybackSettings_0;

				// Token: 0x04012B5E RID: 76638
				public AudioArray audioArray;

				// Token: 0x04012B5F RID: 76639
				public ELightStatus status;
			}
		}
	}
}
