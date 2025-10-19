using System;
using EFT.GlobalEvents;

namespace EFT.Interactive.SecretExfiltrations
{
	// Token: 0x02001D2B RID: 7467
	public class SecretExfiltrationPointFoundShareEvent : SyncEventFromServer
	{
		// Token: 0x0600E4BC RID: 58556 RVA: 0x0021006D File Offset: 0x0020E26D
		public override void Reset()
		{
			this.GroupId = null;
			this.TeamId = null;
			this.ExitName = null;
		}

		// Token: 0x0600E4BD RID: 58557 RVA: 0x00210084 File Offset: 0x0020E284
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.GroupId);
			writerStream.Write(this.TeamId);
			writerStream.Write(this.ExitName);
		}

		// Token: 0x0600E4BE RID: 58558 RVA: 0x005A69F8 File Offset: 0x005A4BF8
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.GroupId = readerStream.ReadString(new uint?(1600U));
			this.TeamId = readerStream.ReadString(new uint?(1600U));
			this.ExitName = readerStream.ReadString(new uint?(1600U));
		}

		// Token: 0x0600E4BF RID: 58559 RVA: 0x002100AD File Offset: 0x0020E2AD
		public void Invoke(string groupId, string teamId, string exitName)
		{
			this.GroupId = groupId;
			this.TeamId = teamId;
			this.ExitName = exitName;
			base.Invoke();
		}

		// Token: 0x0400ACBB RID: 44219
		public string GroupId;

		// Token: 0x0400ACBC RID: 44220
		public string TeamId;

		// Token: 0x0400ACBD RID: 44221
		public string ExitName;
	}
}
