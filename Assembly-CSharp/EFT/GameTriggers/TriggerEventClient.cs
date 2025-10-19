using System;
using EFT.GlobalEvents;

namespace EFT.GameTriggers
{
	// Token: 0x02001BFE RID: 7166
	public class TriggerEventClient : SyncEventFromClient
	{
		// Token: 0x17002553 RID: 9555
		// (get) Token: 0x0600D959 RID: 55641 RVA: 0x00207F51 File Offset: 0x00206151
		// (set) Token: 0x0600D95A RID: 55642 RVA: 0x00207F59 File Offset: 0x00206159
		public int TriggerId { get; set; }

		// Token: 0x17002554 RID: 9556
		// (get) Token: 0x0600D95B RID: 55643 RVA: 0x00207F62 File Offset: 0x00206162
		// (set) Token: 0x0600D95C RID: 55644 RVA: 0x00207F6A File Offset: 0x0020616A
		public new string OriginProfileId { get; set; }

		// Token: 0x0600D95D RID: 55645 RVA: 0x00207F73 File Offset: 0x00206173
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.TriggerId);
		}

		// Token: 0x0600D95E RID: 55646 RVA: 0x00207F82 File Offset: 0x00206182
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.TriggerId = readerStream.ReadInt32();
		}

		// Token: 0x0600D95F RID: 55647 RVA: 0x00207F91 File Offset: 0x00206191
		public override void Reset()
		{
			this.OriginProfileId = string.Empty;
			this.TriggerId = 0;
		}
	}
}
