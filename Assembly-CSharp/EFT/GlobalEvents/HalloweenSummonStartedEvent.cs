using System;
using UnityEngine;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B98 RID: 7064
	public class HalloweenSummonStartedEvent : SyncEventFromServer
	{
		// Token: 0x17002492 RID: 9362
		// (get) Token: 0x0600D680 RID: 54912 RVA: 0x00206027 File Offset: 0x00204227
		// (set) Token: 0x0600D681 RID: 54913 RVA: 0x0020602F File Offset: 0x0020422F
		public Vector3 PointPosition { get; set; }

		// Token: 0x0600D682 RID: 54914 RVA: 0x00206038 File Offset: 0x00204238
		public void Invoke(Vector3 centerPoint)
		{
			this.PointPosition = centerPoint;
			base.Invoke();
		}

		// Token: 0x0600D683 RID: 54915 RVA: 0x00206047 File Offset: 0x00204247
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PointPosition);
		}

		// Token: 0x0600D684 RID: 54916 RVA: 0x00206056 File Offset: 0x00204256
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PointPosition = readerStream.ReadVector3();
		}

		// Token: 0x0600D685 RID: 54917 RVA: 0x0057742C File Offset: 0x0057562C
		public override void Reset()
		{
			this.PointPosition = default(Vector3);
		}
	}
}
