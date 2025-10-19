using System;
using EFT;
using UnityEngine;

// Token: 0x020001ED RID: 493
public struct BotDataStruct
{
	// Token: 0x040009E1 RID: 2529
	public bool Inited;

	// Token: 0x040009E2 RID: 2530
	public string Name;

	// Token: 0x040009E3 RID: 2531
	public EBotState Status;

	// Token: 0x040009E4 RID: 2532
	public int MainTactic;

	// Token: 0x040009E5 RID: 2533
	public string StrategyName;

	// Token: 0x040009E6 RID: 2534
	public int Ammo;

	// Token: 0x040009E7 RID: 2535
	public string LookDirType;

	// Token: 0x040009E8 RID: 2536
	public string Target;

	// Token: 0x040009E9 RID: 2537
	public float VisibleDist;

	// Token: 0x040009EA RID: 2538
	public float GreenDist;

	// Token: 0x040009EB RID: 2539
	public int HourServer;

	// Token: 0x040009EC RID: 2540
	public bool InCover;

	// Token: 0x040009ED RID: 2541
	public byte GreenType;

	// Token: 0x040009EE RID: 2542
	public int CoverIndex;

	// Token: 0x040009EF RID: 2543
	public bool UnderFire;

	// Token: 0x040009F0 RID: 2544
	public bool TriangleLoad;

	// Token: 0x040009F1 RID: 2545
	public bool IsInSpawnWeapon;

	// Token: 0x040009F2 RID: 2546
	public bool Reloading;

	// Token: 0x040009F3 RID: 2547
	public bool HaveAxeEnemy;

	// Token: 0x040009F4 RID: 2548
	public bool IsProblem;

	// Token: 0x040009F5 RID: 2549
	public int Request;

	// Token: 0x040009F6 RID: 2550
	public int BotMoverCurrentState;

	// Token: 0x040009F7 RID: 2551
	public Vector3 DoorOpenerCurrentDoorPosition;

	// Token: 0x040009F8 RID: 2552
	public bool Shooting;

	// Token: 0x040009F9 RID: 2553
	public bool HaveGrenade;

	// Token: 0x040009FA RID: 2554
	public bool IsFlashed;

	// Token: 0x040009FB RID: 2555
	public bool IsLay;

	// Token: 0x040009FC RID: 2556
	public bool IsInPronePos;

	// Token: 0x040009FD RID: 2557
	public bool IsParametesChanged;

	// Token: 0x040009FE RID: 2558
	public bool IsGoalEnemyVisible;

	// Token: 0x040009FF RID: 2559
	public bool CanLookThoughtGrass;

	// Token: 0x04000A00 RID: 2560
	public bool CanShoot;

	// Token: 0x04000A01 RID: 2561
	public bool InBuildingTarget;

	// Token: 0x04000A02 RID: 2562
	public bool InBuildingMe;

	// Token: 0x04000A03 RID: 2563
	public float PoseLevel;

	// Token: 0x04000A04 RID: 2564
	public float BaseVisibilityChangeSpeed;

	// Token: 0x04000A05 RID: 2565
	public float AccuratySpeed;

	// Token: 0x04000A06 RID: 2566
	public float ScatteringPerMeter;

	// Token: 0x04000A07 RID: 2567
	public float RuntimeVisionEffectK;

	// Token: 0x04000A08 RID: 2568
	public float RuntimeVisionEffectKCur;

	// Token: 0x04000A09 RID: 2569
	public float ScatteringPerMeterCur;

	// Token: 0x04000A0A RID: 2570
	public bool ShallRunIfNoAmmo;

	// Token: 0x04000A0B RID: 2571
	public string LayerName;

	// Token: 0x04000A0C RID: 2572
	public int NodeRepeats;

	// Token: 0x04000A0D RID: 2573
	public string NodeName;

	// Token: 0x04000A0E RID: 2574
	public string PrevNodeName;

	// Token: 0x04000A0F RID: 2575
	public string Reason;

	// Token: 0x04000A10 RID: 2576
	public string PrevNodeExitReason;

	// Token: 0x04000A11 RID: 2577
	public string CustomData;

	// Token: 0x04000A12 RID: 2578
	public int BotRole;

	// Token: 0x04000A13 RID: 2579
	public int BotDifficulty;

	// Token: 0x04000A14 RID: 2580
	public bool HasBossToFollow;

	// Token: 0x04000A15 RID: 2581
	public BotStandByType StandBy;

	// Token: 0x04000A16 RID: 2582
	public bool UseMeds;

	// Token: 0x04000A17 RID: 2583
	public bool Damaged;

	// Token: 0x04000A18 RID: 2584
	public bool HaveMeds;

	// Token: 0x04000A19 RID: 2585
	public bool HaveStimulator;

	// Token: 0x04000A1A RID: 2586
	public bool UseStimulator;

	// Token: 0x04000A1B RID: 2587
	public bool HaveSurgical;

	// Token: 0x04000A1C RID: 2588
	public bool UseSurgical;

	// Token: 0x04000A1D RID: 2589
	public int HitsOnMe;

	// Token: 0x04000A1E RID: 2590
	public int ShootsOnMe;

	// Token: 0x04000A1F RID: 2591
	public int Id;

	// Token: 0x04000A20 RID: 2592
	public bool PatrolPointStatus;

	// Token: 0x04000A21 RID: 2593
	public bool PatrolWayStatus;

	// Token: 0x04000A22 RID: 2594
	public string FightType;

	// Token: 0x04000A23 RID: 2595
	public bool CanShootByState;

	// Token: 0x04000A24 RID: 2596
	public EPlayerState PlayerState;

	// Token: 0x04000A25 RID: 2597
	public Vector3 TargetPoint;

	// Token: 0x04000A26 RID: 2598
	public Vector3 PositionOnWay;

	// Token: 0x04000A27 RID: 2599
	public Vector3[] WayPoints;

	// Token: 0x04000A28 RID: 2600
	public int WayPointsLength;

	// Token: 0x04000A29 RID: 2601
	public bool HaveUnderbarrelLauncher;

	// Token: 0x04000A2A RID: 2602
	public bool UnderbarrelLauncherActive;

	// Token: 0x04000A2B RID: 2603
	public bool UnderbarrelLauncherHasAmmoInChamber;

	// Token: 0x04000A2C RID: 2604
	public string GroupId;
}
