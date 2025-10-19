using System;
using UnityEngine;

namespace EFT.GlobalEvents.ArtilleryShellingEcents
{
	// Token: 0x02001BBF RID: 7103
	public class LastShellingExplosionInRoundEvent : SyncEventFromServer
	{
		// Token: 0x170024D4 RID: 9428
		// (get) Token: 0x0600D77E RID: 55166 RVA: 0x00206D2D File Offset: 0x00204F2D
		// (set) Token: 0x0600D77F RID: 55167 RVA: 0x00206D35 File Offset: 0x00204F35
		public string ZoneId { get; set; }

		// Token: 0x170024D5 RID: 9429
		// (get) Token: 0x0600D780 RID: 55168 RVA: 0x00206D3E File Offset: 0x00204F3E
		// (set) Token: 0x0600D781 RID: 55169 RVA: 0x00206D46 File Offset: 0x00204F46
		public float Radius { get; set; }

		// Token: 0x170024D6 RID: 9430
		// (get) Token: 0x0600D782 RID: 55170 RVA: 0x00206D4F File Offset: 0x00204F4F
		// (set) Token: 0x0600D783 RID: 55171 RVA: 0x00206D57 File Offset: 0x00204F57
		public Vector3 Center { get; set; }

		// Token: 0x0600D784 RID: 55172 RVA: 0x00206D60 File Offset: 0x00204F60
		public void Invoke(string id, float radius, Vector3 center)
		{
			this.ZoneId = id;
			this.Radius = radius;
			this.Center = center;
			base.Invoke();
		}

		// Token: 0x0600D785 RID: 55173 RVA: 0x00206D7D File Offset: 0x00204F7D
		public override void Reset()
		{
		}

		// Token: 0x0600D786 RID: 55174 RVA: 0x00206D7F File Offset: 0x00204F7F
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.ZoneId);
			writerStream.Write(this.Radius);
			writerStream.Write(this.Center);
		}

		// Token: 0x0600D787 RID: 55175 RVA: 0x00206DA8 File Offset: 0x00204FA8
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.ZoneId = readerStream.ReadString(new uint?(1600U));
			this.Radius = readerStream.ReadFloat();
			this.Center = readerStream.ReadVector3();
		}
	}
}
