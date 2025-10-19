using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B99 RID: 7065
	public class HalloweenSyncExitsEvent : SyncEventFromServer
	{
		// Token: 0x17002493 RID: 9363
		// (get) Token: 0x0600D687 RID: 54919 RVA: 0x0020606D File Offset: 0x0020426D
		// (set) Token: 0x0600D688 RID: 54920 RVA: 0x00206075 File Offset: 0x00204275
		public string ExitName { get; set; }

		// Token: 0x0600D689 RID: 54921 RVA: 0x0020607E File Offset: 0x0020427E
		public void Invoke(string exitName)
		{
			this.ExitName = exitName;
			base.Invoke();
		}

		// Token: 0x0600D68A RID: 54922 RVA: 0x0020608D File Offset: 0x0020428D
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.ExitName);
		}

		// Token: 0x0600D68B RID: 54923 RVA: 0x0020609C File Offset: 0x0020429C
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.ExitName = readerStream.ReadString(new uint?(1600U));
		}

		// Token: 0x0600D68C RID: 54924 RVA: 0x002060B5 File Offset: 0x002042B5
		public override void Reset()
		{
			this.ExitName = null;
		}
	}
}
