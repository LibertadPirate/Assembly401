using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x0200026A RID: 618
public class BotFollower : GClass429
{
	// Token: 0x06001061 RID: 4193 RVA: 0x002A97D8 File Offset: 0x002A79D8
	public static BotFollower Create(BotOwner bot)
	{
		WildSpawnType role = bot.Profile.Info.Settings.Role;
		if (role != WildSpawnType.followerTest && role - WildSpawnType.followerGluharAssault > 3)
		{
			return new BotFollower(bot);
		}
		return new GClass454(bot);
	}

	// Token: 0x14000026 RID: 38
	// (add) Token: 0x06001062 RID: 4194 RVA: 0x002A9814 File Offset: 0x002A7A14
	// (remove) Token: 0x06001063 RID: 4195 RVA: 0x002A984C File Offset: 0x002A7A4C
	public event Action<IBossToFollow> OnBossFinded;

	// Token: 0x14000027 RID: 39
	// (add) Token: 0x06001064 RID: 4196 RVA: 0x002A9884 File Offset: 0x002A7A84
	// (remove) Token: 0x06001065 RID: 4197 RVA: 0x002A98BC File Offset: 0x002A7ABC
	public event Action<Player> OnBossDead;

	// Token: 0x170003DA RID: 986
	// (get) Token: 0x06001066 RID: 4198 RVA: 0x00180846 File Offset: 0x0017EA46
	// (set) Token: 0x06001067 RID: 4199 RVA: 0x0018084E File Offset: 0x0017EA4E
	public IBossToFollow BossToFollow { get; set; }

	// Token: 0x170003DB RID: 987
	// (get) Token: 0x06001068 RID: 4200 RVA: 0x00180857 File Offset: 0x0017EA57
	// (set) Token: 0x06001069 RID: 4201 RVA: 0x0018087E File Offset: 0x0017EA7E
	public PatrolDataFollower PatrolDataFollower
	{
		get
		{
			if (this.PatrolDataFollower_1 == null)
			{
				this.PatrolDataFollower_1 = new PatrolDataFollower(this.BotOwner_0, this.Index);
			}
			return this.PatrolDataFollower_1;
		}
		set
		{
			this.PatrolDataFollower_1 = value;
		}
	}

	// Token: 0x170003DC RID: 988
	// (get) Token: 0x0600106A RID: 4202 RVA: 0x00180887 File Offset: 0x0017EA87
	// (set) Token: 0x0600106B RID: 4203 RVA: 0x001808A9 File Offset: 0x0017EAA9
	public BotFollowerFight BotFollowerFight
	{
		get
		{
			if (this.BotFollowerFight_1 == null)
			{
				this.BotFollowerFight_1 = new BotFollowerFight(this.BotOwner_0, this);
			}
			return this.BotFollowerFight_1;
		}
		set
		{
			this.BotFollowerFight_1 = value;
		}
	}

	// Token: 0x170003DD RID: 989
	// (get) Token: 0x0600106C RID: 4204 RVA: 0x001808B2 File Offset: 0x0017EAB2
	public bool HaveBoss
	{
		get
		{
			return this.BossToFollow != null;
		}
	}

	// Token: 0x170003DE RID: 990
	// (get) Token: 0x0600106D RID: 4205 RVA: 0x001808BD File Offset: 0x0017EABD
	// (set) Token: 0x0600106E RID: 4206 RVA: 0x001808C5 File Offset: 0x0017EAC5
	public int Index { get; set; }

	// Token: 0x170003DF RID: 991
	// (get) Token: 0x0600106F RID: 4207 RVA: 0x001808CE File Offset: 0x0017EACE
	public virtual bool NeedToProtectBoss
	{
		get
		{
			return this.HaveBoss && this.BossToFollow.NeedProtection;
		}
	}

	// Token: 0x170003E0 RID: 992
	// (get) Token: 0x06001070 RID: 4208 RVA: 0x001808E5 File Offset: 0x0017EAE5
	public int FollowersTargetCount
	{
		get
		{
			return this.BossToFollow.FollowersTargetCount;
		}
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x001808F2 File Offset: 0x0017EAF2
	public BotFollower(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001072 RID: 4210 RVA: 0x001808FB File Offset: 0x0017EAFB
	public void method_0(float period)
	{
		this.PatrolDataFollower.StopFor(Mathf.Clamp(period, 1f, 60f));
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x00180918 File Offset: 0x0017EB18
	public virtual void Activate()
	{
		this.BotFollowerFight = new BotFollowerFight(this.BotOwner_0, this);
		this.PatrolDataFollower = new PatrolDataFollower(this.BotOwner_0, this.Index);
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x002A98F4 File Offset: 0x002A7AF4
	public void TryFindBoss()
	{
		if (this.BotOwner_0.IsFollower())
		{
			this.method_2(null);
			this.method_1(null);
		}
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x002A992C File Offset: 0x002A7B2C
	public virtual void SetToFollow(IBossToFollow boss, int index, bool changeLogicMode = false)
	{
		this.Index = index;
		if (this.BossToFollow == null || changeLogicMode)
		{
			this.BossToFollow = boss;
			this.PatrolDataFollower.Activate();
			this.PatrolDataFollower.SetIndex(this.Index);
			PatrolMode mode = PatrolMode.follower;
			PatrolMode mode2 = PatrolMode.simple;
			if (this.BotOwner_0.Profile.Info.Settings.Role == WildSpawnType.followerBigPipe || this.BotOwner_0.Profile.Info.Settings.Role == WildSpawnType.followerBirdEye)
			{
				mode2 = PatrolMode.groupMoving;
			}
			PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, mode2, this.BotOwner_0.SpawnProfileData);
			this.BotOwner_0.PatrollingData.SetMode(mode, pointChooser);
			this.BotOwner_0.Tactic.SetTactic(BotsGroup.BotCurrentTactic.Protect, false, -1f);
			this.BossFindAction();
			if (boss.IsAI)
			{
				BotOwner botOwner = boss.Player().AIData.BotOwner;
				if (changeLogicMode)
				{
					botOwner.PeacefulActions.OnStartPeacefulMove -= this.method_4;
					botOwner.DeadBodyWork.OnStartLookToBody -= this.method_0;
				}
				botOwner.PeacefulActions.OnStartPeacefulMove += this.method_4;
				botOwner.DeadBodyWork.OnStartLookToBody += this.method_0;
			}
		}
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x002A9A74 File Offset: 0x002A7C74
	public void DrawGizmos()
	{
		if (this.HaveBoss)
		{
			Vector3 center = this.BotOwner_0.Position + Vector3.up * 1.5f;
			Gizmos.color = new Color(1f, 0.64705884f, 0f);
			Gizmos.DrawWireSphere(center, 0.3f);
			if (this.PatrolDataFollower.HaveProblems)
			{
				Gizmos.color = new Color(1f, 0.25490198f, 0.2f);
			}
			Gizmos.DrawWireSphere(center, 0.4f);
		}
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x00180943 File Offset: 0x0017EB43
	public void DrawGizmosSelected()
	{
		if (this.PatrolDataFollower != null)
		{
			this.PatrolDataFollower.OnDrawGizmosSelected();
		}
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x00180958 File Offset: 0x0017EB58
	public virtual void Update(BotOwner bot)
	{
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x002A9AFC File Offset: 0x002A7CFC
	public void BossFindAction()
	{
		Action<IBossToFollow> onBossFinded = this.OnBossFinded;
		if (onBossFinded != null)
		{
			onBossFinded(this.BossToFollow);
		}
		Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.BossToFollow.Player().ProfileId).OnPlayerDead += this.method_3;
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x002A9B4C File Offset: 0x002A7D4C
	public void method_1(float? maxDist = null)
	{
		float num = float.MaxValue;
		if (maxDist != null)
		{
			num = maxDist.Value * maxDist.Value;
		}
		List<Player> allBossPlayers = this.BotOwner_0.BotsGroup.BotGame.BotsController.GetAllBossPlayers();
		Player player = null;
		float num2 = float.MaxValue;
		for (int i = 0; i < allBossPlayers.Count; i++)
		{
			Player player2 = allBossPlayers[i];
			if (player2.HealthController.IsAlive)
			{
				float sqrMagnitude = (player2.Position - this.BotOwner_0.Position).sqrMagnitude;
				if (sqrMagnitude < num2 && sqrMagnitude < num)
				{
					num2 = sqrMagnitude;
					player = player2;
				}
			}
		}
		if (player != null)
		{
			player.AIData.AIBossPlayer.OfferBot(this.BotOwner_0);
		}
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x002A9C1C File Offset: 0x002A7E1C
	public void method_2(float? maxDist = null)
	{
		float num = float.MaxValue;
		if (maxDist != null)
		{
			num = maxDist.Value * maxDist.Value;
		}
		IEnumerable<BotOwner> botOwners = this.BotOwner_0.BotsGroup.BotGame.BotsController.Bots.BotOwners;
		BotBoss botBoss = null;
		float num2 = float.MaxValue;
		foreach (BotOwner botOwner in botOwners)
		{
			if (botOwner.BotState == EBotState.Active && botOwner.HealthController.IsAlive && botOwner.Boss.IamBoss && botOwner.Id != this.BotOwner_0.Id && botOwner.Boss.Followers.Count < botOwner.Boss.TargetFollowersCount && !(botOwner.BotsGroup.BotZone != this.BotOwner_0.BotsGroup.BotZone))
			{
				float sqrMagnitude = (botOwner.Position - this.BotOwner_0.Position).sqrMagnitude;
				if (sqrMagnitude < num2 && sqrMagnitude < num)
				{
					num2 = sqrMagnitude;
					if (BotBoss.IsFollowerSuitableForBoss(this.BotOwner_0.Profile.Info.Settings.Role, botOwner.Profile.Info.Settings.Role))
					{
						botBoss = botOwner.Boss;
					}
				}
			}
		}
		if (botBoss != null)
		{
			botBoss.OfferSelf(this.BotOwner_0);
		}
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x0018095A File Offset: 0x0017EB5A
	public void method_3(Player player, IPlayer lastAggressor, DamageInfoStruct damageInfo, EBodyPart part)
	{
		Action<Player> onBossDead = this.OnBossDead;
		if (onBossDead == null)
		{
			return;
		}
		onBossDead(player);
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x002A9DC0 File Offset: 0x002A7FC0
	public void method_4(GClass413 pairData)
	{
		float value = pairData.EndTime - Time.time;
		if (pairData.ShallStop)
		{
			this.PatrolDataFollower.StopFor(Mathf.Clamp(value, 1f, 60f));
		}
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x002A9E00 File Offset: 0x002A8000
	public virtual bool Dispose()
	{
		this.PatrolDataFollower.Dispose();
		if (this.BossToFollow != null && this.BossToFollow.IsAlive)
		{
			if (this.BotOwner_0.HealthController.IsAlive && this.BotOwner_0.BotState == EBotState.Active)
			{
				PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.simple, this.BotOwner_0.SpawnProfileData);
				PatrollingData patrollingData = this.BotOwner_0.PatrollingData;
				if (patrollingData != null)
				{
					patrollingData.SetMode(PatrolMode.simple, pointChooser);
				}
			}
			this.BossToFollow.RemoveFollower(this.BotOwner_0);
			this.BossToFollow = null;
			return true;
		}
		return false;
	}

	// Token: 0x04000D40 RID: 3392
	[NonSerialized]
	public PatrolDataFollower PatrolDataFollower_1;

	// Token: 0x04000D41 RID: 3393
	[NonSerialized]
	public BotFollowerFight BotFollowerFight_1;
}
