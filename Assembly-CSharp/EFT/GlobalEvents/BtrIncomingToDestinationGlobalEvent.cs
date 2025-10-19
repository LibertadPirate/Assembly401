using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B83 RID: 7043
	public class BtrIncomingToDestinationGlobalEvent : SyncEventFromServer
	{
		// Token: 0x1700247F RID: 9343
		// (get) Token: 0x0600D618 RID: 54808 RVA: 0x00205ACC File Offset: 0x00203CCC
		// (set) Token: 0x0600D619 RID: 54809 RVA: 0x00205AD4 File Offset: 0x00203CD4
		public string PathID { get; set; }

		// Token: 0x17002480 RID: 9344
		// (get) Token: 0x0600D61A RID: 54810 RVA: 0x00205ADD File Offset: 0x00203CDD
		// (set) Token: 0x0600D61B RID: 54811 RVA: 0x00205AE5 File Offset: 0x00203CE5
		public bool IsAnyPassengerInGroupWithAggressor { get; set; }

		// Token: 0x17002481 RID: 9345
		// (get) Token: 0x0600D61C RID: 54812 RVA: 0x00205AEE File Offset: 0x00203CEE
		// (set) Token: 0x0600D61D RID: 54813 RVA: 0x00205AF6 File Offset: 0x00203CF6
		public bool IsAnyEnemyNearBtr { get; set; }

		// Token: 0x0600D61E RID: 54814 RVA: 0x00205AFF File Offset: 0x00203CFF
		public void Invoke(string pathID, bool isAnyPassengerInGroupWithAggressor, bool isAnyEnemyNearBtr)
		{
			this.PathID = pathID;
			this.IsAnyPassengerInGroupWithAggressor = isAnyPassengerInGroupWithAggressor;
			this.IsAnyEnemyNearBtr = isAnyEnemyNearBtr;
			base.Invoke();
		}

		// Token: 0x0600D61F RID: 54815 RVA: 0x00205B1C File Offset: 0x00203D1C
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PathID);
			writerStream.Write(this.IsAnyPassengerInGroupWithAggressor);
			writerStream.Write(this.IsAnyEnemyNearBtr);
		}

		// Token: 0x0600D620 RID: 54816 RVA: 0x00205B45 File Offset: 0x00203D45
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PathID = readerStream.ReadString(new uint?(1600U));
			this.IsAnyPassengerInGroupWithAggressor = readerStream.ReadBool();
			this.IsAnyEnemyNearBtr = readerStream.ReadBool();
		}

		// Token: 0x0600D621 RID: 54817 RVA: 0x00205B78 File Offset: 0x00203D78
		public override void Reset()
		{
			this.PathID = string.Empty;
			this.IsAnyPassengerInGroupWithAggressor = false;
		}
	}
}
