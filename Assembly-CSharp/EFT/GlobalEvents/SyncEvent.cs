using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B77 RID: 7031
	public abstract class SyncEvent : GClass3542, GInterface453, GInterface450
	{
		// Token: 0x0600D5D6 RID: 54742
		public abstract void Serialize(ref GInterface131 writerStream);

		// Token: 0x0600D5D7 RID: 54743
		public abstract void Deserialize(ref IDataReader readerStream);

		// Token: 0x0600D5D8 RID: 54744 RVA: 0x0020583C File Offset: 0x00203A3C
		public SyncEvent()
		{
		}
	}
}
