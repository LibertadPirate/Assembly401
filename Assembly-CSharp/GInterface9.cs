using System;
using EFT;

// Token: 0x020003F5 RID: 1013
public interface GInterface9 : IPositionPoint
{
	// Token: 0x06002122 RID: 8482
	bool IsSame(GInterface9 point);

	// Token: 0x06002123 RID: 8483
	void BotCome(BotOwner owner);
}
