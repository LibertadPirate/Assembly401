using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Cutscene
{
	// Token: 0x02000A01 RID: 2561
	[RequireComponent(typeof(PlayableDirector))]
	public class BlendingDirector : MonoBehaviour
	{
		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x06005362 RID: 21346 RVA: 0x001AFB5A File Offset: 0x001ADD5A
		public PlayableDirector PlayableDirector
		{
			get
			{
				return this._playableDirector;
			}
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x06005363 RID: 21347 RVA: 0x001AFB62 File Offset: 0x001ADD62
		public bool IsPlaying
		{
			get
			{
				return this._playableDirector.state == PlayState.Playing;
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x06005364 RID: 21348 RVA: 0x001AFB72 File Offset: 0x001ADD72
		// (set) Token: 0x06005365 RID: 21349 RVA: 0x001AFB7A File Offset: 0x001ADD7A
		public BlendingDirector.BlendType CurrentBlend { get; set; }

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x06005366 RID: 21350 RVA: 0x001AFB83 File Offset: 0x001ADD83
		public bool IsBlending
		{
			get
			{
				return this.CurrentBlend > BlendingDirector.BlendType.None;
			}
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x06005367 RID: 21351 RVA: 0x001AFB8E File Offset: 0x001ADD8E
		public bool IsBlendingOut
		{
			get
			{
				return this.CurrentBlend == BlendingDirector.BlendType.Out;
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x06005368 RID: 21352 RVA: 0x001AFB99 File Offset: 0x001ADD99
		public bool IsBlendingIn
		{
			get
			{
				return this.CurrentBlend == BlendingDirector.BlendType.In;
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x06005369 RID: 21353 RVA: 0x001AFBA4 File Offset: 0x001ADDA4
		public double TimeRemaining
		{
			get
			{
				return this._playableDirector.time - this._playableDirector.duration;
			}
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x0600536A RID: 21354 RVA: 0x001AFBBD File Offset: 0x001ADDBD
		public string Name
		{
			get
			{
				return this._playableDirector.name;
			}
		}

		// Token: 0x0600536B RID: 21355 RVA: 0x003D81E8 File Offset: 0x003D63E8
		public void Awake()
		{
			this.string_0 = "OverriddenDirectorOutput" + base.GetInstanceID().ToString();
		}

		// Token: 0x0600536C RID: 21356 RVA: 0x003D8214 File Offset: 0x003D6414
		public void Update()
		{
			if (this.IsPlaying && this.CurrentBlend == BlendingDirector.BlendType.None && this.double_0 >= 0.0 && this._playableDirector.time >= this.double_0)
			{
				this.CurrentBlend = BlendingDirector.BlendType.Out;
				this.stopwatch_0.Restart();
				if (this.coroutine_0 != null)
				{
					base.StopCoroutine(this.coroutine_0);
				}
				this.coroutine_0 = base.StartCoroutine(this.method_2(this._playableDirector, this.animationPlayableOutput_0, this.float_2, this.animationPlayableOutput_0.GetWeight<AnimationPlayableOutput>(), new Action(this.method_5)));
			}
		}

		// Token: 0x0600536D RID: 21357 RVA: 0x001AFBCA File Offset: 0x001ADDCA
		public void OnDestroy()
		{
			this.method_0();
		}

		// Token: 0x0600536E RID: 21358 RVA: 0x001AFBD2 File Offset: 0x001ADDD2
		public void OnDisable()
		{
			this.method_0();
		}

		// Token: 0x0600536F RID: 21359 RVA: 0x003D82BC File Offset: 0x003D64BC
		public void method_0()
		{
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
			if (this.coroutine_1 != null)
			{
				base.StopCoroutine(this.coroutine_1);
				this.coroutine_1 = null;
			}
			if (this.coroutine_2 != null)
			{
				base.StopCoroutine(this.coroutine_2);
				this.coroutine_2 = null;
			}
		}

		// Token: 0x06005370 RID: 21360 RVA: 0x003D831C File Offset: 0x003D651C
		public void method_1()
		{
			this._playableDirector.Evaluate();
			if (this._playableDirector.playableGraph.IsValid())
			{
				this.int_2 = 0;
				TimelineAsset timelineAsset = this._playableDirector.playableAsset as TimelineAsset;
				this.trackAsset_0 = ((timelineAsset != null) ? timelineAsset.GetOutputTrack(this.int_2) : null);
				this.animationPlayableOutput_1 = (AnimationPlayableOutput)this._playableDirector.playableGraph.GetOutputByType<AnimationPlayableOutput>(this.int_2);
				this.playable_0 = this.animationPlayableOutput_1.GetSourcePlayable<AnimationPlayableOutput>();
				this.playable_1 = this._playableDirector.playableAsset.CreatePlayable(this._playableDirector.playableGraph, this._playableDirector.gameObject);
				this.animationMixerPlayable_0 = AnimationMixerPlayable.Create(this._playableDirector.playableGraph, 2);
				this.int_0 = this.animationMixerPlayable_0.AddInput(this.playable_1, 0, 0f);
				this.int_1 = this.animationMixerPlayable_0.AddInput(this.playable_0, 0, 1f);
				if (this.animationPlayableOutput_1.IsOutputValid<AnimationPlayableOutput>() && this.animationPlayableOutput_1.GetTarget() != null)
				{
					this.animationPlayableOutput_0 = AnimationPlayableOutput.Create(this._playableDirector.playableGraph, this.string_0, this.animationPlayableOutput_1.GetTarget());
					this.animationPlayableOutput_0.SetSourcePlayable(this.animationMixerPlayable_0);
					this.animationPlayableOutput_0.SetSourceOutputPort(this.animationPlayableOutput_1.GetSourceOutputPort<AnimationPlayableOutput>());
					this.animationPlayableOutput_0.SetWeight(1f);
					this.animationPlayableOutput_1.SetTarget(null);
				}
			}
		}

		// Token: 0x06005371 RID: 21361 RVA: 0x003D84B8 File Offset: 0x003D66B8
		public void Play(float blendInDuration = 0.5f, float blendOutDuration = 0.5f, float startTime = -1f, float endTime = -1f, Action onBlendInFinished = null, Action onFinished = null)
		{
			BlendingDirector.Class745 @class = new BlendingDirector.Class745();
			@class.onBlendInFinished = onBlendInFinished;
			@class.blendingDirector_0 = this;
			if (this.CurrentBlend == BlendingDirector.BlendType.None)
			{
				this.CurrentBlend = BlendingDirector.BlendType.In;
				if (!this.animationPlayableOutput_0.IsOutputValid<AnimationPlayableOutput>())
				{
					this._playableDirector.RebuildGraph();
					this.method_1();
				}
				if (this.animationPlayableOutput_0.IsOutputValid<AnimationPlayableOutput>())
				{
					this.action_0 = onFinished;
					this.float_2 = blendOutDuration;
					this.double_0 = ((endTime < 0f) ? (this.trackAsset_0.start + this.trackAsset_0.duration - (double)blendOutDuration) : ((double)Math.Max(0f, endTime - blendInDuration))) - (double)Time.deltaTime;
					if (blendInDuration == 0f)
					{
						this._playableDirector.Play();
						return;
					}
					if (this.coroutine_0 != null)
					{
						base.StopCoroutine(this.coroutine_0);
					}
					this.coroutine_0 = base.StartCoroutine(this.method_3(this._playableDirector, this.animationPlayableOutput_0, blendInDuration, startTime, new Action(@class.method_0)));
				}
			}
		}

		// Token: 0x06005372 RID: 21362 RVA: 0x003D85C0 File Offset: 0x003D67C0
		public void Stop(float blendDuration = 0.5f, Action onFinished = null)
		{
			BlendingDirector.Class746 @class = new BlendingDirector.Class746();
			@class.onFinished = onFinished;
			@class.blendingDirector_0 = this;
			if (blendDuration <= 0f)
			{
				this._playableDirector.Pause();
			}
			if (this.CurrentBlend != BlendingDirector.BlendType.None && this.CurrentBlend != BlendingDirector.BlendType.In)
			{
				return;
			}
			if (this.CurrentBlend == BlendingDirector.BlendType.In)
			{
				BlendingDirector.bool_0 = true;
			}
			this.CurrentBlend = BlendingDirector.BlendType.Out;
			if (!this.animationPlayableOutput_0.IsOutputValid<AnimationPlayableOutput>())
			{
				this._playableDirector.RebuildGraph();
				this.method_1();
			}
			if (this.animationPlayableOutput_0.IsOutputValid<AnimationPlayableOutput>())
			{
				if (this.coroutine_1 != null)
				{
					base.StopCoroutine(this.coroutine_1);
				}
				this.coroutine_1 = base.StartCoroutine(this.method_2(this._playableDirector, this.animationPlayableOutput_0, blendDuration, this.animationPlayableOutput_0.GetWeight<AnimationPlayableOutput>(), new Action(@class.method_0)));
			}
		}

		// Token: 0x06005373 RID: 21363 RVA: 0x003D8694 File Offset: 0x003D6894
		public void Seek(float toTime, float blendDuration, Action onFinished = null)
		{
			BlendingDirector.Class747 @class = new BlendingDirector.Class747();
			@class.onFinished = onFinished;
			@class.blendingDirector_0 = this;
			if (this.CurrentBlend == BlendingDirector.BlendType.None)
			{
				this.CurrentBlend = BlendingDirector.BlendType.Seek;
				if (this.animationPlayableOutput_0.IsOutputValid<AnimationPlayableOutput>())
				{
					if (this.coroutine_2 != null)
					{
						base.StopCoroutine(this.coroutine_2);
					}
					this.coroutine_2 = base.StartCoroutine(this.method_4(blendDuration, toTime, new Action(@class.method_0)));
				}
			}
		}

		// Token: 0x06005374 RID: 21364 RVA: 0x001AFBDA File Offset: 0x001ADDDA
		public IEnumerator method_2(PlayableDirector director, AnimationPlayableOutput output, float blendTime, float fromWeight = 1f, Action onFinished = null)
		{
			for (float num = blendTime - blendTime * fromWeight; num < blendTime; num += Time.deltaTime)
			{
				float value = 1f - Mathf.Clamp01(num / blendTime);
				if (!output.IsOutputValid<AnimationPlayableOutput>())
				{
					break;
				}
				output.SetWeight(value);
				yield return null;
			}
			if (output.IsOutputValid<AnimationPlayableOutput>())
			{
				output.SetWeight(0f);
			}
			if (onFinished != null)
			{
				onFinished();
			}
			if (director.isActiveAndEnabled)
			{
				director.Pause();
			}
			this.coroutine_1 = null;
			yield break;
		}

		// Token: 0x06005375 RID: 21365 RVA: 0x001AFC0E File Offset: 0x001ADE0E
		public IEnumerator method_3(PlayableDirector director, AnimationPlayableOutput output, float blendTime, float startTime = -1f, Action onFinished = null)
		{
			BlendingDirector.Class748 @class = new BlendingDirector.Class748(0);
			@class.blendingDirector_0 = this;
			@class.director = director;
			@class.output = output;
			@class.blendTime = blendTime;
			@class.startTime = startTime;
			@class.onFinished = onFinished;
			return @class;
		}

		// Token: 0x06005376 RID: 21366 RVA: 0x001AFC42 File Offset: 0x001ADE42
		public IEnumerator method_4(float blendTime, float startTime = -1f, Action onFinished = null)
		{
			BlendingDirector.Class750 @class = new BlendingDirector.Class750(0);
			@class.blendingDirector_0 = this;
			@class.blendTime = blendTime;
			@class.startTime = startTime;
			@class.onFinished = onFinished;
			return @class;
		}

		// Token: 0x06005378 RID: 21368 RVA: 0x001AFC88 File Offset: 0x001ADE88
		[CompilerGenerated]
		public void method_5()
		{
			this.stopwatch_0.Stop();
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
			this.CurrentBlend = BlendingDirector.BlendType.None;
		}

		// Token: 0x040049E2 RID: 18914
		[SerializeField]
		private PlayableDirector _playableDirector;

		// Token: 0x040049E3 RID: 18915
		[CompilerGenerated]
		private BlendingDirector.BlendType blendType_0;

		// Token: 0x040049E4 RID: 18916
		private AnimationPlayableOutput animationPlayableOutput_0;

		// Token: 0x040049E5 RID: 18917
		private Playable playable_0;

		// Token: 0x040049E6 RID: 18918
		private Playable playable_1;

		// Token: 0x040049E7 RID: 18919
		private AnimationMixerPlayable animationMixerPlayable_0;

		// Token: 0x040049E8 RID: 18920
		private int int_0;

		// Token: 0x040049E9 RID: 18921
		private int int_1;

		// Token: 0x040049EA RID: 18922
		private float float_0;

		// Token: 0x040049EB RID: 18923
		private float float_1;

		// Token: 0x040049EC RID: 18924
		private TrackAsset trackAsset_0;

		// Token: 0x040049ED RID: 18925
		private double double_0 = -1.0;

		// Token: 0x040049EE RID: 18926
		private Action action_0;

		// Token: 0x040049EF RID: 18927
		private float float_2;

		// Token: 0x040049F0 RID: 18928
		private AnimationPlayableOutput animationPlayableOutput_1;

		// Token: 0x040049F1 RID: 18929
		private int int_2;

		// Token: 0x040049F2 RID: 18930
		private Stopwatch stopwatch_0 = new Stopwatch();

		// Token: 0x040049F3 RID: 18931
		private static bool bool_0;

		// Token: 0x040049F4 RID: 18932
		private Coroutine coroutine_0;

		// Token: 0x040049F5 RID: 18933
		private Coroutine coroutine_1;

		// Token: 0x040049F6 RID: 18934
		private Coroutine coroutine_2;

		// Token: 0x040049F7 RID: 18935
		private string string_0;

		// Token: 0x02002652 RID: 9810
		public enum BlendType
		{
			// Token: 0x0400E03E RID: 57406
			None,
			// Token: 0x0400E03F RID: 57407
			In,
			// Token: 0x0400E040 RID: 57408
			Out,
			// Token: 0x0400E041 RID: 57409
			Seek
		}

		// Token: 0x02002653 RID: 9811
		[CompilerGenerated]
		public class Class745
		{
			// Token: 0x06011931 RID: 71985 RVA: 0x00236E6C File Offset: 0x0023506C
			public void method_0()
			{
				Action action = this.onBlendInFinished;
				if (action != null)
				{
					action();
				}
				this.blendingDirector_0.action_0 = null;
				this.blendingDirector_0.CurrentBlend = BlendingDirector.BlendType.None;
			}

			// Token: 0x0400E042 RID: 57410
			public Action onBlendInFinished;

			// Token: 0x0400E043 RID: 57411
			public BlendingDirector blendingDirector_0;
		}

		// Token: 0x02002654 RID: 9812
		[CompilerGenerated]
		public class Class746
		{
			// Token: 0x06011933 RID: 71987 RVA: 0x00236E9F File Offset: 0x0023509F
			public void method_0()
			{
				Action action = this.onFinished;
				if (action != null)
				{
					action();
				}
				this.blendingDirector_0.CurrentBlend = BlendingDirector.BlendType.None;
			}

			// Token: 0x0400E044 RID: 57412
			public Action onFinished;

			// Token: 0x0400E045 RID: 57413
			public BlendingDirector blendingDirector_0;
		}

		// Token: 0x02002655 RID: 9813
		[CompilerGenerated]
		public class Class747
		{
			// Token: 0x06011935 RID: 71989 RVA: 0x00236EC6 File Offset: 0x002350C6
			public void method_0()
			{
				Action action = this.onFinished;
				if (action != null)
				{
					action();
				}
				this.blendingDirector_0.CurrentBlend = BlendingDirector.BlendType.None;
			}

			// Token: 0x0400E046 RID: 57414
			public Action onFinished;

			// Token: 0x0400E047 RID: 57415
			public BlendingDirector blendingDirector_0;
		}
	}
}
