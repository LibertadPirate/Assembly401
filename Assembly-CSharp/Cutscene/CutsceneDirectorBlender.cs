using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Timeline;

namespace Cutscene
{
	// Token: 0x02000A02 RID: 2562
	public class CutsceneDirectorBlender : MonoBehaviour
	{
		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x06005379 RID: 21369 RVA: 0x003D8708 File Offset: 0x003D6908
		public bool IsTimelinePlaying
		{
			get
			{
				if (this.queue_0.Count <= 0)
				{
					return this.dictionary_0.Values.Any(new Func<BlendingDirector, bool>(CutsceneDirectorBlender.Class751.class751_0.method_0));
				}
				return true;
			}
		}

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x0600537A RID: 21370 RVA: 0x001AFCB4 File Offset: 0x001ADEB4
		// (set) Token: 0x0600537B RID: 21371 RVA: 0x001AFCBC File Offset: 0x001ADEBC
		public BlendingDirector Current { get; set; }

		// Token: 0x0600537C RID: 21372 RVA: 0x003D8754 File Offset: 0x003D6954
		public void Start()
		{
			this.dictionary_0.Clear();
			foreach (BlendingDirector blendingDirector in this._blendingDirectors)
			{
				this.dictionary_0.Add(blendingDirector.PlayableDirector.playableAsset as TimelineAsset, blendingDirector);
			}
		}

		// Token: 0x0600537D RID: 21373 RVA: 0x003D87C8 File Offset: 0x003D69C8
		public void Update()
		{
			if (this._playAll)
			{
				this._playAll = false;
				this.queue_0 = new Queue<BlendingDirector>(this._blendingDirectors);
			}
			if (this.queue_0 != null && this.queue_0.Count != 0)
			{
				if (this.Current == null || !this.Current.IsPlaying || (this.Current.IsBlendingOut && this.queue_0.Any<BlendingDirector>()))
				{
					this.Current = this.queue_0.Dequeue();
					this.Current.Play(0.5f, 0.5f, -1f, -1f, null, null);
				}
				return;
			}
		}

		// Token: 0x0600537E RID: 21374 RVA: 0x003D8874 File Offset: 0x003D6A74
		public void Play(TimelineAsset timeline, bool playImmediately = true, float transitionTime = 0.5f)
		{
			if (timeline == null)
			{
				return;
			}
			if (!this.dictionary_0.ContainsKey(timeline))
			{
				return;
			}
			BlendingDirector blendingDirector = this.dictionary_0[timeline];
			this.queue_0.Clear();
			if (this.Current == null)
			{
				this.queue_0.Enqueue(blendingDirector);
				return;
			}
			if (this.Current == blendingDirector && this.Current.IsPlaying)
			{
				this.Current.Seek(0f, transitionTime, null);
				return;
			}
			this.queue_0.Enqueue(blendingDirector);
			if (playImmediately && this.Current.IsPlaying)
			{
				this.Current.Stop(transitionTime, null);
			}
		}

		// Token: 0x0600537F RID: 21375 RVA: 0x003D8924 File Offset: 0x003D6B24
		public void Play(List<TimelineAsset> timelineSequence, bool playImmediately = true, float transitionTime = 0.5f)
		{
			this.queue_0.Clear();
			foreach (TimelineAsset key in timelineSequence.Where(new Func<TimelineAsset, bool>(this.method_0)))
			{
				this.queue_0.Enqueue(this.dictionary_0[key]);
			}
			if (playImmediately && this.Current != null && !this.Current.IsBlendingOut)
			{
				this.Current.Stop(transitionTime, null);
			}
		}

		// Token: 0x06005381 RID: 21377 RVA: 0x001AFCE3 File Offset: 0x001ADEE3
		[CompilerGenerated]
		public bool method_0(TimelineAsset t)
		{
			return this.dictionary_0.ContainsKey(t);
		}

		// Token: 0x040049F8 RID: 18936
		[SerializeField]
		private List<BlendingDirector> _blendingDirectors = new List<BlendingDirector>();

		// Token: 0x040049F9 RID: 18937
		[Header("Debug test loop blending")]
		[SerializeField]
		private bool _playAll;

		// Token: 0x040049FA RID: 18938
		[CompilerGenerated]
		private BlendingDirector blendingDirector_0;

		// Token: 0x040049FB RID: 18939
		private Dictionary<TimelineAsset, BlendingDirector> dictionary_0;

		// Token: 0x040049FC RID: 18940
		private Queue<BlendingDirector> queue_0 = new Queue<BlendingDirector>();

		// Token: 0x02002659 RID: 9817
		[CompilerGenerated]
		[Serializable]
		public class Class751
		{
			// Token: 0x0601194A RID: 72010 RVA: 0x00236F71 File Offset: 0x00235171
			public bool method_0(BlendingDirector d)
			{
				return d.IsPlaying;
			}

			// Token: 0x0400E061 RID: 57441
			public static readonly CutsceneDirectorBlender.Class751 class751_0 = new CutsceneDirectorBlender.Class751();

			// Token: 0x0400E062 RID: 57442
			public static Func<BlendingDirector, bool> func_0;
		}
	}
}
