using System;

// Token: 0x020002D7 RID: 727
public enum BotLogicDecision
{
	// Token: 0x04000FC2 RID: 4034
	doorOpen,
	// Token: 0x04000FC3 RID: 4035
	warnPlayer,
	// Token: 0x04000FC4 RID: 4036
	shootToSmoke,
	// Token: 0x04000FC5 RID: 4037
	holdPosition,
	// Token: 0x04000FC6 RID: 4038
	runToCover,
	// Token: 0x04000FC7 RID: 4039
	attackMoving,
	// Token: 0x04000FC8 RID: 4040
	attackMovingWithSuppress,
	// Token: 0x04000FC9 RID: 4041
	shootFromPlace,
	// Token: 0x04000FCA RID: 4042
	goToEnemy,
	// Token: 0x04000FCB RID: 4043
	heal,
	// Token: 0x04000FCC RID: 4044
	goToCoverPoint,
	// Token: 0x04000FCD RID: 4045
	repairMalfunction,
	// Token: 0x04000FCE RID: 4046
	goToCoverPointTactical,
	// Token: 0x04000FCF RID: 4047
	goToPointTactical,
	// Token: 0x04000FD0 RID: 4048
	lay,
	// Token: 0x04000FD1 RID: 4049
	search,
	// Token: 0x04000FD2 RID: 4050
	shootFromCover,
	// Token: 0x04000FD3 RID: 4051
	dogFight,
	// Token: 0x04000FD4 RID: 4052
	turnAwayLight,
	// Token: 0x04000FD5 RID: 4053
	standBy,
	// Token: 0x04000FD6 RID: 4054
	suppressFire,
	// Token: 0x04000FD7 RID: 4055
	suppressGrenade,
	// Token: 0x04000FD8 RID: 4056
	throwGrenadeFromPlace,
	// Token: 0x04000FD9 RID: 4057
	runAndThrowGrenadeFromPlace,
	// Token: 0x04000FDA RID: 4058
	runToEnemy,
	// Token: 0x04000FDB RID: 4059
	runToEnemyZigZag,
	// Token: 0x04000FDC RID: 4060
	goToEnemyZigZag,
	// Token: 0x04000FDD RID: 4061
	goToPoint,
	// Token: 0x04000FDE RID: 4062
	panicSitting,
	// Token: 0x04000FDF RID: 4063
	runToStationary,
	// Token: 0x04000FE0 RID: 4064
	shootFromStationary,
	// Token: 0x04000FE1 RID: 4065
	suppressStationary,
	// Token: 0x04000FE2 RID: 4066
	healStimulators,
	// Token: 0x04000FE3 RID: 4067
	axeTarget,
	// Token: 0x04000FE4 RID: 4068
	healAnotherTarget,
	// Token: 0x04000FE5 RID: 4069
	oneMeleeAttack,
	// Token: 0x04000FE6 RID: 4070
	grenadeSuicide,
	// Token: 0x04000FE7 RID: 4071
	leaveMap,
	// Token: 0x04000FE8 RID: 4072
	deadBody,
	// Token: 0x04000FE9 RID: 4073
	friendlyTilt,
	// Token: 0x04000FEA RID: 4074
	eatDrink,
	// Token: 0x04000FEB RID: 4075
	watchSecondWeapon,
	// Token: 0x04000FEC RID: 4076
	peaceHardAim,
	// Token: 0x04000FED RID: 4077
	peaceLook,
	// Token: 0x04000FEE RID: 4078
	gesture,
	// Token: 0x04000FEF RID: 4079
	peaceful,
	// Token: 0x04000FF0 RID: 4080
	botDropItem,
	// Token: 0x04000FF1 RID: 4081
	botTakeItem,
	// Token: 0x04000FF2 RID: 4082
	followerPatrol,
	// Token: 0x04000FF3 RID: 4083
	alternativePatrol,
	// Token: 0x04000FF4 RID: 4084
	simplePatrol,
	// Token: 0x04000FF5 RID: 4085
	runAwayGrenade,
	// Token: 0x04000FF6 RID: 4086
	runAwayArtillery,
	// Token: 0x04000FF7 RID: 4087
	runAwayBTR,
	// Token: 0x04000FF8 RID: 4088
	followMeRequest,
	// Token: 0x04000FF9 RID: 4089
	runToCoverZigZag,
	// Token: 0x04000FFA RID: 4090
	flashed,
	// Token: 0x04000FFB RID: 4091
	teleportToCover,
	// Token: 0x04000FFC RID: 4092
	crawl,
	// Token: 0x04000FFD RID: 4093
	moveStealthy,
	// Token: 0x04000FFE RID: 4094
	plantMine,
	// Token: 0x04000FFF RID: 4095
	attackMovingFlank,
	// Token: 0x04001000 RID: 4096
	deactivateMine,
	// Token: 0x04001001 RID: 4097
	goToLootPointNode,
	// Token: 0x04001002 RID: 4098
	goToExfiltrationPointNode,
	// Token: 0x04001003 RID: 4099
	khorovodChristmasEvent,
	// Token: 0x04001004 RID: 4100
	doGiftChristmasEvent,
	// Token: 0x04001005 RID: 4101
	summon,
	// Token: 0x04001006 RID: 4102
	followPlayer,
	// Token: 0x04001007 RID: 4103
	debugMove,
	// Token: 0x04001008 RID: 4104
	debugRun,
	// Token: 0x04001009 RID: 4105
	debugDrop,
	// Token: 0x0400100A RID: 4106
	debugTake,
	// Token: 0x0400100B RID: 4107
	debugGestus,
	// Token: 0x0400100C RID: 4108
	debugMeleeChange,
	// Token: 0x0400100D RID: 4109
	debugGrenade,
	// Token: 0x0400100E RID: 4110
	debugLay,
	// Token: 0x0400100F RID: 4111
	debugMelee,
	// Token: 0x04001010 RID: 4112
	debugShuttle,
	// Token: 0x04001011 RID: 4113
	debugTacticalShuttle,
	// Token: 0x04001012 RID: 4114
	debugRotateHead,
	// Token: 0x04001013 RID: 4115
	debugRotate,
	// Token: 0x04001014 RID: 4116
	debugRotateLay,
	// Token: 0x04001015 RID: 4117
	debugRunToPoint,
	// Token: 0x04001016 RID: 4118
	debugShoot,
	// Token: 0x04001017 RID: 4119
	debugStationary,
	// Token: 0x04001018 RID: 4120
	debugWeaponChange,
	// Token: 0x04001019 RID: 4121
	debugStationaryInstantTake,
	// Token: 0x0400101A RID: 4122
	debugRunToCloseCover,
	// Token: 0x0400101B RID: 4123
	debugZigZagRunNode,
	// Token: 0x0400101C RID: 4124
	debugMeds,
	// Token: 0x0400101D RID: 4125
	debugtacticalMove,
	// Token: 0x0400101E RID: 4126
	debugToggleLauncher
}
