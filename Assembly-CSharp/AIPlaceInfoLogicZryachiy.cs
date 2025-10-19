using System;
using EFT;

// Token: 0x020004E9 RID: 1257
public class AIPlaceInfoLogicZryachiy : AIPlaceInfoLogic
{
	// Token: 0x060029C0 RID: 10688 RVA: 0x0019251C File Offset: 0x0019071C
	public bool CanTakeBy(BotOwner bot)
	{
		return bot.Id == this.int_0 || this.int_0 <= 0;
	}

	// Token: 0x060029C1 RID: 10689 RVA: 0x0019253A File Offset: 0x0019073A
	public void TakeBy(BotOwner bot)
	{
		this.int_0 = bot.Id;
	}

	// Token: 0x060029C2 RID: 10690 RVA: 0x00192548 File Offset: 0x00190748
	public void ReleaseBy(BotOwner bot)
	{
		if (this.int_0 == bot.Id)
		{
			this.int_0 = -1;
		}
	}

	// Token: 0x0400214F RID: 8527
	public bool CloseZone;

	// Token: 0x04002150 RID: 8528
	public bool AttackPossible;

	// Token: 0x04002151 RID: 8529
	public bool PermanentVision;

	// Token: 0x04002152 RID: 8530
	public bool ControllableZone;

	// Token: 0x04002153 RID: 8531
	public bool FollowersPositions;

	// Token: 0x04002154 RID: 8532
	public bool BossPositions;

	// Token: 0x04002155 RID: 8533
	public bool LookAtCenter;

	// Token: 0x04002156 RID: 8534
	private int int_0 = -1;
}
