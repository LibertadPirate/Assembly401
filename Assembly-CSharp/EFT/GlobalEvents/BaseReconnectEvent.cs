using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B80 RID: 7040
	public class BaseReconnectEvent : SyncEventFromServer
	{
		// Token: 0x1700247C RID: 9340
		// (get) Token: 0x0600D605 RID: 54789 RVA: 0x002059F3 File Offset: 0x00203BF3
		// (set) Token: 0x0600D606 RID: 54790 RVA: 0x002059FB File Offset: 0x00203BFB
		public int PlayerID { get; set; }

		// Token: 0x0600D607 RID: 54791 RVA: 0x00205A04 File Offset: 0x00203C04
		public void Invoke(int playerId)
		{
			this.PlayerID = playerId;
			base.Invoke();
		}

		// Token: 0x0600D608 RID: 54792 RVA: 0x00205A13 File Offset: 0x00203C13
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PlayerID);
		}

		// Token: 0x0600D609 RID: 54793 RVA: 0x00205A22 File Offset: 0x00203C22
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PlayerID = readerStream.ReadInt32();
		}

		// Token: 0x0600D60A RID: 54794 RVA: 0x00205A31 File Offset: 0x00203C31
		public override void Reset()
		{
			this.PlayerID = 0;
		}
	}
}
