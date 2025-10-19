using System;

namespace EFT
{
	// Token: 0x02000F5A RID: 3930
	public enum EDisconnectionCode
	{
		// Token: 0x04006772 RID: 26482
		Unknown,
		// Token: 0x04006773 RID: 26483
		SABER_ANTICHEAT_AnticheatConnectionFailed,
		// Token: 0x04006774 RID: 26484
		BATTLEYE_ANTICHEAT_ClientNotResponding,
		// Token: 0x04006775 RID: 26485
		BATTLEYE_ANTICHEAT_QueryTimeout,
		// Token: 0x04006776 RID: 26486
		BATTLEYE_ANTICHEAT_GameRestartRequired,
		// Token: 0x04006777 RID: 26487
		BATTLEYE_ANTICHEAT_BadServiceVersion,
		// Token: 0x04006778 RID: 26488
		BATTLEYE_ANTICHEAT_DisallowedProgram,
		// Token: 0x04006779 RID: 26489
		BATTLEYE_ANTICHEAT_CorruptedMemory,
		// Token: 0x0400677A RID: 26490
		BATTLEYE_ANTICHEAT_CorruptedData,
		// Token: 0x0400677B RID: 26491
		BATTLEYE_ANTICHEAT_WinAPIFailure,
		// Token: 0x0400677C RID: 26492
		BATTLEYE_ANTICHEAT_GlobalBan,
		// Token: 0x0400677D RID: 26493
		BAD_RTT,
		// Token: 0x0400677E RID: 26494
		HIGH_PACKETS_LOSS,
		// Token: 0x0400677F RID: 26495
		TIME_MISMATCH
	}
}
