using System;
using System.Collections.Generic;
using EFT;
using EFT.EnvironmentEffect;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200047B RID: 1147
public interface IAIData
{
	// Token: 0x1700063B RID: 1595
	// (get) Token: 0x060025C4 RID: 9668
	IAIDataRoomLogic roomLogicLogic { get; }

	// Token: 0x1700063C RID: 1596
	// (get) Token: 0x060025C5 RID: 9669
	HashSet<AIPlaceInfo> CurrentZones { get; }

	// Token: 0x1700063D RID: 1597
	// (get) Token: 0x060025C6 RID: 9670
	bool IsAI { get; }

	// Token: 0x1700063E RID: 1598
	// (get) Token: 0x060025C7 RID: 9671
	bool UseZombieSimpleAnimator { get; }

	// Token: 0x1700063F RID: 1599
	// (get) Token: 0x060025C8 RID: 9672
	// (set) Token: 0x060025C9 RID: 9673
	BotOwner BotOwner { get; set; }

	// Token: 0x17000640 RID: 1600
	// (get) Token: 0x060025CA RID: 9674
	AIDataRequestController AskRequests { get; }

	// Token: 0x17000641 RID: 1601
	// (get) Token: 0x060025CB RID: 9675
	int EnvironmentId { get; }

	// Token: 0x17000642 RID: 1602
	// (get) Token: 0x060025CC RID: 9676
	AIPlaceInfo PlaceInfo { get; }

	// Token: 0x17000643 RID: 1603
	// (get) Token: 0x060025CD RID: 9677
	bool HaveHelmet { get; }

	// Token: 0x17000644 RID: 1604
	// (get) Token: 0x060025CE RID: 9678
	bool IsAxe { get; }

	// Token: 0x17000645 RID: 1605
	// (get) Token: 0x060025CF RID: 9679
	bool ShallPursuit { get; }

	// Token: 0x17000646 RID: 1606
	// (get) Token: 0x060025D0 RID: 9680
	bool IsInTree { get; }

	// Token: 0x17000647 RID: 1607
	// (get) Token: 0x060025D1 RID: 9681
	float FoliageIntersectionPercent { get; }

	// Token: 0x17000648 RID: 1608
	// (get) Token: 0x060025D2 RID: 9682
	Transform CurrentFoliageRoot { get; }

	// Token: 0x17000649 RID: 1609
	// (get) Token: 0x060025D3 RID: 9683
	float PowerOfEquipment { get; }

	// Token: 0x1700064A RID: 1610
	// (get) Token: 0x060025D4 RID: 9684
	float LastShotTime { get; }

	// Token: 0x1700064B RID: 1611
	// (get) Token: 0x060025D5 RID: 9685
	bool IsScavAttacker { get; }

	// Token: 0x1700064C RID: 1612
	// (get) Token: 0x060025D6 RID: 9686
	bool IAmBoss { get; }

	// Token: 0x1700064D RID: 1613
	// (get) Token: 0x060025D7 RID: 9687
	bool IsNoOffsetShooting { get; }

	// Token: 0x1700064E RID: 1614
	// (get) Token: 0x060025D8 RID: 9688
	bool PlayerLoyaltyIsAggressor { get; }

	// Token: 0x1700064F RID: 1615
	// (get) Token: 0x060025D9 RID: 9689
	bool PlayerLoyaltyBossNoAttack { get; }

	// Token: 0x17000650 RID: 1616
	// (get) Token: 0x060025DA RID: 9690
	bool PlayerLoyaltyCanBeFreeKilled { get; }

	// Token: 0x17000651 RID: 1617
	// (get) Token: 0x060025DB RID: 9691
	string PlayerProfileNickname { get; }

	// Token: 0x17000652 RID: 1618
	// (get) Token: 0x060025DC RID: 9692
	Player Player { get; }

	// Token: 0x17000653 RID: 1619
	// (get) Token: 0x060025DD RID: 9693
	float FlarePower { get; }

	// Token: 0x17000654 RID: 1620
	// (get) Token: 0x060025DE RID: 9694
	bool IsInside { get; }

	// Token: 0x17000655 RID: 1621
	// (get) Token: 0x060025DF RID: 9695
	bool UsingLight { get; }

	// Token: 0x17000656 RID: 1622
	// (get) Token: 0x060025E0 RID: 9696
	bool GetFlare { get; }

	// Token: 0x17000657 RID: 1623
	// (get) Token: 0x060025E1 RID: 9697
	float PoseVisibilityCoef { get; }

	// Token: 0x17000658 RID: 1624
	// (get) Token: 0x060025E2 RID: 9698
	AIBossPlayer AIBossPlayer { get; }

	// Token: 0x17000659 RID: 1625
	// (get) Token: 0x060025E3 RID: 9699
	float LastResetPlaceInfo { get; }

	// Token: 0x1700065A RID: 1626
	// (get) Token: 0x060025E4 RID: 9700
	bool IsDrunk { get; }

	// Token: 0x1700065B RID: 1627
	// (get) Token: 0x060025E5 RID: 9701
	DateTime DrinkTimestamp { get; }

	// Token: 0x1700065C RID: 1628
	// (get) Token: 0x060025E6 RID: 9702
	bool IsMute { get; }

	// Token: 0x060025E7 RID: 9703
	void Activate();

	// Token: 0x060025E8 RID: 9704
	void KillEnemy(Player player);

	// Token: 0x060025E9 RID: 9705
	void TryPlayShootSound(Player getPlayer, Vector3 position, AISoundType spredPower);

	// Token: 0x060025EA RID: 9706
	void SetStationaryWeapon(Weapon stationaryWeaponItem);

	// Token: 0x060025EB RID: 9707
	void TacticalModeChange(bool p0);

	// Token: 0x060025EC RID: 9708
	void SetEnvironment(IndoorTrigger trigger);

	// Token: 0x14000059 RID: 89
	// (add) Token: 0x060025ED RID: 9709
	// (remove) Token: 0x060025EE RID: 9710
	event Action<PlayerAIDataClass> OnBecomeScavAttacker;

	// Token: 0x1400005A RID: 90
	// (add) Token: 0x060025EF RID: 9711
	// (remove) Token: 0x060025F0 RID: 9712
	event Action<PlayerAIDataClass> OnBecomeDrunk;

	// Token: 0x060025F1 RID: 9713
	bool IsBossOrFollowerRequireRevenge();

	// Token: 0x060025F2 RID: 9714
	void LeavePlace(AIPlaceInfo aiPlaceInfo);

	// Token: 0x060025F3 RID: 9715
	void AddPlaceInfo(AIPlaceInfo aiPlaceInfo);

	// Token: 0x060025F4 RID: 9716
	void Dispose();

	// Token: 0x060025F5 RID: 9717
	void BecomeDrunk();

	// Token: 0x060025F6 RID: 9718
	void SetAttackByLoyalityScav();

	// Token: 0x1400005B RID: 91
	// (add) Token: 0x060025F7 RID: 9719
	// (remove) Token: 0x060025F8 RID: 9720
	event Action<AIPlaceInfo> OnComeToPlace;

	// Token: 0x1400005C RID: 92
	// (add) Token: 0x060025F9 RID: 9721
	// (remove) Token: 0x060025FA RID: 9722
	event Action<AIPlaceInfo> OnLeavePlace;

	// Token: 0x060025FB RID: 9723
	void DrawGizmosSelectedVoxel();

	// Token: 0x060025FC RID: 9724
	void CalcPower();

	// Token: 0x060025FD RID: 9725
	void EnterTree(TreeInteractive treeInteractive);

	// Token: 0x060025FE RID: 9726
	void StayInTree(TreeInteractive treeInteractive, Collider enteredCollider, Collider triggerCollider);

	// Token: 0x060025FF RID: 9727
	void ExitTree(TreeInteractive treeInteractive);

	// Token: 0x06002600 RID: 9728
	void SetPosToVoxel(Vector3 ownerPosition);

	// Token: 0x06002601 RID: 9729
	void LateUpdate();

	// Token: 0x06002602 RID: 9730
	void DrawGizmosFoliageIntersection();
}
