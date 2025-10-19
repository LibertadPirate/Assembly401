using System;
using EFT.Interactive;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BEC RID: 7148
	public class HandlerExfiltration : BaseTriggerHandler
	{
		// Token: 0x0600D8C1 RID: 55489 RVA: 0x00207908 File Offset: 0x00205B08
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._triggerId, new Action(this.method_0));
		}

		// Token: 0x0600D8C2 RID: 55490 RVA: 0x00207926 File Offset: 0x00205B26
		public void method_0()
		{
			if (this._exfiltrationPoint == null)
			{
				return;
			}
			this._exfiltrationPoint.ExternalSetStatus(this._targetStatus, "");
		}

		// Token: 0x0400A61C RID: 42524
		[SerializeField]
		private ExfiltrationPoint _exfiltrationPoint;

		// Token: 0x0400A61D RID: 42525
		[SerializeField]
		private EExfiltrationStatus _targetStatus;
	}
}
