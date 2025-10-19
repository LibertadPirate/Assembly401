using System;
using System.Collections.Generic;
using EFT.Interactive;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B71 RID: 7025
	public class TransitInitEvent : SyncEventFromServer
	{
		// Token: 0x1700246B RID: 9323
		// (get) Token: 0x0600D5A2 RID: 54690 RVA: 0x002055DE File Offset: 0x002037DE
		// (set) Token: 0x0600D5A3 RID: 54691 RVA: 0x002055E6 File Offset: 0x002037E6
		public int PlayerId { get; set; }

		// Token: 0x1700246C RID: 9324
		// (get) Token: 0x0600D5A4 RID: 54692 RVA: 0x002055EF File Offset: 0x002037EF
		// (set) Token: 0x0600D5A5 RID: 54693 RVA: 0x002055F7 File Offset: 0x002037F7
		public Dictionary<int, LocationSettingsClass.Location.TransitParameters> Points { get; set; } = new Dictionary<int, LocationSettingsClass.Location.TransitParameters>();

		// Token: 0x1700246D RID: 9325
		// (get) Token: 0x0600D5A6 RID: 54694 RVA: 0x00205600 File Offset: 0x00203800
		// (set) Token: 0x0600D5A7 RID: 54695 RVA: 0x00205608 File Offset: 0x00203808
		public ushort TransitionCount { get; set; }

		// Token: 0x1700246E RID: 9326
		// (get) Token: 0x0600D5A8 RID: 54696 RVA: 0x00205611 File Offset: 0x00203811
		// (set) Token: 0x0600D5A9 RID: 54697 RVA: 0x00205619 File Offset: 0x00203819
		public bool EventPlayer { get; set; }

		// Token: 0x0600D5AA RID: 54698 RVA: 0x005764A8 File Offset: 0x005746A8
		public void Invoke(int playerId, Dictionary<int, TransitPoint> pointsById, TransitDataClass transit)
		{
			this.PlayerId = playerId;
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
			this.TransitionCount = (ushort)transit.count;
			this.EventPlayer = transit.events;
			base.Invoke();
		}

		// Token: 0x0600D5AB RID: 54699 RVA: 0x00576544 File Offset: 0x00574744
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PlayerId);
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
			writerStream.Write(this.TransitionCount);
			writerStream.Write(this.EventPlayer);
		}

		// Token: 0x0600D5AC RID: 54700 RVA: 0x00576600 File Offset: 0x00574800
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PlayerId = readerStream.ReadInt32();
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
			this.TransitionCount = readerStream.ReadUInt16();
			this.EventPlayer = readerStream.ReadBool();
		}

		// Token: 0x0600D5AD RID: 54701 RVA: 0x00205622 File Offset: 0x00203822
		public override void Reset()
		{
			this.PlayerId = 0;
			this.Points.Clear();
			this.TransitionCount = 0;
			this.EventPlayer = false;
		}
	}
}
