using System;
using EFT.GlobalEvents;

namespace EFT.Interactive.SecretExfiltrations
{
	// Token: 0x02001D2C RID: 7468
	public class SecretExfiltrationPointFoundSyncEvent : SyncEventFromClient
	{
		// Token: 0x1700277F RID: 10111
		// (get) Token: 0x0600E4C1 RID: 58561 RVA: 0x002100D2 File Offset: 0x0020E2D2
		// (set) Token: 0x0600E4C2 RID: 58562 RVA: 0x002100DA File Offset: 0x0020E2DA
		public int PlayerId { get; set; }

		// Token: 0x0600E4C3 RID: 58563 RVA: 0x002100E3 File Offset: 0x0020E2E3
		public override void Reset()
		{
			this.PlayerId = 0;
			this.ExitName = null;
			this.ShareExitToGroup = false;
		}

		// Token: 0x0600E4C4 RID: 58564 RVA: 0x002100FA File Offset: 0x0020E2FA
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PlayerId);
			writerStream.Write(this.ExitName);
			writerStream.Write(this.ShareExitToGroup);
		}

		// Token: 0x0600E4C5 RID: 58565 RVA: 0x00210123 File Offset: 0x0020E323
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PlayerId = readerStream.ReadInt32();
			this.ExitName = readerStream.ReadString(new uint?(1600U));
			this.ShareExitToGroup = readerStream.ReadBool();
		}

		// Token: 0x0600E4C6 RID: 58566 RVA: 0x00210156 File Offset: 0x0020E356
		public void Invoke(int playerId, string exitName, bool shareExit)
		{
			this.PlayerId = playerId;
			this.ExitName = exitName;
			this.ShareExitToGroup = shareExit;
			base.Invoke();
		}

		// Token: 0x0400ACBF RID: 44223
		public string ExitName;

		// Token: 0x0400ACC0 RID: 44224
		public bool ShareExitToGroup;
	}
}
