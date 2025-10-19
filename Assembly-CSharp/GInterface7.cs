using System;
using EFT;
using UnityEngine;

// Token: 0x0200025C RID: 604
public interface GInterface7
{
	// Token: 0x170003B1 RID: 945
	// (get) Token: 0x06000F74 RID: 3956
	bool EnoughtHaveGoodCovers { get; }

	// Token: 0x170003B2 RID: 946
	// (get) Token: 0x06000F75 RID: 3957
	Vector3? PointForBoss { get; }

	// Token: 0x06000F76 RID: 3958
	bool CanStartUseStimulator();

	// Token: 0x06000F77 RID: 3959
	void SetFightPosition(bool b, BotOwner owner);

	// Token: 0x06000F78 RID: 3960
	void SomebodyUseStimulator();

	// Token: 0x06000F79 RID: 3961
	void WantAskHeal(BotOwner owner);
}
