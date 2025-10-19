using System;

namespace EFT.GameTriggers
{
	// Token: 0x02001BFD RID: 7165
	public class TriggerEvent : GClass3542
	{
		// Token: 0x17002551 RID: 9553
		// (get) Token: 0x0600D953 RID: 55635 RVA: 0x00207F13 File Offset: 0x00206113
		// (set) Token: 0x0600D954 RID: 55636 RVA: 0x00207F1B File Offset: 0x0020611B
		public int TriggerId { get; set; }

		// Token: 0x17002552 RID: 9554
		// (get) Token: 0x0600D955 RID: 55637 RVA: 0x00207F24 File Offset: 0x00206124
		// (set) Token: 0x0600D956 RID: 55638 RVA: 0x00207F2C File Offset: 0x0020612C
		public string OriginProfileId { get; set; }

		// Token: 0x0600D957 RID: 55639 RVA: 0x00207F35 File Offset: 0x00206135
		public override void Reset()
		{
			this.TriggerId = 0;
			this.OriginProfileId = string.Empty;
		}
	}
}
