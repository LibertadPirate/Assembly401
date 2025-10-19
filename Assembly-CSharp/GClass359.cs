using System;
using EFT;

// Token: 0x0200039D RID: 925
public abstract class GClass359 : GClass356
{
	// Token: 0x170004DF RID: 1247
	// (get) Token: 0x06001DB3 RID: 7603
	public abstract BotOwner Bot { get; }

	// Token: 0x06001DB4 RID: 7604 RVA: 0x0018A9DD File Offset: 0x00188BDD
	public GClass359(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001DB5 RID: 7605
	public abstract void SetBoss(GClass448 sectantPriest);

	// Token: 0x06001DB6 RID: 7606
	public abstract void SetAttackWithDelay(float minDelayToSupportSec);

	// Token: 0x06001DB7 RID: 7607
	public abstract bool IsCurShootAndRun();

	// Token: 0x06001DB8 RID: 7608
	public abstract bool TryChangeToMelee();
}
