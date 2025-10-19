using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.DataProviding;
using EFT.GlobalEvents;

// Token: 0x02001B7B RID: 7035
public class GlobalEventHandlerClass
{
	// Token: 0x1700247A RID: 9338
	// (get) Token: 0x0600D5F1 RID: 54769 RVA: 0x0020593E File Offset: 0x00203B3E
	public static GlobalEventHandlerClass Instance
	{
		get
		{
			if (GlobalEventHandlerClass.GlobalEventHandlerClass == null)
			{
				GlobalEventHandlerClass.GlobalEventHandlerClass = new GlobalEventHandlerClass();
			}
			return GlobalEventHandlerClass.GlobalEventHandlerClass;
		}
	}

	// Token: 0x1400038F RID: 911
	// (add) Token: 0x0600D5F2 RID: 54770 RVA: 0x00577118 File Offset: 0x00575318
	// (remove) Token: 0x0600D5F3 RID: 54771 RVA: 0x0057714C File Offset: 0x0057534C
	public static event Action<GClass3542> OnEventInvoked
	{
		[CompilerGenerated]
		add
		{
			Action<GClass3542> action = GlobalEventHandlerClass.action_0;
			Action<GClass3542> action2;
			do
			{
				action2 = action;
				Action<GClass3542> value2 = (Action<GClass3542>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3542>>(ref GlobalEventHandlerClass.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass3542> action = GlobalEventHandlerClass.action_0;
			Action<GClass3542> action2;
			do
			{
				action2 = action;
				Action<GClass3542> value2 = (Action<GClass3542>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3542>>(ref GlobalEventHandlerClass.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600D5F4 RID: 54772 RVA: 0x00205956 File Offset: 0x00203B56
	public void Initialize()
	{
		if (this.Bool_0)
		{
			return;
		}
		GClass3670.CreateData<CommonEventData>(EDataLifeTime.ApplicationLifecycle);
		GClass3542.InvokeAction += GlobalEventHandlerClass.GlobalEventHandlerClass.method_0;
		this.Bool_0 = true;
	}

	// Token: 0x0600D5F5 RID: 54773 RVA: 0x00577180 File Offset: 0x00575380
	public void method_0(Type eventType, GClass3542 invokedEvent)
	{
		Action<GClass3542> action = GlobalEventHandlerClass.action_0;
		if (action != null)
		{
			action(invokedEvent);
		}
		List<Action<GClass3542>> list;
		if (this.Dictionary_0.TryGetValue(eventType, out list))
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				list[i](invokedEvent);
			}
		}
	}

	// Token: 0x0600D5F6 RID: 54774 RVA: 0x00205984 File Offset: 0x00203B84
	public T CreateCommonEvent<T>() where T : GClass3542
	{
		return GClass3670.GetData<CommonEventData>().Create<T>();
	}

	// Token: 0x0600D5F7 RID: 54775 RVA: 0x00205990 File Offset: 0x00203B90
	public static T CreateEvent<T>() where T : GClass3542
	{
		return GClass3670.GetData<CommonEventData>().Create<T>();
	}

	// Token: 0x0600D5F8 RID: 54776 RVA: 0x0020599C File Offset: 0x00203B9C
	public static bool TryGetEvents<T>(out List<T> eventList) where T : GClass3542
	{
		return GClass3670.GetData<CommonEventData>().TryGet<T>(out eventList);
	}

	// Token: 0x0600D5F9 RID: 54777 RVA: 0x002059A9 File Offset: 0x00203BA9
	public static bool TryGetEvents(string eventName, out List<GInterface450> eventList)
	{
		return GClass3670.GetData<CommonEventData>().TryGet(eventName, out eventList);
	}

	// Token: 0x0600D5FA RID: 54778 RVA: 0x002059B7 File Offset: 0x00203BB7
	public G CreateEvent<T, G>() where T : CommonEventData where G : GClass3542
	{
		return GClass3670.GetData<T>().Create<G>();
	}

	// Token: 0x0600D5FB RID: 54779 RVA: 0x005771D0 File Offset: 0x005753D0
	public Action SubscribeOnEvent<T>(Action<T> callback) where T : GClass3542
	{
		GlobalEventHandlerClass.Class2532<T> @class = new GlobalEventHandlerClass.Class2532<T>();
		@class.callback = callback;
		@class.GlobalEventHandlerClass = this;
		@class.type = typeof(T);
		if (!this.Dictionary_0.ContainsKey(@class.type))
		{
			this.Dictionary_0[@class.type] = new List<Action<GClass3542>>();
		}
		@class.callbackAction = new Action<GClass3542>(@class.method_0);
		this.Dictionary_0[@class.type].Add(@class.callbackAction);
		return new Action(@class.method_1);
	}

	// Token: 0x0600D5FC RID: 54780 RVA: 0x002059C8 File Offset: 0x00203BC8
	public void ApplyEvents()
	{
		GClass3670.GetData<CommonEventData>().Apply();
	}

	// Token: 0x0600D5FD RID: 54781 RVA: 0x002059D4 File Offset: 0x00203BD4
	public void ClearEvents()
	{
		GClass3670.GetData<CommonEventData>().Clear();
	}

	// Token: 0x0400A513 RID: 42259
	[NonSerialized]
	public static GlobalEventHandlerClass GlobalEventHandlerClass;

	// Token: 0x0400A514 RID: 42260
	[CompilerGenerated]
	private static Action<GClass3542> action_0;

	// Token: 0x0400A515 RID: 42261
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A516 RID: 42262
	[NonSerialized]
	public Dictionary<Type, List<Action<GClass3542>>> Dictionary_0 = new Dictionary<Type, List<Action<GClass3542>>>();

	// Token: 0x0200326C RID: 12908
	[CompilerGenerated]
	public class Class2532<T> where T : GClass3542
	{
		// Token: 0x06014459 RID: 83033 RVA: 0x002547D4 File Offset: 0x002529D4
		public void method_0(GClass3542 e)
		{
			this.callback((T)((object)e));
		}

		// Token: 0x0601445A RID: 83034 RVA: 0x002547E7 File Offset: 0x002529E7
		public void method_1()
		{
			this.GlobalEventHandlerClass.Dictionary_0[this.type].Remove(this.callbackAction);
		}

		// Token: 0x04010F08 RID: 69384
		public Action<T> callback;

		// Token: 0x04010F09 RID: 69385
		public GlobalEventHandlerClass GlobalEventHandlerClass;

		// Token: 0x04010F0A RID: 69386
		public Type type;

		// Token: 0x04010F0B RID: 69387
		public Action<GClass3542> callbackAction;
	}
}
