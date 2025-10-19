using System;
using EFT.GlobalEvents;

namespace EFT.GameTriggers
{
	// Token: 0x02001BFF RID: 7167
	public class TriggerEventServer : SyncEventFromServer
	{
		// Token: 0x17002555 RID: 9557
		// (get) Token: 0x0600D961 RID: 55649 RVA: 0x00207FAD File Offset: 0x002061AD
		// (set) Token: 0x0600D962 RID: 55650 RVA: 0x00207FB5 File Offset: 0x002061B5
		public int TriggerId { get; set; }

		// Token: 0x0600D963 RID: 55651 RVA: 0x00207FBE File Offset: 0x002061BE
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.TriggerId);
		}

		// Token: 0x0600D964 RID: 55652 RVA: 0x00207FCD File Offset: 0x002061CD
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.TriggerId = readerStream.ReadInt32();
		}

		// Token: 0x0600D965 RID: 55653 RVA: 0x00207FDC File Offset: 0x002061DC
		public override void Reset()
		{
			this.TriggerId = 0;
		}
	}
}
