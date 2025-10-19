using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B89 RID: 7049
	public class BtrViewReadyEvent : SyncEventFromClient
	{
		// Token: 0x17002486 RID: 9350
		// (get) Token: 0x0600D643 RID: 54851 RVA: 0x00205D61 File Offset: 0x00203F61
		// (set) Token: 0x0600D644 RID: 54852 RVA: 0x00205D69 File Offset: 0x00203F69
		public string profileID { get; set; }

		// Token: 0x0600D645 RID: 54853 RVA: 0x00205D72 File Offset: 0x00203F72
		public void Invoke(string idProfile)
		{
			this.profileID = idProfile;
			base.Invoke();
		}

		// Token: 0x0600D646 RID: 54854 RVA: 0x00205D81 File Offset: 0x00203F81
		public override void Reset()
		{
			this.profileID = string.Empty;
		}

		// Token: 0x0600D647 RID: 54855 RVA: 0x00205D8E File Offset: 0x00203F8E
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.profileID);
		}

		// Token: 0x0600D648 RID: 54856 RVA: 0x00205D9D File Offset: 0x00203F9D
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.profileID = readerStream.ReadString(new uint?(1600U));
		}
	}
}
