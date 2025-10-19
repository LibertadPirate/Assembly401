using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.EnvironmentEffect;
using EFT.Interactive;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000477 RID: 1143
public class PlayerAIDataClass : IAIData
{
	// Token: 0x17000616 RID: 1558
	// (get) Token: 0x06002554 RID: 9556 RVA: 0x0018FC21 File Offset: 0x0018DE21
	public HashSet<AIPlaceInfo> CurrentZones
	{
		get
		{
			return this.HashSet_0;
		}
	}

	// Token: 0x17000617 RID: 1559
	// (get) Token: 0x06002555 RID: 9557 RVA: 0x0018FC29 File Offset: 0x0018DE29
	public IAIDataRoomLogic roomLogicLogic
	{
		get
		{
			return this.Gclass586_0;
		}
	}

	// Token: 0x14000053 RID: 83
	// (add) Token: 0x06002556 RID: 9558 RVA: 0x0030C098 File Offset: 0x0030A298
	// (remove) Token: 0x06002557 RID: 9559 RVA: 0x0030C0D0 File Offset: 0x0030A2D0
	public event Action<Weapon> OnStationaryTaken
	{
		[CompilerGenerated]
		add
		{
			Action<Weapon> action = this.action_0;
			Action<Weapon> action2;
			do
			{
				action2 = action;
				Action<Weapon> value2 = (Action<Weapon>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Weapon>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Weapon> action = this.action_0;
			Action<Weapon> action2;
			do
			{
				action2 = action;
				Action<Weapon> value2 = (Action<Weapon>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Weapon>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000054 RID: 84
	// (add) Token: 0x06002558 RID: 9560 RVA: 0x0030C108 File Offset: 0x0030A308
	// (remove) Token: 0x06002559 RID: 9561 RVA: 0x0030C140 File Offset: 0x0030A340
	public event Action<PlayerAIDataClass> OnBecomeScavAttacker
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

	// Token: 0x14000055 RID: 85
	// (add) Token: 0x0600255A RID: 9562 RVA: 0x0030C178 File Offset: 0x0030A378
	// (remove) Token: 0x0600255B RID: 9563 RVA: 0x0030C1B0 File Offset: 0x0030A3B0
	public event Action<PlayerAIDataClass> OnBecomeDrunk
	{
		[CompilerGenerated]
		add
		{
			Action<PlayerAIDataClass> action = this.action_2;
			Action<PlayerAIDataClass> action2;
			do
			{
				action2 = action;
				Action<PlayerAIDataClass> value2 = (Action<PlayerAIDataClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<PlayerAIDataClass>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PlayerAIDataClass> action = this.action_2;
			Action<PlayerAIDataClass> action2;
			do
			{
				action2 = action;
				Action<PlayerAIDataClass> value2 = (Action<PlayerAIDataClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<PlayerAIDataClass>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000056 RID: 86
	// (add) Token: 0x0600255C RID: 9564 RVA: 0x0030C1E8 File Offset: 0x0030A3E8
	// (remove) Token: 0x0600255D RID: 9565 RVA: 0x0030C220 File Offset: 0x0030A420
	public event Action<PlayerAIDataClass> OnTiltDone
	{
		[CompilerGenerated]
		add
		{
			Action<PlayerAIDataClass> action = this.action_3;
			Action<PlayerAIDataClass> action2;
			do
			{
				action2 = action;
				Action<PlayerAIDataClass> value2 = (Action<PlayerAIDataClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<PlayerAIDataClass>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PlayerAIDataClass> action = this.action_3;
			Action<PlayerAIDataClass> action2;
			do
			{
				action2 = action;
				Action<PlayerAIDataClass> value2 = (Action<PlayerAIDataClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<PlayerAIDataClass>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000057 RID: 87
	// (add) Token: 0x0600255E RID: 9566 RVA: 0x0030C258 File Offset: 0x0030A458
	// (remove) Token: 0x0600255F RID: 9567 RVA: 0x0030C290 File Offset: 0x0030A490
	public event Action<AIPlaceInfo> OnComeToPlace
	{
		[CompilerGenerated]
		add
		{
			Action<AIPlaceInfo> action = this.action_4;
			Action<AIPlaceInfo> action2;
			do
			{
				action2 = action;
				Action<AIPlaceInfo> value2 = (Action<AIPlaceInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<AIPlaceInfo>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<AIPlaceInfo> action = this.action_4;
			Action<AIPlaceInfo> action2;
			do
			{
				action2 = action;
				Action<AIPlaceInfo> value2 = (Action<AIPlaceInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<AIPlaceInfo>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000058 RID: 88
	// (add) Token: 0x06002560 RID: 9568 RVA: 0x0030C2C8 File Offset: 0x0030A4C8
	// (remove) Token: 0x06002561 RID: 9569 RVA: 0x0030C300 File Offset: 0x0030A500
	public event Action<AIPlaceInfo> OnLeavePlace
	{
		[CompilerGenerated]
		add
		{
			Action<AIPlaceInfo> action = this.action_5;
			Action<AIPlaceInfo> action2;
			do
			{
				action2 = action;
				Action<AIPlaceInfo> value2 = (Action<AIPlaceInfo>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<AIPlaceInfo>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<AIPlaceInfo> action = this.action_5;
			Action<AIPlaceInfo> action2;
			do
			{
				action2 = action;
				Action<AIPlaceInfo> value2 = (Action<AIPlaceInfo>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<AIPlaceInfo>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000618 RID: 1560
	// (get) Token: 0x06002562 RID: 9570 RVA: 0x0018FC31 File Offset: 0x0018DE31
	public bool ShallPursuit
	{
		get
		{
			return (this.IsAxe && !this.method_7()) || this.IsScavAttacker;
		}
	}

	// Token: 0x17000619 RID: 1561
	// (get) Token: 0x06002563 RID: 9571 RVA: 0x0018FC4B File Offset: 0x0018DE4B
	// (set) Token: 0x06002564 RID: 9572 RVA: 0x0018FC53 File Offset: 0x0018DE53
	public bool IsAxe { get; set; }

	// Token: 0x1700061A RID: 1562
	// (get) Token: 0x06002565 RID: 9573 RVA: 0x0018FC5C File Offset: 0x0018DE5C
	public bool IsInside
	{
		get
		{
			return this.EnvironmentId > 0;
		}
	}

	// Token: 0x1700061B RID: 1563
	// (get) Token: 0x06002566 RID: 9574 RVA: 0x0018FC67 File Offset: 0x0018DE67
	public bool IsScavAttacker
	{
		get
		{
			return this.Float_8 > Time.time;
		}
	}

	// Token: 0x1700061C RID: 1564
	// (get) Token: 0x06002567 RID: 9575 RVA: 0x0018FC76 File Offset: 0x0018DE76
	// (set) Token: 0x06002568 RID: 9576 RVA: 0x0018FC7E File Offset: 0x0018DE7E
	public int EnvironmentId { get; set; }

	// Token: 0x1700061D RID: 1565
	// (get) Token: 0x06002569 RID: 9577 RVA: 0x0018FC87 File Offset: 0x0018DE87
	// (set) Token: 0x0600256A RID: 9578 RVA: 0x0018FC8F File Offset: 0x0018DE8F
	public float LastShotTime { get; set; }

	// Token: 0x1700061E RID: 1566
	// (get) Token: 0x0600256B RID: 9579 RVA: 0x0018FC98 File Offset: 0x0018DE98
	// (set) Token: 0x0600256C RID: 9580 RVA: 0x0018FCA0 File Offset: 0x0018DEA0
	public DateTime DrinkTimestamp { get; set; }

	// Token: 0x1700061F RID: 1567
	// (get) Token: 0x0600256D RID: 9581 RVA: 0x0018FCA9 File Offset: 0x0018DEA9
	public bool IsMute
	{
		get
		{
			return this.PlaceInfo != null && this.PlaceInfo.IsMute;
		}
	}

	// Token: 0x17000620 RID: 1568
	// (get) Token: 0x0600256E RID: 9582 RVA: 0x0018FCC6 File Offset: 0x0018DEC6
	// (set) Token: 0x0600256F RID: 9583 RVA: 0x0018FCCE File Offset: 0x0018DECE
	public AIPlaceInfo PlaceInfo { get; set; }

	// Token: 0x17000621 RID: 1569
	// (get) Token: 0x06002570 RID: 9584 RVA: 0x0018FCD7 File Offset: 0x0018DED7
	public AIDataRequestController AskRequests { get; }

	// Token: 0x17000622 RID: 1570
	// (get) Token: 0x06002571 RID: 9585 RVA: 0x0018FCDF File Offset: 0x0018DEDF
	public AIBossPlayer AIBossPlayer { get; }

	// Token: 0x17000623 RID: 1571
	// (get) Token: 0x06002572 RID: 9586 RVA: 0x0018FCE7 File Offset: 0x0018DEE7
	// (set) Token: 0x06002573 RID: 9587 RVA: 0x0018FCEF File Offset: 0x0018DEEF
	public bool GetFlare { get; set; }

	// Token: 0x17000624 RID: 1572
	// (get) Token: 0x06002574 RID: 9588 RVA: 0x0018FCF8 File Offset: 0x0018DEF8
	public bool IAmBoss
	{
		get
		{
			return this.AIBossPlayer.IAmBoos;
		}
	}

	// Token: 0x17000625 RID: 1573
	// (get) Token: 0x06002575 RID: 9589 RVA: 0x0018FD05 File Offset: 0x0018DF05
	// (set) Token: 0x06002576 RID: 9590 RVA: 0x0018FD0D File Offset: 0x0018DF0D
	public bool UsingLight { get; set; }

	// Token: 0x17000626 RID: 1574
	// (get) Token: 0x06002577 RID: 9591 RVA: 0x0018FD16 File Offset: 0x0018DF16
	public Player Player { get; }

	// Token: 0x17000627 RID: 1575
	// (get) Token: 0x06002578 RID: 9592 RVA: 0x0018FD1E File Offset: 0x0018DF1E
	// (set) Token: 0x06002579 RID: 9593 RVA: 0x0018FD26 File Offset: 0x0018DF26
	public float PowerOfEquipment { get; set; }

	// Token: 0x17000628 RID: 1576
	// (get) Token: 0x0600257A RID: 9594 RVA: 0x0018FD2F File Offset: 0x0018DF2F
	// (set) Token: 0x0600257B RID: 9595 RVA: 0x0018FD37 File Offset: 0x0018DF37
	public float LastResetPlaceInfo { get; set; }

	// Token: 0x17000629 RID: 1577
	// (get) Token: 0x0600257C RID: 9596 RVA: 0x0018FD40 File Offset: 0x0018DF40
	public bool IsDrunk
	{
		get
		{
			return this.Bool_2;
		}
	}

	// Token: 0x1700062A RID: 1578
	// (get) Token: 0x0600257D RID: 9597 RVA: 0x0030C338 File Offset: 0x0030A538
	public float FlarePower
	{
		get
		{
			if (this.GetFlare)
			{
				if (this.Float_1 < Time.time)
				{
					this.GetFlare = false;
				}
				return LocalBotSettingsProviderClass.Core.FLARE_POWER;
			}
			if (this.Bool_0)
			{
				if (this.Float_2 < Time.time)
				{
					this.Bool_0 = false;
				}
				return LocalBotSettingsProviderClass.Core.MOVE_COEF;
			}
			return 1f;
		}
	}

	// Token: 0x1700062B RID: 1579
	// (get) Token: 0x0600257E RID: 9598 RVA: 0x0018FD48 File Offset: 0x0018DF48
	// (set) Token: 0x0600257F RID: 9599 RVA: 0x0018FD50 File Offset: 0x0018DF50
	public bool IsAI { get; set; }

	// Token: 0x1700062C RID: 1580
	// (get) Token: 0x06002580 RID: 9600 RVA: 0x0018FD59 File Offset: 0x0018DF59
	public bool UseZombieSimpleAnimator
	{
		get
		{
			return this.BotOwner_0.Profile.Info.Settings.UseSimpleAnimator;
		}
	}

	// Token: 0x1700062D RID: 1581
	// (get) Token: 0x06002581 RID: 9601 RVA: 0x0018FD75 File Offset: 0x0018DF75
	// (set) Token: 0x06002582 RID: 9602 RVA: 0x0030C398 File Offset: 0x0030A598
	public BotOwner BotOwner
	{
		get
		{
			return this.BotOwner_0;
		}
		set
		{
			this.BotOwner_0 = value;
			this.IsAI = (this.BotOwner_0 != null);
			if (this.IsAI)
			{
				this.Ginterface12_0.Dispose();
				this.Ginterface12_0 = new GClass588(this.BotOwner_0);
				this.IsNoOffsetShooting = this.BotOwner_0.Settings.FileSettings.Shoot.NO_OFFSET_SHOOTING_FROM_PLAYER;
			}
			this.Player.MovementContext.OnPoseChanged += this.method_0;
			CapsuleCollider capsuleCollider = this.Player.CharacterController.GetCollider() as CapsuleCollider;
			if (capsuleCollider != null)
			{
				this.Gclass1679_0.SetOwnerCollider(capsuleCollider);
				this.Gclass1679_0.RecalculateLocalPoints();
			}
			this.IsNoOffsetShooting = true;
		}
	}

	// Token: 0x1700062E RID: 1582
	// (get) Token: 0x06002583 RID: 9603 RVA: 0x0018FD7D File Offset: 0x0018DF7D
	public float PoseVisibilityCoef
	{
		get
		{
			if (!this.MovementContext_0.IsInPronePose)
			{
				return Mathf.Lerp(LocalBotSettingsProviderClass.Core.LOWER_POSE, LocalBotSettingsProviderClass.Core.MAX_POSE, this.MovementContext_0.PoseLevel);
			}
			return LocalBotSettingsProviderClass.Core.PRONE_POSE;
		}
	}

	// Token: 0x1700062F RID: 1583
	// (set) Token: 0x06002584 RID: 9604 RVA: 0x0018FDBB File Offset: 0x0018DFBB
	public bool Boolean_0
	{
		set
		{
			this.Float_1 = Time.time + LocalBotSettingsProviderClass.Core.FLARE_TIME;
			this.GetFlare = value;
		}
	}

	// Token: 0x17000630 RID: 1584
	// (get) Token: 0x06002585 RID: 9605 RVA: 0x0018FDDA File Offset: 0x0018DFDA
	public bool HaveHelmet
	{
		get
		{
			return this.Bool_7;
		}
	}

	// Token: 0x17000631 RID: 1585
	// (get) Token: 0x06002586 RID: 9606 RVA: 0x0018FDE2 File Offset: 0x0018DFE2
	public bool IsInTree
	{
		get
		{
			return this.TreeInteractive_0 != null;
		}
	}

	// Token: 0x17000632 RID: 1586
	// (get) Token: 0x06002587 RID: 9607 RVA: 0x0018FDF0 File Offset: 0x0018DFF0
	public float FoliageIntersectionPercent
	{
		get
		{
			return this.Gclass1679_0.FoliageIntersectionPercent;
		}
	}

	// Token: 0x17000633 RID: 1587
	// (get) Token: 0x06002588 RID: 9608 RVA: 0x0018FDFD File Offset: 0x0018DFFD
	public Transform CurrentFoliageRoot
	{
		get
		{
			return this.Gclass1679_0.CurrentFoliageRoot;
		}
	}

	// Token: 0x17000634 RID: 1588
	// (get) Token: 0x06002589 RID: 9609 RVA: 0x0018FE0A File Offset: 0x0018E00A
	// (set) Token: 0x0600258A RID: 9610 RVA: 0x0018FE12 File Offset: 0x0018E012
	public bool IsNoOffsetShooting { get; set; }

	// Token: 0x17000635 RID: 1589
	// (get) Token: 0x0600258B RID: 9611 RVA: 0x0018FE1B File Offset: 0x0018E01B
	public bool PlayerLoyaltyIsAggressor
	{
		get
		{
			return this.Player.Loyalty.IsAggressor;
		}
	}

	// Token: 0x17000636 RID: 1590
	// (get) Token: 0x0600258C RID: 9612 RVA: 0x0018FE2D File Offset: 0x0018E02D
	public bool PlayerLoyaltyBossNoAttack
	{
		get
		{
			return this.Player.Loyalty.BossNoAttack;
		}
	}

	// Token: 0x17000637 RID: 1591
	// (get) Token: 0x0600258D RID: 9613 RVA: 0x0018FE3F File Offset: 0x0018E03F
	public bool PlayerLoyaltyCanBeFreeKilled
	{
		get
		{
			return this.Player.Loyalty.CanBeFreeKilled;
		}
	}

	// Token: 0x17000638 RID: 1592
	// (get) Token: 0x0600258E RID: 9614 RVA: 0x0018FE51 File Offset: 0x0018E051
	public string PlayerProfileNickname
	{
		get
		{
			return this.Player.Profile.Nickname;
		}
	}

	// Token: 0x0600258F RID: 9615 RVA: 0x0030C458 File Offset: 0x0030A658
	public PlayerAIDataClass(BotOwner owner, Player player)
	{
		this.Gclass1679_0 = new GClass1679();
		this.AskRequests = new AIDataRequestController(this);
		this.MovementContext_0 = player.MovementContext;
		this.Player = player;
		this.BotOwner = owner;
		this.AIBossPlayer = new AIBossPlayer(player);
		this.IsAxe = this.method_8(this.Player);
		this.MovementContext_0.OnTiltChanged += this.method_4;
		this.MovementContext_0.OnMotionApplied += this.method_2;
		player.HealthController.EffectStartedEvent += this.method_1;
		GInterface12 ginterface12_;
		if (!this.IsAI)
		{
			GInterface12 ginterface = new GClass589();
			ginterface12_ = ginterface;
		}
		else
		{
			GInterface12 ginterface = new GClass588(this.BotOwner);
			ginterface12_ = ginterface;
		}
		this.Ginterface12_0 = ginterface12_;
		LocationScene.GetAllObjects<BotZone>(false).ToList<BotZone>();
		player.MovementContext.OnTiltChanged += this.method_4;
		if (player.Profile.FenceInfo == null)
		{
			player.Profile.SetDefaultFenceInfo();
		}
		this.CalcPower();
	}

	// Token: 0x06002590 RID: 9616 RVA: 0x0018FE63 File Offset: 0x0018E063
	public void method_0(int poseToInt)
	{
		this.Gclass1679_0.RecalculateLocalPoints();
	}

	// Token: 0x06002591 RID: 9617 RVA: 0x0030C588 File Offset: 0x0030A788
	public void method_1(IEffect obj)
	{
		GInterface376 ginterface = obj as GInterface376;
		if (ginterface != null && (ginterface.MedItem.TemplateId.Equals("5d40407c86f774318526545a") || ginterface.MedItem.TemplateId.Equals("5d403f9186f7743cac3f229b") || ginterface.MedItem.TemplateId.Equals("5d1b376e86f774252519444e")))
		{
			this.Int_2++;
			this.DrinkTimestamp = EFTDateTimeClass.UtcNow;
			int num = (this.Player.Profile.Side == EPlayerSide.Savage) ? 2 : 8;
			if (this.Int_2 == num)
			{
				this.BecomeDrunk();
			}
		}
	}

	// Token: 0x06002592 RID: 9618 RVA: 0x0030C640 File Offset: 0x0030A840
	public bool IsBossOrFollowerRequireRevenge()
	{
		return this.IsAI && ((this.BotOwner_0.SpawnProfileData.IsBossOrFollower() && this.BotOwner_0.Profile.Info.Settings.Role != WildSpawnType.pmcBot && this.BotOwner_0.Profile.Info.Settings.Role != WildSpawnType.exUsec) || this.BotOwner_0.Profile.Info.Settings.Role == WildSpawnType.assault || this.BotOwner_0.Profile.Info.Settings.Role == WildSpawnType.marksman);
	}

	// Token: 0x06002593 RID: 9619 RVA: 0x0030C6E4 File Offset: 0x0030A8E4
	public void KillEnemy(Player victim)
	{
		this.Int_0++;
		if (this.IsAxe && this.Int_0 > LocalBotSettingsProviderClass.Core.AXE_MAN_KILLS_END)
		{
			this.IsAxe = false;
		}
		this.Player.Loyalty.KillEnemy(victim);
	}

	// Token: 0x06002594 RID: 9620 RVA: 0x0018FE70 File Offset: 0x0018E070
	public void DoMove()
	{
		this.Float_2 = Time.time + 0.5f;
		this.Bool_0 = true;
	}

	// Token: 0x06002595 RID: 9621 RVA: 0x0018FE8A File Offset: 0x0018E08A
	public void BecomeDrunk()
	{
		if (this.Bool_2)
		{
			return;
		}
		this.Bool_2 = true;
		Action<PlayerAIDataClass> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x06002596 RID: 9622 RVA: 0x0018FEAD File Offset: 0x0018E0AD
	public void SetAttackByLoyalityScav()
	{
		this.Float_8 = Time.time + LocalBotSettingsProviderClass.Core.SCAV_ATTACK_PERIOD;
		Action<PlayerAIDataClass> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x06002597 RID: 9623 RVA: 0x0018FED6 File Offset: 0x0018E0D6
	public void LeavePlace([NotNull] AIPlaceInfo place)
	{
		this.HashSet_0.Remove(place);
		this.method_6();
		Action<AIPlaceInfo> action = this.action_5;
		if (action == null)
		{
			return;
		}
		action(place);
	}

	// Token: 0x06002598 RID: 9624 RVA: 0x0018FEFC File Offset: 0x0018E0FC
	public void Activate()
	{
		this.method_3();
	}

	// Token: 0x06002599 RID: 9625 RVA: 0x0018FF04 File Offset: 0x0018E104
	public void AddPlaceInfo([NotNull] AIPlaceInfo place)
	{
		this.HashSet_0.Add(place);
		this.method_6();
		Action<AIPlaceInfo> action = this.action_4;
		if (action == null)
		{
			return;
		}
		action(place);
	}

	// Token: 0x0600259A RID: 9626 RVA: 0x0030C734 File Offset: 0x0030A934
	public void CalcPower()
	{
		if (this.Player.HandsController == null)
		{
			return;
		}
		Weapon weapon = this.Player.HandsController.Item as Weapon;
		float num = 0f;
		if (weapon != null)
		{
			if (!(weapon is ShotgunItemClass) && !(weapon is RevolverItemClass))
			{
				if (!(weapon is AssaultRifleItemClass) && !(weapon is AssaultCarbineItemClass))
				{
					if (weapon is PistolItemClass)
					{
						num = LocalBotSettingsProviderClass.Core.PISTOL_POWER;
					}
					else if (weapon is SmgItemClass)
					{
						num = LocalBotSettingsProviderClass.Core.SMG_POWER;
					}
					else if (weapon is MarksmanRifleItemClass)
					{
						num = LocalBotSettingsProviderClass.Core.SNIPE_POWER;
					}
				}
				else
				{
					num = LocalBotSettingsProviderClass.Core.RIFLE_POWER;
				}
			}
			else
			{
				num = LocalBotSettingsProviderClass.Core.SHOTGUN_POWER;
			}
		}
		Slot slot = this.Player.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Headwear);
		if (slot.ContainedItem != null)
		{
			this.Bool_7 = slot.ContainedItem.GetItemComponentsInChildren(true).Any<ArmorComponent>();
		}
		float num2 = this.method_9();
		num2 *= LocalBotSettingsProviderClass.Core.ARMOR_CLASS_COEF;
		if (DebugBotData.UseDebugData && DebugBotData.Instance.NoArmorToPower)
		{
			num2 = 0f;
		}
		this.PowerOfEquipment = num2 + num;
	}

	// Token: 0x0600259B RID: 9627 RVA: 0x0030C860 File Offset: 0x0030AA60
	public void TryPlayShootSound(Player getPlayer, Vector3 position, AISoundType soundType)
	{
		this.LastShotTime = Time.time;
		float power = (float)LocalBotSettingsProviderClass.Core.GUNSHOT_SPREAD;
		if (soundType == AISoundType.silencedGun)
		{
			power = (float)LocalBotSettingsProviderClass.Core.GUNSHOT_SPREAD_SILENCE;
		}
		bool flag = this.Float_0 < Time.time;
		this.Boolean_0 = true;
		if (flag)
		{
			this.Float_0 = Time.time + 1f;
			if (Singleton<BotEventHandler>.Instantiated)
			{
				Singleton<BotEventHandler>.Instance.PlaySound(getPlayer, position, power, soundType);
			}
		}
	}

	// Token: 0x0600259C RID: 9628 RVA: 0x0018FF2A File Offset: 0x0018E12A
	public void TacticalModeChange(bool siActive)
	{
		this.UsingLight = siActive;
	}

	// Token: 0x0600259D RID: 9629 RVA: 0x0018FF33 File Offset: 0x0018E133
	public void SetStationaryWeapon(Weapon stationaryWeaponItem)
	{
		if (this.action_0 != null)
		{
			this.action_0(stationaryWeaponItem);
		}
	}

	// Token: 0x0600259E RID: 9630 RVA: 0x0018FF49 File Offset: 0x0018E149
	public void EnterTree(TreeInteractive treeInteractive)
	{
		this.TreeInteractive_0 = treeInteractive;
	}

	// Token: 0x0600259F RID: 9631 RVA: 0x0018FF52 File Offset: 0x0018E152
	public void StayInTree(TreeInteractive treeInteractive, Collider enteredCollider, Collider triggerCollider)
	{
		this.TreeInteractive_0 = treeInteractive;
		this.Gclass1679_0.StayInTreeUpdate(enteredCollider, triggerCollider, this.IsAI);
	}

	// Token: 0x060025A0 RID: 9632 RVA: 0x0018FF6E File Offset: 0x0018E16E
	public void LateUpdate()
	{
		this.Gclass1679_0.LateUpdate();
	}

	// Token: 0x060025A1 RID: 9633 RVA: 0x0018FF7B File Offset: 0x0018E17B
	public void DrawGizmosFoliageIntersection()
	{
		this.Gclass1679_0.DrawGizmosFoliageIntersection(this.IsAI, this.Player);
	}

	// Token: 0x060025A2 RID: 9634 RVA: 0x0018FF94 File Offset: 0x0018E194
	public void ExitTree(TreeInteractive treeInteractive)
	{
		if (this.TreeInteractive_0 == treeInteractive)
		{
			this.TreeInteractive_0 = null;
		}
	}

	// Token: 0x060025A3 RID: 9635 RVA: 0x0018FFAB File Offset: 0x0018E1AB
	public void SetAim(bool value)
	{
		if (Singleton<BotEventHandler>.Instantiated)
		{
			Singleton<BotEventHandler>.Instance.HardAim(this.Player, value);
		}
	}

	// Token: 0x060025A4 RID: 9636 RVA: 0x0018FFC5 File Offset: 0x0018E1C5
	public void SetPosToVoxel(Vector3 pos)
	{
		this.Ginterface12_0.SetPos(pos, false);
	}

	// Token: 0x060025A5 RID: 9637 RVA: 0x0030C8D0 File Offset: 0x0030AAD0
	public void DrawGizmosSelectedVoxel()
	{
		try
		{
			this.Ginterface12_0.TryDrawAffectionGizmos();
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x060025A6 RID: 9638 RVA: 0x0030C900 File Offset: 0x0030AB00
	public void method_2(CollisionFlags obj, Vector3 motion)
	{
		if (this.IsAI)
		{
			return;
		}
		if (this.Float_5 < Time.time)
		{
			this.Float_5 = Time.time + 0.5f;
			Vector3 position = this.Player.Position;
			if ((this.Vector3_0 - position).sqrMagnitude > 0.7f)
			{
				this.Vector3_0 = position;
				this.method_3();
			}
		}
	}

	// Token: 0x060025A7 RID: 9639 RVA: 0x0030C968 File Offset: 0x0030AB68
	public void method_3()
	{
		Vector3 position = this.Player.Position;
		this.SetPosToVoxel(position);
	}

	// Token: 0x060025A8 RID: 9640 RVA: 0x0030C988 File Offset: 0x0030AB88
	public void method_4(float tiltSide)
	{
		float time = Time.time;
		if (Time.time - this.Float_3 < 1f)
		{
			if (Math.Abs(Mathf.Abs(tiltSide) - 5f) < 0.01f)
			{
				if (this.Float_4 != tiltSide)
				{
					this.method_5();
				}
				this.Float_4 = tiltSide;
				this.Float_3 = time;
				return;
			}
		}
		else if (Math.Abs(Mathf.Abs(tiltSide) - 5f) < 0.01f)
		{
			this.Float_4 = tiltSide;
			this.Float_3 = time;
		}
	}

	// Token: 0x060025A9 RID: 9641 RVA: 0x0018FFD4 File Offset: 0x0018E1D4
	public void method_5()
	{
		if (Singleton<BotEventHandler>.Instantiated)
		{
			Singleton<BotEventHandler>.Instance.QETilt(this.Player);
		}
	}

	// Token: 0x060025AA RID: 9642 RVA: 0x0030CA0C File Offset: 0x0030AC0C
	public void method_6()
	{
		AIPlaceInfo aiplaceInfo;
		if (this.HashSet_0.Count == 0)
		{
			aiplaceInfo = null;
		}
		else
		{
			aiplaceInfo = this.HashSet_0.FirstOrDefault<AIPlaceInfo>();
		}
		if (aiplaceInfo == null)
		{
			if (this.IsAI)
			{
				this.BotOwner.BotLight.IsInDarkPlace = false;
			}
			this.PlaceInfo = null;
		}
		else
		{
			this.PlaceInfo = aiplaceInfo;
			if (this.IsAI && this.PlaceInfo.IsDark)
			{
				this.BotOwner.BotLight.IsInDarkPlace = true;
			}
			BotEventHandler instance = Singleton<BotEventHandler>.Instance;
			AIPlaceInfo placeInfo = this.PlaceInfo;
			instance.PlayerComeToPlace((placeInfo != null) ? placeInfo.Id : null);
		}
		this.LastResetPlaceInfo = Time.time;
	}

	// Token: 0x060025AB RID: 9643 RVA: 0x0030CAB8 File Offset: 0x0030ACB8
	public bool method_7()
	{
		if (this.Float_6 + 25f > Time.time)
		{
			return this.Bool_1;
		}
		string groupId = this.Player.GroupId;
		foreach (Player player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
		{
			if (!string.IsNullOrEmpty(groupId) && player.GroupId == groupId && player != this.Player && !this.method_8(player))
			{
				this.Float_6 = Time.time;
				this.Bool_1 = true;
				return true;
			}
		}
		this.Float_6 = Time.time;
		this.Bool_1 = false;
		return false;
	}

	// Token: 0x060025AC RID: 9644 RVA: 0x0030CB88 File Offset: 0x0030AD88
	public bool method_8(Player player)
	{
		if (player.IsAI)
		{
			return false;
		}
		Inventory inventory = player.InventoryController.Inventory;
		IEnumerable<Item> itemsInSlots = inventory.GetItemsInSlots(new EquipmentSlot[]
		{
			EquipmentSlot.FirstPrimaryWeapon,
			EquipmentSlot.SecondPrimaryWeapon
		});
		bool flag = false;
		using (IEnumerator<Item> enumerator = itemsInSlots.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current != null)
				{
					flag = true;
					break;
				}
			}
		}
		float num = this.method_9();
		IEnumerable<Item> itemsInSlots2 = inventory.GetItemsInSlots(new EquipmentSlot[]
		{
			EquipmentSlot.Backpack,
			EquipmentSlot.TacticalVest
		});
		bool flag2 = false;
		using (IEnumerator<Item> enumerator = itemsInSlots2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current != null)
				{
					flag2 = true;
					break;
				}
			}
		}
		return !flag && num <= 0.1f && !flag2;
	}

	// Token: 0x060025AD RID: 9645 RVA: 0x0030CC64 File Offset: 0x0030AE64
	public float method_9()
	{
		IEnumerable<ArmorComponent> putOnArmors = this.Player.InventoryController.Inventory.GetPutOnArmors();
		float num = 0f;
		foreach (ArmorComponent armorComponent in putOnArmors)
		{
			num += (float)armorComponent.ArmorClass;
		}
		return num;
	}

	// Token: 0x060025AE RID: 9646 RVA: 0x0030CCCC File Offset: 0x0030AECC
	public void Dispose()
	{
		this.MovementContext_0.OnTiltChanged -= this.method_4;
		this.MovementContext_0.OnMotionApplied -= this.method_2;
		this.Player.HealthController.EffectStartedEvent -= this.method_1;
		this.Player.MovementContext.OnPoseChanged -= this.method_0;
		this.AskRequests.Dispose();
		this.AIBossPlayer.Dispose();
	}

	// Token: 0x060025AF RID: 9647 RVA: 0x0018FFED File Offset: 0x0018E1ED
	public void SetEnvironment(IndoorTrigger trigger)
	{
		if (trigger == null)
		{
			this.EnvironmentId = 0;
			return;
		}
		this.EnvironmentId = trigger.AreaAutoId;
	}

	// Token: 0x04001A6A RID: 6762
	public const float TILT_VALUE = 5f;

	// Token: 0x04001A6B RID: 6763
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001A6C RID: 6764
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001A6D RID: 6765
	[NonSerialized]
	public float Float_2;

	// Token: 0x04001A6E RID: 6766
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001A6F RID: 6767
	[NonSerialized]
	public MovementContext MovementContext_0;

	// Token: 0x04001A70 RID: 6768
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x04001A71 RID: 6769
	[NonSerialized]
	public TreeInteractive TreeInteractive_0;

	// Token: 0x04001A72 RID: 6770
	[NonSerialized]
	public int Int_0;

	// Token: 0x04001A73 RID: 6771
	[NonSerialized]
	public GClass586 Gclass586_0 = new GClass586();

	// Token: 0x04001A74 RID: 6772
	[NonSerialized]
	public float Float_3;

	// Token: 0x04001A75 RID: 6773
	[NonSerialized]
	public float Float_4;

	// Token: 0x04001A76 RID: 6774
	[NonSerialized]
	public HashSet<AIPlaceInfo> HashSet_0 = new HashSet<AIPlaceInfo>();

	// Token: 0x04001A77 RID: 6775
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001A78 RID: 6776
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001A79 RID: 6777
	[NonSerialized]
	public GInterface12 Ginterface12_0;

	// Token: 0x04001A7A RID: 6778
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001A7B RID: 6779
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04001A7C RID: 6780
	[NonSerialized]
	public float Float_6 = -9999f;

	// Token: 0x04001A7D RID: 6781
	[NonSerialized]
	public const float Float_7 = 25f;

	// Token: 0x04001A7E RID: 6782
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001A7F RID: 6783
	[CompilerGenerated]
	private Action<Weapon> action_0;

	// Token: 0x04001A80 RID: 6784
	[CompilerGenerated]
	private Action<PlayerAIDataClass> action_1;

	// Token: 0x04001A81 RID: 6785
	[CompilerGenerated]
	private Action<PlayerAIDataClass> action_2;

	// Token: 0x04001A82 RID: 6786
	[CompilerGenerated]
	private Action<PlayerAIDataClass> action_3;

	// Token: 0x04001A83 RID: 6787
	[CompilerGenerated]
	private Action<AIPlaceInfo> action_4;

	// Token: 0x04001A84 RID: 6788
	[CompilerGenerated]
	private Action<AIPlaceInfo> action_5;

	// Token: 0x04001A85 RID: 6789
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04001A86 RID: 6790
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x04001A87 RID: 6791
	[CompilerGenerated]
	[NonSerialized]
	public float Float_9;

	// Token: 0x04001A88 RID: 6792
	[CompilerGenerated]
	[NonSerialized]
	public DateTime DateTime_0;

	// Token: 0x04001A89 RID: 6793
	[NonSerialized]
	public int Int_2;

	// Token: 0x04001A8A RID: 6794
	[NonSerialized]
	public const int Int_3 = 8;

	// Token: 0x04001A8B RID: 6795
	[NonSerialized]
	public const int Int_4 = 2;

	// Token: 0x04001A8C RID: 6796
	[NonSerialized]
	public const string String_0 = "5d40407c86f774318526545a";

	// Token: 0x04001A8D RID: 6797
	[NonSerialized]
	public const string String_1 = "5d403f9186f7743cac3f229b";

	// Token: 0x04001A8E RID: 6798
	[NonSerialized]
	public const string String_2 = "5d1b376e86f774252519444e";

	// Token: 0x04001A8F RID: 6799
	[CompilerGenerated]
	[NonSerialized]
	public AIPlaceInfo AiplaceInfo_0;

	// Token: 0x04001A90 RID: 6800
	[CompilerGenerated]
	[NonSerialized]
	public AIDataRequestController AidataRequestController_0;

	// Token: 0x04001A91 RID: 6801
	[CompilerGenerated]
	[NonSerialized]
	public AIBossPlayer AibossPlayer_0;

	// Token: 0x04001A92 RID: 6802
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001A93 RID: 6803
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04001A94 RID: 6804
	[CompilerGenerated]
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04001A95 RID: 6805
	[CompilerGenerated]
	[NonSerialized]
	public float Float_10;

	// Token: 0x04001A96 RID: 6806
	[CompilerGenerated]
	[NonSerialized]
	public float Float_11;

	// Token: 0x04001A97 RID: 6807
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x04001A98 RID: 6808
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x04001A99 RID: 6809
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_8;

	// Token: 0x04001A9A RID: 6810
	[NonSerialized]
	public GClass1679 Gclass1679_0;
}
