using System;

// Token: 0x02000604 RID: 1540
public enum EPlayerState : byte
{
	// Token: 0x0400281E RID: 10270
	None,
	// Token: 0x0400281F RID: 10271
	Idle,
	// Token: 0x04002820 RID: 10272
	ProneIdle,
	// Token: 0x04002821 RID: 10273
	ProneMove,
	// Token: 0x04002822 RID: 10274
	Run,
	// Token: 0x04002823 RID: 10275
	Sprint,
	// Token: 0x04002824 RID: 10276
	Jump,
	// Token: 0x04002825 RID: 10277
	FallDown,
	// Token: 0x04002826 RID: 10278
	Transition,
	// Token: 0x04002827 RID: 10279
	BreachDoor,
	// Token: 0x04002828 RID: 10280
	Loot,
	// Token: 0x04002829 RID: 10281
	Pickup,
	// Token: 0x0400282A RID: 10282
	Open,
	// Token: 0x0400282B RID: 10283
	Close,
	// Token: 0x0400282C RID: 10284
	Unlock,
	// Token: 0x0400282D RID: 10285
	Sidestep,
	// Token: 0x0400282E RID: 10286
	DoorInteraction,
	// Token: 0x0400282F RID: 10287
	Approach,
	// Token: 0x04002830 RID: 10288
	Prone2Stand,
	// Token: 0x04002831 RID: 10289
	Transit2Prone,
	// Token: 0x04002832 RID: 10290
	Plant,
	// Token: 0x04002833 RID: 10291
	Stationary,
	// Token: 0x04002834 RID: 10292
	Roll,
	// Token: 0x04002835 RID: 10293
	JumpLanding,
	// Token: 0x04002836 RID: 10294
	ClimbOver,
	// Token: 0x04002837 RID: 10295
	ClimbUp,
	// Token: 0x04002838 RID: 10296
	VaultingFallDown,
	// Token: 0x04002839 RID: 10297
	VaultingLanding,
	// Token: 0x0400283A RID: 10298
	BlindFire,
	// Token: 0x0400283B RID: 10299
	IdleWeaponMounting,
	// Token: 0x0400283C RID: 10300
	IdleZombieState,
	// Token: 0x0400283D RID: 10301
	MoveZombieState,
	// Token: 0x0400283E RID: 10302
	TurnZombieState,
	// Token: 0x0400283F RID: 10303
	StartMoveZombieState,
	// Token: 0x04002840 RID: 10304
	EndMoveZombieState,
	// Token: 0x04002841 RID: 10305
	DoorInteractionZombieState
}
