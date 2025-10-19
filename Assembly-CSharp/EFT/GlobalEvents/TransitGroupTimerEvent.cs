using System;
using System.Collections.Generic;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B70 RID: 7024
	public class TransitGroupTimerEvent : SyncEventFromServer
	{
		// Token: 0x17002469 RID: 9321
		// (get) Token: 0x0600D599 RID: 54681 RVA: 0x0020557F File Offset: 0x0020377F
		// (set) Token: 0x0600D59A RID: 54682 RVA: 0x00205587 File Offset: 0x00203787
		public int PointId { get; set; }

		// Token: 0x1700246A RID: 9322
		// (get) Token: 0x0600D59B RID: 54683 RVA: 0x00205590 File Offset: 0x00203790
		// (set) Token: 0x0600D59C RID: 54684 RVA: 0x00205598 File Offset: 0x00203798
		public Dictionary<int, ushort> Timers { get; set; } = new Dictionary<int, ushort>();

		// Token: 0x0600D59D RID: 54685 RVA: 0x002055A1 File Offset: 0x002037A1
		public void Invoke(int pointId, Dictionary<int, ushort> playerTimers)
		{
			this.PointId = pointId;
			this.Timers = playerTimers;
			base.Invoke();
		}

		// Token: 0x0600D59E RID: 54686 RVA: 0x005763C0 File Offset: 0x005745C0
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PointId);
			writerStream.Write((ushort)this.Timers.Count);
			foreach (KeyValuePair<int, ushort> keyValuePair in this.Timers)
			{
				int num;
				ushort num2;
				keyValuePair.Deconstruct(out num, out num2);
				int value = num;
				ushort value2 = num2;
				writerStream.Write(value);
				writerStream.Write(value2);
			}
		}

		// Token: 0x0600D59F RID: 54687 RVA: 0x00576450 File Offset: 0x00574650
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.Timers.Clear();
			this.PointId = readerStream.ReadInt32();
			ushort num = readerStream.ReadUInt16();
			for (ushort num2 = 0; num2 < num; num2 += 1)
			{
				int key = readerStream.ReadInt32();
				ushort value = readerStream.ReadUInt16();
				this.Timers.Add(key, value);
			}
		}

		// Token: 0x0600D5A0 RID: 54688 RVA: 0x002055B7 File Offset: 0x002037B7
		public override void Reset()
		{
			this.PointId = 0;
			this.Timers.Clear();
		}
	}
}
