using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.AnimationSequencePlayer;
using uLipSync;
using UnityEngine;

// Token: 0x020021B2 RID: 8626
public abstract class GClass4065
{
	// Token: 0x17002C82 RID: 11394
	// (get) Token: 0x06010BE4 RID: 68580 RVA: 0x0022E11F File Offset: 0x0022C31F
	// (set) Token: 0x06010BE5 RID: 68581 RVA: 0x0022E126 File Offset: 0x0022C326
	public static bool IsPlaying { get; set; }

	// Token: 0x14000471 RID: 1137
	// (add) Token: 0x06010BE6 RID: 68582 RVA: 0x0063AAA4 File Offset: 0x00638CA4
	// (remove) Token: 0x06010BE7 RID: 68583 RVA: 0x0063AAD8 File Offset: 0x00638CD8
	public static event Action<bool> OnPlayingStateChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = GClass4065.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref GClass4065.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = GClass4065.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref GClass4065.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000472 RID: 1138
	// (add) Token: 0x06010BE8 RID: 68584 RVA: 0x0063AB0C File Offset: 0x00638D0C
	// (remove) Token: 0x06010BE9 RID: 68585 RVA: 0x0063AB40 File Offset: 0x00638D40
	public static event Action<string> OnSubtitleChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = GClass4065.action_1;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref GClass4065.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = GClass4065.action_1;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref GClass4065.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06010BEA RID: 68586 RVA: 0x0063AB74 File Offset: 0x00638D74
	public static Task RunCombinedSequence(Animator animator, AnimationDictionary animationDictionary, List<GClass4071> animKeys, SecondaryAnimationDictionary secondaryAnimationDictionary, List<GClass4071> secondaryAnimKeys, uLipSyncBakedDataPlayer lipSyncPlayer, LipSyncDictionary lipSyncDictionary, List<GClass4072> lipSyncKeys, List<GClass4073> subtitleKeys)
	{
		GClass4065.Struct1309 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.animator = animator;
		@struct.animationDictionary = animationDictionary;
		@struct.animKeys = animKeys;
		@struct.secondaryAnimationDictionary = secondaryAnimationDictionary;
		@struct.secondaryAnimKeys = secondaryAnimKeys;
		@struct.lipSyncPlayer = lipSyncPlayer;
		@struct.lipSyncDictionary = lipSyncDictionary;
		@struct.lipSyncKeys = lipSyncKeys;
		@struct.subtitleKeys = subtitleKeys;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4065.Struct1309>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010BEB RID: 68587 RVA: 0x0063ABFC File Offset: 0x00638DFC
	public static Task smethod_0(Animator animator, AnimationDictionary animationDictionary, List<GClass4071> keysWithParams, CancellationToken cancellationToken)
	{
		GClass4065.Struct1308 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.animator = animator;
		@struct.animationDictionary = animationDictionary;
		@struct.keysWithParams = keysWithParams;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4065.Struct1308>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010BEC RID: 68588 RVA: 0x0063AC58 File Offset: 0x00638E58
	public static Task smethod_1(uLipSyncBakedDataPlayer lipSyncPlayer, LipSyncDictionary lipSyncDictionary, List<GClass4072> lipSyncKeys, CancellationToken cancellationToken)
	{
		GClass4065.Struct1310 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.lipSyncPlayer = lipSyncPlayer;
		@struct.lipSyncDictionary = lipSyncDictionary;
		@struct.lipSyncKeys = lipSyncKeys;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4065.Struct1310>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010BED RID: 68589 RVA: 0x0063ACB4 File Offset: 0x00638EB4
	public static Task smethod_2(List<GClass4073> subtitleKeys, CancellationToken cancellationToken)
	{
		GClass4065.Struct1311 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.subtitleKeys = subtitleKeys;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4065.Struct1311>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010BEE RID: 68590 RVA: 0x0022E12E File Offset: 0x0022C32E
	public static void StopSequence()
	{
		if (!GClass4065.IsPlaying)
		{
			return;
		}
		CancellationTokenSource cancellationTokenSource_ = GClass4065.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null)
		{
			cancellationTokenSource_.Cancel();
		}
		CancellationTokenSource cancellationTokenSource_2 = GClass4065.CancellationTokenSource_0;
		if (cancellationTokenSource_2 != null)
		{
			cancellationTokenSource_2.Dispose();
		}
		GClass4065.CancellationTokenSource_0 = null;
		GClass4065.smethod_3();
		UnityEngine.Debug.Log("[AnimSeqPlayer] Stop sequence");
	}

	// Token: 0x06010BEF RID: 68591 RVA: 0x0063AD00 File Offset: 0x00638F00
	public static void smethod_3()
	{
		GClass4065.IsPlaying = false;
		uLipSyncBakedDataPlayer ulipSyncBakedDataPlayer_ = GClass4065.ULipSyncBakedDataPlayer_0;
		if (ulipSyncBakedDataPlayer_ != null)
		{
			ulipSyncBakedDataPlayer_.Stop();
		}
		if (!string.IsNullOrEmpty(GClass4065.String_0))
		{
			Action<string> action = GClass4065.action_1;
			if (action != null)
			{
				action(string.Empty);
			}
			GClass4065.String_0 = null;
		}
		Action<bool> action2 = GClass4065.action_0;
		if (action2 == null)
		{
			return;
		}
		action2(GClass4065.IsPlaying);
	}

	// Token: 0x06010BF0 RID: 68592 RVA: 0x0063AD60 File Offset: 0x00638F60
	public static void smethod_4(AnimationDictionary sequenceDictionary)
	{
		if (sequenceDictionary == null)
		{
			return;
		}
		foreach (string key in sequenceDictionary.GetAllKeys())
		{
			AnimationElement animationElement;
			if (sequenceDictionary.TryGetValue(key, out animationElement) && animationElement != null && animationElement.props != null)
			{
				foreach (GameObject gameObject in animationElement.props)
				{
					if (!(gameObject == null))
					{
						gameObject.SetActive(false);
					}
				}
			}
		}
	}

	// Token: 0x06010BF1 RID: 68593 RVA: 0x0063AE00 File Offset: 0x00639000
	public static void smethod_5(GameObject[] props, bool active)
	{
		if (props == null)
		{
			return;
		}
		foreach (GameObject gameObject in props)
		{
			if (!(gameObject == null))
			{
				gameObject.SetActive(active);
			}
		}
	}

	// Token: 0x0400CD53 RID: 52563
	[CompilerGenerated]
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x0400CD54 RID: 52564
	[CompilerGenerated]
	private static Action<bool> action_0;

	// Token: 0x0400CD55 RID: 52565
	[CompilerGenerated]
	private static Action<string> action_1;

	// Token: 0x0400CD56 RID: 52566
	[NonSerialized]
	public static CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x0400CD57 RID: 52567
	[NonSerialized]
	public static string String_0;

	// Token: 0x0400CD58 RID: 52568
	[NonSerialized]
	public static uLipSyncBakedDataPlayer ULipSyncBakedDataPlayer_0;

	// Token: 0x020038FE RID: 14590
	[CompilerGenerated]
	[Serializable]
	public class Class3634
	{
		// Token: 0x060159BA RID: 88506 RVA: 0x0071D95C File Offset: 0x0071BB5C
		public int method_0(GClass4071 a, GClass4071 b)
		{
			return a.Start.CompareTo(b.Start);
		}

		// Token: 0x060159BB RID: 88507 RVA: 0x0071D980 File Offset: 0x0071BB80
		public int method_1(GClass4072 a, GClass4072 b)
		{
			return a.Start.CompareTo(b.Start);
		}

		// Token: 0x060159BC RID: 88508 RVA: 0x0071D9A4 File Offset: 0x0071BBA4
		public int method_2(GClass4073 a, GClass4073 b)
		{
			return a.Start.CompareTo(b.Start);
		}

		// Token: 0x0401260C RID: 75276
		public static readonly GClass4065.Class3634 class3634_0 = new GClass4065.Class3634();

		// Token: 0x0401260D RID: 75277
		public static Comparison<GClass4071> comparison_0;

		// Token: 0x0401260E RID: 75278
		public static Comparison<GClass4072> comparison_1;

		// Token: 0x0401260F RID: 75279
		public static Comparison<GClass4073> comparison_2;
	}

	// Token: 0x020038FF RID: 14591
	[CompilerGenerated]
	public class Class3635
	{
		// Token: 0x060159BE RID: 88510 RVA: 0x0071D9C8 File Offset: 0x0071BBC8
		public Task method_0(AnimationElement element, float delay)
		{
			GClass4065.Class3635.Struct1307 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.class3635_0 = this;
			@struct.element = element;
			@struct.delay = delay;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GClass4065.Class3635.Struct1307>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x04012610 RID: 75280
		public CancellationToken cancellationToken;

		// Token: 0x04012611 RID: 75281
		public Animator animator;

		// Token: 0x02003AF9 RID: 15097
		[StructLayout(LayoutKind.Auto)]
		public struct Struct1307 : IAsyncStateMachine
		{
			// Token: 0x0601623A RID: 90682 RVA: 0x0073E14C File Offset: 0x0073C34C
			public void MoveNext()
			{
				int num = this.int_0;
				GClass4065.Class3635 @class = this.class3635_0;
				try
				{
					TaskAwaiter taskAwaiter_;
					if (num != 0)
					{
						taskAwaiter_ = Task.Delay((int)(this.delay * 1000f), @class.cancellationToken).GetAwaiter();
						if (!taskAwaiter_.IsCompleted)
						{
							this.int_0 = 0;
							this.TaskAwaiter_0 = taskAwaiter_;
							this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, GClass4065.Class3635.Struct1307>(ref taskAwaiter_, ref this);
							return;
						}
					}
					else
					{
						taskAwaiter_ = this.TaskAwaiter_0;
						this.TaskAwaiter_0 = default(TaskAwaiter);
						this.int_0 = -1;
					}
					taskAwaiter_.GetResult();
					if (!@class.cancellationToken.IsCancellationRequested)
					{
						if (!string.IsNullOrEmpty(this.element.exitIntName))
						{
							@class.animator.SetInteger(this.element.exitIntName, this.element.exitIntValue);
						}
						@class.animator.SetTrigger(this.element.exitTriggerName);
					}
				}
				catch (Exception exception)
				{
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetException(exception);
					return;
				}
				this.int_0 = -2;
				this.asyncTaskMethodBuilder_0.SetResult();
			}

			// Token: 0x0601623B RID: 90683 RVA: 0x00269FB4 File Offset: 0x002681B4
			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
			}

			// Token: 0x04012D4C RID: 77132
			public int int_0;

			// Token: 0x04012D4D RID: 77133
			public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

			// Token: 0x04012D4E RID: 77134
			public float delay;

			// Token: 0x04012D4F RID: 77135
			public GClass4065.Class3635 class3635_0;

			// Token: 0x04012D50 RID: 77136
			public AnimationElement element;

			// Token: 0x04012D51 RID: 77137
			[NonSerialized]
			public TaskAwaiter TaskAwaiter_0;
		}
	}
}
