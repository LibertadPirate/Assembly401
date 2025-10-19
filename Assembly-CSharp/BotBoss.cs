using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using UnityEngine;

// Token: 0x02000268 RID: 616
public class BotBoss : GClass429, IBossToFollow
{
	// Token: 0x06001025 RID: 4133 RVA: 0x00180616 File Offset: 0x0017E816
	public static bool IsFollowerSuitableForBoss(WildSpawnType follower, WildSpawnType boss)
	{
		return BotSettingsRepoClass.IsSuitable(boss, follower);
	}

	// Token: 0x14000023 RID: 35
	// (add) Token: 0x06001026 RID: 4134 RVA: 0x002A9080 File Offset: 0x002A7280
	// (remove) Token: 0x06001027 RID: 4135 RVA: 0x002A90B8 File Offset: 0x002A72B8
	public event Action<BotOwner, List<BotOwner>> OnBossDead;

	// Token: 0x14000024 RID: 36
	// (add) Token: 0x06001028 RID: 4136 RVA: 0x002A90F0 File Offset: 0x002A72F0
	// (remove) Token: 0x06001029 RID: 4137 RVA: 0x002A9128 File Offset: 0x002A7328
	public event Action<BotOwner> OnBecomeBoss;

	// Token: 0x14000025 RID: 37
	// (add) Token: 0x0600102A RID: 4138 RVA: 0x002A9160 File Offset: 0x002A7360
	// (remove) Token: 0x0600102B RID: 4139 RVA: 0x002A9198 File Offset: 0x002A7398
	public event Action<BotOwner, FollowerStatusChange> OnFollowerStatusChange;

	// Token: 0x170003BF RID: 959
	// (get) Token: 0x0600102C RID: 4140 RVA: 0x0018061F File Offset: 0x0017E81F
	// (set) Token: 0x0600102D RID: 4141 RVA: 0x00180627 File Offset: 0x0017E827
	public bool IamBoss { get; set; }

	// Token: 0x170003C0 RID: 960
	// (get) Token: 0x0600102E RID: 4142 RVA: 0x00180630 File Offset: 0x0017E830
	public bool AllowRequestSelf
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.ALLOW_REQUEST_SELF;
		}
	}

	// Token: 0x170003C1 RID: 961
	// (get) Token: 0x0600102F RID: 4143 RVA: 0x0018064C File Offset: 0x0017E84C
	// (set) Token: 0x06001030 RID: 4144 RVA: 0x00180654 File Offset: 0x0017E854
	public ABossLogic BossLogic { get; set; }

	// Token: 0x170003C2 RID: 962
	// (get) Token: 0x06001031 RID: 4145 RVA: 0x0018065D File Offset: 0x0017E85D
	// (set) Token: 0x06001032 RID: 4146 RVA: 0x00180665 File Offset: 0x0017E865
	public bool NeedProtection { get; set; } = true;

	// Token: 0x170003C3 RID: 963
	// (get) Token: 0x06001033 RID: 4147 RVA: 0x0018066E File Offset: 0x0017E86E
	public PatrollingData PatrollingData
	{
		get
		{
			return this.BotOwner_0.PatrollingData;
		}
	}

	// Token: 0x170003C4 RID: 964
	// (get) Token: 0x06001034 RID: 4148 RVA: 0x0018067B File Offset: 0x0017E87B
	public bool IsAI
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170003C5 RID: 965
	// (get) Token: 0x06001035 RID: 4149 RVA: 0x0018067E File Offset: 0x0017E87E
	public BotOwner Owner
	{
		get
		{
			return this.BotOwner_0;
		}
	}

	// Token: 0x170003C6 RID: 966
	// (get) Token: 0x06001036 RID: 4150 RVA: 0x00180686 File Offset: 0x0017E886
	public Vector3 PositionOrTargetCover
	{
		get
		{
			if (this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint != null)
			{
				return this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint.Position;
			}
			return this.BotOwner_0.Position;
		}
	}

	// Token: 0x170003C7 RID: 967
	// (get) Token: 0x06001037 RID: 4151 RVA: 0x001806C5 File Offset: 0x0017E8C5
	public Vector3 PositionIfInCover
	{
		get
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint.Position;
			}
			return this.BotOwner_0.Position;
		}
	}

	// Token: 0x170003C8 RID: 968
	// (get) Token: 0x06001038 RID: 4152 RVA: 0x001806FF File Offset: 0x0017E8FF
	public Vector3 Position
	{
		get
		{
			return this.BotOwner_0.Position;
		}
	}

	// Token: 0x170003C9 RID: 969
	// (get) Token: 0x06001039 RID: 4153 RVA: 0x0018070C File Offset: 0x0017E90C
	public float MoveSpeed
	{
		get
		{
			return this.BotOwner_0.Mover.DestMoveSpeed;
		}
	}

	// Token: 0x170003CA RID: 970
	// (get) Token: 0x0600103A RID: 4154 RVA: 0x0018071E File Offset: 0x0017E91E
	public List<string> DebugInfoFollower
	{
		get
		{
			return this.Followers_1.DebugInfo();
		}
	}

	// Token: 0x170003CB RID: 971
	// (get) Token: 0x0600103B RID: 4155 RVA: 0x0018072B File Offset: 0x0017E92B
	public List<BotOwner> Followers
	{
		get
		{
			return this.Followers_1.Followers;
		}
	}

	// Token: 0x170003CC RID: 972
	// (get) Token: 0x0600103C RID: 4156 RVA: 0x00180738 File Offset: 0x0017E938
	public int FollowersTargetCount
	{
		get
		{
			return this.Followers_1.TargetFollowersCount;
		}
	}

	// Token: 0x170003CD RID: 973
	// (get) Token: 0x0600103D RID: 4157 RVA: 0x00180745 File Offset: 0x0017E945
	public bool IsAlive
	{
		get
		{
			return this.BotOwner_0.HealthController.IsAlive;
		}
	}

	// Token: 0x170003CE RID: 974
	// (get) Token: 0x0600103E RID: 4158 RVA: 0x00180757 File Offset: 0x0017E957
	public int Id
	{
		get
		{
			return this.BotOwner_0.Id;
		}
	}

	// Token: 0x170003CF RID: 975
	// (get) Token: 0x0600103F RID: 4159 RVA: 0x00180764 File Offset: 0x0017E964
	public int TargetFollowersCount
	{
		get
		{
			return this.Followers_1.TargetFollowersCount;
		}
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x002A91D0 File Offset: 0x002A73D0
	public BotBoss(BotOwner owner) : base(owner)
	{
		WildSpawnType role = this.BotOwner_0.Profile.Info.Settings.Role;
		if (role != WildSpawnType.bossTest)
		{
			if (role != WildSpawnType.bossGluhar)
			{
				this.Followers_1 = new GClass456(this.BotOwner_0);
				return;
			}
		}
		this.Followers_1 = new GClass457(this.BotOwner_0);
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x00180771 File Offset: 0x0017E971
	public PatrolPoint GetPatrolPosByIndex(int botFollowerIndex)
	{
		if (this.PatrollingData.CurPatrolPoint != null)
		{
			return this.PatrollingData.CurPatrolPoint.TargetPoint.GetSubPoint(botFollowerIndex);
		}
		return null;
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x00180798 File Offset: 0x0017E998
	public ABossLogic GetBossLogic()
	{
		return this.BotOwner_0.Boss.BossLogic;
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x001807AA File Offset: 0x0017E9AA
	public void ManualUpdate()
	{
		if (this.IamBoss)
		{
			this.Followers_1.CheckFollowers();
			this.BossLogic.BossLogicUpdate();
		}
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x001807CA File Offset: 0x0017E9CA
	public IPlayer Player()
	{
		return this.BotOwner_0;
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x001807D2 File Offset: 0x0017E9D2
	public EnemyInfo CurEnemy()
	{
		return this.BotOwner_0.Memory.GoalEnemy;
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x002A9234 File Offset: 0x002A7434
	public BotOwner GetFirstFollower(bool withGrenade)
	{
		for (int i = 0; i < this.Followers_1.Followers.Count; i++)
		{
			BotOwner botOwner = this.Followers_1.Followers[i];
			if (botOwner.HealthController.IsAlive && (!withGrenade || botOwner.WeaponManager.Grenades.HaveGrenade))
			{
				return botOwner;
			}
		}
		return null;
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x002A9294 File Offset: 0x002A7494
	public void SetBoss(int followersCount)
	{
		this.method_0();
		this.Followers_1.SetTargetFollowersCount(followersCount);
		this.IamBoss = true;
		this.Followers_1.UpdateFollowers();
		this.method_1();
		Action<BotOwner> onBecomeBoss = this.OnBecomeBoss;
		if (onBecomeBoss == null)
		{
			return;
		}
		onBecomeBoss(this.BotOwner_0);
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x001807E4 File Offset: 0x0017E9E4
	public bool HaveFollowers()
	{
		return this.Followers_1.Followers.Any<BotOwner>();
	}

	// Token: 0x06001049 RID: 4169 RVA: 0x001807F6 File Offset: 0x0017E9F6
	public void RemoveFollower(BotOwner botFollower)
	{
		this.Followers_1.Remove(botFollower);
		Action<BotOwner, FollowerStatusChange> onFollowerStatusChange = this.OnFollowerStatusChange;
		if (onFollowerStatusChange == null)
		{
			return;
		}
		onFollowerStatusChange(botFollower, FollowerStatusChange.Remove);
	}

	// Token: 0x0600104A RID: 4170 RVA: 0x00180816 File Offset: 0x0017EA16
	public bool IsMe(IPlayer player)
	{
		return false;
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x00180819 File Offset: 0x0017EA19
	public void DeletePlayer(Player getPlayer)
	{
		if (this.IamBoss)
		{
			this.BotOwner_0.BotsGroup.BotGroupWarnData.PlayerDead(getPlayer);
		}
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x002A92E4 File Offset: 0x002A74E4
	public bool OfferSelf(BotOwner offer)
	{
		if (this.Followers_1.Followers.Count >= this.Followers_1.TargetFollowersCount)
		{
			return false;
		}
		if (!BotBoss.IsFollowerSuitableForBoss(offer.Profile.Info.Settings.Role, this.BotOwner_0.Profile.Info.Settings.Role))
		{
			return false;
		}
		if (!offer.BotFollower.HaveBoss && !offer.Boss.IamBoss)
		{
			this.Followers_1.AddFollower(offer);
			Action<BotOwner, FollowerStatusChange> onFollowerStatusChange = this.OnFollowerStatusChange;
			if (onFollowerStatusChange != null)
			{
				onFollowerStatusChange(offer, FollowerStatusChange.Add);
			}
			offer.BotFollower.SetToFollow(this, this.Followers_1.Followers.Count - 1, false);
		}
		return true;
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x002A93A4 File Offset: 0x002A75A4
	public void method_0()
	{
		switch (this.BotOwner_0.Profile.Info.Settings.Role)
		{
		case WildSpawnType.bossTest:
		case WildSpawnType.gifter:
			this.BossLogic = new GClass452(this.BotOwner_0, this);
			goto IL_360;
		case WildSpawnType.bossBully:
			this.BossLogic = new GClass432(this.BotOwner_0, this);
			goto IL_360;
		case WildSpawnType.followerTest:
		case WildSpawnType.followerBully:
		case WildSpawnType.pmcBot:
		case WildSpawnType.assaultGroup:
		case WildSpawnType.exUsec:
		case WildSpawnType.arenaFighter:
		case WildSpawnType.arenaFighterEvent:
		case WildSpawnType.crazyAssaultEvent:
		case WildSpawnType.shooterBTR:
		case WildSpawnType.peacemaker:
		case WildSpawnType.pmcBEAR:
		case WildSpawnType.pmcUSEC:
		case WildSpawnType.skier:
		case WildSpawnType.infectedAssault:
		case WildSpawnType.infectedPmc:
		case WildSpawnType.infectedCivil:
		case WildSpawnType.infectedLaborant:
			this.BossLogic = new GClass433(this.BotOwner_0, this);
			goto IL_360;
		case WildSpawnType.bossKilla:
		case WildSpawnType.cursedAssault:
		case WildSpawnType.bossKillaAgro:
			this.BossLogic = new GClass436(this.BotOwner_0, this);
			goto IL_360;
		case WildSpawnType.bossKojaniy:
		case WildSpawnType.followerKojaniy:
			this.BossLogic = new GClass446(this.BotOwner_0, this);
			this.NeedProtection = false;
			goto IL_360;
		case WildSpawnType.bossGluhar:
			this.BossLogic = new GClass435(this.BotOwner_0, this);
			this.NeedProtection = true;
			goto IL_360;
		case WildSpawnType.bossSanitar:
			this.BossLogic = new BossLogicClass(this.BotOwner_0, this);
			goto IL_360;
		case WildSpawnType.sectantPriest:
			this.BossLogic = new GClass448(this.BotOwner_0, this);
			this.NeedProtection = false;
			goto IL_360;
		case WildSpawnType.bossTagilla:
		case WildSpawnType.infectedTagilla:
			this.BossLogic = new GClass437(this.BotOwner_0, this);
			goto IL_360;
		case WildSpawnType.bossKnight:
			this.BossLogic = new GClass440(this.BotOwner_0, this);
			this.NeedProtection = false;
			goto IL_360;
		case WildSpawnType.bossZryachiy:
		case WildSpawnType.followerZryachiy:
			this.BossLogic = new ZyriachyBossLogicClass(this.BotOwner_0, this);
			this.NeedProtection = false;
			goto IL_360;
		case WildSpawnType.bossBoar:
			this.BossLogic = new GClass430(this.BotOwner_0, this);
			this.NeedProtection = false;
			goto IL_360;
		case WildSpawnType.bossBoarSniper:
			this.BossLogic = new GClass431(this.BotOwner_0, this);
			this.NeedProtection = false;
			goto IL_360;
		case WildSpawnType.peacefullZryachiyEvent:
			this.BossLogic = new GClass450(this.BotOwner_0, this);
			goto IL_360;
		case WildSpawnType.sectactPriestEvent:
			this.BossLogic = new GClass444(this.BotOwner_0, this);
			goto IL_360;
		case WildSpawnType.ravangeZryachiyEvent:
			this.BossLogic = new GClass451(this.BotOwner_0, this);
			goto IL_360;
		case WildSpawnType.bossKolontay:
			this.BossLogic = new GClass441(this.BotOwner_0, this);
			this.NeedProtection = false;
			goto IL_360;
		case WildSpawnType.bossPartisan:
			this.BossLogic = new GClass442(this.BotOwner_0, this);
			this.NeedProtection = false;
			goto IL_360;
		case WildSpawnType.sectantPredvestnik:
			this.BossLogic = new GClass447(this.BotOwner_0, this);
			this.NeedProtection = false;
			goto IL_360;
		case WildSpawnType.bossTagillaAgro:
			this.BossLogic = new GClass438(this.BotOwner_0, this);
			goto IL_360;
		case WildSpawnType.tagillaHelperAgro:
			this.BossLogic = new GClass434(this.BotOwner_0, this);
			this.NeedProtection = false;
			goto IL_360;
		}
		this.BossLogic = new GClass433(this.BotOwner_0, this);
		IL_360:
		this.BossLogic.Activate();
		this.BotOwner_0.BotsGroup.BossAppear(this.BotOwner_0);
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x00180839 File Offset: 0x0017EA39
	public void method_1()
	{
		this.BossLogic.SetPatrolMode();
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x002A9734 File Offset: 0x002A7934
	public void Dispose()
	{
		this.OnBecomeBoss = null;
		this.OnFollowerStatusChange = null;
		if (this.IamBoss)
		{
			this.BossLogic.Dispose();
			List<BotOwner> arg = this.Followers_1.Followers.ToList<BotOwner>();
			BotOwner[] array = this.Followers_1.Followers.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].BotFollower.Dispose();
			}
			Action<BotOwner, List<BotOwner>> onBossDead = this.OnBossDead;
			if (onBossDead != null)
			{
				onBossDead(this.BotOwner_0, arg);
			}
			this.OnBossDead = null;
			this.Followers_1.Dispose();
			this.Followers_1.Clear();
		}
	}

	// Token: 0x04000D38 RID: 3384
	[NonSerialized]
	public GClass456 Followers_1;

	// Token: 0x04000D39 RID: 3385
	[NonSerialized]
	public GInterface10 PatrolMove;
}
