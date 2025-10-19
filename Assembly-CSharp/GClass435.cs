using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.MovingPlatforms;
using UnityEngine;

// Token: 0x02000253 RID: 595
public class GClass435 : ABossLogic
{
	// Token: 0x14000016 RID: 22
	// (add) Token: 0x06000ECD RID: 3789 RVA: 0x002A3820 File Offset: 0x002A1A20
	// (remove) Token: 0x06000ECE RID: 3790 RVA: 0x002A3858 File Offset: 0x002A1A58
	public event Action<BotOwner> OnScoutWannaAttack
	{
		[CompilerGenerated]
		add
		{
			Action<BotOwner> action = this.action_0;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BotOwner> action = this.action_0;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000396 RID: 918
	// (get) Token: 0x06000ECF RID: 3791 RVA: 0x0017FA11 File Offset: 0x0017DC11
	// (set) Token: 0x06000ED0 RID: 3792 RVA: 0x0017FA19 File Offset: 0x0017DC19
	public bool HaveTrainInfo { get; set; }

	// Token: 0x17000397 RID: 919
	// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x0017FA22 File Offset: 0x0017DC22
	// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x0017FA2A File Offset: 0x0017DC2A
	public AIPlaceInfo TrainBounds { get; set; }

	// Token: 0x17000398 RID: 920
	// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x0017FA33 File Offset: 0x0017DC33
	// (set) Token: 0x06000ED4 RID: 3796 RVA: 0x0017FA3B File Offset: 0x0017DC3B
	public int GoodCovers { get; set; }

	// Token: 0x17000399 RID: 921
	// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x0017FA44 File Offset: 0x0017DC44
	public AIPlaceInfo CorePlace
	{
		get
		{
			return this.BotOwner_0.AIData.PlaceInfo;
		}
	}

	// Token: 0x1700039A RID: 922
	// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0017FA56 File Offset: 0x0017DC56
	public bool FightAtZone
	{
		get
		{
			return !this.TrainSecure && this.CorePlace != null;
		}
	}

	// Token: 0x1700039B RID: 923
	// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x0017FA6E File Offset: 0x0017DC6E
	// (set) Token: 0x06000ED8 RID: 3800 RVA: 0x0017FA76 File Offset: 0x0017DC76
	public bool BossShallAttack { get; set; }

	// Token: 0x1700039C RID: 924
	// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x0017FA7F File Offset: 0x0017DC7F
	// (set) Token: 0x06000EDA RID: 3802 RVA: 0x0017FA87 File Offset: 0x0017DC87
	public bool AssaultFollowersShallAttack
	{
		get
		{
			return this._assaultFollowersShallAttack;
		}
		set
		{
			this._assaultFollowersShallAttack = value;
		}
	}

	// Token: 0x1700039D RID: 925
	// (get) Token: 0x06000EDB RID: 3803 RVA: 0x0017FA90 File Offset: 0x0017DC90
	public bool SecurityFightAtHomeEnought
	{
		get
		{
			return this.GoodCovers >= 2;
		}
	}

	// Token: 0x1700039E RID: 926
	// (get) Token: 0x06000EDC RID: 3804 RVA: 0x0017FA9E File Offset: 0x0017DC9E
	public bool IsInSector
	{
		get
		{
			return this.BotOwner_0.AIData.PlaceInfo != null;
		}
	}

	// Token: 0x1700039F RID: 927
	// (get) Token: 0x06000EDD RID: 3805 RVA: 0x002A3890 File Offset: 0x002A1A90
	// (set) Token: 0x06000EDE RID: 3806 RVA: 0x0017FAB6 File Offset: 0x0017DCB6
	public bool SecurityWannaAttack
	{
		get
		{
			if (this.FightAtZone)
			{
				EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
				if (goalEnemy != null)
				{
					return goalEnemy.Person.AIData.PlaceInfo == this.CorePlace;
				}
			}
			return this.Bool_1;
		}
		set
		{
			if (value != this.Bool_1)
			{
				this.Bool_1 = value;
				if (this.Bool_1)
				{
					this.AssaultFollowersShallAttack = true;
				}
			}
		}
	}

	// Token: 0x170003A0 RID: 928
	// (get) Token: 0x06000EDF RID: 3807 RVA: 0x0017FAD7 File Offset: 0x0017DCD7
	// (set) Token: 0x06000EE0 RID: 3808 RVA: 0x0017FADF File Offset: 0x0017DCDF
	public int SecurityCount { get; set; }

	// Token: 0x06000EE1 RID: 3809 RVA: 0x002A38DC File Offset: 0x002A1ADC
	public GClass435(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
		this.BossLogic.OnFollowerStatusChange += this.method_1;
		this.Bool_0 = GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_BOSS_WANNA_ATTACK_CHANCE_0_100);
		BotEventHandler instance = Singleton<BotEventHandler>.Instance;
		this.SecurityCount = 0;
		if (instance != null)
		{
			instance.OnTrainCome += this.method_0;
		}
	}

	// Token: 0x06000EE2 RID: 3810 RVA: 0x002A395C File Offset: 0x002A1B5C
	public override void SetPatrolMode()
	{
		GClass558 pointChooser = new GClass558(this.BotOwner_0, this.BotOwner_0.SpawnProfileData, "BossGluhar", "BossGluharAlt");
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossRoundProtectAndStay, pointChooser);
	}

	// Token: 0x06000EE3 RID: 3811 RVA: 0x002A399C File Offset: 0x002A1B9C
	public override void Activate()
	{
		this.BotOwner_0.BotsGroup.CurrentEnemies.OnCurrentCheck += this.method_3;
		AIPlaceInfo trainBounds = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.FindPlace("TrainBounds");
		this.TrainBounds = trainBounds;
		this.HaveTrainInfo = (this.TrainBounds != null);
	}

	// Token: 0x06000EE4 RID: 3812 RVA: 0x002A3A10 File Offset: 0x002A1C10
	public override void BossLogicUpdate()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.AssaultFollowersShallAttack)
		{
			if (goalEnemy == null || goalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_STOP_ASSAULT_ATTACK_DIST)
			{
				this.AssaultFollowersShallAttack = false;
				return;
			}
		}
		else if (goalEnemy != null && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_ASSAULT_ATTACK_DIST)
		{
			this.AssaultFollowersShallAttack = true;
		}
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x0017FAE8 File Offset: 0x0017DCE8
	public EnemyInfo FindDangerEnemyFor(BotOwner owner)
	{
		return null;
	}

	// Token: 0x06000EE6 RID: 3814 RVA: 0x0017FAEB File Offset: 0x0017DCEB
	public bool SeenLessTimeBoss(float delta)
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && Time.time - this.BotOwner_0.Memory.GoalEnemy.PersonalLastSeenTime < delta;
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x002A3A90 File Offset: 0x002A1C90
	public bool SeenLessTimeFollowersSecurity(float delta, out int count)
	{
		count = 0;
		bool result = false;
		foreach (BotOwner botOwner in this.BossLogic.Followers)
		{
			if (botOwner.Profile.Info.Settings.Role == WildSpawnType.followerGluharSecurity && botOwner.Memory.GoalEnemy != null && Time.time - botOwner.Memory.GoalEnemy.PersonalLastSeenTime < delta)
			{
				result = true;
				count++;
			}
		}
		return result;
	}

	// Token: 0x06000EE8 RID: 3816 RVA: 0x0017FB22 File Offset: 0x0017DD22
	public void OneScoutDoAttack(BotOwner scoutAttack)
	{
		if (this.action_0 != null)
		{
			this.action_0(scoutAttack);
		}
	}

	// Token: 0x06000EE9 RID: 3817 RVA: 0x002A3B34 File Offset: 0x002A1D34
	public void SetHaveCover(int id, bool haveCover)
	{
		if (!this.Dictionary_0.ContainsKey(id))
		{
			this.Dictionary_0.Add(id, false);
		}
		if (this.Dictionary_0[id] != haveCover)
		{
			this.Dictionary_0[id] = haveCover;
			int goodCovers;
			if (haveCover)
			{
				goodCovers = this.GoodCovers;
				this.GoodCovers = goodCovers + 1;
				return;
			}
			goodCovers = this.GoodCovers;
			this.GoodCovers = goodCovers - 1;
		}
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x0017FB38 File Offset: 0x0017DD38
	public void method_0(Locomotive.ETravelState obj)
	{
		if (this.HaveTrainInfo)
		{
			if (obj == Locomotive.ETravelState.OnRouteToDestination)
			{
				this.TrainSecure = true;
				return;
			}
			if (obj != Locomotive.ETravelState.OnRouteBack)
			{
				return;
			}
			this.TrainSecure = false;
		}
	}

	// Token: 0x06000EEB RID: 3819 RVA: 0x002A3B9C File Offset: 0x002A1D9C
	public void method_1(BotOwner follower, FollowerStatusChange status)
	{
		if (status == FollowerStatusChange.Add)
		{
			if (follower.Profile.Info.Settings.Role == WildSpawnType.followerGluharSecurity)
			{
				int securityCount = this.SecurityCount;
				this.SecurityCount = securityCount + 1;
				return;
			}
		}
		else if (status == FollowerStatusChange.Remove)
		{
			WildSpawnType role = follower.Profile.Info.Settings.Role;
			if (role != WildSpawnType.followerGluharAssault)
			{
				if (role == WildSpawnType.followerGluharSecurity)
				{
					int securityCount = this.SecurityCount;
					this.SecurityCount = securityCount - 1;
					if (this.SecurityCount < 0)
					{
						this.SecurityCount = 0;
					}
					for (int i = 0; i < this.BossLogic.Followers.Count; i++)
					{
						BotOwner botOwner = this.BossLogic.Followers[i];
						if (botOwner.Profile.Info.Settings.Role != WildSpawnType.followerGluharSecurity && botOwner.Profile.Info.Settings.Role != WildSpawnType.followerGluharSnipe)
						{
							securityCount = this.SecurityCount;
							this.SecurityCount = securityCount + 1;
							this.method_2();
							return;
						}
					}
					return;
				}
			}
			else
			{
				foreach (BotOwner botOwner2 in this.BossLogic.Followers)
				{
					if (botOwner2.Profile.Info.Settings.Role == WildSpawnType.followerGluharAssault)
					{
						botOwner2.Tactic.SetTactic(BotsGroup.BotCurrentTactic.Protect, false, -1f);
					}
				}
			}
		}
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x002A3D14 File Offset: 0x002A1F14
	public void method_2()
	{
		for (int i = 0; i < this.BossLogic.Followers.Count; i++)
		{
			BotOwner botOwner = this.BossLogic.Followers[i];
			botOwner.BotFollower.SetToFollow(this.BossLogic, i, true);
			botOwner.Memory.GoalTarget.Clear();
		}
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x002A3D70 File Offset: 0x002A1F70
	public void method_3(int obj)
	{
		if (this.Bool_0)
		{
			if (obj < 4)
			{
				if (this.BossShallAttack)
				{
					this.BotOwner_0.Tactic.SetTactic(BotsGroup.BotCurrentTactic.Protect, false, -1f);
				}
				this.BossShallAttack = false;
				return;
			}
			if (!this.BossShallAttack)
			{
				this.BotOwner_0.Tactic.SetTactic(BotsGroup.BotCurrentTactic.Attack, false, -1f);
			}
			this.BossShallAttack = true;
		}
	}

	// Token: 0x06000EEE RID: 3822 RVA: 0x002A3DD8 File Offset: 0x002A1FD8
	public override void Dispose()
	{
		BotEventHandler instance = Singleton<BotEventHandler>.Instance;
		if (instance != null)
		{
			instance.OnTrainCome -= this.method_0;
		}
		this.action_0 = null;
		this.BossLogic.OnFollowerStatusChange -= this.method_1;
		if (this.BotOwner_0.BotsGroup != null)
		{
			this.BotOwner_0.BotsGroup.CurrentEnemies.OnCurrentCheck -= this.method_3;
		}
	}

	// Token: 0x04000C8A RID: 3210
	[NonSerialized]
	public const int Int_0 = 4;

	// Token: 0x04000C8B RID: 3211
	[NonSerialized]
	public const string String_0 = "BossGluhar";

	// Token: 0x04000C8C RID: 3212
	[NonSerialized]
	public const string String_1 = "BossGluharAlt";

	// Token: 0x04000C8D RID: 3213
	[NonSerialized]
	public const string String_2 = "TrainBounds";

	// Token: 0x04000C8E RID: 3214
	public bool TrainSecure;

	// Token: 0x04000C8F RID: 3215
	public bool _assaultFollowersShallAttack;

	// Token: 0x04000C90 RID: 3216
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000C91 RID: 3217
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04000C92 RID: 3218
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000C93 RID: 3219
	[NonSerialized]
	public float Float_1;

	// Token: 0x04000C94 RID: 3220
	[NonSerialized]
	public Dictionary<int, bool> Dictionary_0 = new Dictionary<int, bool>();

	// Token: 0x04000C95 RID: 3221
	[CompilerGenerated]
	private Action<BotOwner> action_0;

	// Token: 0x04000C96 RID: 3222
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04000C97 RID: 3223
	[CompilerGenerated]
	[NonSerialized]
	public AIPlaceInfo AiplaceInfo_0;

	// Token: 0x04000C98 RID: 3224
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x04000C99 RID: 3225
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04000C9A RID: 3226
	[CompilerGenerated]
	[NonSerialized]
	public int Int_2;
}
