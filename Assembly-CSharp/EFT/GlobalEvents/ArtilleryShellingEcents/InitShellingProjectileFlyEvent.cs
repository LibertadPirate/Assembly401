using System;
using UnityEngine;

namespace EFT.GlobalEvents.ArtilleryShellingEcents
{
	// Token: 0x02001BBE RID: 7102
	public class InitShellingProjectileFlyEvent : SyncEventFromServer
	{
		// Token: 0x170024D0 RID: 9424
		// (get) Token: 0x0600D771 RID: 55153 RVA: 0x00206C4E File Offset: 0x00204E4E
		// (set) Token: 0x0600D772 RID: 55154 RVA: 0x00206C56 File Offset: 0x00204E56
		public int ProjectileID { get; set; }

		// Token: 0x170024D1 RID: 9425
		// (get) Token: 0x0600D773 RID: 55155 RVA: 0x00206C5F File Offset: 0x00204E5F
		// (set) Token: 0x0600D774 RID: 55156 RVA: 0x00206C67 File Offset: 0x00204E67
		public float Speed { get; set; }

		// Token: 0x170024D2 RID: 9426
		// (get) Token: 0x0600D775 RID: 55157 RVA: 0x00206C70 File Offset: 0x00204E70
		// (set) Token: 0x0600D776 RID: 55158 RVA: 0x00206C78 File Offset: 0x00204E78
		public Vector3 StartPosition { get; set; }

		// Token: 0x170024D3 RID: 9427
		// (get) Token: 0x0600D777 RID: 55159 RVA: 0x00206C81 File Offset: 0x00204E81
		// (set) Token: 0x0600D778 RID: 55160 RVA: 0x00206C89 File Offset: 0x00204E89
		public Vector3 EndPosition { get; set; }

		// Token: 0x0600D779 RID: 55161 RVA: 0x00206C92 File Offset: 0x00204E92
		public void Invoke(int id, float speed, Vector3 startPosition, Vector3 endPosition)
		{
			this.ProjectileID = id;
			this.Speed = speed;
			this.StartPosition = startPosition;
			this.EndPosition = endPosition;
			base.Invoke();
		}

		// Token: 0x0600D77A RID: 55162 RVA: 0x00206CB7 File Offset: 0x00204EB7
		public override void Reset()
		{
		}

		// Token: 0x0600D77B RID: 55163 RVA: 0x00206CB9 File Offset: 0x00204EB9
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.ProjectileID);
			writerStream.Write(this.Speed);
			writerStream.Write(this.StartPosition);
			writerStream.Write(this.EndPosition);
		}

		// Token: 0x0600D77C RID: 55164 RVA: 0x00206CEF File Offset: 0x00204EEF
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.ProjectileID = readerStream.ReadInt32();
			this.Speed = readerStream.ReadFloat();
			this.StartPosition = readerStream.ReadVector3();
			this.EndPosition = readerStream.ReadVector3();
		}
	}
}
