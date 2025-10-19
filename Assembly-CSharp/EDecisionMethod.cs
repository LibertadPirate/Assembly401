using System;

// Token: 0x020001F5 RID: 501
public enum EDecisionMethod
{
	// Token: 0x04000A62 RID: 2658
	HaveTargetLogic = 1,
	// Token: 0x04000A63 RID: 2659
	GetLogic,
	// Token: 0x04000A64 RID: 2660
	InFightLogic,
	// Token: 0x04000A65 RID: 2661
	VisibleEnemyDecision,
	// Token: 0x04000A66 RID: 2662
	FightAtZone,
	// Token: 0x04000A67 RID: 2663
	FightAtFree,
	// Token: 0x04000A68 RID: 2664
	DefenceMode,
	// Token: 0x04000A69 RID: 2665
	ShootFromPlaceOrGo,
	// Token: 0x04000A6A RID: 2666
	RunIfCantShoot,
	// Token: 0x04000A6B RID: 2667
	CloseDist,
	// Token: 0x04000A6C RID: 2668
	MidDist,
	// Token: 0x04000A6D RID: 2669
	FarDist,
	// Token: 0x04000A6E RID: 2670
	FarestDist,
	// Token: 0x04000A6F RID: 2671
	ManyEnemiesAttackLogic,
	// Token: 0x04000A70 RID: 2672
	FewEnemiesAttackLogic,
	// Token: 0x04000A71 RID: 2673
	RunOrStrike,
	// Token: 0x04000A72 RID: 2674
	AssaultMode,
	// Token: 0x04000A73 RID: 2675
	Suppress,
	// Token: 0x04000A74 RID: 2676
	HaveEnemyLogic,
	// Token: 0x04000A75 RID: 2677
	GoToNextCover,
	// Token: 0x04000A76 RID: 2678
	Unknown = 999
}
