using System;
using System.Collections.Generic;
using EFT.Interactive;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B74 RID: 7028
	public class TransitUpdateEvent : SyncEventFromServer
	{
		// Token: 0x17002473 RID: 9331
		// (get) Token: 0x0600D5C1 RID: 54721 RVA: 0x00205758 File Offset: 0x00203958
		// (set) Token: 0x0600D5C2 RID: 54722 RVA: 0x00205760 File Offset: 0x00203960
		public int PlayerId { get; set; }

		// Token: 0x17002474 RID: 9332
		// (get) Token: 0x0600D5C3 RID: 54723 RVA: 0x00205769 File Offset: 0x00203969
		// (set) Token: 0x0600D5C4 RID: 54724 RVA: 0x00205771 File Offset: 0x00203971
		public bool EventOnly { get; set; }

		// Token: 0x17002475 RID: 9333
		// (get) Token: 0x0600D5C5 RID: 54725 RVA: 0x0020577A File Offset: 0x0020397A
		// (set) Token: 0x0600D5C6 RID: 54726 RVA: 0x00205782 File Offset: 0x00203982
		public Dictionary<int, LocationSettingsClass.Location.TransitParameters> Points { get; set; } = new Dictionary<int, LocationSettingsClass.Location.TransitParameters>();

		// Token: 0x0600D5C7 RID: 54727 RVA: 0x00576760 File Offset: 0x00574960
		public void Invoke(int playerId, Dictionary<int, TransitPoint> pointsById, bool eventOnly)
		{
			this.PlayerId = playerId;
			this.EventOnly = eventOnly;
			this.Points.Clear();
			foreach (KeyValuePair<int, TransitPoint> keyValuePair in pointsById)
			{
				int num;
				TransitPoint transitPoint;
				keyValuePair.Deconstruct(out num, out transitPoint);
				int key = num;
				TransitPoint transitPoint2 = transitPoint;
				this.Points.Add(key, transitPoint2.parameters);
			}
			base.Invoke();
		}

		// Token: 0x0600D5C8 RID: 54728 RVA: 0x005767EC File Offset: 0x005749EC
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PlayerId);
			writerStream.Write(this.EventOnly);
			writerStream.Write((ushort)this.Points.Count);
			foreach (KeyValuePair<int, LocationSettingsClass.Location.TransitParameters> keyValuePair in this.Points)
			{
				int num;
				LocationSettingsClass.Location.TransitParameters transitParameters;
				keyValuePair.Deconstruct(out num, out transitParameters);
				int value = num;
				LocationSettingsClass.Location.TransitParameters transitParameters2 = transitParameters;
				writerStream.Write(value);
				writerStream.Write((ushort)transitParameters2.activateAfterSec);
				writerStream.Write(transitParameters2.eventsEnable);
			}
		}

		// Token: 0x0600D5C9 RID: 54729 RVA: 0x0057689C File Offset: 0x00574A9C
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PlayerId = readerStream.ReadInt32();
			this.EventOnly = readerStream.ReadBool();
			this.Points.Clear();
			ushort num = readerStream.ReadUInt16();
			for (ushort num2 = 0; num2 < num; num2 += 1)
			{
				int key = readerStream.ReadInt32();
				ushort activateAfterSec = readerStream.ReadUInt16();
				bool eventsEnable = readerStream.ReadBool();
				this.Points.Add(key, new LocationSettingsClass.Location.TransitParameters
				{
					activateAfterSec = (int)activateAfterSec,
					eventsEnable = eventsEnable
				});
			}
		}

		// Token: 0x0600D5CA RID: 54730 RVA: 0x0020578B File Offset: 0x0020398B
		public override void Reset()
		{
			this.PlayerId = 0;
			this.EventOnly = false;
			this.Points.Clear();
		}
	}
}
