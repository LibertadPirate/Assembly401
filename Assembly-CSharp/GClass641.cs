using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02000517 RID: 1303
public class GClass641
{
	// Token: 0x06002AE4 RID: 10980 RVA: 0x00321D3C File Offset: 0x0031FF3C
	public GClass641.IBotTimer MakeTimer(float endTime, float duration, bool isLopped = false)
	{
		GClass641.Class298 @class = new GClass641.Class298();
		@class.gclass641_0 = this;
		@class.timer = new GClass641.Class297();
		@class.timer.Init(new Action(@class.method_0), new Action(@class.method_1));
		@class.timer.Start(endTime, duration, isLopped);
		return @class.timer;
	}

	// Token: 0x06002AE5 RID: 10981 RVA: 0x00321D98 File Offset: 0x0031FF98
	public GClass641.IBotTimer MakeTimer(TimeSpan duration, bool isLopped = false)
	{
		float num = (float)duration.TotalSeconds;
		return this.MakeTimer(Time.time + num, num, isLopped);
	}

	// Token: 0x06002AE6 RID: 10982 RVA: 0x00321DC0 File Offset: 0x0031FFC0
	public void Update()
	{
		LinkedListNode<GClass641.Class297> next;
		for (LinkedListNode<GClass641.Class297> linkedListNode = this.LinkedList_0.First; linkedListNode != null; linkedListNode = next)
		{
			next = linkedListNode.Next;
			if (Time.time <= linkedListNode.Value.EndTime)
			{
				break;
			}
			GClass641.Class297 value = linkedListNode.Value;
			if (value.IsLoopped)
			{
				value.Restart(value.EndTime + value.Duration);
			}
			else
			{
				value.Stop(false);
			}
			value.Fire();
		}
	}

	// Token: 0x06002AE7 RID: 10983 RVA: 0x00321E2C File Offset: 0x0032002C
	public void method_0(GClass641.Class297 timer)
	{
		LinkedListNode<GClass641.Class297> linkedListNode = this.LinkedList_0.First;
		if (linkedListNode == null)
		{
			this.LinkedList_0.AddFirst(timer);
			return;
		}
		while (linkedListNode != null)
		{
			LinkedListNode<GClass641.Class297> next = linkedListNode.Next;
			if (linkedListNode.Value.EndTime > timer.EndTime)
			{
				this.LinkedList_0.AddBefore(linkedListNode, timer);
				return;
			}
			linkedListNode = next;
		}
		this.LinkedList_0.AddLast(timer);
	}

	// Token: 0x06002AE8 RID: 10984 RVA: 0x00321E94 File Offset: 0x00320094
	public void StopAllTimers()
	{
		foreach (GClass641.Class297 @class in this.LinkedList_0.ToList<GClass641.Class297>())
		{
			@class.Stop(false);
		}
		this.LinkedList_0.Clear();
	}

	// Token: 0x04002228 RID: 8744
	[NonSerialized]
	public LinkedList<GClass641.Class297> LinkedList_0 = new LinkedList<GClass641.Class297>();

	// Token: 0x020022F3 RID: 8947
	public interface IBotTimer
	{
		// Token: 0x14000473 RID: 1139
		// (add) Token: 0x06010F7D RID: 69501
		// (remove) Token: 0x06010F7E RID: 69502
		event Action OnTimer;

		// Token: 0x17002CB8 RID: 11448
		// (get) Token: 0x06010F7F RID: 69503
		float Duration { get; }

		// Token: 0x17002CB9 RID: 11449
		// (get) Token: 0x06010F80 RID: 69504
		float StartTime { get; }

		// Token: 0x17002CBA RID: 11450
		// (get) Token: 0x06010F81 RID: 69505
		float EndTime { get; }

		// Token: 0x17002CBB RID: 11451
		// (get) Token: 0x06010F82 RID: 69506
		float TimeLeft { get; }

		// Token: 0x17002CBC RID: 11452
		// (get) Token: 0x06010F83 RID: 69507
		bool IsLoopped { get; }

		// Token: 0x17002CBD RID: 11453
		// (get) Token: 0x06010F84 RID: 69508
		bool IsActive { get; }

		// Token: 0x06010F85 RID: 69509
		void Stop(bool shallFire = false);

		// Token: 0x06010F86 RID: 69510
		void Restart(float endTime);
	}

	// Token: 0x020022F4 RID: 8948
	public class Class297 : GClass641.IBotTimer
	{
		// Token: 0x14000474 RID: 1140
		// (add) Token: 0x06010F87 RID: 69511 RVA: 0x00647138 File Offset: 0x00645338
		// (remove) Token: 0x06010F88 RID: 69512 RVA: 0x00647170 File Offset: 0x00645370
		public event Action OnTimer
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002CBE RID: 11454
		// (get) Token: 0x06010F89 RID: 69513 RVA: 0x00230998 File Offset: 0x0022EB98
		// (set) Token: 0x06010F8A RID: 69514 RVA: 0x002309A0 File Offset: 0x0022EBA0
		public float EndTime { get; set; }

		// Token: 0x17002CBF RID: 11455
		// (get) Token: 0x06010F8B RID: 69515 RVA: 0x002309A9 File Offset: 0x0022EBA9
		// (set) Token: 0x06010F8C RID: 69516 RVA: 0x002309B1 File Offset: 0x0022EBB1
		public float Duration { get; set; }

		// Token: 0x17002CC0 RID: 11456
		// (get) Token: 0x06010F8D RID: 69517 RVA: 0x002309BA File Offset: 0x0022EBBA
		public float TimeLeft
		{
			get
			{
				return this.EndTime - Time.time;
			}
		}

		// Token: 0x17002CC1 RID: 11457
		// (get) Token: 0x06010F8E RID: 69518 RVA: 0x002309C8 File Offset: 0x0022EBC8
		public float StartTime
		{
			get
			{
				return this.EndTime - this.Duration;
			}
		}

		// Token: 0x17002CC2 RID: 11458
		// (get) Token: 0x06010F8F RID: 69519 RVA: 0x002309D7 File Offset: 0x0022EBD7
		// (set) Token: 0x06010F90 RID: 69520 RVA: 0x002309DF File Offset: 0x0022EBDF
		public bool IsLoopped { get; set; }

		// Token: 0x17002CC3 RID: 11459
		// (get) Token: 0x06010F91 RID: 69521 RVA: 0x002309E8 File Offset: 0x0022EBE8
		// (set) Token: 0x06010F92 RID: 69522 RVA: 0x002309F0 File Offset: 0x0022EBF0
		public bool IsActive { get; set; }

		// Token: 0x06010F93 RID: 69523 RVA: 0x002309F9 File Offset: 0x0022EBF9
		public void Init(Action onStop, Action onStart)
		{
			this.Action_0 = onStop;
			this.Action_1 = onStart;
		}

		// Token: 0x06010F94 RID: 69524 RVA: 0x00230A09 File Offset: 0x0022EC09
		public void Start(float endTime, float duration, bool isLopped = false)
		{
			this.EndTime = endTime;
			this.Duration = duration;
			this.IsLoopped = isLopped;
			this.Action_1();
			this.IsActive = true;
		}

		// Token: 0x06010F95 RID: 69525 RVA: 0x00230A32 File Offset: 0x0022EC32
		public void Stop(bool shallFire = false)
		{
			if (!this.IsActive)
			{
				Debug.LogError("Trying to stop inactive timer.");
				return;
			}
			this.Action_0();
			this.IsActive = false;
			if (shallFire)
			{
				this.Fire();
			}
		}

		// Token: 0x06010F96 RID: 69526 RVA: 0x006471A8 File Offset: 0x006453A8
		public void Fire()
		{
			try
			{
				if (this.action_2 != null)
				{
					this.action_2();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				if (this.IsActive)
				{
					this.Stop(false);
				}
			}
		}

		// Token: 0x06010F97 RID: 69527 RVA: 0x00230A62 File Offset: 0x0022EC62
		public void Restart(float endTime)
		{
			this.Action_0();
			this.EndTime = endTime;
			this.Action_1();
		}

		// Token: 0x0400D21C RID: 53788
		[NonSerialized]
		public Action Action_0;

		// Token: 0x0400D21D RID: 53789
		[NonSerialized]
		public Action Action_1;

		// Token: 0x0400D21E RID: 53790
		[CompilerGenerated]
		private Action action_2;

		// Token: 0x0400D21F RID: 53791
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400D220 RID: 53792
		[CompilerGenerated]
		[NonSerialized]
		public float Float_1;

		// Token: 0x0400D221 RID: 53793
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400D222 RID: 53794
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_1;
	}

	// Token: 0x020022F5 RID: 8949
	[CompilerGenerated]
	public class Class298
	{
		// Token: 0x06010F9A RID: 69530 RVA: 0x00230A91 File Offset: 0x0022EC91
		public void method_0()
		{
			this.gclass641_0.LinkedList_0.Remove(this.timer);
		}

		// Token: 0x06010F9B RID: 69531 RVA: 0x00230AAA File Offset: 0x0022ECAA
		public void method_1()
		{
			this.gclass641_0.method_0(this.timer);
		}

		// Token: 0x0400D223 RID: 53795
		public GClass641 gclass641_0;

		// Token: 0x0400D224 RID: 53796
		public GClass641.Class297 timer;
	}
}
