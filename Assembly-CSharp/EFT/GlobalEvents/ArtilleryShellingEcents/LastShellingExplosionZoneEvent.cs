using System;
using UnityEngine;

namespace EFT.GlobalEvents.ArtilleryShellingEcents
{
	// Token: 0x02001BC0 RID: 7104
	public class LastShellingExplosionZoneEvent : SyncEventFromServer
	{
		// Token: 0x170024D7 RID: 9431
		// (get) Token: 0x0600D789 RID: 55177 RVA: 0x00206DE3 File Offset: 0x00204FE3
		// (set) Token: 0x0600D78A RID: 55178 RVA: 0x00206DEB File Offset: 0x00204FEB
		public string ZoneId { get; set; }

		// Token: 0x170024D8 RID: 9432
		// (get) Token: 0x0600D78B RID: 55179 RVA: 0x00206DF4 File Offset: 0x00204FF4
		// (set) Token: 0x0600D78C RID: 55180 RVA: 0x00206DFC File Offset: 0x00204FFC
		public float Radius { get; set; }

		// Token: 0x170024D9 RID: 9433
		// (get) Token: 0x0600D78D RID: 55181 RVA: 0x00206E05 File Offset: 0x00205005
		// (set) Token: 0x0600D78E RID: 55182 RVA: 0x00206E0D File Offset: 0x0020500D
		public Vector3 Center { get; set; }

		// Token: 0x0600D78F RID: 55183 RVA: 0x00206E16 File Offset: 0x00205016
		public void Invoke(string id, float radius, Vector3 center)
		{
			this.ZoneId = id;
			this.Radius = radius;
			this.Center = center;
			base.Invoke();
		}

		// Token: 0x0600D790 RID: 55184 RVA: 0x00206E33 File Offset: 0x00205033
		public override void Reset()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D791 RID: 55185 RVA: 0x00206E3A File Offset: 0x0020503A
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.ZoneId);
			writerStream.Write(this.Radius);
			writerStream.Write(this.Center);
		}

		// Token: 0x0600D792 RID: 55186 RVA: 0x00206E63 File Offset: 0x00205063
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.ZoneId = readerStream.ReadString(new uint?(1600U));
			this.Radius = readerStream.ReadFloat();
			this.Center = readerStream.ReadVector3();
		}
	}
}
