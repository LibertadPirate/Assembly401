using System;
using System.Collections.Generic;
using EFT.GlobalEvents;

namespace EFT
{
	// Token: 0x02001201 RID: 4609
	public class RunddansStateEvent : SyncEventFromServer
	{
		// Token: 0x170015F9 RID: 5625
		// (get) Token: 0x060090A5 RID: 37029 RVA: 0x001D8D27 File Offset: 0x001D6F27
		// (set) Token: 0x060090A6 RID: 37030 RVA: 0x001D8D2F File Offset: 0x001D6F2F
		public int PlayerId { get; set; }

		// Token: 0x170015FA RID: 5626
		// (get) Token: 0x060090A7 RID: 37031 RVA: 0x001D8D38 File Offset: 0x001D6F38
		// (set) Token: 0x060090A8 RID: 37032 RVA: 0x001D8D40 File Offset: 0x001D6F40
		public Dictionary<int, EventObject.EState> Objects { get; set; } = new Dictionary<int, EventObject.EState>();

		// Token: 0x060090A9 RID: 37033 RVA: 0x004AF144 File Offset: 0x004AD344
		public void Invoke(int playerId, Dictionary<int, EventObject> objects)
		{
			this.PlayerId = playerId;
			this.Objects.Clear();
			foreach (KeyValuePair<int, EventObject> keyValuePair in objects)
			{
				int num;
				EventObject eventObject;
				keyValuePair.Deconstruct(out num, out eventObject);
				int key = num;
				EventObject eventObject2 = eventObject;
				this.Objects.Add(key, eventObject2.State);
			}
			base.Invoke();
		}

		// Token: 0x060090AA RID: 37034 RVA: 0x004AF1C8 File Offset: 0x004AD3C8
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PlayerId);
			writerStream.Write((ushort)this.Objects.Count);
			foreach (KeyValuePair<int, EventObject.EState> keyValuePair in this.Objects)
			{
				int num;
				EventObject.EState estate;
				keyValuePair.Deconstruct(out num, out estate);
				int value = num;
				EventObject.EState value2 = estate;
				writerStream.Write(value);
				writerStream.Write<EventObject.EState>(value2);
			}
		}

		// Token: 0x060090AB RID: 37035 RVA: 0x004AF258 File Offset: 0x004AD458
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PlayerId = readerStream.ReadInt32();
			this.Objects.Clear();
			ushort num = readerStream.ReadUInt16();
			for (ushort num2 = 0; num2 < num; num2 += 1)
			{
				int key = readerStream.ReadInt32();
				EventObject.EState value = readerStream.ReadEnum<EventObject.EState>();
				this.Objects.Add(key, value);
			}
		}

		// Token: 0x060090AC RID: 37036 RVA: 0x001D8D49 File Offset: 0x001D6F49
		public override void Reset()
		{
			this.PlayerId = 0;
			this.Objects.Clear();
		}
	}
}
