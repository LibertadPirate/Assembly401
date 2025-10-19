using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B75 RID: 7029
	public class NotifyEvent : SyncEventFromServer
	{
		// Token: 0x0600D5CC RID: 54732 RVA: 0x002057B9 File Offset: 0x002039B9
		public override void Reset()
		{
			this.ReceiverId = 0;
			this.MessageType = NotifyEvent.EMessageType.ArtilleryBusy;
		}

		// Token: 0x0600D5CD RID: 54733 RVA: 0x002057C9 File Offset: 0x002039C9
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.ReceiverId);
			writerStream.Write<NotifyEvent.EMessageType>(this.MessageType);
		}

		// Token: 0x0600D5CE RID: 54734 RVA: 0x002057E5 File Offset: 0x002039E5
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.ReceiverId = readerStream.ReadInt32();
			this.MessageType = (NotifyEvent.EMessageType)readerStream.ReadByte();
		}

		// Token: 0x0400A505 RID: 42245
		public NotifyEvent.EMessageType MessageType;

		// Token: 0x0400A506 RID: 42246
		public int ReceiverId;

		// Token: 0x0200326A RID: 12906
		public enum EMessageType : byte
		{
			// Token: 0x04010F06 RID: 69382
			ArtilleryBusy
		}
	}
}
