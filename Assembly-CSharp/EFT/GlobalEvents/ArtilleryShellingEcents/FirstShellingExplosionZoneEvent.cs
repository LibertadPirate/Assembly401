using System;
using UnityEngine;

namespace EFT.GlobalEvents.ArtilleryShellingEcents
{
	// Token: 0x02001BBD RID: 7101
	public class FirstShellingExplosionZoneEvent : SyncEventFromServer
	{
		// Token: 0x170024CD RID: 9421
		// (get) Token: 0x0600D766 RID: 55142 RVA: 0x00206B93 File Offset: 0x00204D93
		// (set) Token: 0x0600D767 RID: 55143 RVA: 0x00206B9B File Offset: 0x00204D9B
		public string ZoneId { get; set; }

		// Token: 0x170024CE RID: 9422
		// (get) Token: 0x0600D768 RID: 55144 RVA: 0x00206BA4 File Offset: 0x00204DA4
		// (set) Token: 0x0600D769 RID: 55145 RVA: 0x00206BAC File Offset: 0x00204DAC
		public float Radius { get; set; }

		// Token: 0x170024CF RID: 9423
		// (get) Token: 0x0600D76A RID: 55146 RVA: 0x00206BB5 File Offset: 0x00204DB5
		// (set) Token: 0x0600D76B RID: 55147 RVA: 0x00206BBD File Offset: 0x00204DBD
		public Vector3 Center { get; set; }

		// Token: 0x0600D76C RID: 55148 RVA: 0x00206BC6 File Offset: 0x00204DC6
		public void Invoke(string id, float radius, Vector3 center)
		{
			this.ZoneId = id;
			this.Radius = radius;
			this.Center = center;
			base.Invoke();
		}

		// Token: 0x0600D76D RID: 55149 RVA: 0x00206BE3 File Offset: 0x00204DE3
		public override void Reset()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D76E RID: 55150 RVA: 0x00206BEA File Offset: 0x00204DEA
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.ZoneId);
			writerStream.Write(this.Radius);
			writerStream.Write(this.Center);
		}

		// Token: 0x0600D76F RID: 55151 RVA: 0x00206C13 File Offset: 0x00204E13
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.ZoneId = readerStream.ReadString(new uint?(1600U));
			this.Radius = readerStream.ReadFloat();
			this.Center = readerStream.ReadVector3();
		}
	}
}
