using System;
using UnityEngine;

namespace EFT.GlobalEvents.ArtilleryShellingEcents
{
	// Token: 0x02001BC2 RID: 7106
	public class ShellingProjectileExplosionEvent : SyncEventFromServer
	{
		// Token: 0x170024DC RID: 9436
		// (get) Token: 0x0600D79D RID: 55197 RVA: 0x00206EE0 File Offset: 0x002050E0
		// (set) Token: 0x0600D79E RID: 55198 RVA: 0x00206EE8 File Offset: 0x002050E8
		public string ZoneId { get; set; }

		// Token: 0x170024DD RID: 9437
		// (get) Token: 0x0600D79F RID: 55199 RVA: 0x00206EF1 File Offset: 0x002050F1
		// (set) Token: 0x0600D7A0 RID: 55200 RVA: 0x00206EF9 File Offset: 0x002050F9
		public float Radius { get; set; }

		// Token: 0x170024DE RID: 9438
		// (get) Token: 0x0600D7A1 RID: 55201 RVA: 0x00206F02 File Offset: 0x00205102
		// (set) Token: 0x0600D7A2 RID: 55202 RVA: 0x00206F0A File Offset: 0x0020510A
		public Vector3 Center { get; set; }

		// Token: 0x0600D7A3 RID: 55203 RVA: 0x00206F13 File Offset: 0x00205113
		public void Invoke(string id, float radius, Vector3 center)
		{
			this.ZoneId = id;
			this.Radius = radius;
			this.Center = center;
			base.Invoke();
		}

		// Token: 0x0600D7A4 RID: 55204 RVA: 0x00206F30 File Offset: 0x00205130
		public override void Reset()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600D7A5 RID: 55205 RVA: 0x00206F37 File Offset: 0x00205137
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.ZoneId);
			writerStream.Write(this.Radius);
			writerStream.Write(this.Center);
		}

		// Token: 0x0600D7A6 RID: 55206 RVA: 0x00206F60 File Offset: 0x00205160
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.ZoneId = readerStream.ReadString(new uint?(1600U));
			this.Radius = readerStream.ReadFloat();
			this.Center = readerStream.ReadVector3();
		}
	}
}
