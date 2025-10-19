using System;

namespace EFT
{
	// Token: 0x020012E3 RID: 4835
	[Flags]
	public enum EReportType
	{
		// Token: 0x04007E9D RID: 32413
		None = 0,
		// Token: 0x04007E9E RID: 32414
		[GAttribute24("abuse")]
		Abuse = 1,
		// Token: 0x04007E9F RID: 32415
		[GAttribute24("cheat")]
		Cheat = 2,
		// Token: 0x04007EA0 RID: 32416
		[GAttribute24("offensiveNickname")]
		OffensiveNickname = 4,
		// Token: 0x04007EA1 RID: 32417
		[GAttribute24("suspiciousProfile")]
		SuspiciousProfile = 8,
		// Token: 0x04007EA2 RID: 32418
		[GAttribute24("ragfairOffer")]
		RagfairOffer = 16
	}
}
