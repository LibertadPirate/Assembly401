using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B78 RID: 7032
	public abstract class SyncEventFromClient : SyncEvent, GInterface451, GInterface453, GInterface450
	{
		// Token: 0x17002476 RID: 9334
		// (get) Token: 0x0600D5D9 RID: 54745 RVA: 0x00205844 File Offset: 0x00203A44
		// (set) Token: 0x0600D5DA RID: 54746 RVA: 0x0020584C File Offset: 0x00203A4C
		public string OriginProfileId { get; set; }

		// Token: 0x0600D5DB RID: 54747 RVA: 0x00205855 File Offset: 0x00203A55
		public SyncEventFromClient()
		{
		}
	}
}
