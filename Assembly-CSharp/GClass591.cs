using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.EnvironmentEffect;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000480 RID: 1152
public class GClass591 : IAIData
{
	// Token: 0x1700066B RID: 1643
	// (get) Token: 0x06002630 RID: 9776 RVA: 0x00190313 File Offset: 0x0018E513
	public IAIDataRoomLogic roomLogicLogic
	{
		get
		{
			return this.Gclass590_0;
		}
	}

	// Token: 0x1700066C RID: 1644
	// (get) Token: 0x06002631 RID: 9777 RVA: 0x0019031B File Offset: 0x0018E51B
	public HashSet<AIPlaceInfo> CurrentZones
	{
		get
		{
			return this.HashSet_0;
		}
	}

	// Token: 0x1700066D RID: 1645
	// (get) Token: 0x06002632 RID: 9778 RVA: 0x00190323 File Offset: 0x0018E523
	public bool IsAI
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700066E RID: 1646
	// (get) Token: 0x06002633 RID: 9779 RVA: 0x00190326 File Offset: 0x0018E526
	public bool UseZombieSimpleAnimator { get; }

	// Token: 0x1700066F RID: 1647
	// (get) Token: 0x06002634 RID: 9780 RVA: 0x0019032E File Offset: 0x0018E52E
	// (set) Token: 0x06002635 RID: 9781 RVA: 0x00190336 File Offset: 0x0018E536
	public BotOwner BotOwner { get; set; }

	// Token: 0x17000670 RID: 1648
	// (get) Token: 0x06002636 RID: 9782 RVA: 0x0019033F File Offset: 0x0018E53F
	public AIDataRequestController AskRequests
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000671 RID: 1649
	// (get) Token: 0x06002637 RID: 9783 RVA: 0x00190342 File Offset: 0x0018E542
	public int EnvironmentId
	{
		get
		{
			return -1;
		}
	}

	// Token: 0x17000672 RID: 1650
	// (get) Token: 0x06002638 RID: 9784 RVA: 0x00190345 File Offset: 0x0018E545
	public AIPlaceInfo PlaceInfo
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000673 RID: 1651
	// (get) Token: 0x06002639 RID: 9785 RVA: 0x00190348 File Offset: 0x0018E548
	public bool HaveHelmet
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000674 RID: 1652
	// (get) Token: 0x0600263A RID: 9786 RVA: 0x0019034B File Offset: 0x0018E54B
	public bool IsAxe
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000675 RID: 1653
	// (get) Token: 0x0600263B RID: 9787 RVA: 0x0019034E File Offset: 0x0018E54E
	public bool ShallPursuit
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000676 RID: 1654
	// (get) Token: 0x0600263C RID: 9788 RVA: 0x00190351 File Offset: 0x0018E551
	public bool IsInTree
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000677 RID: 1655
	// (get) Token: 0x0600263D RID: 9789 RVA: 0x00190354 File Offset: 0x0018E554
	public float FoliageIntersectionPercent
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000678 RID: 1656
	// (get) Token: 0x0600263E RID: 9790 RVA: 0x0019035B File Offset: 0x0018E55B
	public Transform CurrentFoliageRoot
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000679 RID: 1657
	// (get) Token: 0x0600263F RID: 9791 RVA: 0x0019035E File Offset: 0x0018E55E
	public float LastShotTime
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x1700067A RID: 1658
	// (get) Token: 0x06002640 RID: 9792 RVA: 0x00190365 File Offset: 0x0018E565
	public float PowerOfEquipment
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x1700067B RID: 1659
	// (get) Token: 0x06002641 RID: 9793 RVA: 0x0019036C File Offset: 0x0018E56C
	public bool IsScavAttacker
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700067C RID: 1660
	// (get) Token: 0x06002642 RID: 9794 RVA: 0x0019036F File Offset: 0x0018E56F
	public bool IAmBoss
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700067D RID: 1661
	// (get) Token: 0x06002643 RID: 9795 RVA: 0x00190372 File Offset: 0x0018E572
	public bool IsNoOffsetShooting
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700067E RID: 1662
	// (get) Token: 0x06002644 RID: 9796 RVA: 0x00190375 File Offset: 0x0018E575
	public bool PlayerLoyaltyIsAggressor
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700067F RID: 1663
	// (get) Token: 0x06002645 RID: 9797 RVA: 0x00190378 File Offset: 0x0018E578
	public bool PlayerLoyaltyBossNoAttack
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000680 RID: 1664
	// (get) Token: 0x06002646 RID: 9798 RVA: 0x0019037B File Offset: 0x0018E57B
	public bool PlayerLoyaltyCanBeFreeKilled
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000681 RID: 1665
	// (get) Token: 0x06002647 RID: 9799 RVA: 0x0019037E File Offset: 0x0018E57E
	public string PlayerProfileNickname
	{
		get
		{
			return "";
		}
	}

	// Token: 0x17000682 RID: 1666
	// (get) Token: 0x06002648 RID: 9800 RVA: 0x00190385 File Offset: 0x0018E585
	public Player Player
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000683 RID: 1667
	// (get) Token: 0x06002649 RID: 9801 RVA: 0x00190388 File Offset: 0x0018E588
	public float FlarePower
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000684 RID: 1668
	// (get) Token: 0x0600264A RID: 9802 RVA: 0x0019038F File Offset: 0x0018E58F
	public bool IsInside
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000685 RID: 1669
	// (get) Token: 0x0600264B RID: 9803 RVA: 0x00190392 File Offset: 0x0018E592
	public bool UsingLight
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000686 RID: 1670
	// (get) Token: 0x0600264C RID: 9804 RVA: 0x00190395 File Offset: 0x0018E595
	public bool GetFlare
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000687 RID: 1671
	// (get) Token: 0x0600264D RID: 9805 RVA: 0x00190398 File Offset: 0x0018E598
	public float PoseVisibilityCoef
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x17000688 RID: 1672
	// (get) Token: 0x0600264E RID: 9806 RVA: 0x0019039F File Offset: 0x0018E59F
	public AIBossPlayer AIBossPlayer
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000689 RID: 1673
	// (get) Token: 0x0600264F RID: 9807 RVA: 0x001903A2 File Offset: 0x0018E5A2
	public float LastResetPlaceInfo
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x1700068A RID: 1674
	// (get) Token: 0x06002650 RID: 9808 RVA: 0x001903A9 File Offset: 0x0018E5A9
	public bool IsDrunk { get; }

	// Token: 0x1700068B RID: 1675
	// (get) Token: 0x06002651 RID: 9809 RVA: 0x001903B1 File Offset: 0x0018E5B1
	public DateTime DrinkTimestamp { get; }

	// Token: 0x1700068C RID: 1676
	// (get) Token: 0x06002652 RID: 9810 RVA: 0x001903B9 File Offset: 0x0018E5B9
	public bool IsMute
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1400005D RID: 93
	// (add) Token: 0x06002653 RID: 9811 RVA: 0x0030D790 File Offset: 0x0030B990
	// (remove) Token: 0x06002654 RID: 9812 RVA: 0x0030D7C8 File Offset: 0x0030B9C8
	public event Action<PlayerAIDataClass> OnBecomeScavAttacker
	{
		[CompilerGenerated]
		add
		{
			Action<PlayerAIDataClass> action = this.action_0;
			Action<PlayerAIDataClass> action2;
			do
			{
				action2 = action;
				Action<PlayerAIDataClass> value2 = (Action<PlayerAIDataClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<PlayerAIDataClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PlayerAIDataClass> action = this.action_0;
			Action<PlayerAIDataClass> action2;
			do
			{
				action2 = action;
				Action<PlayerAIDataClass> value2 = (Action<PlayerAIDataClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<PlayerAIDataClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400005E RID: 94
	// (add) Token: 0x06002655 RID: 9813 RVA: 0x0030D800 File Offset: 0x0030BA00
	// (remove) Token: 0x06002656 RID: 9814 RVA: 0x0030D838 File Offset: 0x0030BA38
	public event Action<PlayerAIDataClass> OnBecomeDrunk
	{
		[CompilerGenerated]
		add
		{
			Action<PlayerAIDataClass> action = this.action_1;
			Action<PlayerAIDataClass> action2;
			do
			{
				action2 = action;
				Action<PlayerAIDataClass> value2 = (Action<PlayerAIDataClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<PlayerAIDataClass>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PlayerAIDataClass> action = this.action_1;
			Action<PlayerAIDataClass> action2;
			do
			{
				action2 = action;
				Action<PlayerAIDataClass> value2 = (Action<PlayerAIDataClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<PlayerAIDataClass>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400005F RID: 95
	// (add) Token: 0x06002657 RID: 9815 RVA: 0x0030D870 File Offset: 0x0030BA70
	// (remove) Token: 0x06002658 RID: 9816 RVA: 0x0030D8A8 File Offset: 0x0030BAA8
	public event Action<AIPlaceInfo> OnComeToPlace
	{
		[CompilerGenerated]
		add
		{
			Action<AIPlaceInfo> action = this.action_2;
			Action<AIPlaceInfo> action2;
			do
			{
				action2 = action;
				Action<AIPlaceInfo> value2 = (Action<AIPlaceInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<AIPlaceInfo>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<AIPlaceInfo> action = this.action_2;
			Action<AIPlaceInfo> action2;
			do
			{
				action2 = action;
				Action<AIPlaceInfo> value2 = (Action<AIPlaceInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<AIPlaceInfo>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000060 RID: 96
	// (add) Token: 0x06002659 RID: 9817 RVA: 0x0030D8E0 File Offset: 0x0030BAE0
	// (remove) Token: 0x0600265A RID: 9818 RVA: 0x0030D918 File Offset: 0x0030BB18
	public event Action<AIPlaceInfo> OnLeavePlace
	{
		[CompilerGenerated]
		add
		{
			Action<AIPlaceInfo> action = this.action_3;
			Action<AIPlaceInfo> action2;
			do
			{
				action2 = action;
				Action<AIPlaceInfo> value2 = (Action<AIPlaceInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<AIPlaceInfo>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<AIPlaceInfo> action = this.action_3;
			Action<AIPlaceInfo> action2;
			do
			{
				action2 = action;
				Action<AIPlaceInfo> value2 = (Action<AIPlaceInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<AIPlaceInfo>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600265B RID: 9819 RVA: 0x001903BC File Offset: 0x0018E5BC
	public void Activate()
	{
	}

	// Token: 0x0600265C RID: 9820 RVA: 0x001903BE File Offset: 0x0018E5BE
	public void KillEnemy(Player player)
	{
	}

	// Token: 0x0600265D RID: 9821 RVA: 0x001903C0 File Offset: 0x0018E5C0
	public void TryPlayShootSound(Player getPlayer, Vector3 position, AISoundType spredPower)
	{
	}

	// Token: 0x0600265E RID: 9822 RVA: 0x001903C2 File Offset: 0x0018E5C2
	public void SetStationaryWeapon(Weapon stationaryWeaponItem)
	{
	}

	// Token: 0x0600265F RID: 9823 RVA: 0x001903C4 File Offset: 0x0018E5C4
	public void TacticalModeChange(bool p0)
	{
	}

	// Token: 0x06002660 RID: 9824 RVA: 0x001903C6 File Offset: 0x0018E5C6
	public void SetEnvironment(IndoorTrigger trigger)
	{
	}

	// Token: 0x06002661 RID: 9825 RVA: 0x001903C8 File Offset: 0x0018E5C8
	public void StayInTree(TreeInteractive treeInteractive, Collider enteredCollider, Collider triggerCollider)
	{
	}

	// Token: 0x06002662 RID: 9826 RVA: 0x001903CA File Offset: 0x0018E5CA
	public void ExitTree(TreeInteractive treeInteractive)
	{
	}

	// Token: 0x06002663 RID: 9827 RVA: 0x001903CC File Offset: 0x0018E5CC
	public bool IsBossOrFollowerRequireRevenge()
	{
		return false;
	}

	// Token: 0x06002664 RID: 9828 RVA: 0x001903CF File Offset: 0x0018E5CF
	public void LeavePlace(AIPlaceInfo aiPlaceInfo)
	{
	}

	// Token: 0x06002665 RID: 9829 RVA: 0x001903D1 File Offset: 0x0018E5D1
	public void AddPlaceInfo(AIPlaceInfo aiPlaceInfo)
	{
	}

	// Token: 0x06002666 RID: 9830 RVA: 0x001903D3 File Offset: 0x0018E5D3
	public void Dispose()
	{
	}

	// Token: 0x06002667 RID: 9831 RVA: 0x001903D5 File Offset: 0x0018E5D5
	public void BecomeDrunk()
	{
	}

	// Token: 0x06002668 RID: 9832 RVA: 0x001903D7 File Offset: 0x0018E5D7
	public void SetAttackByLoyalityScav()
	{
	}

	// Token: 0x06002669 RID: 9833 RVA: 0x001903D9 File Offset: 0x0018E5D9
	public void DrawGizmosSelectedVoxel()
	{
	}

	// Token: 0x0600266A RID: 9834 RVA: 0x001903DB File Offset: 0x0018E5DB
	public void CalcPower()
	{
	}

	// Token: 0x0600266B RID: 9835 RVA: 0x001903DD File Offset: 0x0018E5DD
	public void EnterTree(TreeInteractive treeInteractive)
	{
	}

	// Token: 0x0600266C RID: 9836 RVA: 0x001903DF File Offset: 0x0018E5DF
	public void SetPosToVoxel(Vector3 ownerPosition)
	{
	}

	// Token: 0x0600266D RID: 9837 RVA: 0x001903E1 File Offset: 0x0018E5E1
	public void LateUpdate()
	{
	}

	// Token: 0x0600266E RID: 9838 RVA: 0x001903E3 File Offset: 0x0018E5E3
	public void DrawGizmosFoliageIntersection()
	{
	}

	// Token: 0x04001AB1 RID: 6833
	[NonSerialized]
	public GClass590 Gclass590_0 = new GClass590();

	// Token: 0x04001AB2 RID: 6834
	[NonSerialized]
	public HashSet<AIPlaceInfo> HashSet_0 = new HashSet<AIPlaceInfo>();

	// Token: 0x04001AB3 RID: 6835
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001AB4 RID: 6836
	[CompilerGenerated]
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x04001AB5 RID: 6837
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001AB6 RID: 6838
	[CompilerGenerated]
	[NonSerialized]
	public DateTime DateTime_0;

	// Token: 0x04001AB7 RID: 6839
	[CompilerGenerated]
	private Action<PlayerAIDataClass> action_0;

	// Token: 0x04001AB8 RID: 6840
	[CompilerGenerated]
	private Action<PlayerAIDataClass> action_1;

	// Token: 0x04001AB9 RID: 6841
	[CompilerGenerated]
	private Action<AIPlaceInfo> action_2;

	// Token: 0x04001ABA RID: 6842
	[CompilerGenerated]
	private Action<AIPlaceInfo> action_3;
}
