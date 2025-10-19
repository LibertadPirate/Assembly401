using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Game.Spawning;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000264 RID: 612
public class ZyriachyBossLogicClass : ABossLogic
{
	// Token: 0x170003BE RID: 958
	// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x0018046A File Offset: 0x0017E66A
	// (set) Token: 0x06000FF9 RID: 4089 RVA: 0x00180472 File Offset: 0x0017E672
	public bool IsManyEnemy { get; set; }

	// Token: 0x06000FFA RID: 4090 RVA: 0x0018047B File Offset: 0x0017E67B
	public ZyriachyBossLogicClass(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x001804B1 File Offset: 0x0017E6B1
	public override void SetPatrolMode()
	{
	}

	// Token: 0x06000FFC RID: 4092 RVA: 0x002A856C File Offset: 0x002A676C
	public override void Activate()
	{
		this.Float_1 = Time.time + 5f;
		List<AIPlaceInfo> places = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places;
		this.BotOwner_0.GetPlayer.BeingHitAction += this.method_2;
		this.BotOwner_0.GetPlayer.OnPlayerDead += this.method_17;
		Singleton<BotEventHandler>.Instance.OnSoundPlayed += this.method_1;
		Singleton<BotEventHandler>.Instance.OnBeingHit += this.method_0;
		foreach (BotOwner follower in this.BotOwner_0.Boss.Followers)
		{
			this.method_8(follower);
		}
		foreach (AIPlaceInfo aiplaceInfo in places)
		{
			AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoLogicZryachiy;
			if (aiplaceInfoLogicZryachiy != null && aiplaceInfoLogicZryachiy.ControllableZone)
			{
				this.AiplaceInfo_0 = aiplaceInfo;
				break;
			}
		}
		if (this.AiplaceInfo_0 == null)
		{
			Debug.LogError("Zryachiy don't have controllable zone FIX it. Create aiplace with AIPlaceInfoLogicZryachiy");
		}
		else
		{
			this.AiplaceInfo_0.OnPlayerEnter += this.method_13;
			this.AiplaceInfo_0.OnPlayerExit += this.method_12;
		}
		this.BotOwner_0.Boss.OnFollowerStatusChange += this.method_7;
	}

	// Token: 0x06000FFD RID: 4093 RVA: 0x002A8728 File Offset: 0x002A6928
	public void AddEnemy(IPlayer person, EBotEnemyCause cause = EBotEnemyCause.zryachiyLogic)
	{
		this.HashSet_1.Add(person.Id);
		this.BotOwner_0.BotsGroup.AddEnemy(person, cause);
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			EnemyInfo enemyInfo;
			if (this.BotOwner_0.BotsGroup.Member(i).EnemiesController.EnemyInfos.TryGetValue(person, out enemyInfo))
			{
				GClass541 gclass = enemyInfo as GClass541;
				if (gclass != null)
				{
					gclass.SetGetHitFrom();
				}
			}
		}
	}

	// Token: 0x06000FFE RID: 4094 RVA: 0x002A87AC File Offset: 0x002A69AC
	public override void BossLogicUpdate()
	{
		if (this.Float_1 > Time.time)
		{
			return;
		}
		float num = 3f;
		this.Float_1 = Time.time + num;
		foreach (BotOwner closestBot in this.BotOwner_0.Boss.Followers)
		{
			foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.BotOwner_0.BotsGroup.Neutrals)
			{
				this.method_18(keyValuePair.Key, closestBot);
			}
		}
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair2 in this.BotOwner_0.BotsGroup.Neutrals)
		{
			this.method_18(keyValuePair2.Key, this.BotOwner_0);
		}
	}

	// Token: 0x06000FFF RID: 4095 RVA: 0x002A88D4 File Offset: 0x002A6AD4
	public bool IsEnemyNow(IPlayer person)
	{
		if (this.HashSet_1.Contains(person.Id))
		{
			return true;
		}
		if (this.method_6(person))
		{
			IPlayersCollection instance = Singleton<GameWorld>.Instance;
			IPlayer[] array = instance.GroupPlayers(person.GroupId, null).ToArray<IPlayer>();
			if (array.Length != 0)
			{
				foreach (IPlayer player in array)
				{
					if (!this.method_6(player))
					{
						return true;
					}
				}
			}
			this.method_10(person, instance);
			return false;
		}
		return true;
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x001804B3 File Offset: 0x0017E6B3
	public bool HaveHitFrom(int personId)
	{
		return this.HashSet_1.Contains(personId);
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x001804C1 File Offset: 0x0017E6C1
	public bool IsMeAttackFirst(int playerId)
	{
		return this.HashSet_2.Contains(playerId);
	}

	// Token: 0x06001002 RID: 4098 RVA: 0x001804CF File Offset: 0x0017E6CF
	public void MarkEnemyAsFirstAttacker(int personId)
	{
		this.HashSet_2.Add(personId);
	}

	// Token: 0x06001003 RID: 4099 RVA: 0x002A894C File Offset: 0x002A6B4C
	public void method_0(DamageInfoStruct damageinfo, Player victim)
	{
		if (damageinfo.Player == null)
		{
			return;
		}
		IPlayer iPlayer = damageinfo.Player.iPlayer;
		if (iPlayer != null)
		{
			if (this.HashSet_1.Contains(iPlayer.Id))
			{
				return;
			}
			foreach (AIPlaceInfo aiplaceInfo in iPlayer.AIData.CurrentZones)
			{
				AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoLogicZryachiy;
				if (aiplaceInfoLogicZryachiy != null && aiplaceInfoLogicZryachiy.CloseZone && this.HashSet_1.Contains(victim.Id))
				{
					this.HashSet_1.Add(iPlayer.Id);
					this.BotOwner_0.BotsGroup.AddEnemy(iPlayer, EBotEnemyCause.zryachiyLogic);
					break;
				}
			}
		}
	}

	// Token: 0x06001004 RID: 4100 RVA: 0x002A8A1C File Offset: 0x002A6C1C
	public void method_1(IPlayer player, Vector3 position, float power, AISoundType type)
	{
		if (type - AISoundType.silencedGun <= 1)
		{
			IFirearmHandsController firearmHandsController = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId).HandsController as IFirearmHandsController;
			if (firearmHandsController != null && firearmHandsController.Item.IsGrenadeLauncher)
			{
				Vector3 v = this.BotOwner_0.Position - player.Position;
				if (v.magnitude > 600f)
				{
					return;
				}
				if (GClass855.IsAngLessNormalized(GClass855.NormalizeFastSelf(v), GClass855.NormalizeFastSelf(player.LookDirection), 0.9396926f))
				{
					this.HashSet_1.Add(player.Id);
					this.BotOwner_0.BotsGroup.AddEnemy(player, EBotEnemyCause.zryachiyLogic);
					EnemyInfo enemyInfo;
					if (this.BotOwner_0.EnemiesController.EnemyInfos.TryGetValue(player, out enemyInfo))
					{
						GClass541 gclass = enemyInfo as GClass541;
						if (gclass != null)
						{
							gclass.SetGetHitFrom();
						}
					}
				}
			}
		}
	}

	// Token: 0x06001005 RID: 4101 RVA: 0x001804DE File Offset: 0x0017E6DE
	public void method_2(DamageInfoStruct damage, EBodyPart arg2, float arg3)
	{
		this.method_3(damage);
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x002A8AF8 File Offset: 0x002A6CF8
	public void method_3(DamageInfoStruct damageinfo)
	{
		IPlayerOwner player = damageinfo.Player;
		if (player == null)
		{
			return;
		}
		if (this.HashSet_1.Add(player.iPlayer.Id))
		{
			this.method_4(player.iPlayer);
			IPlayer[] groupPlayersToENemies = Singleton<GameWorld>.Instance.GroupPlayers(player.iPlayer.GroupId, null).ToArray<IPlayer>();
			this.method_11(groupPlayersToENemies);
		}
	}

	// Token: 0x06001007 RID: 4103 RVA: 0x002A8B58 File Offset: 0x002A6D58
	public void method_4(IPlayer aggressor)
	{
		if (aggressor.IsAI)
		{
			return;
		}
		this.HashSet_1.Add(aggressor.Id);
		this.BotOwner_0.BotsGroup.AddEnemy(aggressor, EBotEnemyCause.zryachiyLogic);
		EnemyInfo enemyInfo;
		if (this.BotOwner_0.EnemiesController.EnemyInfos.TryGetValue(aggressor, out enemyInfo))
		{
			GClass541 gclass = enemyInfo as GClass541;
			if (gclass != null)
			{
				gclass.SetGetHitFrom();
			}
		}
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x001804E7 File Offset: 0x0017E6E7
	public void method_5(DamageInfoStruct damage, EBodyPart part, float val)
	{
		this.method_3(damage);
	}

	// Token: 0x06001009 RID: 4105 RVA: 0x002A8BC0 File Offset: 0x002A6DC0
	public bool method_6(IPlayer player)
	{
		RadioTransmitterRecodableComponent radioTransmitterRecodableComponent = player.FindRadioTransmitter();
		return radioTransmitterRecodableComponent != null && radioTransmitterRecodableComponent.Handler.Status == RadioTransmitterStatus.Green;
	}

	// Token: 0x0600100A RID: 4106 RVA: 0x002A8BE8 File Offset: 0x002A6DE8
	public void method_7(BotOwner follower, FollowerStatusChange st)
	{
		if (st == FollowerStatusChange.Add)
		{
			this.method_8(follower);
			return;
		}
		if (st != FollowerStatusChange.Remove)
		{
			return;
		}
		follower.GetPlayer.BeingHitAction -= this.method_5;
		follower.GetPlayer.OnPlayerDead -= this.method_15;
		this.method_9();
	}

	// Token: 0x0600100B RID: 4107 RVA: 0x001804F0 File Offset: 0x0017E6F0
	public void method_8(BotOwner follower)
	{
		follower.GetPlayer.BeingHitAction += this.method_5;
		follower.GetPlayer.OnPlayerDead += this.method_15;
	}

	// Token: 0x0600100C RID: 4108 RVA: 0x002A8C3C File Offset: 0x002A6E3C
	public void method_9()
	{
		if (this.Int_0 >= 3)
		{
			return;
		}
		this.Int_0++;
		this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 5f, new Action(this.method_19));
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x002A8C8C File Offset: 0x002A6E8C
	public void method_10(IPlayer person, IPlayersCollection playersCollection)
	{
		ZyriachyBossLogicClass.Class177 @class = new ZyriachyBossLogicClass.Class177();
		@class.ZyriachyBossLogicClass = this;
		@class.playersCollection = playersCollection;
		@class.person = person;
		@class.player = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(@class.person.ProfileId);
		@class.trRec = @class.player.RecodableItemsHandler.GetRecodableComponent<RadioTransmitterRecodableComponent>();
		if (@class.trRec != null && @class.trRec.Handler != null)
		{
			@class.trRec.Handler.OnStatusChanged += @class.method_0;
			return;
		}
	}

	// Token: 0x0600100E RID: 4110 RVA: 0x002A8D18 File Offset: 0x002A6F18
	public void method_11(IPlayer[] groupPlayersToENemies)
	{
		if (!GClass398.Instance.IsTraceEnable() || groupPlayersToENemies == null)
		{
		}
		if (groupPlayersToENemies != null)
		{
			foreach (IPlayer player in groupPlayersToENemies)
			{
				this.method_4(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId));
			}
		}
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x00180520 File Offset: 0x0017E720
	public void method_12(Player obj)
	{
		if (this.BotOwner_0.EnemiesController.IsEnemy(obj))
		{
			this.method_14();
		}
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x0018053B File Offset: 0x0017E73B
	public void method_13(Player obj)
	{
		if (this.BotOwner_0.EnemiesController.IsEnemy(obj))
		{
			this.method_14();
		}
	}

	// Token: 0x06001011 RID: 4113 RVA: 0x002A8D64 File Offset: 0x002A6F64
	public void method_14()
	{
		int count = this.AiplaceInfo_0.GetCount(new Func<Player, bool>(this.method_20));
		this.IsManyEnemy = (count > 1);
	}

	// Token: 0x06001012 RID: 4114 RVA: 0x00180556 File Offset: 0x0017E756
	public void method_15(Player player, IPlayer lastaggressor, DamageInfoStruct damageinfo, EBodyPart part)
	{
		this.method_16(player, lastaggressor, damageinfo, part);
	}

	// Token: 0x06001013 RID: 4115 RVA: 0x00180563 File Offset: 0x0017E763
	public void method_16(Player player, IPlayer lastaggressor, DamageInfoStruct damageinfo, EBodyPart part)
	{
		if (damageinfo.Player == null)
		{
			return;
		}
		this.method_3(damageinfo);
	}

	// Token: 0x06001014 RID: 4116 RVA: 0x00180575 File Offset: 0x0017E775
	public void method_17(Player player, IPlayer lastaggressor, DamageInfoStruct damageinfo, EBodyPart part)
	{
		this.method_16(player, lastaggressor, damageinfo, part);
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x002A8D94 File Offset: 0x002A6F94
	public override void Dispose()
	{
		Singleton<BotEventHandler>.Instance.OnBeingHit -= this.method_0;
		Singleton<BotEventHandler>.Instance.OnSoundPlayed -= this.method_1;
		this.BotOwner_0.Boss.OnFollowerStatusChange -= this.method_7;
		this.AiplaceInfo_0.OnPlayerEnter -= this.method_13;
		this.AiplaceInfo_0.OnPlayerExit -= this.method_12;
		this.BotOwner_0.GetPlayer.BeingHitAction -= this.method_2;
		this.BotOwner_0.GetPlayer.OnPlayerDead -= this.method_17;
		foreach (BotOwner botOwner in this.BotOwner_0.Boss.Followers)
		{
			botOwner.GetPlayer.BeingHitAction -= this.method_5;
			botOwner.GetPlayer.OnPlayerDead -= this.method_15;
		}
	}

	// Token: 0x06001016 RID: 4118 RVA: 0x002A8EC8 File Offset: 0x002A70C8
	[CompilerGenerated]
	public void method_18(IPlayer info, BotOwner closestBot)
	{
		if ((closestBot.Position - info.Position).sqrMagnitude < this.Float_2)
		{
			this.AddEnemy(info, EBotEnemyCause.zryachiyLogic);
		}
	}

	// Token: 0x06001017 RID: 4119 RVA: 0x002A8F00 File Offset: 0x002A7100
	[CompilerGenerated]
	public void method_19()
	{
		BotWaveDataClass botWaveDataClass = new BotWaveDataClass();
		botWaveDataClass.BotsCount = 1;
		botWaveDataClass.Difficulty = BotDifficulty.normal;
		botWaveDataClass.SpawnAreaName = this.BotOwner_0.BotsGroup.BotZone.name;
		botWaveDataClass.Time = 61f;
		botWaveDataClass.IsPlayers = false;
		botWaveDataClass.WildSpawnType = WildSpawnType.followerZryachiy;
		botWaveDataClass.Side = EPlayerSide.Savage;
		botWaveDataClass.WithCheckMinMax = false;
		this.BotOwner_0.BotsGroup.BotGame.BotsController.BotSpawner.ActivateBotsByWave(botWaveDataClass).HandleExceptions();
	}

	// Token: 0x06001018 RID: 4120 RVA: 0x00180582 File Offset: 0x0017E782
	[CompilerGenerated]
	public bool method_20(Player player)
	{
		return this.BotOwner_0.EnemiesController.IsEnemy(player);
	}

	// Token: 0x04000D2B RID: 3371
	public const int MAX_RESPAWNS = 3;

	// Token: 0x04000D2C RID: 3372
	[NonSerialized]
	public const float Float_0 = 600f;

	// Token: 0x04000D2D RID: 3373
	[NonSerialized]
	public AIPlaceInfo AiplaceInfo_0;

	// Token: 0x04000D2E RID: 3374
	[NonSerialized]
	public HashSet<IPlayer> HashSet_0 = new HashSet<IPlayer>();

	// Token: 0x04000D2F RID: 3375
	[NonSerialized]
	public int Int_0;

	// Token: 0x04000D30 RID: 3376
	[NonSerialized]
	public HashSet<int> HashSet_1 = new HashSet<int>();

	// Token: 0x04000D31 RID: 3377
	[NonSerialized]
	public HashSet<int> HashSet_2 = new HashSet<int>();

	// Token: 0x04000D32 RID: 3378
	[NonSerialized]
	public float Float_1;

	// Token: 0x04000D33 RID: 3379
	[NonSerialized]
	public float Float_2 = 49f;

	// Token: 0x04000D34 RID: 3380
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002264 RID: 8804
	[CompilerGenerated]
	public class Class177
	{
		// Token: 0x06010E31 RID: 69169 RVA: 0x00644E8C File Offset: 0x0064308C
		public void method_0(Player obj)
		{
			if (!this.ZyriachyBossLogicClass.method_6(this.player))
			{
				this.trRec.Handler.OnStatusChanged -= this.method_0;
				IPlayer[] groupPlayersToENemies = this.playersCollection.GroupPlayers(this.person.GroupId, null).ToArray<IPlayer>();
				this.ZyriachyBossLogicClass.method_11(groupPlayersToENemies);
				this.ZyriachyBossLogicClass.method_4(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.person.ProfileId));
			}
		}

		// Token: 0x0400D08E RID: 53390
		public ZyriachyBossLogicClass ZyriachyBossLogicClass;

		// Token: 0x0400D08F RID: 53391
		public Player player;

		// Token: 0x0400D090 RID: 53392
		public RadioTransmitterRecodableComponent trRec;

		// Token: 0x0400D091 RID: 53393
		public IPlayersCollection playersCollection;

		// Token: 0x0400D092 RID: 53394
		public IPlayer person;
	}
}
