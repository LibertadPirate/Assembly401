using System;
using System.Collections.Generic;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B73 RID: 7027
	public class TransitMessagesEvent : SyncEventFromServer
	{
		// Token: 0x17002472 RID: 9330
		// (get) Token: 0x0600D5BA RID: 54714 RVA: 0x00205718 File Offset: 0x00203918
		// (set) Token: 0x0600D5BB RID: 54715 RVA: 0x00205720 File Offset: 0x00203920
		public Dictionary<int, TransitMessagesEvent.EType> Messages { get; set; } = new Dictionary<int, TransitMessagesEvent.EType>();

		// Token: 0x0600D5BC RID: 54716 RVA: 0x00205729 File Offset: 0x00203929
		public void Invoke(Dictionary<int, TransitMessagesEvent.EType> messages)
		{
			this.Messages = messages;
			base.Invoke();
		}

		// Token: 0x0600D5BD RID: 54717 RVA: 0x00576690 File Offset: 0x00574890
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write((ushort)this.Messages.Count);
			foreach (KeyValuePair<int, TransitMessagesEvent.EType> keyValuePair in this.Messages)
			{
				int num;
				TransitMessagesEvent.EType etype;
				keyValuePair.Deconstruct(out num, out etype);
				int value = num;
				TransitMessagesEvent.EType value2 = etype;
				writerStream.Write(value);
				writerStream.Write<TransitMessagesEvent.EType>(value2);
			}
		}

		// Token: 0x0600D5BE RID: 54718 RVA: 0x00576714 File Offset: 0x00574914
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.Messages.Clear();
			ushort num = readerStream.ReadUInt16();
			for (ushort num2 = 0; num2 < num; num2 += 1)
			{
				int key = readerStream.ReadInt32();
				TransitMessagesEvent.EType value = readerStream.ReadEnum<TransitMessagesEvent.EType>();
				this.Messages.Add(key, value);
			}
		}

		// Token: 0x0600D5BF RID: 54719 RVA: 0x00205738 File Offset: 0x00203938
		public override void Reset()
		{
			this.Messages.Clear();
		}

		// Token: 0x02003269 RID: 12905
		public enum EType
		{
			// Token: 0x04010F03 RID: 69379
			NonAllTeammates,
			// Token: 0x04010F04 RID: 69380
			NonReady
		}
	}
}
