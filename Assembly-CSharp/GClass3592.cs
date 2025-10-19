using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.GameTriggers;

// Token: 0x02001C04 RID: 7172
public abstract class GClass3592 : IDisposable
{
	// Token: 0x17002566 RID: 9574
	// (get) Token: 0x0600D990 RID: 55696 RVA: 0x002081DD File Offset: 0x002063DD
	public static GClass3592 Instance
	{
		get
		{
			return Singleton<GameWorld>.Instance.TriggersEmitter;
		}
	}

	// Token: 0x0600D991 RID: 55697 RVA: 0x0057D624 File Offset: 0x0057B824
	public GClass3592()
	{
		this.List_0.Add(GlobalEventHandlerClass.Instance.SubscribeOnEvent<TriggerEvent>(new Action<TriggerEvent>(this.method_0)));
	}

	// Token: 0x0600D992 RID: 55698 RVA: 0x0057D684 File Offset: 0x0057B884
	public void method_0(TriggerEvent triggerEvent)
	{
		foreach (Action<TriggerEvent> action in this.List_1)
		{
			if (action != null)
			{
				action(triggerEvent);
			}
		}
		List<Action<TriggerEvent>> list;
		if (!this.Dictionary_0.TryGetValue(triggerEvent.TriggerId, out list))
		{
			return;
		}
		foreach (Action<TriggerEvent> action2 in list)
		{
			if (action2 != null)
			{
				action2(triggerEvent);
			}
		}
	}

	// Token: 0x0600D993 RID: 55699
	public abstract void Emit(string triggerId, string originProfileId);

	// Token: 0x0600D994 RID: 55700 RVA: 0x0057D734 File Offset: 0x0057B934
	public virtual void Dispose()
	{
		this.HashSet_0.Clear();
		foreach (Action action in this.List_0)
		{
			if (action != null)
			{
				action();
			}
		}
	}

	// Token: 0x0600D995 RID: 55701 RVA: 0x0057D798 File Offset: 0x0057B998
	public void Subscribe(string triggerId, Action onTriggerEvent)
	{
		GClass3592.Class2601 @class = new GClass3592.Class2601();
		@class.onTriggerEvent = onTriggerEvent;
		this.Subscribe(triggerId, new Action<TriggerEvent>(@class.method_0));
	}

	// Token: 0x0600D996 RID: 55702 RVA: 0x0057D7C8 File Offset: 0x0057B9C8
	public void Subscribe(string triggerId, Action<TriggerEvent> onTriggerEvent)
	{
		if (string.IsNullOrEmpty(triggerId))
		{
			return;
		}
		int stableHashCode = triggerId.GetStableHashCode();
		List<Action<TriggerEvent>> list;
		if (!this.Dictionary_0.TryGetValue(stableHashCode, out list))
		{
			list = new List<Action<TriggerEvent>>();
			this.Dictionary_0.Add(stableHashCode, list);
		}
		list.Add(onTriggerEvent);
	}

	// Token: 0x0600D997 RID: 55703 RVA: 0x002081E9 File Offset: 0x002063E9
	public void SetTriggerState(string triggerId, bool state)
	{
		if (state)
		{
			this.HashSet_0.Remove(triggerId);
			return;
		}
		this.HashSet_0.Add(triggerId);
	}

	// Token: 0x0600D998 RID: 55704 RVA: 0x00208209 File Offset: 0x00206409
	public void Subscribe(Action<TriggerEvent> onTriggerEvent)
	{
		this.List_1.Add(onTriggerEvent);
	}

	// Token: 0x0600D999 RID: 55705 RVA: 0x0057D810 File Offset: 0x0057BA10
	public void Subscribe(IEnumerable<string> triggerIds, Action<TriggerEvent> onTriggerEvent)
	{
		foreach (string triggerId in triggerIds)
		{
			this.Subscribe(triggerId, onTriggerEvent);
		}
	}

	// Token: 0x0400A685 RID: 42629
	[NonSerialized]
	public List<Action> List_0 = new List<Action>();

	// Token: 0x0400A686 RID: 42630
	[NonSerialized]
	public Dictionary<int, List<Action<TriggerEvent>>> Dictionary_0 = new Dictionary<int, List<Action<TriggerEvent>>>();

	// Token: 0x0400A687 RID: 42631
	[NonSerialized]
	public List<Action<TriggerEvent>> List_1 = new List<Action<TriggerEvent>>();

	// Token: 0x0400A688 RID: 42632
	[NonSerialized]
	public HashSet<string> HashSet_0 = new HashSet<string>();

	// Token: 0x020032DC RID: 13020
	[CompilerGenerated]
	public class Class2601
	{
		// Token: 0x0601462E RID: 83502 RVA: 0x00255803 File Offset: 0x00253A03
		public void method_0(TriggerEvent _)
		{
			Action action = this.onTriggerEvent;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0401106F RID: 69743
		public Action onTriggerEvent;
	}
}
