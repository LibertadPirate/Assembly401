using System;
using Comfort.Common;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BE7 RID: 7143
	public class HandlerBotsEvent : BaseTriggerHandler
	{
		// Token: 0x0600D89E RID: 55454 RVA: 0x00207753 File Offset: 0x00205953
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._triggerId, new Action<TriggerEvent>(this.method_0));
		}

		// Token: 0x0600D89F RID: 55455 RVA: 0x00207771 File Offset: 0x00205971
		public void method_0(TriggerEvent triggerEvent)
		{
			if (!base.HasAuthority())
			{
				return;
			}
			if (Singleton<BotEventHandler>.Instance == null)
			{
				return;
			}
			Singleton<BotEventHandler>.Instance.AnyEvent(this._botsEventId);
		}

		// Token: 0x0400A60D RID: 42509
		[SerializeField]
		private string _botsEventId;
	}
}
