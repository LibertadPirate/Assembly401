using System;
using System.Runtime.CompilerServices;
using EFT.GameTriggers;

// Token: 0x02001C07 RID: 7175
public class GClass3595 : GClass3592
{
	// Token: 0x0600D9A1 RID: 55713 RVA: 0x00208286 File Offset: 0x00206486
	public GClass3595()
	{
		this.List_0.Add(GlobalEventHandlerClass.Instance.SubscribeOnEvent<TriggerEventServer>(new Action<TriggerEventServer>(GClass3595.Class2602.class2602_0.method_0)));
	}

	// Token: 0x0600D9A2 RID: 55714 RVA: 0x002082C2 File Offset: 0x002064C2
	public override void Emit(string triggerId, string _)
	{
		if (this.HashSet_0.Contains(triggerId))
		{
			return;
		}
		TriggerEventClient triggerEventClient = GlobalEventHandlerClass.Instance.CreateCommonEvent<TriggerEventClient>();
		triggerEventClient.TriggerId = triggerId.GetStableHashCode();
		triggerEventClient.OriginProfileId = string.Empty;
		triggerEventClient.Invoke();
	}

	// Token: 0x0600D9A3 RID: 55715 RVA: 0x0057DA34 File Offset: 0x0057BC34
	public override void Dispose()
	{
		base.Dispose();
		foreach (Action action in this.List_0)
		{
			if (action != null)
			{
				action();
			}
		}
	}

	// Token: 0x020032DD RID: 13021
	[CompilerGenerated]
	[Serializable]
	public class Class2602
	{
		// Token: 0x06014631 RID: 83505 RVA: 0x00255829 File Offset: 0x00253A29
		public void method_0(TriggerEventServer eventFromServer)
		{
			TriggerEvent triggerEvent = GlobalEventHandlerClass.Instance.CreateCommonEvent<TriggerEvent>();
			triggerEvent.TriggerId = eventFromServer.TriggerId;
			triggerEvent.OriginProfileId = string.Empty;
			triggerEvent.Invoke();
		}

		// Token: 0x04011070 RID: 69744
		public static readonly GClass3595.Class2602 class2602_0 = new GClass3595.Class2602();

		// Token: 0x04011071 RID: 69745
		public static Action<TriggerEventServer> action_0;
	}
}
