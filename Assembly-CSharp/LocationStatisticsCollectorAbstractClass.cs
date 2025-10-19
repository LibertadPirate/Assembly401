using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.Counters;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020011DF RID: 4575
public abstract class LocationStatisticsCollectorAbstractClass : GClass2266, IStatisticsManager
{
	// Token: 0x1400021F RID: 543
	// (add) Token: 0x06008F87 RID: 36743 RVA: 0x004AA628 File Offset: 0x004A8828
	// (remove) Token: 0x06008F88 RID: 36744 RVA: 0x004AA660 File Offset: 0x004A8860
	public event Action OnUniqueLoot
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170015DD RID: 5597
	// (get) Token: 0x06008F89 RID: 36745 RVA: 0x001D82AE File Offset: 0x001D64AE
	public TimeSpan CurrentSessionLength
	{
		get
		{
			return EFTDateTimeClass.UtcNow - this.DateTime_0;
		}
	}

	// Token: 0x06008F8A RID: 36746 RVA: 0x001D82C0 File Offset: 0x001D64C0
	public void Init(Player player)
	{
		this.Player_0 = player;
		base.Init(this.Player_0.Profile, this.Player_0.HealthController);
	}

	// Token: 0x06008F8B RID: 36747 RVA: 0x001D82E5 File Offset: 0x001D64E5
	public IEnumerator method_11()
	{
		LocationStatisticsCollectorAbstractClass.Class1443 @class = new LocationStatisticsCollectorAbstractClass.Class1443(0);
		@class.LocationStatisticsCollectorAbstractClass = this;
		return @class;
	}

	// Token: 0x06008F8C RID: 36748 RVA: 0x004AA698 File Offset: 0x004A8898
	public override void BeginStatisticsSession()
	{
		if (this.Coroutine_0 != null)
		{
			StaticManager.KillCoroutine(this.Coroutine_0);
		}
		this.Coroutine_0 = StaticManager.BeginCoroutine(this.method_11());
		ProfileStats eftStats = base.Profile_0.EftStats;
		eftStats.LastSessionDate = EFTDateTimeClass.UtcNowUnixInt;
		this.DateTime_0 = EFTDateTimeClass.UtcNow;
		int num;
		if (!TransitControllerAbstractClass.IsTransit(base.Profile_0.Id, out num))
		{
			eftStats.Victims.Clear();
		}
		eftStats.Aggressor = null;
		eftStats.SessionExperienceMult = 0f;
		eftStats.ExperienceBonusMult = 0f;
		eftStats.TotalSessionExperience = 0;
		this.HashSet_0.Clear();
		this.HashSet_1.Clear();
		this.method_19(this.Player_0.Profile.Inventory);
		base.BeginStatisticsSession();
		this.Dictionary_0 = this.method_18();
		this.Player_0.OnPlayerDead += this.OnDeath;
		this.Player_0.OnSpecialPlaceVisited += this.method_16;
		this.Player_0.SearchController.OnItemFound += this.method_14;
	}

	// Token: 0x06008F8D RID: 36749 RVA: 0x004AA7B8 File Offset: 0x004A89B8
	public virtual void EndStatisticsSession(ExitStatus exitStatus, float pastTime)
	{
		if (this.Coroutine_0 != null)
		{
			StaticManager.KillCoroutine(this.Coroutine_0);
		}
		base.method_0();
		ProfileStats eftStats = base.Profile_0.EftStats;
		CounterTag counterTag = (base.Profile_0.Info.Side == EPlayerSide.Savage) ? CounterTag.Scav : CounterTag.Pmc;
		if (exitStatus != ExitStatus.Survived)
		{
			if (exitStatus != ExitStatus.Transit)
			{
				int @int = eftStats.OverallCounters.GetInt(new object[]
				{
					CounterTag.CurrentWinStreak,
					counterTag
				});
				eftStats.OverallCounters.MaxInt(@int, new object[]
				{
					CounterTag.LongestWinStreak,
					counterTag
				});
				eftStats.OverallCounters.SetInt(0, new object[]
				{
					CounterTag.CurrentWinStreak,
					counterTag
				});
				goto IL_E0;
			}
		}
		eftStats.OverallCounters.AddInt(1, new object[]
		{
			CounterTag.CurrentWinStreak,
			counterTag
		});
		IL_E0:
		int num;
		eftStats.SessionExperienceMult = base.GClass1720_0.MatchEnd.GetMultiplier(exitStatus, TransitControllerAbstractClass.IsTransit(base.Profile_0.Id, out num) ? num : 0);
		eftStats.ExperienceBonusMult = (float)base.Profile_0.BonusController.Calculate(EBonusType.ExperienceRate, 1.0);
		eftStats.SessionCounters.AddInt(base.GClass1720_0.MatchEnd.GetReward(exitStatus), SessionCounterTypesAbstractClass.ExpExitStatus);
		int allInt = eftStats.SessionCounters.GetAllInt(new object[]
		{
			CounterTag.Exp
		});
		if (exitStatus != ExitStatus.Transit)
		{
			eftStats.TotalSessionExperience = (int)((float)allInt * eftStats.SessionExperienceMult * eftStats.ExperienceBonusMult);
			base.Profile_0.Info.Experience += eftStats.TotalSessionExperience;
		}
		long value = (long)this.Player_0.Pedometer.GetDistance();
		eftStats.SessionCounters.AddLong(value, SessionCounterTypesAbstractClass.Pedometer);
		int int2 = eftStats.SessionCounters.GetInt(SessionCounterTypesAbstractClass.Kills);
		eftStats.SessionCounters.MaxLong((long)int2, SessionCounterTypesAbstractClass.LongestKillStreak);
		int allInt2 = eftStats.SessionCounters.GetAllInt(new object[]
		{
			CounterTag.ExpKill
		});
		eftStats.SessionCounters.SetInt(allInt2, SessionCounterTypesAbstractClass.ExpKill);
		int allInt3 = eftStats.SessionCounters.GetAllInt(new object[]
		{
			CounterTag.ExpLooting
		});
		eftStats.SessionCounters.SetInt(allInt3, SessionCounterTypesAbstractClass.ExpLooting);
		eftStats.OverallCounters.AddInt(1, new object[]
		{
			CounterTag.Sessions,
			counterTag
		});
		eftStats.OverallCounters.AddInt(1, new object[]
		{
			CounterTag.ExitStatus,
			exitStatus,
			counterTag
		});
		eftStats.OverallCounters.AddLong((long)pastTime, new object[]
		{
			CounterTag.LifeTime,
			counterTag
		});
		Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> dictionary = this.method_18();
		foreach (SessionCountersClass.SessionCounterIdentifierValueClass key in dictionary.Keys)
		{
			long num2 = dictionary[key] - this.Dictionary_0[key];
			if (num2 > 0L)
			{
				eftStats.SessionCounters.SetLong(num2, key);
			}
		}
		MarkOfUnknownItemClass markOfUnknownItemClass;
		if (exitStatus != ExitStatus.Transit && this.Player_0.HasMarkOfUnknown(out markOfUnknownItemClass))
		{
			int num3 = eftStats.SessionCounters.GetInt(new object[]
			{
				CounterTag.KilledPmc
			});
			int int3 = eftStats.SessionCounters.GetInt(new object[]
			{
				CounterTag.KilledTeammate
			});
			int int4 = eftStats.SessionCounters.GetInt(new object[]
			{
				CounterTag.KilledCasualSavage
			});
			num3 -= int3;
			if (int4 > 0 && num3 == 0)
			{
				base.Profile_0.FenceInfo.AddStanding((double)markOfUnknownItemClass.ScavKillStandingPenalty, EFenceStandingSource.ScavKill, false);
			}
		}
		this.Player_0.OnPlayerDead -= this.OnDeath;
		this.Player_0.OnSpecialPlaceVisited -= this.method_16;
		this.Player_0.SearchController.OnItemFound -= this.method_14;
		Action action_ = this.Action_1;
		if (action_ != null)
		{
			action_();
		}
		this.Action_1 = null;
		if (exitStatus != ExitStatus.Transit)
		{
			this.method_12();
		}
	}

	// Token: 0x06008F8E RID: 36750 RVA: 0x004AAC0C File Offset: 0x004A8E0C
	public void method_12()
	{
		foreach (SessionCountersClass.SessionCounterIdentifierValueClass sessionCounterIdentifierValueClass in SessionCounterTypesAbstractClass.SessionToOverallCounters)
		{
			ProfileStats eftStats = base.Profile_0.EftStats;
			long @long = eftStats.SessionCounters.GetLong(sessionCounterIdentifierValueClass);
			if (SessionCounterTypesAbstractClass.SessionToOverallMinCounters.Contains(sessionCounterIdentifierValueClass))
			{
				eftStats.OverallCounters.MinLong(@long, sessionCounterIdentifierValueClass);
			}
			else if (SessionCounterTypesAbstractClass.SessionToOverallMaxCounters.Contains(sessionCounterIdentifierValueClass))
			{
				eftStats.OverallCounters.MaxLong(@long, sessionCounterIdentifierValueClass);
			}
			else
			{
				eftStats.OverallCounters.AddLong(@long, sessionCounterIdentifierValueClass);
			}
		}
	}

	// Token: 0x06008F8F RID: 36751 RVA: 0x004AACB8 File Offset: 0x004A8EB8
	public static void ForeachItems(Item item, Action<Item, bool> action, bool grab = false)
	{
		foreach (Item arg in item.GetAllItems())
		{
			action(arg, grab);
		}
	}

	// Token: 0x06008F90 RID: 36752 RVA: 0x001D82F4 File Offset: 0x001D64F4
	public void OnGrabLoot(Item item)
	{
		LocationStatisticsCollectorAbstractClass.ForeachItems(item, new Action<Item, bool>(this.method_13), true);
	}

	// Token: 0x06008F91 RID: 36753 RVA: 0x001D8309 File Offset: 0x001D6509
	public virtual bool IsNeedWriteLootExperience()
	{
		return true;
	}

	// Token: 0x06008F92 RID: 36754 RVA: 0x004AAD08 File Offset: 0x004A8F08
	public void method_13(Item item, bool grab)
	{
		if ((grab && this.HashSet_0.Contains(item.Id)) || (!grab && this.HashSet_1.Contains(item.Id)))
		{
			return;
		}
		if (grab && this.action_0 != null && !(item is AmmoItemClass) && !(item is MoneyItemClass))
		{
			this.action_0();
		}
		SessionCountersClass sessionCounters = base.Profile_0.EftStats.SessionCounters;
		sessionCounters.AddLong(1L, new object[]
		{
			CounterTag.LootItem,
			item.TemplateId
		});
		int @int = sessionCounters.GetInt(new object[]
		{
			CounterTag.LootItem,
			item.TemplateId
		});
		float multForLootingAttempts = base.GClass1720_0.GetMultForLootingAttempts(@int);
		int num = (int)Math.Ceiling((double)((float)item.Template.LootExperience * multForLootingAttempts));
		if (num > 0 && this.IsNeedWriteLootExperience())
		{
			if (base.Profile_0.Skills != null && base.Profile_0.Skills.AttentionEliteExtraLootExp)
			{
				num *= 2;
			}
			sessionCounters.AddInt(num, SessionCounterTypesAbstractClass.ExpItemLooting);
			this.method_17(num, grab);
		}
		if (grab)
		{
			if (!(item is Weapon))
			{
				if (!(item is Mod))
				{
					if (!(item is ThrowWeapItemClass))
					{
						if (!(item is SpecItemItemClass))
						{
							if (!(item is FoodDrinkItemClass))
							{
								if (item.GetItemComponent<KeyComponent>() != null)
								{
									sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.Keys);
								}
								else if (item is BarterItemItemClass)
								{
									sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.BartItems);
								}
							}
							else
							{
								sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.FoodDrinks);
							}
						}
						else
						{
							sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.SpecialItems);
						}
					}
					else
					{
						sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.ThrowWeapons);
					}
				}
				else
				{
					sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.Mods);
				}
			}
			else
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.Weapons);
			}
			this.HashSet_0.Add(item.Id);
			return;
		}
		if (!(item is LockableContainerItemClass))
		{
			if (!(item is MobContainerItemClass))
			{
				if (item is EquipmentItemClass)
				{
					sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.Equipments);
				}
			}
			else
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.MobContainers);
			}
		}
		else
		{
			sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.LockableContainers);
		}
		this.HashSet_1.Add(item.Id);
	}

	// Token: 0x06008F93 RID: 36755 RVA: 0x004AAF94 File Offset: 0x004A9194
	public void OnInteractWithLootContainer(Item item)
	{
		if (this.HashSet_1.Contains(item.Id))
		{
			return;
		}
		if (item.TemplateId == GClass3382.Safe)
		{
			base.Profile_0.EftStats.SessionCounters.AddInt(1, SessionCounterTypesAbstractClass.SafeLooted);
			return;
		}
		if (item is InventoryEquipment)
		{
			base.Profile_0.EftStats.SessionCounters.AddInt(1, SessionCounterTypesAbstractClass.BodiesLooted);
			LocationStatisticsCollectorAbstractClass.ForeachItems(item, new Action<Item, bool>(this.method_13), false);
			return;
		}
		if (item is StationaryContainerItemClass)
		{
			base.Profile_0.EftStats.SessionCounters.AddInt(item.Template.LootExperience, SessionCounterTypesAbstractClass.ExpStationaryContainer);
		}
	}

	// Token: 0x06008F94 RID: 36756 RVA: 0x001D830C File Offset: 0x001D650C
	public void method_14(Item item)
	{
		this.method_13(item, false);
	}

	// Token: 0x06008F95 RID: 36757 RVA: 0x004AB04C File Offset: 0x004A924C
	public void AddDoorExperience(bool breached)
	{
		int value;
		if (breached)
		{
			value = base.GClass1720_0.ExpForLockedDoorBreach;
			base.Profile_0.EftStats.SessionCounters.AddInt(value, SessionCounterTypesAbstractClass.ExpDoorBreached);
			this.ShowStatNotification(LocalizationKey.StatsLooting, LocalizationKey.StatsDoorsBreached, value);
			return;
		}
		value = base.GClass1720_0.ExpForLockedDoorOpen;
		base.Profile_0.EftStats.SessionCounters.AddInt(value, SessionCounterTypesAbstractClass.ExpDoorUnlocked);
		this.ShowStatNotification(LocalizationKey.StatsLooting, LocalizationKey.StatsDoorsUnlocked, value);
	}

	// Token: 0x06008F96 RID: 36758 RVA: 0x004AB0C0 File Offset: 0x004A92C0
	public virtual void OnEnemyKill(DamageInfoStruct damage, EDamageType lethalDamageType, EBodyPart bodyPart, EPlayerSide playerSide, WildSpawnType role, string playerAccountId, string playerProfileId, string playerName, string groupId, int level, int killExp, float distance, int hour, List<string> targetEquipment, HealthEffects enemyEffects, List<string> zoneIds, bool isFriendly, bool isAI)
	{
		if (role != WildSpawnType.pmcBEAR)
		{
			if (role == WildSpawnType.pmcUSEC)
			{
				playerSide = EPlayerSide.Usec;
			}
		}
		else
		{
			playerSide = EPlayerSide.Bear;
		}
		GClass1628<GClass2201> victims = base.Profile_0.EftStats.Victims;
		EPlayerSide side = playerSide;
		TimeSpan time = EFTDateTimeClass.UtcNow - this.DateTime_0;
		Item weapon = damage.Weapon;
		victims.Add(new GClass2201(playerAccountId, playerProfileId, playerName, side, time, level, bodyPart, (weapon != null) ? weapon.ShortName : null, lethalDamageType, distance, role));
		float num = 0f;
		SessionCountersClass sessionCounters = base.Profile_0.EftStats.SessionCounters;
		if (bodyPart == EBodyPart.Head)
		{
			if (playerSide - EPlayerSide.Usec > 1)
			{
				if (playerSide != EPlayerSide.Savage)
				{
					num = 0f;
				}
				else
				{
					num = base.GClass1720_0.Kill.BotHeadShotMult;
				}
			}
			else
			{
				num = base.GClass1720_0.Kill.PmcHeadShotMult;
			}
			if (distance >= base.GClass1720_0.Kill.LongShotDistance && !(damage.Weapon is ThrowWeapItemClass))
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.LongShots);
			}
			sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.HeadShots);
		}
		CounterTag counterTag = (base.Profile_0.Info.Side == EPlayerSide.Savage) ? CounterTag.Scav : CounterTag.Pmc;
		sessionCounters.AddLong(1L, new object[]
		{
			CounterTag.Kills,
			counterTag
		});
		sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.Kills);
		if (playerSide != EPlayerSide.Savage)
		{
			if (0 < level && level <= 10)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledLevel0010);
			}
			else if (10 < level && level <= 30)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledLevel1030);
			}
			else if (30 < level && level <= 50)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledLevel3050);
			}
			else if (50 < level && level <= 70)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledLevel5070);
			}
			else if (70 < level && level <= 99)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledLevel7099);
			}
			else if (100 <= level)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledLevel100);
			}
		}
		string location = this.Player_0.Location;
		bool flag = string.IsNullOrEmpty(groupId) || string.IsNullOrEmpty(base.Profile_0.Info.GroupId) || groupId != base.Profile_0.Info.GroupId;
		Item weapon2 = damage.Weapon;
		bool flag2 = weapon2 is ThrowWeapItemClass;
		List<string> list = new List<string>();
		this.AddSide(list, playerSide, playerProfileId);
		Profile.TraderInfo traderInfo;
		if (Singleton<AbstractGame>.Instance.GameType == EGameType.Offline && role == WildSpawnType.bossZryachiy && base.Profile_0.TradersInfo.TryGetValue("638f541a29ffd1183d187f57", out traderInfo))
		{
			traderInfo.SetStanding(0.0);
		}
		int num2;
		switch (playerSide)
		{
		case EPlayerSide.Usec:
			sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledUsec);
			sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledPmc);
			if (flag)
			{
				list.Add("Usec");
				list.Add("AnyPmc");
				list.Add("Enemy");
			}
			else
			{
				sessionCounters.AddLong(1L, new object[]
				{
					CounterTag.KilledTeammate
				});
			}
			num2 = base.GClass1720_0.Kill.VictimLevelExp;
			goto IL_508;
		case EPlayerSide.Bear:
			sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledBear);
			sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledPmc);
			if (flag)
			{
				list.Add("Bear");
				list.Add("AnyPmc");
				list.Add("Enemy");
			}
			else
			{
				sessionCounters.AddLong(1L, new object[]
				{
					CounterTag.KilledTeammate
				});
			}
			num2 = base.GClass1720_0.Kill.VictimLevelExp;
			goto IL_508;
		case EPlayerSide.Savage:
		{
			bool flag3 = role.CountAsBossForStatistics();
			bool flag4 = role == WildSpawnType.assault || role == WildSpawnType.marksman || !isAI;
			sessionCounters.AddLong(1L, (!flag3) ? SessionCounterTypesAbstractClass.KilledSavage : SessionCounterTypesAbstractClass.KilledBoss);
			if (flag3)
			{
				sessionCounters.AddLong(1L, new object[]
				{
					CounterTag.KilledBossName,
					role
				});
			}
			if (!flag3 && flag4)
			{
				sessionCounters.AddLong(1L, new object[]
				{
					CounterTag.KilledCasualSavage
				});
			}
			if (flag)
			{
				list.Add("Savage");
				list.Add("Bot");
			}
			num2 = killExp;
			if (num2 < 0)
			{
				num2 = base.GClass1720_0.Kill.VictimBotLevelExp;
			}
			MarkOfUnknownItemClass markOfUnknownItemClass;
			if (flag4 && this.Player_0.HasMarkOfUnknown(out markOfUnknownItemClass))
			{
				num2 = Mathf.CeilToInt((float)num2 * markOfUnknownItemClass.ScavKillExpPenalty);
				goto IL_508;
			}
			goto IL_508;
		}
		}
		throw new ArgumentOutOfRangeException("playerSide", playerSide, null);
		IL_508:
		if (flag && !isFriendly)
		{
			list.Add("Any");
			foreach (string target in list)
			{
				foreach (GInterface518 ginterface in this.Player_0.IEnumerable_0)
				{
					ginterface.CheckKillConditionCounter(target, playerProfileId, targetEquipment, weapon2, bodyPart, location, distance, role.ToStringNoBox<WildSpawnType>(), hour, enemyEffects, base.IHealthController_0.BodyPartEffects, zoneIds, base.IHealthController_0.ActiveBuffsNames());
				}
			}
		}
		if (!flag)
		{
			return;
		}
		int @int = sessionCounters.GetInt(SessionCounterTypesAbstractClass.Kills);
		float num3 = (float)base.GClass1720_0.Kill.GetKillingBonusPercent(@int) / 100f;
		int num4 = (int)((float)num2 * num);
		int num5 = (int)((float)num2 * num3);
		if (num2 > 0)
		{
			sessionCounters.AddInt(num2, SessionCounterTypesAbstractClass.ExpKillBase);
		}
		if (num4 > 0)
		{
			sessionCounters.AddInt(num4, SessionCounterTypesAbstractClass.ExpKillBodyPartBonus);
		}
		if (num5 > 0)
		{
			sessionCounters.AddInt(num5, SessionCounterTypesAbstractClass.ExpKillStreakBonus);
		}
		Item itemInHands = this.Player_0.InventoryController.ItemInHands;
		if (((itemInHands != null) ? itemInHands.GetItemComponent<KnifeComponent>() : null) != null && !flag2)
		{
			sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithKnife);
		}
		if (damage.Weapon != null)
		{
			if (damage.Weapon is PistolItemClass)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithPistol);
			}
			else if (damage.Weapon is SmgItemClass)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithSmg);
			}
			else if (damage.Weapon is ShotgunItemClass)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithShotgun);
			}
			else if (damage.Weapon is AssaultRifleItemClass)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithAssaultRifle);
			}
			else if (damage.Weapon is AssaultCarbineItemClass)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithAssaultCarbine);
			}
			else if (damage.Weapon is GrenadeLauncherItemClass)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithGrenadeLauncher);
			}
			else if (damage.Weapon is MachineGunItemClass)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithMachineGun);
			}
			else if (damage.Weapon is MarksmanRifleItemClass)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithMarksmanRifle);
			}
			else if (damage.Weapon is SniperRifleItemClass)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithSniperRifle);
			}
			else if (damage.Weapon is SpecialWeaponItemClass)
			{
				sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithSpecialWeapon);
			}
			else if (damage.Weapon is ThrowWeapItemClass)
			{
				if (damage.DelayedDamage)
				{
					sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithTripwires);
				}
				else
				{
					sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.KilledWithThrowWeapon);
				}
			}
			sessionCounters.AddLong(1L, new object[]
			{
				CounterTag.KilledWithTemplate,
				damage.Weapon.TemplateId
			});
		}
		if (!flag2)
		{
			sessionCounters.MaxFloat(distance, SessionCounterTypesAbstractClass.LongestKillShot);
		}
		Player everExistedPlayerByID = Singleton<GameWorld>.Instance.GetEverExistedPlayerByID(playerProfileId);
		if (everExistedPlayerByID != null && everExistedPlayerByID.IsAI && !flag2)
		{
			sessionCounters.MaxFloat(distance, SessionCounterTypesAbstractClass.LongestKillShotOnBot);
		}
	}

	// Token: 0x06008F97 RID: 36759 RVA: 0x004AB980 File Offset: 0x004A9B80
	public virtual void OnEnemyDamage(DamageInfoStruct damage, EBodyPart bodyPart, string playerProfileId, EPlayerSide playerSide, WildSpawnType role, string groupId, float fullHealth, bool isHeavyDamage, float distance, int hour, List<string> targetEquipment, HealthEffects enemyEffects, List<string> zoneIds)
	{
		if (role != WildSpawnType.pmcBEAR)
		{
			if (role == WildSpawnType.pmcUSEC)
			{
				playerSide = EPlayerSide.Usec;
			}
		}
		else
		{
			playerSide = EPlayerSide.Bear;
		}
		SessionCountersClass sessionCounters = base.Profile_0.EftStats.SessionCounters;
		if (isHeavyDamage)
		{
			int num = -1;
			if (playerSide - EPlayerSide.Usec > 1)
			{
				if (playerSide == EPlayerSide.Savage)
				{
					num = (int)(base.GClass1720_0.Kill.BotExpOnDamageAllHealth * damage.Damage / fullHealth);
				}
			}
			else
			{
				num = (int)(base.GClass1720_0.Kill.PmcExpOnDamageAllHealth * damage.Damage / fullHealth);
			}
			if (num != -1)
			{
				sessionCounters.AddInt(num, SessionCounterTypesAbstractClass.ExpDamage);
			}
		}
		sessionCounters.AddFloat(damage.DidBodyDamage, SessionCounterTypesAbstractClass.CauseBodyDamage);
		sessionCounters.AddFloat(damage.DidArmorDamage, SessionCounterTypesAbstractClass.CauseArmorDamage);
		sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.HitCount);
		if (distance >= base.GClass1720_0.Kill.LongShotDistance && !(damage.Weapon is ThrowWeapItemClass))
		{
			sessionCounters.MaxFloat(distance, SessionCounterTypesAbstractClass.LongestShot);
		}
		bool flag = string.IsNullOrEmpty(groupId) || string.IsNullOrEmpty(base.Profile_0.Info.GroupId) || groupId != base.Profile_0.Info.GroupId;
		List<string> list = new List<string>();
		this.AddSide(list, playerSide, playerProfileId);
		switch (playerSide)
		{
		case EPlayerSide.Usec:
			if (flag)
			{
				list.Add("Usec");
				list.Add("AnyPmc");
				list.Add("Enemy");
				goto IL_1CB;
			}
			goto IL_1CB;
		case EPlayerSide.Bear:
			if (flag)
			{
				list.Add("Bear");
				list.Add("AnyPmc");
				list.Add("Enemy");
				goto IL_1CB;
			}
			goto IL_1CB;
		case EPlayerSide.Savage:
			if (flag)
			{
				list.Add("Savage");
				list.Add("Bot");
				goto IL_1CB;
			}
			goto IL_1CB;
		}
		throw new ArgumentOutOfRangeException("playerSide", playerSide, null);
		IL_1CB:
		if (flag)
		{
			list.Add("Any");
			foreach (string target in list)
			{
				foreach (GInterface518 ginterface in this.Player_0.IEnumerable_0)
				{
					ginterface.CheckShotConditionCounter(target, playerProfileId, targetEquipment, damage.Weapon, bodyPart, this.Player_0.Location, distance, role.ToStringNoBox<WildSpawnType>(), hour, enemyEffects, base.IHealthController_0.BodyPartEffects, zoneIds, base.IHealthController_0.ActiveBuffsNames());
				}
			}
		}
		if (damage.Weapon is Weapon && damage.FireIndex >= 0 && damage.FireIndex > this.Int_1)
		{
			sessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.AmmoReached);
			this.Int_1 = damage.FireIndex;
			return;
		}
	}

	// Token: 0x06008F98 RID: 36760 RVA: 0x001D8316 File Offset: 0x001D6516
	public virtual void AddSide(List<string> side, EPlayerSide playerSide, string playerProfileId)
	{
	}

	// Token: 0x06008F99 RID: 36761 RVA: 0x001D8318 File Offset: 0x001D6518
	public void OnShot(Weapon weapon, AmmoItemClass ammo)
	{
		base.Profile_0.EftStats.SessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.AmmoUsed);
		this.method_15(weapon, ammo);
	}

	// Token: 0x06008F9A RID: 36762 RVA: 0x004ABC70 File Offset: 0x004A9E70
	public void method_15(Weapon weapon, AmmoItemClass ammo)
	{
		string text;
		if (weapon.IsFlareGun)
		{
			text = ammo.Template._name;
		}
		else
		{
			if (!weapon.Template._name.StartsWith("weapon_rsp30"))
			{
				return;
			}
			text = weapon.Template._name;
		}
		if (text.EndsWith("white"))
		{
			text = "white";
		}
		else if (text.EndsWith("yellow"))
		{
			text = "yellow";
		}
		else if (text.EndsWith("green"))
		{
			text = "green";
		}
		else if (text.EndsWith("red"))
		{
			text = "red";
		}
		if (!string.IsNullOrEmpty(text))
		{
			base.Profile_0.EftStats.SessionCounters.AddLong(1L, new object[]
			{
				CounterTag.RSPShoot,
				text
			});
		}
	}

	// Token: 0x06008F9B RID: 36763 RVA: 0x004ABD48 File Offset: 0x004A9F48
	public void method_16(string id, int experience)
	{
		SessionCountersClass overallCounters = base.Profile_0.EftStats.OverallCounters;
		bool flag = overallCounters.GetInt(new object[]
		{
			CounterTag.TriggerVisited,
			id
		}) > 0;
		overallCounters.AddInt(1, new object[]
		{
			CounterTag.TriggerVisited,
			id
		});
		if (!flag)
		{
			int num = (int)(base.GClass1720_0.TriggerMult * (float)experience);
			base.Profile_0.EftStats.SessionCounters.AddInt(num, SessionCounterTypesAbstractClass.ExpTrigger);
			overallCounters.AddInt(1, SessionCounterTypesAbstractClass.Triggers);
			if (experience > 0 && num > 0)
			{
				this.ShowStatNotification(LocalizationKey.StatsExploring, LocalizationKey.StatsExpTrigger, num);
			}
		}
		foreach (GInterface518 ginterface in this.Player_0.IEnumerable_0)
		{
			ginterface.CheckTriggerConditionCounter(id, base.IHealthController_0.BodyPartEffects, this.Player_0.Location);
		}
	}

	// Token: 0x06008F9C RID: 36764 RVA: 0x004ABE44 File Offset: 0x004AA044
	public virtual void OnDeath(Player player, IPlayer lastAggressor, DamageInfoStruct damage, EBodyPart part)
	{
		base.Profile_0.EftStats.SessionCounters.AddLong(1L, SessionCounterTypesAbstractClass.Deaths);
		base.Profile_0.EftStats.DeathCause = new GClass2199();
		base.Profile_0.EftStats.DeathCause.DamageType = damage.DamageType;
		if (lastAggressor != null)
		{
			base.Profile_0.EftStats.DeathCause.Side = lastAggressor.Side;
			IPlayerOwner everExistedBridgeByProfileID = Singleton<GameWorld>.Instance.GetEverExistedBridgeByProfileID(lastAggressor.ProfileId);
			try
			{
				base.Profile_0.EftStats.DeathCause.WeaponId = everExistedBridgeByProfileID.ItemInHandTemplateID;
				if (lastAggressor.IsAI)
				{
					base.Profile_0.EftStats.DeathCause.Role = lastAggressor.AIData.BotOwner.Profile.Info.Settings.Role;
				}
			}
			catch (Exception message)
			{
				Debug.LogError(message);
			}
		}
	}

	// Token: 0x06008F9D RID: 36765 RVA: 0x001D8345 File Offset: 0x001D6545
	public void method_17(int exp, bool grab)
	{
		if (grab)
		{
			this.Int_2 += exp;
			return;
		}
		this.Int_3 += exp;
	}

	// Token: 0x06008F9E RID: 36766 RVA: 0x004ABF48 File Offset: 0x004AA148
	public Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> method_18()
	{
		Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> dictionary = new Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long>();
		SessionCountersClass.SessionCounterIdentifierValueClass ammunitions = SessionCounterTypesAbstractClass.Ammunitions;
		dictionary[ammunitions] = 0L;
		SessionCountersClass.SessionCounterIdentifierValueClass moneyUsd = SessionCounterTypesAbstractClass.MoneyUsd;
		dictionary[moneyUsd] = 0L;
		SessionCountersClass.SessionCounterIdentifierValueClass moneyEur = SessionCounterTypesAbstractClass.MoneyEur;
		dictionary[moneyEur] = 0L;
		SessionCountersClass.SessionCounterIdentifierValueClass key = SessionCounterTypesAbstractClass.MoneyRub;
		dictionary[key] = 0L;
		Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> dictionary2 = dictionary;
		foreach (Item item in this.Player_0.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment))
		{
			if (!(item is AmmoItemClass))
			{
				if (item is MoneyItemClass)
				{
					switch (((MoneyTemplateClass)item.Template).type)
					{
					case ECurrencyType.RUB:
					{
						Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> dictionary3 = dictionary2;
						key = SessionCounterTypesAbstractClass.MoneyRub;
						dictionary3[key] += (long)item.StackObjectsCount;
						break;
					}
					case ECurrencyType.USD:
					{
						Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> dictionary3 = dictionary2;
						key = SessionCounterTypesAbstractClass.MoneyUsd;
						dictionary3[key] += (long)item.StackObjectsCount;
						break;
					}
					case ECurrencyType.EUR:
					{
						Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> dictionary3 = dictionary2;
						key = SessionCounterTypesAbstractClass.MoneyEur;
						dictionary3[key] += (long)item.StackObjectsCount;
						break;
					}
					case ECurrencyType.GP:
						break;
					default:
						throw new ArgumentOutOfRangeException();
					}
				}
			}
			else
			{
				Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> dictionary3 = dictionary2;
				key = SessionCounterTypesAbstractClass.Ammunitions;
				dictionary3[key] += (long)item.StackObjectsCount;
			}
		}
		return dictionary2;
	}

	// Token: 0x06008F9F RID: 36767 RVA: 0x004AC104 File Offset: 0x004AA304
	public void method_19(Inventory inventory)
	{
		foreach (Item item in inventory.GetPlayerItems(EPlayerItems.Equipment))
		{
			this.HashSet_0.Add(item.Id);
			this.HashSet_1.Add(item.Id);
		}
	}

	// Token: 0x06008FA0 RID: 36768 RVA: 0x001D8367 File Offset: 0x001D6567
	public void OnGroupMemberConnected(Inventory inventory)
	{
		this.method_19(inventory);
	}

	// Token: 0x06008FA1 RID: 36769 RVA: 0x001D8370 File Offset: 0x001D6570
	public LocationStatisticsCollectorAbstractClass()
	{
	}

	// Token: 0x040078B3 RID: 30899
	[NonSerialized]
	public const int Int_0 = 10;

	// Token: 0x040078B4 RID: 30900
	[NonSerialized]
	public const float Float_4 = 1f;

	// Token: 0x040078B5 RID: 30901
	[NonSerialized]
	public const string String_0 = "Bear";

	// Token: 0x040078B6 RID: 30902
	[NonSerialized]
	public const string String_1 = "Usec";

	// Token: 0x040078B7 RID: 30903
	[NonSerialized]
	public const string String_2 = "AnyPmc";

	// Token: 0x040078B8 RID: 30904
	[NonSerialized]
	public const string String_3 = "Savage";

	// Token: 0x040078B9 RID: 30905
	[NonSerialized]
	public const string String_4 = "Any";

	// Token: 0x040078BA RID: 30906
	[NonSerialized]
	public const string String_5 = "Enemy";

	// Token: 0x040078BB RID: 30907
	[NonSerialized]
	public const string String_6 = "Bot";

	// Token: 0x040078BC RID: 30908
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040078BD RID: 30909
	[NonSerialized]
	public Player Player_0;

	// Token: 0x040078BE RID: 30910
	[NonSerialized]
	public HashSet<string> HashSet_0 = new HashSet<string>();

	// Token: 0x040078BF RID: 30911
	[NonSerialized]
	public HashSet<string> HashSet_1 = new HashSet<string>();

	// Token: 0x040078C0 RID: 30912
	[NonSerialized]
	public int Int_1 = -1;

	// Token: 0x040078C1 RID: 30913
	[NonSerialized]
	public float Float_5;

	// Token: 0x040078C2 RID: 30914
	[NonSerialized]
	public float Float_6;

	// Token: 0x040078C3 RID: 30915
	[NonSerialized]
	public float Float_7;

	// Token: 0x040078C4 RID: 30916
	[NonSerialized]
	public DateTime DateTime_0;

	// Token: 0x040078C5 RID: 30917
	[NonSerialized]
	public int Int_2;

	// Token: 0x040078C6 RID: 30918
	[NonSerialized]
	public int Int_3;

	// Token: 0x040078C7 RID: 30919
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x040078C8 RID: 30920
	[NonSerialized]
	public Dictionary<SessionCountersClass.SessionCounterIdentifierValueClass, long> Dictionary_0;

	// Token: 0x040078C9 RID: 30921
	[NonSerialized]
	public Action Action_1;
}
