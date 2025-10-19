using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Video;

namespace EFT.Hideout
{
	// Token: 0x0200139B RID: 5019
	[RequireComponent(typeof(VideoPlayer))]
	public class VideoAmbiance : InteractiveAmbianceObject<VideoAmbiance.VideoPlaybackSettings>
	{
		// Token: 0x0600A04B RID: 41035 RVA: 0x001E28D6 File Offset: 0x001E0AD6
		public void Awake()
		{
			this.videoPlayer_0 = base.GetComponent<VideoPlayer>();
			this.videoPlayer_0.loopPointReached += this.videoPlayer_0_loopPointReached;
			this.OnEnable();
		}

		// Token: 0x0600A04C RID: 41036 RVA: 0x001E2901 File Offset: 0x001E0B01
		public override void OnEnable()
		{
			if (this.videoPlayer_0 == null)
			{
				return;
			}
			base.OnEnable();
		}

		// Token: 0x0600A04D RID: 41037 RVA: 0x001E2918 File Offset: 0x001E0B18
		public override void OnDisable()
		{
			if (this.videoPlayer_0 == null)
			{
				return;
			}
			base.OnDisable();
		}

		// Token: 0x0600A04E RID: 41038 RVA: 0x004E13F0 File Offset: 0x004DF5F0
		public void method_1(VideoClip lastClip)
		{
			VideoAmbiance.Class1889 @class;
			if (lastClip == null && this.dictionary_1.TryGetValue(base.PreviousStatus, out @class))
			{
				@class.CurrentTime += (float)this.stopwatch_0.ElapsedMilliseconds / 1000f;
			}
			Pattern<VideoAmbiance.VideoPlaybackSettings> pattern;
			if (!this.Patterns.TryGetValue(base.CombinedStatus, out pattern))
			{
				return;
			}
			this.stopwatch_0 = Stopwatch.StartNew();
			VideoAmbiance.Class1889 class2;
			if (!this.dictionary_1.TryGetValue(base.CombinedStatus, out class2))
			{
				class2 = new VideoAmbiance.Class1889(pattern.Value.GetRandomClip(lastClip));
				this.dictionary_1.Add(base.CombinedStatus, class2);
			}
			this.videoPlayer_0.enabled = pattern.Value.PlayerEnabled;
			this.videoPlayer_0.targetTexture.Release();
			this.videoPlayer_0.clip = class2.VideoClip;
			if (class2.VideoClip != null)
			{
				this.videoPlayer_0.time = (double)Mathf.Clamp(class2.CurrentTime, 0f, (float)class2.VideoClip.length);
			}
		}

		// Token: 0x0600A04F RID: 41039 RVA: 0x004E1504 File Offset: 0x004DF704
		public void videoPlayer_0_loopPointReached(VideoPlayer source)
		{
			VideoAmbiance.Class1889 @class;
			if (!this.dictionary_1.TryGetValue(base.CombinedStatus, out @class))
			{
				return;
			}
			this.dictionary_1.Remove(base.CombinedStatus);
			this.method_1(@class.VideoClip);
		}

		// Token: 0x0600A050 RID: 41040 RVA: 0x004E1548 File Offset: 0x004DF748
		public override Task<bool> PerformInteraction(ELightStatus status)
		{
			VideoAmbiance.Struct611 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.videoAmbiance_0 = this;
			@struct.status = status;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<VideoAmbiance.Struct611>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A051 RID: 41041 RVA: 0x001E292F File Offset: 0x001E0B2F
		public void OnDestroy()
		{
			this.videoPlayer_0.loopPointReached -= this.videoPlayer_0_loopPointReached;
		}

		// Token: 0x0600A053 RID: 41043 RVA: 0x001E2966 File Offset: 0x001E0B66
		[CompilerGenerated]
		[DebuggerHidden]
		public Task<bool> method_2(ELightStatus status)
		{
			return base.PerformInteraction(status);
		}

		// Token: 0x040082E3 RID: 33507
		private VideoPlayer videoPlayer_0;

		// Token: 0x040082E4 RID: 33508
		private Stopwatch stopwatch_0 = Stopwatch.StartNew();

		// Token: 0x040082E5 RID: 33509
		private Dictionary<ELightStatus, VideoAmbiance.Class1889> dictionary_1 = new Dictionary<ELightStatus, VideoAmbiance.Class1889>();

		// Token: 0x02002D42 RID: 11586
		public class Class1889
		{
			// Token: 0x06013322 RID: 78626 RVA: 0x00248669 File Offset: 0x00246869
			public Class1889(VideoClip clip)
			{
				this.VideoClip = clip;
				this.CurrentTime = 0f;
			}

			// Token: 0x0400FD06 RID: 64774
			public VideoClip VideoClip;

			// Token: 0x0400FD07 RID: 64775
			public float CurrentTime;
		}

		// Token: 0x02002D43 RID: 11587
		[Serializable]
		public class VideoPlaybackSettings
		{
			// Token: 0x06013323 RID: 78627 RVA: 0x006B8418 File Offset: 0x006B6618
			public VideoClip GetRandomClip(VideoClip lastClip)
			{
				int count = this.VideoClips.Count;
				if (count == 0)
				{
					return null;
				}
				if (count == 1)
				{
					return this.VideoClips[0];
				}
				VideoClip videoClip;
				do
				{
					videoClip = this.VideoClips[UnityEngine.Random.Range(0, count)];
				}
				while (videoClip != lastClip);
				return videoClip;
			}

			// Token: 0x0400FD08 RID: 64776
			public List<VideoClip> VideoClips = new List<VideoClip>();

			// Token: 0x0400FD09 RID: 64777
			public bool PlayerEnabled = true;
		}
	}
}
