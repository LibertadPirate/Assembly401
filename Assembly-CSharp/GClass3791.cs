using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Counters;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.SessionEnd;
using UnityEngine;

// Token: 0x02001E85 RID: 7813
public class GClass3791
{
	// Token: 0x0600F10A RID: 61706 RVA: 0x00219D3A File Offset: 0x00217F3A
	public static string smethod_0(ProfileStats.ESurvivorClass survivorClass)
	{
		return survivorClass.ToString();
	}

	// Token: 0x170028EE RID: 10478
	// (get) Token: 0x0600F10B RID: 61707 RVA: 0x00219D49 File Offset: 0x00217F49
	public bool Boolean_0
	{
		get
		{
			return this.SessionCountersClass != null;
		}
	}

	// Token: 0x0600F10C RID: 61708 RVA: 0x00219D54 File Offset: 0x00217F54
	public GClass3791(StatisticsSpawn.EStatisticsType type, Profile profile, SessionCountersClass counters, List<SessionResultStatistics.GClass3857> statGroups)
	{
		this.EstatisticsType_0 = type;
		this.Profile_0 = profile;
		this.SessionCountersClass = counters;
		this.List_0 = statGroups;
		this.StaticIcons_0 = EFTHardSettings.Instance.StaticIcons;
	}

	// Token: 0x0600F10D RID: 61709 RVA: 0x005D514C File Offset: 0x005D334C
	public void AddOverallStats()
	{
		GClass3791.Class3003 @class = new GClass3791.Class3003();
		if (!this.Boolean_0)
		{
			return;
		}
		if (this.EstatisticsType_0 != StatisticsSpawn.EStatisticsType.Overall)
		{
			return;
		}
		SessionResultStatistics.GClass3857 gclass = this.method_0("Common stats", EStatGroupId.CommonStats);
		List<ProfileStats.GClass787> statItems = gclass.StatItems;
		this.method_1(statItems, "registrationDate", ProfileStats.EStatType.Date, (this.Profile_0.Info.RegistrationDate != 0) ? EFTDateTimeClass.LocalDateTimeFromUnixTime((double)this.Profile_0.Info.RegistrationDate).ToString("dd.MM.yyyy") : "-", false);
		this.method_1(statItems, "lastSession", ProfileStats.EStatType.Date, (this.Profile_0.EftStats.LastSessionDate != 0) ? EFTDateTimeClass.LocalDateTimeFromUnixTime((double)this.Profile_0.EftStats.LastSessionDate).ToString("dd.MM.yyyy") : "-", false);
		this.method_1(statItems, "survClass", ProfileStats.EStatType.SurvivorClass, GClass3791.smethod_0(this.Profile_0.SurvivorClass).Localized(null), false);
		this.method_1(statItems, "expKill", ProfileStats.EStatType.Experience, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.ExpKill).ToString(), false);
		this.method_1(statItems, "expLoot", ProfileStats.EStatType.Experience, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.ExpLooting).ToString(), false);
		this.method_1(statItems, "expHeal", ProfileStats.EStatType.Experience, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.ExpHeal).ToString(), false);
		this.method_1(statItems, "expSurvive", ProfileStats.EStatType.Experience, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.ExpExitStatus).ToString(), false);
		this.method_1(statItems, "maxWinStreak", ProfileStats.EStatType.Number, this.SessionCountersClass.GetAllLong(new object[]
		{
			CounterTag.LongestWinStreak
		}).ToString(), false);
		this.method_1(statItems, "currWinStreak", ProfileStats.EStatType.Number, this.SessionCountersClass.GetAllLong(new object[]
		{
			CounterTag.CurrentWinStreak
		}).ToString(), false);
		@class.handbook = Singleton<HandbookClass>.Instance;
		if (@class.handbook != null)
		{
			GClass3791.Class3003 class2 = @class;
			Slot slot = this.Profile_0.Inventory.Equipment.GetSlot(EquipmentSlot.Dogtag);
			string privateDogtagId;
			if (slot == null)
			{
				privateDogtagId = null;
			}
			else
			{
				Item containedItem = slot.ContainedItem;
				privateDogtagId = ((containedItem != null) ? containedItem.Id : null);
			}
			class2.privateDogtagId = privateDogtagId;
			this.method_1(statItems, "CommonValue", ProfileStats.EStatType.Number, this.Profile_0.Inventory.GetPlayerItems(EPlayerItems.All).Sum(new Func<Item, float>(@class.method_0)).FormatSeparate(""), false);
		}
		if (statItems.Count > 0)
		{
			this.List_0.Add(gclass);
		}
	}

	// Token: 0x0600F10E RID: 61710 RVA: 0x005D53D8 File Offset: 0x005D35D8
	public void AddStandingStats()
	{
		if (!this.Boolean_0)
		{
			return;
		}
		SessionResultStatistics.GClass3857 gclass = this.method_0(EStatGroupId.StandingStats.LocalizationKey<EStatGroupId>(), EStatGroupId.StandingStats);
		List<ProfileStats.GClass787> statItems = gclass.StatItems;
		double num = 0.0;
		foreach (EFenceStandingSource efenceStandingSource in GClass866<EFenceStandingSource>.Values)
		{
			double num2 = this.SessionCountersClass.GetDouble(new object[]
			{
				CounterTag.FenceStanding,
				efenceStandingSource
			});
			if (num2 != 0.0)
			{
				num2 = Math.Round(num2, 4);
				num += num2;
				this.method_1(statItems, efenceStandingSource.LocalizationKey<EFenceStandingSource>(), ProfileStats.EStatType.Number, num2.ToString("0.##"), false);
			}
		}
		if (num.IsZero())
		{
			return;
		}
		this.method_1(statItems, CounterTag.FenceStanding.LocalizationKey<CounterTag>(), ProfileStats.EStatType.Number, num.ToString("0.##"), false);
		this.List_0.Add(gclass);
	}

	// Token: 0x0600F10F RID: 61711 RVA: 0x005D54D8 File Offset: 0x005D36D8
	public void AddHealthStats()
	{
		if (!this.Boolean_0)
		{
			return;
		}
		SessionResultStatistics.GClass3857 gclass = this.method_0("Health and physical condition", EStatGroupId.HealthAndPhysicalCondition);
		List<ProfileStats.GClass787> statItems = gclass.StatItems;
		EBodyPart part = this.method_3();
		this.method_1(statItems, "bloodLost", ProfileStats.EStatType.Litres, (this.SessionCountersClass.GetFloat(SessionCounterTypesAbstractClass.BloodLoss) * Singleton<BackendConfigSettingsClass>.Instance.Experience.Kill.BloodLossToLitre).ToString("0.##"), false);
		this.method_1(statItems, "bodypartsLost", ProfileStats.EStatType.BodyPart, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.BodyPartsDestroyed).ToString(), false);
		this.method_1(statItems, "lessDamagedPart", ProfileStats.EStatType.BodyPart, this.method_2(part).Localized(null), false);
		this.method_1(statItems, "hpHealed", ProfileStats.EStatType.Number, this.SessionCountersClass.GetFloat(SessionCounterTypesAbstractClass.Heal).ToString(), false);
		this.method_1(statItems, "fractures", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Fractures).ToString(), false);
		this.method_1(statItems, "contusions", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Contusions).ToString(), false);
		this.method_1(statItems, "dehydrations", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Dehydrations).ToString(), false);
		this.method_1(statItems, "exhaustions", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Exhaustions).ToString(), false);
		this.method_1(statItems, "drinksUsed", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.UsedDrinks).ToString(), false);
		this.method_1(statItems, "foodUsed", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.UsedFoods).ToString(), false);
		this.method_1(statItems, "medicineUsed", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Medicines).ToString(), false);
		if (statItems.Count > 0)
		{
			this.List_0.Add(gclass);
		}
	}

	// Token: 0x0600F110 RID: 61712 RVA: 0x005D56D8 File Offset: 0x005D38D8
	public void AddLootingStats()
	{
		if (!this.Boolean_0)
		{
			return;
		}
		SessionResultStatistics.GClass3857 gclass = this.method_0("LootingCategory", EStatGroupId.LootingCategory);
		List<ProfileStats.GClass787> statItems = gclass.StatItems;
		this.method_1(statItems, "kmTraveled", ProfileStats.EStatType.Number, ((float)this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Pedometer) / 1000f).ToString(), false);
		this.method_1(statItems, "StatFoundMoneyUSD", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.MoneyUsd).ToString(), false);
		this.method_1(statItems, "StatFoundMoneyEUR", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.MoneyEur).ToString(), false);
		this.method_1(statItems, "StatFoundMoneyRUB", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.MoneyRub).ToString(), false);
		this.method_1(statItems, "bodiesLooted", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.BodiesLooted).ToString(), false);
		this.method_1(statItems, "placesLooted", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Triggers).ToString(), false);
		this.method_1(statItems, "unlockedSafes", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.SafeLooted).ToString(), false);
		this.method_1(statItems, "weapFound", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Weapons).ToString(), false);
		this.method_1(statItems, "modsFound", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Mods).ToString(), false);
		this.method_1(statItems, "throwFound", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.ThrowWeapons).ToString(), false);
		this.method_1(statItems, "specFound", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.SpecialItems).ToString(), false);
		this.method_1(statItems, "foodDrinksFound", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.FoodDrinks).ToString(), false);
		this.method_1(statItems, "keysFound", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Keys).ToString(), false);
		this.method_1(statItems, "bartitemsFound", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.BartItems).ToString(), false);
		this.method_1(statItems, "eqipFound", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Equipments).ToString(), false);
		if (statItems.Count > 0)
		{
			this.List_0.Add(gclass);
		}
	}

	// Token: 0x0600F111 RID: 61713 RVA: 0x005D5958 File Offset: 0x005D3B58
	public void AddBattleStats()
	{
		if (!this.Boolean_0)
		{
			return;
		}
		SessionResultStatistics.GClass3857 gclass = this.method_0("BattleCategory", EStatGroupId.BattleCategory);
		List<ProfileStats.GClass787> statItems = gclass.StatItems;
		this.method_1(statItems, "damAppliedBody", ProfileStats.EStatType.Health, ((int)this.SessionCountersClass.GetFloat(SessionCounterTypesAbstractClass.CauseBodyDamage)).ToString(), false);
		this.method_1(statItems, "damAppliedArmor", ProfileStats.EStatType.Health, ((int)this.SessionCountersClass.GetFloat(SessionCounterTypesAbstractClass.CauseArmorDamage)).ToString(), false);
		this.method_1(statItems, "ammoUsed", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.AmmoUsed).ToString(), false);
		this.method_1(statItems, "hitCount", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.HitCount).ToString(), false);
		this.method_1(statItems, "fatalHits", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.Kills).ToString(), false);
		long @long = this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.AmmoUsed);
		this.method_1(statItems, "overallAccr", ProfileStats.EStatType.Number, (@long > 0L) ? string.Format("{0:0.##}", (float)this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.AmmoReached) / (float)@long) : "0", false);
		this.method_1(statItems, "010Kills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledLevel0010).ToString(), false);
		this.method_1(statItems, "1030Kills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledLevel1030).ToString(), false);
		this.method_1(statItems, "3050Kills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledLevel3050).ToString(), false);
		this.method_1(statItems, "5070Kills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledLevel5070).ToString(), false);
		this.method_1(statItems, "7099Kills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledLevel7099).ToString(), false);
		this.method_1(statItems, "100Kills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledLevel100).ToString(), false);
		this.method_1(statItems, "bearKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledBear).ToString(), false);
		this.method_1(statItems, "usecKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledUsec).ToString(), false);
		this.method_1(statItems, "savageKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledSavage).ToString(), false);
		this.method_1(statItems, "pmcKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledPmc).ToString(), false);
		this.method_1(statItems, "bossKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledBoss).ToString(), false);
		this.method_1(statItems, "headshots", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.HeadShots).ToString(), false);
		this.method_1(statItems, "longshots", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.LongShots).ToString(), false);
		this.method_1(statItems, "longshotDist", ProfileStats.EStatType.Number, this.SessionCountersClass.GetFloat(SessionCounterTypesAbstractClass.LongestShot).ToString(), false);
		this.method_1(statItems, "killStreak", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.LongestKillStreak).ToString(), false);
		this.method_1(statItems, "knifeKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithKnife).ToString(), false);
		this.method_1(statItems, "pistolKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithPistol).ToString(), false);
		this.method_1(statItems, "smgKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithSmg).ToString(), false);
		this.method_1(statItems, "shotgunKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithShotgun).ToString(), false);
		this.method_1(statItems, "assaultKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithAssaultRifle).ToString(), false);
		this.method_1(statItems, "carbineKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithAssaultCarbine).ToString(), false);
		this.method_1(statItems, "glKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithGrenadeLauncher).ToString(), false);
		this.method_1(statItems, "mgKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithMachineGun).ToString(), false);
		this.method_1(statItems, "dmrKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithMarksmanRifle).ToString(), false);
		this.method_1(statItems, "sniperKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithSniperRifle).ToString(), false);
		this.method_1(statItems, "specKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithSpecialWeapon).ToString(), false);
		this.method_1(statItems, "grenadeKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithThrowWeapon).ToString(), false);
		this.method_1(statItems, "tripwireKills", ProfileStats.EStatType.Number, this.SessionCountersClass.GetLong(SessionCounterTypesAbstractClass.KilledWithTripwires).ToString(), false);
		if (statItems.Count > 0)
		{
			this.List_0.Add(gclass);
		}
	}

	// Token: 0x0600F112 RID: 61714 RVA: 0x005D5EF4 File Offset: 0x005D40F4
	public void AddDailyStats()
	{
		if (!this.Boolean_0)
		{
			return;
		}
		int @int = this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyTotalCompleteCount);
		int int2 = this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyTotalFailCount);
		if (@int == 0 && int2 == 0)
		{
			return;
		}
		SessionResultStatistics.GClass3857 gclass = this.method_0("Daily/Stat/Header", EStatGroupId.BattleCategory);
		gclass.LayoutType = StatisticsSpawn.EStatGroupLayoutType.SameColumn;
		List<ProfileStats.GClass787> statItems = gclass.StatItems;
		this.method_1(statItems, "Daily/Stat/Total", ProfileStats.EStatType.Number, @int.ToString(), true);
		this.method_1(statItems, "Daily/Stat/VeryEasy", ProfileStats.EStatType.Number, this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyVeryEasyCount).ToString(), true);
		this.method_1(statItems, "Daily/Stat/Easy", ProfileStats.EStatType.Number, this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyEasyCount).ToString(), true);
		this.method_1(statItems, "Daily/Stat/Medium", ProfileStats.EStatType.Number, this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyMediumCount).ToString(), true);
		this.method_1(statItems, "Daily/Stat/Hard", ProfileStats.EStatType.Number, this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyHardCount).ToString(), true);
		this.method_1(statItems, "Daily/Stat/VeryHard", ProfileStats.EStatType.Number, this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyVeryHardCount).ToString(), true);
		int int3 = this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyAvgCompletionTimeDay);
		if (int3 > 0)
		{
			this.method_1(statItems, "Daily/Stat/TimeDay", ProfileStats.EStatType.Text, TimeSpan.FromSeconds((double)int3).DailyStatFormat(), true);
		}
		int int4 = this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyAvgCompletionTimeWeek);
		if (int4 > 0)
		{
			this.method_1(statItems, "Daily/Stat/TimeWeek", ProfileStats.EStatType.Number, TimeSpan.FromSeconds((double)int4).DailyStatFormat(), true);
		}
		this.method_1(statItems, "Daily/Stat/MaxCompleteStreak", ProfileStats.EStatType.Number, this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyMaxCompleteStreak).ToString(), true);
		this.method_1(statItems, "Daily/Stat/CurrentCompleteStreak", ProfileStats.EStatType.Number, this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyCurrentCompleteStreak).ToString(), true);
		RawQuestClass.EStatQuestType id;
		if (this.method_5(out id))
		{
			this.method_1(statItems, "Daily/Stat/FavoriteQuest", ProfileStats.EStatType.Text, id.Localized(EStringCase.None), false);
		}
		this.method_1(statItems, "Daily/Stat/Fails", ProfileStats.EStatType.Number, int2.ToString(), true);
		this.method_1(statItems, "Daily/Stat/MaxFailStreak", ProfileStats.EStatType.Number, this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyMaxFailStreak).ToString(), true);
		this.method_1(statItems, "Daily/Stat/MoneyEarned", ProfileStats.EStatType.Number, this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyMoneyEarned).ToString("N0"), true);
		this.method_1(statItems, "Daily/Stat/ExpEarned", ProfileStats.EStatType.Experience, this.SessionCountersClass.GetInt(SessionCounterTypesAbstractClass.DailyExpEarned).ToString("N0"), true);
		if (statItems.Count > 0)
		{
			this.List_0.Add(gclass);
		}
	}

	// Token: 0x0600F113 RID: 61715 RVA: 0x00219D89 File Offset: 0x00217F89
	public SessionResultStatistics.GClass3857 method_0(string caption, EStatGroupId statGroupId)
	{
		return new SessionResultStatistics.GClass3857
		{
			Caption = caption.Localized(null),
			Icon = this.StaticIcons_0.GetStatGroupIcon(statGroupId)
		};
	}

	// Token: 0x0600F114 RID: 61716 RVA: 0x005D61A4 File Offset: 0x005D43A4
	public void method_1(ICollection<ProfileStats.GClass787> list, string caption, ProfileStats.EStatType type, string value, bool forceIgnoreZero = false)
	{
		ProfileStats.GClass787 gclass = new ProfileStats.GClass787
		{
			Caption = caption.Localized(null),
			Type = type,
			Value = value
		};
		if (gclass.Value.ToString() != "0" || (this.EstatisticsType_0 == StatisticsSpawn.EStatisticsType.Overall && !forceIgnoreZero))
		{
			list.Add(gclass);
		}
	}

	// Token: 0x0600F115 RID: 61717 RVA: 0x005D6200 File Offset: 0x005D4400
	public string method_2(EBodyPart part)
	{
		switch (part)
		{
		case EBodyPart.Head:
			return "Head";
		case EBodyPart.Chest:
			return "Chest";
		case EBodyPart.Stomach:
			return "Stomach";
		case EBodyPart.LeftArm:
			return "Left Hand";
		case EBodyPart.RightArm:
			return "Right Hand";
		case EBodyPart.LeftLeg:
			return "Left Leg";
		case EBodyPart.RightLeg:
			return "Right Leg";
		case EBodyPart.Common:
			return string.Empty;
		default:
			return "Left Leg";
		}
	}

	// Token: 0x0600F116 RID: 61718 RVA: 0x005D6268 File Offset: 0x005D4468
	public EBodyPart method_3()
	{
		List<EBodyPart> list = GClass3058.RealBodyParts.ToList<EBodyPart>();
		List<SessionCountersClass.SessionCounterIdentifierValueClass> supersetIdentifiers = this.SessionCountersClass.GetSupersetIdentifiers(new object[]
		{
			CounterTag.BodyPartDamage
		});
		float num = float.MaxValue;
		SessionCountersClass.SessionCounterIdentifierValueClass sessionCounterIdentifierValueClass = null;
		foreach (SessionCountersClass.SessionCounterIdentifierValueClass sessionCounterIdentifierValueClass2 in supersetIdentifiers)
		{
			list.Remove(this.method_4(sessionCounterIdentifierValueClass2));
			float @float = this.SessionCountersClass.GetFloat(sessionCounterIdentifierValueClass2);
			if (@float < num)
			{
				num = @float;
				sessionCounterIdentifierValueClass = sessionCounterIdentifierValueClass2;
			}
		}
		if (sessionCounterIdentifierValueClass != null && list.Count == 0)
		{
			return this.method_4(sessionCounterIdentifierValueClass);
		}
		if (list.Count <= 0)
		{
			return EBodyPart.Common;
		}
		return list.FirstOrDefault<EBodyPart>();
	}

	// Token: 0x0600F117 RID: 61719 RVA: 0x005D6330 File Offset: 0x005D4530
	public EBodyPart method_4(SessionCountersClass.SessionCounterIdentifierValueClass key)
	{
		HashSet<string> hashSet = new HashSet<string>(key.Set);
		hashSet.Remove(CounterTag.BodyPartDamage.ToString());
		string text = hashSet.FirstOrDefault<string>();
		if (text != null)
		{
			return (EBodyPart)Enum.Parse(typeof(EBodyPart), text);
		}
		Debug.LogError("cant get EBodyPart from counter");
		return EBodyPart.Common;
	}

	// Token: 0x0600F118 RID: 61720 RVA: 0x005D6388 File Offset: 0x005D4588
	public bool method_5(out RawQuestClass.EStatQuestType questType)
	{
		List<SessionCountersClass.SessionCounterIdentifierValueClass> supersetIdentifiers = this.SessionCountersClass.GetSupersetIdentifiers(new object[]
		{
			CounterTag.RepeatableQuest,
			CounterTag.QuestTypes
		});
		long num = -1L;
		SessionCountersClass.SessionCounterIdentifierValueClass sessionCounterIdentifierValueClass = null;
		foreach (SessionCountersClass.SessionCounterIdentifierValueClass sessionCounterIdentifierValueClass2 in supersetIdentifiers)
		{
			long num2;
			if (this.SessionCountersClass.Counters.TryGetValue(sessionCounterIdentifierValueClass2, out num2) && num < num2)
			{
				sessionCounterIdentifierValueClass = sessionCounterIdentifierValueClass2;
				num = num2;
			}
		}
		if (sessionCounterIdentifierValueClass == null)
		{
			questType = RawQuestClass.EStatQuestType.Eliminate;
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>(sessionCounterIdentifierValueClass.Set);
		hashSet.Remove(CounterTag.RepeatableQuest.ToString());
		hashSet.Remove(CounterTag.QuestTypes.ToString());
		string value = hashSet.FirstOrDefault<string>();
		if (string.IsNullOrEmpty(value))
		{
			questType = RawQuestClass.EStatQuestType.Eliminate;
			return false;
		}
		bool flag = Enum.TryParse<RawQuestClass.EStatQuestType>(value, false, out questType);
		if (!flag)
		{
			Debug.LogErrorFormat("Can't parse {0} to QuestTemplate.EStatQuestType", Array.Empty<object>());
		}
		return flag;
	}

	// Token: 0x0400B7D3 RID: 47059
	[NonSerialized]
	public StatisticsSpawn.EStatisticsType EstatisticsType_0;

	// Token: 0x0400B7D4 RID: 47060
	[NonSerialized]
	public StaticIcons StaticIcons_0;

	// Token: 0x0400B7D5 RID: 47061
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x0400B7D6 RID: 47062
	[NonSerialized]
	public List<SessionResultStatistics.GClass3857> List_0;

	// Token: 0x0400B7D7 RID: 47063
	[NonSerialized]
	public SessionCountersClass SessionCountersClass;

	// Token: 0x02003572 RID: 13682
	[CompilerGenerated]
	public class Class3003
	{
		// Token: 0x06014EC8 RID: 85704 RVA: 0x0070268C File Offset: 0x0070088C
		public float method_0(Item item)
		{
			EntityNodeClass entityNodeClass = this.handbook[item.TemplateId];
			if (entityNodeClass != null && !(item.Id == this.privateDogtagId))
			{
				return entityNodeClass.Data.Price * (float)item.StackObjectsCount;
			}
			return 0f;
		}

		// Token: 0x040119FA RID: 72186
		public HandbookClass handbook;

		// Token: 0x040119FB RID: 72187
		public string privateDogtagId;
	}
}
