using System;
using EFT.GameTriggers;

// Token: 0x02001C06 RID: 7174
public class GClass3594 : GClass3592
{
	// Token: 0x0600D99F RID: 55711 RVA: 0x0020824B File Offset: 0x0020644B
	public override void Emit(string triggerId, string originProfileId)
	{
		if (this.HashSet_0.Contains(triggerId))
		{
			return;
		}
		TriggerEvent triggerEvent = GlobalEventHandlerClass.Instance.CreateCommonEvent<TriggerEvent>();
		triggerEvent.TriggerId = triggerId.GetStableHashCode();
		triggerEvent.OriginProfileId = originProfileId;
		triggerEvent.Invoke();
	}
}
