using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B87 RID: 7047
	public class BtrServicePurchaseEvent : SyncEventFromServer
	{
		// Token: 0x0600D633 RID: 54835 RVA: 0x00205C57 File Offset: 0x00203E57
		public void Invoke(int[] playerIds, ETraderServiceType serviceType)
		{
			this.PlayerIds = playerIds;
			this.ServiceType = serviceType;
			base.Invoke();
		}

		// Token: 0x0600D634 RID: 54836 RVA: 0x00577264 File Offset: 0x00575464
		public override void Serialize(ref GInterface131 writerStream)
		{
			int num = this.PlayerIds.Length;
			writerStream.Write(num);
			for (int i = 0; i < num; i++)
			{
				writerStream.Write(this.PlayerIds[i]);
			}
			writerStream.Write<ETraderServiceType>(this.ServiceType);
		}

		// Token: 0x0600D635 RID: 54837 RVA: 0x005772AC File Offset: 0x005754AC
		public override void Deserialize(ref IDataReader readerStream)
		{
			int num = readerStream.ReadInt32();
			this.PlayerIds = new int[num];
			for (int i = 0; i < num; i++)
			{
				this.PlayerIds[i] = readerStream.ReadInt32();
			}
			this.ServiceType = readerStream.ReadEnum<ETraderServiceType>();
		}

		// Token: 0x0600D636 RID: 54838 RVA: 0x00205C6D File Offset: 0x00203E6D
		public override void Reset()
		{
			this.PlayerIds = null;
			this.ServiceType = ETraderServiceType.ExUsecLoyalty;
		}

		// Token: 0x0400A520 RID: 42272
		public int[] PlayerIds;

		// Token: 0x0400A521 RID: 42273
		public ETraderServiceType ServiceType;
	}
}
