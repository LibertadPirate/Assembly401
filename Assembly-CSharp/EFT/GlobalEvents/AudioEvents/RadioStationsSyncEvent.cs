using System;
using System.Collections.Generic;
using CommonAssets.Scripts.Audio.RadioSystem;

namespace EFT.GlobalEvents.AudioEvents
{
	// Token: 0x02001BB9 RID: 7097
	public class RadioStationsSyncEvent : SyncEventFromServer
	{
		// Token: 0x170024C5 RID: 9413
		// (get) Token: 0x0600D745 RID: 55109 RVA: 0x002069DC File Offset: 0x00204BDC
		// (set) Token: 0x0600D746 RID: 55110 RVA: 0x002069E4 File Offset: 0x00204BE4
		public string ProfileID { get; set; }

		// Token: 0x170024C6 RID: 9414
		// (get) Token: 0x0600D747 RID: 55111 RVA: 0x002069ED File Offset: 0x00204BED
		// (set) Token: 0x0600D748 RID: 55112 RVA: 0x002069F5 File Offset: 0x00204BF5
		public List<BroadcastDataPacket> BroadcastData { get; set; } = new List<BroadcastDataPacket>();

		// Token: 0x0600D749 RID: 55113 RVA: 0x00577780 File Offset: 0x00575980
		public void Invoke(string profileID, List<BroadcastDataPacket> broadcastData)
		{
			this.ProfileID = profileID;
			this.BroadcastData.Clear();
			foreach (BroadcastDataPacket item in broadcastData)
			{
				this.BroadcastData.Add(item);
			}
			base.Invoke();
		}

		// Token: 0x0600D74A RID: 55114 RVA: 0x005777EC File Offset: 0x005759EC
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.ProfileID);
			writerStream.Write((ushort)this.BroadcastData.Count);
			foreach (BroadcastDataPacket broadcastDataPacket in this.BroadcastData)
			{
				writerStream.Write(broadcastDataPacket.radioStation);
				writerStream.Write(broadcastDataPacket.broadcastItemType);
				writerStream.Write(broadcastDataPacket.broadcastItemIndex);
				writerStream.Write(broadcastDataPacket.currentClipTime);
			}
		}

		// Token: 0x0600D74B RID: 55115 RVA: 0x00577890 File Offset: 0x00575A90
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.ProfileID = readerStream.ReadString(new uint?(1600U));
			this.BroadcastData.Clear();
			ushort num = readerStream.ReadUInt16();
			for (int i = 0; i < (int)num; i++)
			{
				BroadcastDataPacket item = new BroadcastDataPacket
				{
					radioStation = readerStream.ReadByte(),
					broadcastItemType = readerStream.ReadByte(),
					broadcastItemIndex = readerStream.ReadInt32(),
					currentClipTime = readerStream.ReadFloat()
				};
				this.BroadcastData.Add(item);
			}
		}

		// Token: 0x0600D74C RID: 55116 RVA: 0x002069FE File Offset: 0x00204BFE
		public override void Reset()
		{
			this.BroadcastData = null;
		}
	}
}
