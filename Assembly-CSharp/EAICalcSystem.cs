using System;

// Token: 0x020004DE RID: 1246
public enum EAICalcSystem
{
	// Token: 0x040020FE RID: 8446
	NavMesh = 1,
	// Token: 0x040020FF RID: 8447
	PatrolsBorns,
	// Token: 0x04002100 RID: 8448
	CellsAndDoors,
	// Token: 0x04002101 RID: 8449
	NavMeshCutter = 6,
	// Token: 0x04002102 RID: 8450
	AirDrop,
	// Token: 0x04002103 RID: 8451
	Stationary = 10,
	// Token: 0x04002104 RID: 8452
	EnvironmentApplier,
	// Token: 0x04002105 RID: 8453
	EntranceApplier,
	// Token: 0x04002106 RID: 8454
	Triangulation = 14,
	// Token: 0x04002107 RID: 8455
	AllMapCovers,
	// Token: 0x04002108 RID: 8456
	SaveManualCovers,
	// Token: 0x04002109 RID: 8457
	CoversNetCacl = 19,
	// Token: 0x0400210A RID: 8458
	CoverExtraConnection,
	// Token: 0x0400210B RID: 8459
	ClearLongWaysNet,
	// Token: 0x0400210C RID: 8460
	FindClosestPointsToVoxeles,
	// Token: 0x0400210D RID: 8461
	PrepareCorePoints,
	// Token: 0x0400210E RID: 8462
	ApplySpecialParamToCovers,
	// Token: 0x0400210F RID: 8463
	OptimizeSerialization,
	// Token: 0x04002110 RID: 8464
	AIPlaceCalcSystem,
	// Token: 0x04002111 RID: 8465
	CoversByPortals,
	// Token: 0x04002112 RID: 8466
	Mines,
	// Token: 0x04002113 RID: 8467
	ServerPortalAndRoomCalc,
	// Token: 0x04002114 RID: 8468
	AutoMinePlaces,
	// Token: 0x04002115 RID: 8469
	LootPoints,
	// Token: 0x04002116 RID: 8470
	ExtractionPoints = 33,
	// Token: 0x04002117 RID: 8471
	DangerPoints,
	// Token: 0x04002118 RID: 8472
	ClearNavmeshModifiersSystem
}
