using System;

namespace EFT
{
	// Token: 0x02000F52 RID: 3922
	public enum NetworkError
	{
		// Token: 0x04006731 RID: 26417
		Ok,
		// Token: 0x04006732 RID: 26418
		WrongHost,
		// Token: 0x04006733 RID: 26419
		WrongConnection,
		// Token: 0x04006734 RID: 26420
		WrongChannel,
		// Token: 0x04006735 RID: 26421
		NoResources,
		// Token: 0x04006736 RID: 26422
		BadMessage,
		// Token: 0x04006737 RID: 26423
		Timeout,
		// Token: 0x04006738 RID: 26424
		MessageToLong,
		// Token: 0x04006739 RID: 26425
		WrongOperation,
		// Token: 0x0400673A RID: 26426
		VersionMismatch,
		// Token: 0x0400673B RID: 26427
		CRCMismatch,
		// Token: 0x0400673C RID: 26428
		DNSFailure,
		// Token: 0x0400673D RID: 26429
		UsageError
	}
}
