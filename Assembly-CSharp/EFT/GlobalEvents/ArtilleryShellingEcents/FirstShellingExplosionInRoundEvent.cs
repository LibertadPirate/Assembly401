using System;
using UnityEngine;

namespace EFT.GlobalEvents.ArtilleryShellingEcents
{
	// Token: 0x02001BBC RID: 7100
	public class FirstShellingExplosionInRoundEvent : SyncEventFromServer
	{
		// Token: 0x170024CA RID: 9418
		// (get) Token: 0x0600D75B RID: 55131 RVA: 0x00206AD8 File Offset: 0x00204CD8
		// (set) Token: 0x0600D75C RID: 55132 RVA: 0x00206AE0 File Offset: 0x00204CE0
		public string ZoneId { get; set; }

		// Token: 0x170024CB RID: 9419
		// (get) Token: 0x0600D75D RID: 55133 RVA: 0x00206AE9 File Offset: 0x00204CE9
		// (set) Token: 0x0600D75E RID: 55134 RVA: 0x00206AF1 File Offset: 0x00204CF1
		public float Radius { get; set; }

		// Token: 0x170024CC RID: 9420
		// (get) Token: 0x0600D75F RID: 55135 RVA: 0x00206AFA File Offset: 0x00204CFA
		// (set) Token: 0x0600D760 RID: 55136 RVA: 0x00206B02 File Offset: 0x00204D02
		public Vector3 Center { get; set; }

		// Token: 0x0600D761 RID: 55137 RVA: 0x00206B0B File Offset: 0x00204D0B
		public void Invoke(string id, float radius, Vector3 center)
		{
			this.ZoneId = id;
			this.Radius = radius;
			this.Center = center;
			base.Invoke();
		}

		// Token: 0x0600D762 RID: 55138 RVA: 0x00206B28 File Offset: 0x00204D28
		public override void Reset()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D763 RID: 55139 RVA: 0x00206B2F File Offset: 0x00204D2F
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.ZoneId);
			writerStream.Write(this.Radius);
			writerStream.Write(this.Center);
		}

		// Token: 0x0600D764 RID: 55140 RVA: 0x00206B58 File Offset: 0x00204D58
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.ZoneId = readerStream.ReadString(new uint?(1600U));
			this.Radius = readerStream.ReadFloat();
			this.Center = readerStream.ReadVector3();
		}
	}
}
