using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B72 RID: 7026
	public class TransitInteractionEvent : SyncEventFromServer
	{
		// Token: 0x1700246F RID: 9327
		// (get) Token: 0x0600D5AF RID: 54703 RVA: 0x00205657 File Offset: 0x00203857
		// (set) Token: 0x0600D5B0 RID: 54704 RVA: 0x0020565F File Offset: 0x0020385F
		public int PlayerId { get; set; }

		// Token: 0x17002470 RID: 9328
		// (get) Token: 0x0600D5B1 RID: 54705 RVA: 0x00205668 File Offset: 0x00203868
		// (set) Token: 0x0600D5B2 RID: 54706 RVA: 0x00205670 File Offset: 0x00203870
		public int PointId { get; set; }

		// Token: 0x17002471 RID: 9329
		// (get) Token: 0x0600D5B3 RID: 54707 RVA: 0x00205679 File Offset: 0x00203879
		// (set) Token: 0x0600D5B4 RID: 54708 RVA: 0x00205681 File Offset: 0x00203881
		public TransitInteractionEvent.EType Type { get; set; }

		// Token: 0x0600D5B5 RID: 54709 RVA: 0x0020568A File Offset: 0x0020388A
		public void Invoke(int playerId, int pointId, TransitInteractionEvent.EType type)
		{
			this.PlayerId = playerId;
			this.PointId = pointId;
			this.Type = type;
			base.Invoke();
		}

		// Token: 0x0600D5B6 RID: 54710 RVA: 0x002056A7 File Offset: 0x002038A7
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PlayerId);
			writerStream.Write(this.PointId);
			writerStream.Write<TransitInteractionEvent.EType>(this.Type);
		}

		// Token: 0x0600D5B7 RID: 54711 RVA: 0x002056D0 File Offset: 0x002038D0
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PlayerId = readerStream.ReadInt32();
			this.PointId = readerStream.ReadInt32();
			this.Type = readerStream.ReadEnum<TransitInteractionEvent.EType>();
		}

		// Token: 0x0600D5B8 RID: 54712 RVA: 0x002056F9 File Offset: 0x002038F9
		public override void Reset()
		{
			this.PlayerId = 0;
			this.PointId = 0;
			this.Type = TransitInteractionEvent.EType.Show;
		}

		// Token: 0x02003268 RID: 12904
		public enum EType
		{
			// Token: 0x04010EFD RID: 69373
			Show,
			// Token: 0x04010EFE RID: 69374
			Hide,
			// Token: 0x04010EFF RID: 69375
			CheckAccess,
			// Token: 0x04010F00 RID: 69376
			InactivePoint,
			// Token: 0x04010F01 RID: 69377
			Confirm
		}
	}
}
