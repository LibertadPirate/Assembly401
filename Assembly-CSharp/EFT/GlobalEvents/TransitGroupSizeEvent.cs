using System;
using System.Collections.Generic;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B6F RID: 7023
	public class TransitGroupSizeEvent : SyncEventFromServer
	{
		// Token: 0x17002468 RID: 9320
		// (get) Token: 0x0600D592 RID: 54674 RVA: 0x0020553F File Offset: 0x0020373F
		// (set) Token: 0x0600D593 RID: 54675 RVA: 0x00205547 File Offset: 0x00203747
		public Dictionary<int, byte> Sizes { get; set; } = new Dictionary<int, byte>();

		// Token: 0x0600D594 RID: 54676 RVA: 0x00205550 File Offset: 0x00203750
		public void Invoke(Dictionary<int, byte> playerSizes)
		{
			this.Sizes = playerSizes;
			base.Invoke();
		}

		// Token: 0x0600D595 RID: 54677 RVA: 0x005762F0 File Offset: 0x005744F0
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write((ushort)this.Sizes.Count);
			foreach (KeyValuePair<int, byte> keyValuePair in this.Sizes)
			{
				int num;
				byte b;
				keyValuePair.Deconstruct(out num, out b);
				int value = num;
				byte value2 = b;
				writerStream.Write(value);
				writerStream.Write(value2);
			}
		}

		// Token: 0x0600D596 RID: 54678 RVA: 0x00576374 File Offset: 0x00574574
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.Sizes.Clear();
			ushort num = readerStream.ReadUInt16();
			for (ushort num2 = 0; num2 < num; num2 += 1)
			{
				int key = readerStream.ReadInt32();
				byte value = readerStream.ReadByte();
				this.Sizes.Add(key, value);
			}
		}

		// Token: 0x0600D597 RID: 54679 RVA: 0x0020555F File Offset: 0x0020375F
		public override void Reset()
		{
			this.Sizes.Clear();
		}
	}
}
