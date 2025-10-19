using System;

namespace EFT.GlobalEvents.ArtilleryShellingEcents
{
	// Token: 0x02001BC1 RID: 7105
	public class ShellingNotifyEvent : SyncEventFromServer
	{
		// Token: 0x170024DA RID: 9434
		// (get) Token: 0x0600D794 RID: 55188 RVA: 0x00206E9E File Offset: 0x0020509E
		// (set) Token: 0x0600D795 RID: 55189 RVA: 0x00206EA6 File Offset: 0x002050A6
		public string ZoneId { get; set; }

		// Token: 0x170024DB RID: 9435
		// (get) Token: 0x0600D796 RID: 55190 RVA: 0x00206EAF File Offset: 0x002050AF
		// (set) Token: 0x0600D797 RID: 55191 RVA: 0x00206EB7 File Offset: 0x002050B7
		public int[] PlayersIDs { get; set; }

		// Token: 0x0600D798 RID: 55192 RVA: 0x00206EC0 File Offset: 0x002050C0
		public void Invoke(int[] playerIds, string zoneId)
		{
			this.ZoneId = zoneId;
			this.PlayersIDs = playerIds;
			base.Invoke();
		}

		// Token: 0x0600D799 RID: 55193 RVA: 0x00206ED6 File Offset: 0x002050D6
		public override void Reset()
		{
		}

		// Token: 0x0600D79A RID: 55194 RVA: 0x00577950 File Offset: 0x00575B50
		public override void Serialize(ref GInterface131 writerStream)
		{
			int num = this.PlayersIDs.Length;
			writerStream.Write(num);
			for (int i = 0; i < num; i++)
			{
				writerStream.Write(this.PlayersIDs[i]);
			}
			writerStream.Write(this.ZoneId);
		}

		// Token: 0x0600D79B RID: 55195 RVA: 0x00577998 File Offset: 0x00575B98
		public override void Deserialize(ref IDataReader readerStream)
		{
			int num = readerStream.ReadInt32();
			this.PlayersIDs = new int[num];
			for (int i = 0; i < num; i++)
			{
				this.PlayersIDs[i] = readerStream.ReadInt32();
			}
			this.ZoneId = readerStream.ReadString(new uint?(1600U));
		}
	}
}
