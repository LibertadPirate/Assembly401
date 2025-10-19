using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.GameTriggers;
using UnityEngine;

// Token: 0x02001C05 RID: 7173
public class GClass3593 : GClass3592
{
	// Token: 0x0600D99A RID: 55706 RVA: 0x00208217 File Offset: 0x00206417
	public GClass3593()
	{
		this.HashSet_1 = new HashSet<int>();
		this.List_0.Add(GlobalEventHandlerClass.Instance.SubscribeOnEvent<TriggerEventClient>(new Action<TriggerEventClient>(this.method_1)));
	}

	// Token: 0x0600D99B RID: 55707 RVA: 0x0057D85C File Offset: 0x0057BA5C
	public void SetClientAuthorityTriggers()
	{
		foreach (GInterface457 ginterface in LocationScene.GetAllObjectsNoBehaviour<GInterface457>())
		{
			if (ginterface.IsClientAuthority)
			{
				foreach (string text in ginterface.OutputTriggerIds)
				{
					this.HashSet_1.Add(text.GetStableHashCode());
				}
			}
		}
	}

	// Token: 0x0600D99C RID: 55708 RVA: 0x0057D8F4 File Offset: 0x0057BAF4
	public override void Emit(string triggerId, string originProfileId)
	{
		if (this.HashSet_0.Contains(triggerId))
		{
			return;
		}
		TriggerEventServer triggerEventServer = GlobalEventHandlerClass.Instance.CreateCommonEvent<TriggerEventServer>();
		triggerEventServer.TriggerId = triggerId.GetStableHashCode();
		triggerEventServer.Invoke();
		TriggerEvent triggerEvent = GlobalEventHandlerClass.Instance.CreateCommonEvent<TriggerEvent>();
		triggerEvent.TriggerId = triggerId.GetStableHashCode();
		triggerEvent.OriginProfileId = originProfileId;
		triggerEvent.Invoke();
	}

	// Token: 0x0600D99D RID: 55709 RVA: 0x0057D950 File Offset: 0x0057BB50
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

	// Token: 0x0600D99E RID: 55710 RVA: 0x0057D9B0 File Offset: 0x0057BBB0
	[CompilerGenerated]
	public void method_1(TriggerEventClient eventFromClient)
	{
		if (!this.HashSet_1.Contains(eventFromClient.TriggerId))
		{
			Debug.LogError(string.Format("Not allowed trigger from player: {0} trigger id:{1}", eventFromClient.OriginProfileId, eventFromClient.TriggerId));
			return;
		}
		TriggerEvent triggerEvent = GlobalEventHandlerClass.Instance.CreateCommonEvent<TriggerEvent>();
		triggerEvent.TriggerId = eventFromClient.TriggerId;
		triggerEvent.OriginProfileId = eventFromClient.OriginProfileId;
		triggerEvent.Invoke();
		TriggerEventServer triggerEventServer = GlobalEventHandlerClass.Instance.CreateCommonEvent<TriggerEventServer>();
		triggerEventServer.TriggerId = eventFromClient.TriggerId;
		triggerEventServer.Invoke();
	}

	// Token: 0x0400A689 RID: 42633
	[NonSerialized]
	public HashSet<int> HashSet_1;
}
