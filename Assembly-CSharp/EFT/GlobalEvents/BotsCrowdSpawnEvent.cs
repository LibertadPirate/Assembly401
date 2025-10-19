using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B81 RID: 7041
	public class BotsCrowdSpawnEvent : SyncEventFromServer
	{
		// Token: 0x1700247D RID: 9341
		// (get) Token: 0x0600D60C RID: 54796 RVA: 0x00205A42 File Offset: 0x00203C42
		// (set) Token: 0x0600D60D RID: 54797 RVA: 0x00205A4A File Offset: 0x00203C4A
		public string ProfileID { get; set; }

		// Token: 0x0600D60E RID: 54798 RVA: 0x00205A53 File Offset: 0x00203C53
		public void Invoke(string playerProfileID)
		{
			this.ProfileID = playerProfileID;
			base.Invoke();
		}

		// Token: 0x0600D60F RID: 54799 RVA: 0x00205A62 File Offset: 0x00203C62
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.ProfileID);
		}

		// Token: 0x0600D610 RID: 54800 RVA: 0x00205A71 File Offset: 0x00203C71
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.ProfileID = readerStream.ReadString(new uint?(1600U));
		}

		// Token: 0x0600D611 RID: 54801 RVA: 0x00205A8A File Offset: 0x00203C8A
		public override void Reset()
		{
			this.ProfileID = null;
		}
	}
}
