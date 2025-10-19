using System;
using EFT;

// Token: 0x02001197 RID: 4503
public interface GInterface214
{
	// Token: 0x1700159A RID: 5530
	// (get) Token: 0x06008E04 RID: 36356
	string ProfileId { get; }

	// Token: 0x1700159B RID: 5531
	// (get) Token: 0x06008E05 RID: 36357
	string Nickname { get; }

	// Token: 0x1700159C RID: 5532
	// (get) Token: 0x06008E06 RID: 36358
	EPlayerSide Side { get; }

	// Token: 0x1700159D RID: 5533
	// (get) Token: 0x06008E07 RID: 36359
	int PrestigeLevel { get; }
}
