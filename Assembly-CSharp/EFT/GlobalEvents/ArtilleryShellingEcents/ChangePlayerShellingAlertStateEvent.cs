using System;
using UnityEngine;

namespace EFT.GlobalEvents.ArtilleryShellingEcents
{
	// Token: 0x02001BBB RID: 7099
	public class ChangePlayerShellingAlertStateEvent : SyncEventFromServer
	{
		// Token: 0x170024C7 RID: 9415
		// (get) Token: 0x0600D750 RID: 55120 RVA: 0x00206A24 File Offset: 0x00204C24
		// (set) Token: 0x0600D751 RID: 55121 RVA: 0x00206A2C File Offset: 0x00204C2C
		public int PlayerId { get; set; }

		// Token: 0x170024C8 RID: 9416
		// (get) Token: 0x0600D752 RID: 55122 RVA: 0x00206A35 File Offset: 0x00204C35
		// (set) Token: 0x0600D753 RID: 55123 RVA: 0x00206A3D File Offset: 0x00204C3D
		public string ZoneId { get; set; }

		// Token: 0x170024C9 RID: 9417
		// (get) Token: 0x0600D754 RID: 55124 RVA: 0x00206A46 File Offset: 0x00204C46
		// (set) Token: 0x0600D755 RID: 55125 RVA: 0x00206A4E File Offset: 0x00204C4E
		public Vector3 NearestPoint { get; set; }

		// Token: 0x0600D756 RID: 55126 RVA: 0x00206A57 File Offset: 0x00204C57
		public void Invoke(int playerId, string alertStage, Vector3 nearestPoint)
		{
			this.PlayerId = playerId;
			this.ZoneId = alertStage;
			this.NearestPoint = nearestPoint;
			base.Invoke();
		}

		// Token: 0x0600D757 RID: 55127 RVA: 0x00577924 File Offset: 0x00575B24
		public override void Reset()
		{
			this.PlayerId = 0;
			this.ZoneId = null;
			this.NearestPoint = default(Vector3);
		}

		// Token: 0x0600D758 RID: 55128 RVA: 0x00206A74 File Offset: 0x00204C74
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PlayerId);
			writerStream.Write(this.ZoneId);
			writerStream.Write(this.NearestPoint);
		}

		// Token: 0x0600D759 RID: 55129 RVA: 0x00206A9D File Offset: 0x00204C9D
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PlayerId = readerStream.ReadInt32();
			this.ZoneId = readerStream.ReadString(new uint?(1600U));
			this.NearestPoint = readerStream.ReadVector3();
		}
	}
}
