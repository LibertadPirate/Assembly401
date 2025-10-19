using System;
using EFT.Vehicle;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B84 RID: 7044
	public class BtrNotificationInteractionMessageEvent : SyncEventFromServer
	{
		// Token: 0x0600D623 RID: 54819 RVA: 0x00205B94 File Offset: 0x00203D94
		public void Invoke(int playerId, EBtrInteractionStatus interactionStatus)
		{
			this.PlayerId = playerId;
			this.InteractionStatus = interactionStatus;
			base.Invoke();
		}

		// Token: 0x0600D624 RID: 54820 RVA: 0x00205BAA File Offset: 0x00203DAA
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PlayerId);
			writerStream.Write<EBtrInteractionStatus>(this.InteractionStatus);
		}

		// Token: 0x0600D625 RID: 54821 RVA: 0x00205BC6 File Offset: 0x00203DC6
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PlayerId = readerStream.ReadInt32();
			this.InteractionStatus = readerStream.ReadEnum<EBtrInteractionStatus>();
		}

		// Token: 0x0600D626 RID: 54822 RVA: 0x00205BE2 File Offset: 0x00203DE2
		public override void Reset()
		{
			this.PlayerId = 0;
			this.InteractionStatus = EBtrInteractionStatus.Confirmed;
		}

		// Token: 0x0400A51D RID: 42269
		public int PlayerId;

		// Token: 0x0400A51E RID: 42270
		public EBtrInteractionStatus InteractionStatus;
	}
}
