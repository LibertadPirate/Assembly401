using System;
using UnityEngine;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B88 RID: 7048
	public class BtrSpawnOnThePathEvent : SyncEventFromServer
	{
		// Token: 0x17002483 RID: 9347
		// (get) Token: 0x0600D638 RID: 54840 RVA: 0x00205C85 File Offset: 0x00203E85
		// (set) Token: 0x0600D639 RID: 54841 RVA: 0x00205C8D File Offset: 0x00203E8D
		public Vector3 Position { get; set; }

		// Token: 0x17002484 RID: 9348
		// (get) Token: 0x0600D63A RID: 54842 RVA: 0x00205C96 File Offset: 0x00203E96
		// (set) Token: 0x0600D63B RID: 54843 RVA: 0x00205C9E File Offset: 0x00203E9E
		public Quaternion Rotation { get; set; }

		// Token: 0x17002485 RID: 9349
		// (get) Token: 0x0600D63C RID: 54844 RVA: 0x00205CA7 File Offset: 0x00203EA7
		// (set) Token: 0x0600D63D RID: 54845 RVA: 0x00205CAF File Offset: 0x00203EAF
		public string PlayerProfileId { get; set; }

		// Token: 0x0600D63E RID: 54846 RVA: 0x00205CB8 File Offset: 0x00203EB8
		public void Invoke(Vector3 position, Quaternion rotation, string profileId)
		{
			this.Position = position;
			this.Rotation = this.Rotation;
			this.PlayerProfileId = profileId;
			base.Invoke();
		}

		// Token: 0x0600D63F RID: 54847 RVA: 0x00205CDA File Offset: 0x00203EDA
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.Position);
			writerStream.Write(this.Rotation);
			writerStream.Write(this.PlayerProfileId);
		}

		// Token: 0x0600D640 RID: 54848 RVA: 0x00205D03 File Offset: 0x00203F03
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.Position = readerStream.ReadVector3();
			this.Rotation = readerStream.ReadQuaternion();
			this.PlayerProfileId = readerStream.ReadString(new uint?(1600U));
		}

		// Token: 0x0600D641 RID: 54849 RVA: 0x00205D36 File Offset: 0x00203F36
		public override void Reset()
		{
			this.Position = Vector3.zero;
			this.Rotation = Quaternion.identity;
			this.PlayerProfileId = string.Empty;
		}
	}
}
