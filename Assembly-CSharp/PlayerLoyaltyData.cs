using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Counters;
using UnityEngine;

// Token: 0x0200047D RID: 1149
public class PlayerLoyaltyData
{
	// Token: 0x1700065D RID: 1629
	// (get) Token: 0x06002606 RID: 9734 RVA: 0x00190110 File Offset: 0x0018E310
	public float BotPmcAggressorStreak
	{
		get
		{
			return this.BotPmcAggressorStreak_1;
		}
	}

	// Token: 0x1700065E RID: 1630
	// (get) Token: 0x06002607 RID: 9735 RVA: 0x00190118 File Offset: 0x0018E318
	public bool ReactOnMarkOnUnknowns
	{
		get
		{
			Profile.FenceTraderInfo loyaltySetting = this.LoyaltySetting;
			return loyaltySetting != null && loyaltySetting.FenceLoyalty.ReactOnMarkOnUnknowns;
		}
	}

	// Token: 0x1700065F RID: 1631
	// (get) Token: 0x06002608 RID: 9736 RVA: 0x00190130 File Offset: 0x0018E330
	public bool HostileScavs
	{
		get
		{
			Profile.FenceTraderInfo loyaltySetting = this.LoyaltySetting;
			return loyaltySetting != null && loyaltySetting.FenceLoyalty.HostileScavs;
		}
	}

	// Token: 0x17000660 RID: 1632
	// (get) Token: 0x06002609 RID: 9737 RVA: 0x00190148 File Offset: 0x0018E348
	public bool BossNoAttack
	{
		get
		{
			Profile.FenceTraderInfo loyaltySetting = this.LoyaltySetting;
			return loyaltySetting != null && !loyaltySetting.FenceLoyalty.HostileBosses;
		}
	}

	// Token: 0x17000661 RID: 1633
	// (get) Token: 0x0600260A RID: 9738 RVA: 0x00190163 File Offset: 0x0018E363
	public float ChanceApplyStopRequest
	{
		get
		{
			Profile.FenceTraderInfo loyaltySetting = this.LoyaltySetting;
			if (loyaltySetting == null)
			{
				return 0f;
			}
			return loyaltySetting.FenceLoyalty.BotStopChance;
		}
	}

	// Token: 0x17000662 RID: 1634
	// (get) Token: 0x0600260B RID: 9739 RVA: 0x0019017F File Offset: 0x0018E37F
	public float ChanceApplyGetInCoverRequest
	{
		get
		{
			Profile.FenceTraderInfo loyaltySetting = this.LoyaltySetting;
			if (loyaltySetting == null)
			{
				return 0f;
			}
			return loyaltySetting.FenceLoyalty.BotGetInCoverChance;
		}
	}

	// Token: 0x17000663 RID: 1635
	// (get) Token: 0x0600260C RID: 9740 RVA: 0x0019019B File Offset: 0x0018E39B
	public float ChanceApplySilenceRequest
	{
		get
		{
			Profile.FenceTraderInfo loyaltySetting = this.LoyaltySetting;
			if (loyaltySetting == null)
			{
				return 0f;
			}
			return loyaltySetting.FenceLoyalty.BotApplySilenceChance;
		}
	}

	// Token: 0x17000664 RID: 1636
	// (get) Token: 0x0600260D RID: 9741 RVA: 0x001901B7 File Offset: 0x0018E3B7
	public float ChanceApplySpreadoutRequest
	{
		get
		{
			Profile.FenceTraderInfo loyaltySetting = this.LoyaltySetting;
			if (loyaltySetting == null)
			{
				return 0f;
			}
			return loyaltySetting.FenceLoyalty.BotSpreadoutChance;
		}
	}

	// Token: 0x17000665 RID: 1637
	// (get) Token: 0x0600260E RID: 9742 RVA: 0x001901D3 File Offset: 0x0018E3D3
	public float ChanceApplyHelpRequest
	{
		get
		{
			Profile.FenceTraderInfo loyaltySetting = this.LoyaltySetting;
			if (loyaltySetting == null)
			{
				return 0f;
			}
			return loyaltySetting.FenceLoyalty.BotHelpChance;
		}
	}

	// Token: 0x17000666 RID: 1638
	// (get) Token: 0x0600260F RID: 9743 RVA: 0x001901EF File Offset: 0x0018E3EF
	public float ChanceApplyFollowRequest
	{
		get
		{
			Profile.FenceTraderInfo loyaltySetting = this.LoyaltySetting;
			if (loyaltySetting == null)
			{
				return 0f;
			}
			return loyaltySetting.FenceLoyalty.BotFollowChance;
		}
	}

	// Token: 0x17000667 RID: 1639
	// (get) Token: 0x06002610 RID: 9744 RVA: 0x0019020B File Offset: 0x0018E40B
	public bool ScavAttackSupport
	{
		get
		{
			Profile.FenceTraderInfo loyaltySetting = this.LoyaltySetting;
			return loyaltySetting != null && loyaltySetting.FenceLoyalty.ScavAttackSupport;
		}
	}

	// Token: 0x17000668 RID: 1640
	// (get) Token: 0x06002611 RID: 9745 RVA: 0x00190223 File Offset: 0x0018E423
	public bool IsAggressor
	{
		get
		{
			return this.EndAggressor > EFTDateTimeClass.UtcNowUnix;
		}
	}

	// Token: 0x17000669 RID: 1641
	// (get) Token: 0x06002612 RID: 9746 RVA: 0x00190232 File Offset: 0x0018E432
	// (set) Token: 0x06002613 RID: 9747 RVA: 0x0019023A File Offset: 0x0018E43A
	public bool CanBeFreeKilled { get; set; }

	// Token: 0x06002614 RID: 9748 RVA: 0x0030D044 File Offset: 0x0030B244
	public PlayerLoyaltyData(Player player)
	{
		this.Player = player;
		this.LoyaltySetting = player.Profile.FenceInfo;
		this.CanBeFreeKilled = this.HostileScavs;
	}

	// Token: 0x06002615 RID: 9749 RVA: 0x00190243 File Offset: 0x0018E443
	public void KillEnemy(Player victim)
	{
	}

	// Token: 0x06002616 RID: 9750 RVA: 0x00190245 File Offset: 0x0018E445
	public void MarkAsAggressor(IPlayer victim)
	{
	}

	// Token: 0x06002617 RID: 9751 RVA: 0x0030D094 File Offset: 0x0030B294
	public void TryAddDamagedScavToHashSet(IPlayer victim)
	{
		if (this.BotPmcDamagedScavHashSet.Add(victim.ProfileId))
		{
			this.BotPmcAggressorStreak_1 += (float)victim.Profile.Info.Settings.AggressorBonus;
			string.Format("Added victim with id: {0}, agressorBonus: {1} to hashSet. New total aggressor bonus for player with id: {2} is now {3}", new object[]
			{
				victim.Id,
				victim.Profile.Info.Settings.AggressorBonus,
				this.Player.Id,
				this.BotPmcAggressorStreak
			});
		}
	}

	// Token: 0x06002618 RID: 9752 RVA: 0x0030D138 File Offset: 0x0030B338
	public bool WasAttackedBy(IPlayer person)
	{
		bool flag;
		return this.Enemies.TryGetValue(person.ProfileId, out flag) && flag;
	}

	// Token: 0x06002619 RID: 9753 RVA: 0x00190247 File Offset: 0x0018E447
	public void MarkAsCanBeFreeKilled()
	{
		this.CanBeFreeKilled = true;
	}

	// Token: 0x0600261A RID: 9754 RVA: 0x0030D15C File Offset: 0x0030B35C
	public void method_0(Player victim, string title, double standingDelta)
	{
		InfoClass info = victim.Profile.Info;
		FenceLoyaltyLevel fenceLoyalty = this.LoyaltySetting.FenceLoyalty;
		double standing = this.LoyaltySetting.Standing;
		IAIData aidata = victim.AIData;
		PlayerLoyaltyData loyalty = victim.Loyalty;
		ProfileInfoSettingsClass settings = info.Settings;
		string message = string.Format(" {0}  VictimId: {1}  VictimName: {2}  StandingDelta: {3}  AddStandingTo: {4}  InitialStanding: {5}  HasMaxFenceLevel: {6}  HostileScavs: {7} victim.CanBeFreeKilled:{8}  victim.IsAI:{9}  WasAttackedBy:{10}", new object[]
		{
			title,
			victim.Id,
			info.Nickname,
			standingDelta,
			this.Player.Profile.Nickname,
			standing,
			fenceLoyalty.IsMaxLevel,
			fenceLoyalty.HostileScavs,
			loyalty.CanBeFreeKilled,
			aidata.IsAI,
			this.WasAttackedBy(victim)
		});
		this.Player.ShowStringNotification(message);
	}

	// Token: 0x0600261B RID: 9755 RVA: 0x0030D250 File Offset: 0x0030B450
	public void method_1(Player victim)
	{
		InfoClass info = victim.Profile.Info;
		FenceLoyaltyLevel fenceLoyalty = this.LoyaltySetting.FenceLoyalty;
		double standing = this.LoyaltySetting.Standing;
		IAIData aidata = victim.AIData;
		PlayerLoyaltyData loyalty = victim.Loyalty;
		ProfileInfoSettingsClass settings = info.Settings;
		double num = settings.StandingForKill;
		if (victim.Profile.Info.Settings.Role.IsPmcBot())
		{
			this.method_5(loyalty);
			this.method_0(victim, "KillAsScav  PMC AGGRESSOR", (double)loyalty.BotPmcAggressorStreak);
			return;
		}
		if (info.Side != EPlayerSide.Savage)
		{
			if (!loyalty.IsAggressor)
			{
				return;
			}
			this.method_6(loyalty);
			this.method_0(victim, "KillAsScav  PMC AGGRESSOR", loyalty.AggressorBonus.Item1);
			return;
		}
		else
		{
			if (settings.Role.IsHostileToEverybody())
			{
				this.method_0(victim, "Kill for free  CULTIST OR RAIDER", 0.0);
				return;
			}
			string groupId = this.Player.GroupId;
			if (!string.IsNullOrEmpty(groupId) && groupId == victim.GroupId)
			{
				this.method_0(victim, "Kill for free  TEAM KILL", 0.0);
				return;
			}
			if (!aidata.IsAI && loyalty.CanBeFreeKilled)
			{
				this.method_3(settings.AggressorBonus, EFenceStandingSource.TraitorKill);
				this.method_0(victim, "KillAsScav  BAD PLAYER_SCAV", settings.AggressorBonus);
				return;
			}
			if (fenceLoyalty.IsMaxLevel && settings.Role.IsBossOrFollower() && settings.Role != WildSpawnType.assaultGroup)
			{
				if (settings.StandingForKill != 0.0)
				{
					double standingDelta = num - (standing - fenceLoyalty.StandingRequired);
					this.method_3(standingDelta, EFenceStandingSource.BossKill);
					this.CanBeFreeKilled = true;
					this.method_0(victim, "KillAsScav  FRIENDLY BOSS", standingDelta);
				}
				return;
			}
			if (!this.WasAttackedBy(victim) && !loyalty.CanBeFreeKilled)
			{
				int num2;
				EFenceStandingSource efenceStandingSource;
				if (settings.Role.IsBossOrFollower())
				{
					if ((num2 = ((settings.Role != WildSpawnType.assaultGroup) ? 1 : 0)) != 0)
					{
						efenceStandingSource = EFenceStandingSource.BossKill;
						goto IL_1DE;
					}
				}
				else
				{
					num2 = 0;
				}
				efenceStandingSource = EFenceStandingSource.ScavKill;
				IL_1DE:
				EFenceStandingSource standingSource = efenceStandingSource;
				if (num2 == 0)
				{
					this.RegularScavKills++;
				}
				double standingRequired = fenceLoyalty.StandingRequired;
				if (fenceLoyalty.IsMaxLevel)
				{
					double val = standing - standingRequired;
					float num3 = Mathf.Pow(2f, (float)this.RegularScavKills);
					num -= Math.Min(val, (double)num3);
				}
				this.method_3(num, standingSource);
				this.CanBeFreeKilled = true;
				this.method_0(victim, "KillAsScav  REGULAR BOSS OR SAVAGE OR PLAYER_SCAV", num);
				return;
			}
			this.method_0(victim, "Kill for free", 0.0);
			return;
		}
	}

	// Token: 0x0600261C RID: 9756 RVA: 0x0030D4BC File Offset: 0x0030B6BC
	public void method_2(Player victim)
	{
		InfoClass info = victim.Profile.Info;
		FenceLoyaltyLevel fenceLoyalty = this.LoyaltySetting.FenceLoyalty;
		double standing = this.LoyaltySetting.Standing;
		ProfileInfoSettingsClass settings = info.Settings;
		double num = settings.StandingForKill;
		bool flag = settings.Role.IsBossOrFollower();
		EFenceStandingSource standingSource = flag ? EFenceStandingSource.BossKill : EFenceStandingSource.ScavKill;
		if (!flag)
		{
			this.RegularScavKills++;
		}
		double standingRequired = fenceLoyalty.StandingRequired;
		if (fenceLoyalty.IsMaxLevel)
		{
			double val = standing - standingRequired;
			float num2 = Mathf.Pow(2f, (float)this.RegularScavKills);
			num -= Math.Min(val, (double)num2);
		}
		this.method_3(num, standingSource);
		this.CanBeFreeKilled = true;
		this.method_0(victim, "KillAsScav  REGULAR BOSS OR SAVAGE OR PLAYER_SCAV", num);
	}

	// Token: 0x0600261D RID: 9757 RVA: 0x00190250 File Offset: 0x0018E450
	public void method_3(double standingDelta, EFenceStandingSource standingSource)
	{
		if (this.LoyaltySetting == null)
		{
			return;
		}
		this.LoyaltySetting.AddStanding(standingDelta, standingSource, true);
	}

	// Token: 0x0600261E RID: 9758 RVA: 0x0030D56C File Offset: 0x0030B76C
	public void method_4(ProfileInfoSettingsClass victimSettings)
	{
		double aggressorBonus = victimSettings.AggressorBonus;
		if (Math.Abs(aggressorBonus) < 1.0000000116860974E-07)
		{
			return;
		}
		if (aggressorBonus > this.AggressorBonus.Item1 || !this.IsAggressor)
		{
			EFenceStandingSource item = victimSettings.Role.IsBossOrFollower() ? EFenceStandingSource.BossHelp : EFenceStandingSource.ScavHelp;
			this.AggressorBonus = new ValueTuple<double, EFenceStandingSource>(aggressorBonus, item);
		}
		this.EndAggressor = EFTDateTimeClass.UtcNowUnix + 180.0;
	}

	// Token: 0x0600261F RID: 9759 RVA: 0x00190269 File Offset: 0x0018E469
	public void method_5(PlayerLoyaltyData loyaltyData)
	{
		if (this.LoyaltySetting == null)
		{
			return;
		}
		if (loyaltyData.BotPmcAggressorStreak > 0f)
		{
			this.LoyaltySetting.AddStanding((double)loyaltyData.BotPmcAggressorStreak, EFenceStandingSource.PmcBotKill, true);
		}
	}

	// Token: 0x06002620 RID: 9760 RVA: 0x0030D5DC File Offset: 0x0030B7DC
	public void method_6(PlayerLoyaltyData loyaltyData)
	{
		if (this.LoyaltySetting == null)
		{
			return;
		}
		ValueTuple<double, EFenceStandingSource> aggressorBonus = loyaltyData.AggressorBonus;
		double item = aggressorBonus.Item1;
		EFenceStandingSource item2 = aggressorBonus.Item2;
		if (loyaltyData.IsAggressor && !item.IsZero())
		{
			this.LoyaltySetting.AddStanding(item, item2, true);
		}
	}

	// Token: 0x04001AA2 RID: 6818
	[NonSerialized]
	public const float AGGRESSOR_PERIOD = 180f;

	// Token: 0x04001AA3 RID: 6819
	[NonSerialized]
	public double EndAggressor;

	// Token: 0x04001AA4 RID: 6820
	[NonSerialized]
	public Player Player;

	// Token: 0x04001AA5 RID: 6821
	[NonSerialized]
	public Profile.FenceTraderInfo LoyaltySetting;

	// Token: 0x04001AA6 RID: 6822
	[NonSerialized]
	public int RegularScavKills;

	// Token: 0x04001AA7 RID: 6823
	[NonSerialized]
	public HashSet<string> BotPmcDamagedScavHashSet = new HashSet<string>();

	// Token: 0x04001AA8 RID: 6824
	[NonSerialized]
	public float BotPmcAggressorStreak_1;

	// Token: 0x04001AA9 RID: 6825
	[TupleElementNames(new string[]
	{
		"standing",
		"source"
	})]
	[NonSerialized]
	public ValueTuple<double, EFenceStandingSource> AggressorBonus;

	// Token: 0x04001AAA RID: 6826
	[NonSerialized]
	public Dictionary<string, bool> Enemies = new Dictionary<string, bool>();
}
