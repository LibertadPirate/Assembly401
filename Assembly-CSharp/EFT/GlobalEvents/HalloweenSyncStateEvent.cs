using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B9A RID: 7066
	public class HalloweenSyncStateEvent : SyncEventFromServer
	{
		// Token: 0x17002494 RID: 9364
		// (get) Token: 0x0600D68E RID: 54926 RVA: 0x002060C6 File Offset: 0x002042C6
		// (set) Token: 0x0600D68F RID: 54927 RVA: 0x002060CE File Offset: 0x002042CE
		public EEventState EventState { get; set; }

		// Token: 0x0600D690 RID: 54928 RVA: 0x002060D7 File Offset: 0x002042D7
		public void Invoke(EEventState eventState)
		{
			this.EventState = eventState;
			base.Invoke();
		}

		// Token: 0x0600D691 RID: 54929 RVA: 0x002060E6 File Offset: 0x002042E6
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write<EEventState>(this.EventState);
		}

		// Token: 0x0600D692 RID: 54930 RVA: 0x002060F5 File Offset: 0x002042F5
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.EventState = readerStream.ReadEnum<EEventState>();
		}

		// Token: 0x0600D693 RID: 54931 RVA: 0x00206104 File Offset: 0x00204304
		public override void Reset()
		{
			this.EventState = EEventState.NotStarted;
		}
	}
}
