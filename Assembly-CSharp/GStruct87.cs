using System;
using EFT.Communications;

// Token: 0x02000A1D RID: 2589
public struct GStruct87
{
	// Token: 0x060053E5 RID: 21477 RVA: 0x003D94CC File Offset: 0x003D76CC
	public static GStruct87 Create(ProfileChangeEvent profileEvent)
	{
		return new GStruct87
		{
			EventId = profileEvent.Id,
			MessageId = profileEvent.MessageId
		};
	}

	// Token: 0x04004A5E RID: 19038
	public string MessageId;

	// Token: 0x04004A5F RID: 19039
	public string EventId;
}
