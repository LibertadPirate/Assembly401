using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Counters;
using EFT.Game.Spawning;
using EFT.HealthSystem;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000461 RID: 1121
public class BotsGroup
{
	// Token: 0x170005D2 RID: 1490
	// (get) Token: 0x06002450 RID: 9296 RVA: 0x0018F180 File Offset: 0x0018D380
	// (set) Token: 0x06002451 RID: 9297 RVA: 0x0018F188 File Offset: 0x0018D388
	public bool Locked { get; set; }

	// Token: 0x170005D3 RID: 1491
	// (get) Token: 0x06002452 RID: 9298 RVA: 0x0018F191 File Offset: 0x0018D391
	public BotGlobalsMindSettings InitialBotMindSettings
	{
		get
		{
			return this.InitialBotMindSettings_1;
		}
	}

	// Token: 0x1400004C RID: 76
	// (add) Token: 0x06002453 RID: 9299 RVA: 0x00308D48 File Offset: 0x00306F48
	// (remove) Token: 0x06002454 RID: 9300 RVA: 0x00308D80 File Offset: 0x00306F80
	public event Action<IPlayer, EBotEnemyCause> OnEnemyAdd;

	// Token: 0x1400004D RID: 77
	// (add) Token: 0x06002455 RID: 9301 RVA: 0x00308DB8 File Offset: 0x00306FB8
	// (remove) Token: 0x06002456 RID: 9302 RVA: 0x00308DF0 File Offset: 0x00306FF0
	public event Action<IPlayer> OnEnemyRemove;

	// Token: 0x1400004E RID: 78
	// (add) Token: 0x06002457 RID: 9303 RVA: 0x00308E28 File Offset: 0x00307028
	// (remove) Token: 0x06002458 RID: 9304 RVA: 0x00308E60 File Offset: 0x00307060
	public event Action<IPlayer> OnAddNeutral;

	// Token: 0x1400004F RID: 79
	// (add) Token: 0x06002459 RID: 9305 RVA: 0x00308E98 File Offset: 0x00307098
	// (remove) Token: 0x0600245A RID: 9306 RVA: 0x00308ED0 File Offset: 0x003070D0
	public event GDelegate6 OnReportEnemy;

	// Token: 0x14000050 RID: 80
	// (add) Token: 0x0600245B RID: 9307 RVA: 0x00308F08 File Offset: 0x00307108
	// (remove) Token: 0x0600245C RID: 9308 RVA: 0x00308F40 File Offset: 0x00307140
	public event Action<BotOwner> OnBossSetted;

	// Token: 0x14000051 RID: 81
	// (add) Token: 0x0600245D RID: 9309 RVA: 0x00308F78 File Offset: 0x00307178
	// (remove) Token: 0x0600245E RID: 9310 RVA: 0x00308FB0 File Offset: 0x003071B0
	public event Action<BotOwner> OnMemberRemove;

	// Token: 0x14000052 RID: 82
	// (add) Token: 0x0600245F RID: 9311 RVA: 0x00308FE8 File Offset: 0x003071E8
	// (remove) Token: 0x06002460 RID: 9312 RVA: 0x00309020 File Offset: 0x00307220
	public event Action<BotOwner> OnMemberAdd;

	// Token: 0x170005D4 RID: 1492
	// (get) Token: 0x06002461 RID: 9313 RVA: 0x0018F199 File Offset: 0x0018D399
	public WildSpawnType InitialBotType { get; }

	// Token: 0x170005D5 RID: 1493
	// (get) Token: 0x06002462 RID: 9314 RVA: 0x0018F1A1 File Offset: 0x0018D3A1
	public BotDifficulty InitialBotDifficulty { get; }

	// Token: 0x170005D6 RID: 1494
	// (get) Token: 0x06002463 RID: 9315 RVA: 0x0018F1A9 File Offset: 0x0018D3A9
	public BotSettingsComponents InitialFileSettings { get; }

	// Token: 0x170005D7 RID: 1495
	// (get) Token: 0x06002464 RID: 9316 RVA: 0x0018F1B1 File Offset: 0x0018D3B1
	public List<IPlayer> Allies { get; } = new List<IPlayer>();

	// Token: 0x170005D8 RID: 1496
	// (get) Token: 0x06002465 RID: 9317 RVA: 0x0018F1B9 File Offset: 0x0018D3B9
	// (set) Token: 0x06002466 RID: 9318 RVA: 0x0018F1C1 File Offset: 0x0018D3C1
	public BossGroup BossGroup { get; set; }

	// Token: 0x170005D9 RID: 1497
	// (get) Token: 0x06002467 RID: 9319 RVA: 0x0018F1CA File Offset: 0x0018D3CA
	public int DangerAreasCount
	{
		get
		{
			return this.GroupDangerAreas.DangerZonesCount;
		}
	}

	// Token: 0x170005DA RID: 1498
	// (get) Token: 0x06002468 RID: 9320 RVA: 0x0018F1D7 File Offset: 0x0018D3D7
	public int AssaultGroupsCount
	{
		get
		{
			return this.GroupDangerAreas.AssaultGroupsCount;
		}
	}

	// Token: 0x170005DB RID: 1499
	// (get) Token: 0x06002469 RID: 9321 RVA: 0x0018F1E4 File Offset: 0x0018D3E4
	// (set) Token: 0x0600246A RID: 9322 RVA: 0x0018F1EC File Offset: 0x0018D3EC
	public float EnemyLastSeenTimeSence { get; set; }

	// Token: 0x170005DC RID: 1500
	// (get) Token: 0x0600246B RID: 9323 RVA: 0x0018F1F5 File Offset: 0x0018D3F5
	// (set) Token: 0x0600246C RID: 9324 RVA: 0x0018F1FD File Offset: 0x0018D3FD
	public float EnemyLastSeenTimeReal { get; set; }

	// Token: 0x170005DD RID: 1501
	// (get) Token: 0x0600246D RID: 9325 RVA: 0x0018F206 File Offset: 0x0018D406
	public BotsGroupMarkOfUnknown GroupMarkOfUnknown { get; }

	// Token: 0x170005DE RID: 1502
	// (get) Token: 0x0600246E RID: 9326 RVA: 0x0018F20E File Offset: 0x0018D40E
	public BotsGroupGrenade GroupGrenade { get; }

	// Token: 0x170005DF RID: 1503
	// (get) Token: 0x0600246F RID: 9327 RVA: 0x0018F216 File Offset: 0x0018D416
	public BotsGroupLaying GroupLaying { get; }

	// Token: 0x170005E0 RID: 1504
	// (get) Token: 0x06002470 RID: 9328 RVA: 0x0018F21E File Offset: 0x0018D41E
	public BotGroupTalk GroupTalk { get; }

	// Token: 0x170005E1 RID: 1505
	// (get) Token: 0x06002471 RID: 9329 RVA: 0x0018F226 File Offset: 0x0018D426
	// (set) Token: 0x06002472 RID: 9330 RVA: 0x0018F22E File Offset: 0x0018D42E
	public Vector3 EnemyLastSeenPositionReal { get; set; }

	// Token: 0x170005E2 RID: 1506
	// (get) Token: 0x06002473 RID: 9331 RVA: 0x0018F237 File Offset: 0x0018D437
	// (set) Token: 0x06002474 RID: 9332 RVA: 0x0018F23F File Offset: 0x0018D43F
	public Vector3 EnemyLastSeenPositionSence { get; set; }

	// Token: 0x170005E3 RID: 1507
	// (get) Token: 0x06002475 RID: 9333 RVA: 0x0018F248 File Offset: 0x0018D448
	public LastSoundsController LastSoundsController { get; }

	// Token: 0x170005E4 RID: 1508
	// (get) Token: 0x06002476 RID: 9334 RVA: 0x0018F250 File Offset: 0x0018D450
	public CoverPointMaster CoverPointMaster { get; }

	// Token: 0x170005E5 RID: 1509
	// (get) Token: 0x06002477 RID: 9335 RVA: 0x0018F258 File Offset: 0x0018D458
	public BotZone BotZone { get; }

	// Token: 0x170005E6 RID: 1510
	// (get) Token: 0x06002478 RID: 9336 RVA: 0x0018F260 File Offset: 0x0018D460
	public DeadBodiesController DeadBodiesController { get; }

	// Token: 0x170005E7 RID: 1511
	// (get) Token: 0x06002479 RID: 9337 RVA: 0x0018F268 File Offset: 0x0018D468
	// (set) Token: 0x0600247A RID: 9338 RVA: 0x0018F270 File Offset: 0x0018D470
	public BotGroupWarnData BotGroupWarnData { get; set; }

	// Token: 0x170005E8 RID: 1512
	// (get) Token: 0x0600247B RID: 9339 RVA: 0x0018F279 File Offset: 0x0018D479
	public string Name { get; }

	// Token: 0x170005E9 RID: 1513
	// (get) Token: 0x0600247C RID: 9340 RVA: 0x0018F281 File Offset: 0x0018D481
	public int Id { get; }

	// Token: 0x170005EA RID: 1514
	// (get) Token: 0x0600247D RID: 9341 RVA: 0x0018F289 File Offset: 0x0018D489
	// (set) Token: 0x0600247E RID: 9342 RVA: 0x0018F291 File Offset: 0x0018D491
	public bool IsLastPositionOld { get; set; }

	// Token: 0x170005EB RID: 1515
	// (get) Token: 0x0600247F RID: 9343 RVA: 0x0018F29A File Offset: 0x0018D49A
	public BotGroupRequestController RequestsController { get; }

	// Token: 0x170005EC RID: 1516
	// (get) Token: 0x06002480 RID: 9344 RVA: 0x0018F2A2 File Offset: 0x0018D4A2
	// (set) Token: 0x06002481 RID: 9345 RVA: 0x0018F2AA File Offset: 0x0018D4AA
	public bool ForcedAggressiveForNewPlayers { get; set; }

	// Token: 0x170005ED RID: 1517
	// (get) Token: 0x06002482 RID: 9346 RVA: 0x00309058 File Offset: 0x00307258
	public float GroupPower
	{
		get
		{
			float num = 0f;
			foreach (BotOwner botOwner in this.Members)
			{
				num += botOwner.AIData.PowerOfEquipment;
			}
			return num;
		}
	}

	// Token: 0x170005EE RID: 1518
	// (get) Token: 0x06002483 RID: 9347 RVA: 0x003090BC File Offset: 0x003072BC
	public float Single_0
	{
		get
		{
			return this.Enemies.Where(new Func<KeyValuePair<IPlayer, BotSettingsClass>, bool>(BotsGroup.Class272.class272_0.method_0)).Sum(new Func<KeyValuePair<IPlayer, BotSettingsClass>, float>(BotsGroup.Class272.class272_0.method_1));
		}
	}

	// Token: 0x170005EF RID: 1519
	// (get) Token: 0x06002484 RID: 9348 RVA: 0x0018F2B3 File Offset: 0x0018D4B3
	public int MembersCount
	{
		get
		{
			return this.Members.Count;
		}
	}

	// Token: 0x170005F0 RID: 1520
	// (get) Token: 0x06002485 RID: 9349 RVA: 0x0018F2C0 File Offset: 0x0018D4C0
	public int AllyCount
	{
		get
		{
			return this.Allies.Count;
		}
	}

	// Token: 0x170005F1 RID: 1521
	// (get) Token: 0x06002486 RID: 9350 RVA: 0x0018F2CD File Offset: 0x0018D4CD
	public List<PlaceForCheck> PlacesForCheck { get; } = new List<PlaceForCheck>(70);

	// Token: 0x170005F2 RID: 1522
	// (get) Token: 0x06002487 RID: 9351 RVA: 0x0018F2D5 File Offset: 0x0018D4D5
	// (set) Token: 0x06002488 RID: 9352 RVA: 0x0018F2DD File Offset: 0x0018D4DD
	public bool AnyBodyShootImmediately { get; set; }

	// Token: 0x170005F3 RID: 1523
	// (get) Token: 0x06002489 RID: 9353 RVA: 0x0018F2E6 File Offset: 0x0018D4E6
	// (set) Token: 0x0600248A RID: 9354 RVA: 0x0018F2EE File Offset: 0x0018D4EE
	public int TargetMembersCount { get; set; }

	// Token: 0x170005F4 RID: 1524
	// (get) Token: 0x0600248B RID: 9355 RVA: 0x0018F2F7 File Offset: 0x0018D4F7
	// (set) Token: 0x0600248C RID: 9356 RVA: 0x0018F2FF File Offset: 0x0018D4FF
	public bool IsFull { get; set; }

	// Token: 0x0600248D RID: 9357 RVA: 0x00309118 File Offset: 0x00307318
	public BotsGroup(BotZone zone, IBotGame botGame, BotOwner initialBot, List<BotOwner> enemies, DeadBodiesController deadBodiesController, List<Player> allPlayers, bool forBoss)
	{
		this.GroupTalk = new BotGroupTalk();
		this.GroupGrenade = new BotsGroupGrenade();
		this.GroupLaying = new BotsGroupLaying();
		this.CurrentEnemies = new BotCurrentEnemiesClass(this);
		this.LastSoundsController = new LastSoundsController(this);
		this.RequestsController = new BotGroupRequestController(this);
		this.GroupMarkOfUnknown = new BotsGroupMarkOfUnknown(this);
		this.DeadBodiesController = deadBodiesController;
		this.BotGroupWarnData = new BotGroupWarnData(this);
		this.InitialBot = initialBot;
		this.Id = BotsGroup.GroupsIds++;
		this.Side = initialBot.Profile.Info.Side;
		this.InitialBotType = initialBot.Profile.Info.Settings.Role;
		this.InitialBotDifficulty = initialBot.Profile.Info.Settings.BotDifficulty;
		this.InitialFileSettings = initialBot.Settings.FileSettings;
		this.BotGame = botGame;
		this.BotZone = zone;
		this.InitialBotMindSettings_1 = initialBot.Settings.FileSettings.Mind;
		this.DefWildSpawnType = initialBot.Profile.Info.Settings.Role;
		this.EnemyByGroupsPmcPlayers = initialBot.Settings.FileSettings.Mind.ENEMY_BY_GROUPS_PMC_PLAYERS;
		this.EnemyByGroupsSavagePlayers = initialBot.Settings.FileSettings.Mind.ENEMY_BY_GROUPS_SAVAGE_PLAYERS;
		foreach (Player player in allPlayers)
		{
			if (this.IsPlayerEnemy(player))
			{
				this.AddEnemy(player, EBotEnemyCause.initial);
			}
			else
			{
				this.AddNeutral(player);
			}
		}
		foreach (IPlayer player2 in this.Enemies.Keys.ToArray<IPlayer>())
		{
			this.AddEnemyGroupIfAllowed(player2.GroupId, player2.Side);
		}
		foreach (BotOwner person in enemies)
		{
			this.AddEnemy(person, EBotEnemyCause.initCauseEnemy);
		}
		this.Name = string.Format("{1} [{0}]", forBoss ? "Boss" : "Simple", zone.gameObject.name);
		this.CoverPointMaster = CoverPointMaster.Create(zone);
		StaticManager.Instance.StaticUpdate += this.method_3;
		this.method_16();
		this.GroupDangerAreas = new GClass573(zone.ZoneDangerAreas, this);
	}

	// Token: 0x0600248E RID: 9358 RVA: 0x0018F308 File Offset: 0x0018D508
	public void Lock()
	{
		this.Locked = true;
	}

	// Token: 0x0600248F RID: 9359 RVA: 0x00309428 File Offset: 0x00307628
	public bool IsPlayerEnemy(IPlayer player)
	{
		bool flag = false;
		if (player.AIData.IsAI)
		{
			WildSpawnType role = player.AIData.BotOwner.Profile.Info.Settings.Role;
			if (this.IsSuitable(role))
			{
				return false;
			}
			if (this.InitialBot.Settings.GetFriendlyBotTypes().Contains(role) || this.InitialBot.Settings.GetWarnBotTypes().Contains(role))
			{
				return false;
			}
			if (this.InitialBot.Settings.GetEnemyBotTypes().Contains(role))
			{
				flag = true;
			}
		}
		bool flag2 = false;
		if (!player.IsAI || (player.IsAI && player.AIData.BotOwner.BotsGroup != this))
		{
			flag2 = this.InitialBot.Settings.IsPlayerEnemy(player);
		}
		switch (player.Side)
		{
		case EPlayerSide.Usec:
			flag = (flag || flag2 || this.method_1(player));
			break;
		case EPlayerSide.Bear:
			flag = (flag || flag2);
			break;
		case EPlayerSide.Savage:
			flag = (flag || player.Loyalty.HostileScavs);
			if (flag2)
			{
				flag = (!this.InitialBotType.IsBoss() || player.Loyalty == null || flag || !player.Loyalty.BossNoAttack || this.InitialBotMindSettings_1.BOSS_IGNORE_LOYALTY);
			}
			break;
		}
		if (!player.IsAI && this.InitialBotMindSettings_1.CHECK_MARK_OF_UNKNOWS)
		{
			EPlayerSide side = player.Side;
			if (side - EPlayerSide.Usec <= 1 && this.GroupMarkOfUnknown.HasMarkOfUnknown(player))
			{
				flag = false;
			}
		}
		return flag;
	}

	// Token: 0x06002490 RID: 9360 RVA: 0x0018F311 File Offset: 0x0018D511
	public bool IsAlly(IPlayer player)
	{
		return this.Allies.Contains(player);
	}

	// Token: 0x06002491 RID: 9361 RVA: 0x0018F31F File Offset: 0x0018D51F
	public void SetAggressiveToAllNewPlayers(bool state)
	{
		this.ForcedAggressiveForNewPlayers = state;
	}

	// Token: 0x06002492 RID: 9362 RVA: 0x003095B0 File Offset: 0x003077B0
	public bool HaveMemberWithRole(WildSpawnType type)
	{
		using (List<BotOwner>.Enumerator enumerator = this.Members.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsRole(type))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06002493 RID: 9363 RVA: 0x0030960C File Offset: 0x0030780C
	public void AddEnemyGroupIfAllowed(string playerGroupId, EPlayerSide playerSide)
	{
		if (((this.EnemyByGroupsPmcPlayers && playerSide != EPlayerSide.Savage) || (this.EnemyByGroupsSavagePlayers && playerSide == EPlayerSide.Savage)) && !string.IsNullOrEmpty(playerGroupId) && !this.EnemyPlayerGroups.Contains(playerGroupId))
		{
			this.EnemyPlayerGroups.Add(playerGroupId);
			foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.Neutrals.ToArray<KeyValuePair<IPlayer, BotSettingsClass>>())
			{
				if (keyValuePair.Key.GroupId == playerGroupId)
				{
					this.AddEnemy(keyValuePair.Key, EBotEnemyCause.addCauseGroup);
				}
			}
		}
	}

	// Token: 0x06002494 RID: 9364 RVA: 0x0018F328 File Offset: 0x0018D528
	public BotOwner Member(int i)
	{
		return this.Members[i];
	}

	// Token: 0x06002495 RID: 9365 RVA: 0x0018F336 File Offset: 0x0018D536
	public bool Contains(BotOwner member)
	{
		return this.Members.Contains(member);
	}

	// Token: 0x06002496 RID: 9366 RVA: 0x0018F344 File Offset: 0x0018D544
	public void CalcGoalForBot(BotOwner bot)
	{
		bot.GoalCulculator.CalcGoalForBot();
	}

	// Token: 0x06002497 RID: 9367 RVA: 0x00309698 File Offset: 0x00307898
	[CanBeNull]
	public PlaceForCheck YoungestFastPlace(BotOwner owner, float distRestriction, float timeOld)
	{
		float num = distRestriction * distRestriction;
		if (this.PlacesForCheck.Count <= 0)
		{
			return null;
		}
		PlaceForCheck placeForCheck = this.PlacesForCheck[this.PlacesForCheck.Count - 1];
		if ((owner.Transform.position - placeForCheck.BasePoint).sqrMagnitude < num && Time.time - placeForCheck.CreatedTime < timeOld)
		{
			return placeForCheck;
		}
		return null;
	}

	// Token: 0x06002498 RID: 9368 RVA: 0x00309708 File Offset: 0x00307908
	[CanBeNull]
	public PlaceForCheck YoungestPlace(BotOwner owner, float distRestriction, bool priorityDanger)
	{
		float num = distRestriction * distRestriction;
		PlaceForCheck result = null;
		float num2 = float.MaxValue;
		for (int i = this.PlacesForCheck.Count - 1; i >= 0; i--)
		{
			PlaceForCheck placeForCheck = this.PlacesForCheck[i];
			if ((owner.Transform.position - placeForCheck.BasePoint).sqrMagnitude < num)
			{
				float num3 = Time.time - placeForCheck.CreatedTime;
				if (priorityDanger && placeForCheck.IsDanger && num3 < owner.Settings.FileSettings.Look.GOAL_TO_FULL_DISSAPEAR)
				{
					num3 *= 0.8f;
				}
				if (num3 < num2)
				{
					num2 = num3;
					result = placeForCheck;
				}
			}
		}
		return result;
	}

	// Token: 0x06002499 RID: 9369 RVA: 0x0018F351 File Offset: 0x0018D551
	public void AddAlly(Player ally)
	{
		if (this.Allies.Contains(ally))
		{
			return;
		}
		this.Allies.Add(ally);
	}

	// Token: 0x0600249A RID: 9370 RVA: 0x003097B8 File Offset: 0x003079B8
	public void RemoveAlly(BotOwner ally)
	{
		this.Members.Remove(ally);
		Action<BotOwner> onMemberRemove = this.OnMemberRemove;
		if (onMemberRemove != null)
		{
			onMemberRemove(ally);
		}
		foreach (BotOwner botOwner in this.Members)
		{
			botOwner.Tactic.AggressionChange(botOwner.Settings.FileSettings.Mind.FRIEND_DEAD_AGR_LOW);
		}
		if (!ally.HealthController.IsAlive)
		{
			this.DeadBodiesController.AddBody(ally.GetPlayer);
		}
		if (this.Members.Count == 0)
		{
			this.PlacesForCheck.Clear();
			List<IPlayer> list = new List<IPlayer>();
			foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.Enemies)
			{
				keyValuePair.Value.Clear();
				if (keyValuePair.Key.Side == this.Side)
				{
					list.Add(keyValuePair.Key);
				}
			}
			foreach (IPlayer player in list)
			{
				this.Enemies.Remove(player);
				Action<IPlayer> onEnemyRemove = this.OnEnemyRemove;
				if (onEnemyRemove != null)
				{
					onEnemyRemove(player);
				}
				foreach (BotOwner botOwner2 in this.Members)
				{
					botOwner2.Memory.DeleteInfoAboutEnemy(player);
				}
			}
		}
		this.method_16();
	}

	// Token: 0x0600249B RID: 9371 RVA: 0x00309994 File Offset: 0x00307B94
	public void ReportAboutEnemy([NotNull] IPlayer enemy, EEnemyPartVisibleType isVisibleOnlyBySence, BotOwner reporter)
	{
		this.SetEnemyPos(enemy, enemy.Transform.position, enemy.WeaponRoot.position, isVisibleOnlyBySence);
		GDelegate6 onReportEnemy = this.OnReportEnemy;
		if (onReportEnemy == null)
		{
			return;
		}
		onReportEnemy(enemy, enemy.Transform.position, enemy.WeaponRoot.position, isVisibleOnlyBySence, reporter);
	}

	// Token: 0x0600249C RID: 9372 RVA: 0x003099E8 File Offset: 0x00307BE8
	public bool IsInSmoke(Vector3 p)
	{
		if (this.GrenadeSmokePlaces == null)
		{
			return false;
		}
		if (this.GrenadeSmokePlaces.Count == 0)
		{
			return false;
		}
		using (List<GClass578>.Enumerator enumerator = this.GrenadeSmokePlaces.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsInRadius(p))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600249D RID: 9373 RVA: 0x00309A5C File Offset: 0x00307C5C
	public void AddSmokePlace(Vector3 pos, float duration, float radius, Vector3 throwPos)
	{
		BotsGroup.Class273 @class = new BotsGroup.Class273();
		@class.botsGroup_0 = this;
		if (this.Members.Count <= 0)
		{
			return;
		}
		if ((this.ClosestMemberToPoint(pos).Position - pos).sqrMagnitude > 22500f)
		{
			return;
		}
		@class.place = new GClass578(pos, duration, radius);
		this.GrenadeSmokePlaces.Add(@class.place);
		StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)duration), false).OnTimer += @class.method_0;
		for (int i = 0; i < this.Members.Count; i++)
		{
			BotOwner botOwner = this.Member(i);
			botOwner.SmokeGrenade.AddSmokeGrenadeData(@class.place);
			this.AddPointToSearch(throwPos, 160f, botOwner, false, true);
		}
	}

	// Token: 0x0600249E RID: 9374 RVA: 0x00309B30 File Offset: 0x00307D30
	[CanBeNull]
	public PlaceForCheck AddPointToSearch(Vector3 suspectedPoint, float power, BotOwner owner, bool baseReacheble = true, bool canUseCovers = true)
	{
		bool flag = power > LocalBotSettingsProviderClass.Core.DANGER_POWER;
		PlaceForCheck placeForCheck = null;
		PlaceForCheck result;
		try
		{
			placeForCheck = this.method_13(owner, suspectedPoint, flag ? PlaceForCheckType.danger : PlaceForCheckType.simple, canUseCovers);
			goto IL_2B;
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
		IL_2B:
		if (placeForCheck == null)
		{
			return null;
		}
		if (this.IsInSmoke(suspectedPoint))
		{
			baseReacheble = false;
		}
		placeForCheck.Reacheble = baseReacheble;
		if (baseReacheble)
		{
			if (this.method_7(placeForCheck))
			{
				this.method_11(placeForCheck);
			}
		}
		else
		{
			this.method_11(placeForCheck);
		}
		return placeForCheck;
	}

	// Token: 0x0600249F RID: 9375 RVA: 0x0018F36E File Offset: 0x0018D56E
	public void RemoveInfo(IPlayer person)
	{
		this.method_14(person.Transform.position, null);
	}

	// Token: 0x060024A0 RID: 9376 RVA: 0x00309BB4 File Offset: 0x00307DB4
	public bool AddEnemy(IPlayer person, EBotEnemyCause cause)
	{
		BotsGroup.Class274 @class = new BotsGroup.Class274();
		@class.botsGroup_0 = this;
		if (!this.IsFirstMemberAdded)
		{
			this.RecheckPersonsAfterInit.Add(person);
			return false;
		}
		using (List<BotOwner>.Enumerator enumerator = this.Members.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.GetPlayer.Id == person.Id)
				{
					return false;
				}
			}
		}
		if (this.InitialBot.Settings.FileSettings.Mind.USE_ADD_TO_ENEMY_VALIDATION && !this.InitialBot.Settings.FileSettings.Mind.VALID_REASONS_TO_ADD_ENEMY.Contains(cause))
		{
			return false;
		}
		if (cause != EBotEnemyCause.checkAddTODO && cause != EBotEnemyCause.byKill && this.InitialBot.Settings.FileSettings.Mind.REACT_ADD_DRUNK_ENEMY && !person.IsAI && person.AIData.IsDrunk)
		{
			return false;
		}
		BotSettingsClass botSettingsClass;
		if (!this.Enemies.TryGetValue(person, out botSettingsClass))
		{
			if (person.IsAI && this.HaveMemberWithRole(WildSpawnType.gifter))
			{
				return false;
			}
			bool flag = true;
			WildSpawnType defWildSpawnType = this.DefWildSpawnType;
			if (defWildSpawnType > WildSpawnType.assault && defWildSpawnType != WildSpawnType.assaultGroup && defWildSpawnType - WildSpawnType.bossZryachiy <= 1 && this.Members.Count > 0)
			{
				foreach (BotOwner botOwner in this.Members)
				{
					if (botOwner.IsRole(WildSpawnType.bossZryachiy))
					{
						ZyriachyBossLogicClass zyriachyBossLogicClass = botOwner.Boss.BossLogic as ZyriachyBossLogicClass;
						if (zyriachyBossLogicClass != null && !zyriachyBossLogicClass.IsEnemyNow(person))
						{
							flag = false;
							break;
						}
					}
				}
			}
			if (!flag)
			{
				this.AddNeutral(person);
				return false;
			}
			person.AIData.CalcPower();
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(person.ProfileId);
			if (alivePlayerByProfileID == null)
			{
				return false;
			}
			botSettingsClass = new BotSettingsClass(alivePlayerByProfileID, this, cause);
			if (this.InitialBot.Settings.FileSettings.Mind.REACT_ADD_DRUNK_ENEMY)
			{
				@class.enemy = person;
				@class.enemy.AIData.OnBecomeDrunk += @class.method_0;
			}
			this.Enemies.Add(person, botSettingsClass);
			Action<IPlayer, EBotEnemyCause> onEnemyAdd = this.OnEnemyAdd;
			if (onEnemyAdd != null)
			{
				onEnemyAdd(person, cause);
			}
			this.RequestsController.RemoveAllRequestByRequester(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(person.ProfileId));
			this.Neutrals.Remove(person);
			this.Allies.Remove(person);
		}
		this.BotGame.BotsController.Bots.GetConnector().Remove(person);
		foreach (BotOwner botOwner2 in this.Members)
		{
			botOwner2.Memory.AddEnemy(person, botSettingsClass, false);
		}
		this.method_16();
		return true;
	}

	// Token: 0x060024A1 RID: 9377 RVA: 0x0018F383 File Offset: 0x0018D583
	public void method_0(IPlayer person, BotSettingsClass value)
	{
		this.Enemies.Add(person, value);
		person.OnIPlayerDeadOrUnspawn += this.method_18;
	}

	// Token: 0x060024A2 RID: 9378 RVA: 0x0018F3A4 File Offset: 0x0018D5A4
	public void PlaceChecked(PlaceForCheck currentPlaceForCheck)
	{
		this.method_14(currentPlaceForCheck.Position, currentPlaceForCheck);
	}

	// Token: 0x060024A3 RID: 9379 RVA: 0x00309EBC File Offset: 0x003080BC
	public void RemoveEnemy(IPlayer player, EBotEnemyCause cause = EBotEnemyCause.initial)
	{
		this.Enemies.Remove(player);
		Action<IPlayer> onEnemyRemove = this.OnEnemyRemove;
		if (onEnemyRemove != null)
		{
			onEnemyRemove(player);
		}
		this.Neutrals.Remove(player);
		IHealthController healthController = player.HealthController;
		if (healthController != null && !healthController.IsAlive)
		{
			this.DeadBodiesController.AddBody(player);
		}
		foreach (BotOwner botOwner in this.Members)
		{
			botOwner.Memory.DeleteInfoAboutEnemy(player);
		}
	}

	// Token: 0x060024A4 RID: 9380 RVA: 0x0018F3B4 File Offset: 0x0018D5B4
	public void DeletePlayerCauseDead(IPlayer player)
	{
		this.RemoveEnemy(player, EBotEnemyCause.death);
		this.method_16();
	}

	// Token: 0x060024A5 RID: 9381 RVA: 0x0018F3C5 File Offset: 0x0018D5C5
	public void PointChecked(PlaceForCheck place)
	{
		this.method_15(place);
		this.PlacesForCheck.Remove(place);
	}

	// Token: 0x060024A6 RID: 9382 RVA: 0x00309F64 File Offset: 0x00308164
	public void LoseVision(IPlayer target)
	{
		BotSettingsClass botSettingsClass;
		if (this.Enemies.TryGetValue(target, out botSettingsClass))
		{
			botSettingsClass.IsLastPositionChecked = false;
			botSettingsClass.EnemyLastPosition = target.Transform.position;
			this.CurrentEnemies.LoseVision();
		}
	}

	// Token: 0x060024A7 RID: 9383 RVA: 0x0018F3DB File Offset: 0x0018D5DB
	public void GetVision()
	{
		this.method_9();
	}

	// Token: 0x060024A8 RID: 9384 RVA: 0x00309FA4 File Offset: 0x003081A4
	public string MessageInfoWide()
	{
		string text = "";
		foreach (BotOwner botOwner in this.Members)
		{
			text = text + botOwner.Memory.MessageInfo(false) + "; \n";
		}
		return text;
	}

	// Token: 0x060024A9 RID: 9385 RVA: 0x0030A010 File Offset: 0x00308210
	public string MessageInfo()
	{
		return string.Format("Initial:{0} name:{1} M:{2}  E:{3}   Side:{4} ", new object[]
		{
			this.InitialBotType,
			this.Name,
			this.Members.Count,
			this.Enemies.Count,
			this.Side
		});
	}

	// Token: 0x060024AA RID: 9386 RVA: 0x0030A078 File Offset: 0x00308278
	public bool CheckAndAddEnemy(IPlayer player, bool ignoreAI = false)
	{
		if (!player.HealthController.IsAlive)
		{
			return false;
		}
		if (player.AIData.IsAI && this.InitialBot.Settings.GetAlwaysFriendlyBotTypes().Contains(player.AIData.BotOwner.Profile.Info.Settings.Role))
		{
			return false;
		}
		if (!player.AIData.IsAI && this.InitialBot.Settings.IsPlayerAlwaysFriends(player))
		{
			return false;
		}
		if (player.AIData.IsAI)
		{
			if (this.InitialBot.Id == player.AIData.BotOwner.Id)
			{
				return false;
			}
			if (!ignoreAI)
			{
				return false;
			}
		}
		return !this.Enemies.ContainsKey(player) && this.AddEnemy(player, EBotEnemyCause.checkAddTODO);
	}

	// Token: 0x060024AB RID: 9387 RVA: 0x0030A144 File Offset: 0x00308344
	public void AddNeutral(IPlayer player)
	{
		if (this.Neutrals.ContainsKey(player))
		{
			return;
		}
		this.Neutrals.Add(player, new BotSettingsClass(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId), this, EBotEnemyCause.Unknown));
		Action<IPlayer> onAddNeutral = this.OnAddNeutral;
		if (onAddNeutral == null)
		{
			return;
		}
		onAddNeutral(player);
	}

	// Token: 0x060024AC RID: 9388 RVA: 0x0030A198 File Offset: 0x00308398
	public bool IsEnemy(IPlayer player)
	{
		if (player == null)
		{
			return false;
		}
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.Enemies)
		{
			if (keyValuePair.Value.Player != null && keyValuePair.Value.Player.Id == player.Id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060024AD RID: 9389 RVA: 0x0018F3E3 File Offset: 0x0018D5E3
	public void SetLastVisionEnemyTimeSence(float enemyLastSeenTime, Vector3 pos)
	{
		this.EnemyLastSeenTimeSence = enemyLastSeenTime;
		this.EnemyLastSeenPositionSence = pos;
	}

	// Token: 0x060024AE RID: 9390 RVA: 0x0018F3F3 File Offset: 0x0018D5F3
	public void SetLastVisionEnemyTimeReal(float enemyLastSeenTime, Vector3 pos)
	{
		this.EnemyLastSeenTimeReal = enemyLastSeenTime;
		this.EnemyLastSeenPositionReal = pos;
	}

	// Token: 0x060024AF RID: 9391 RVA: 0x0018F403 File Offset: 0x0018D603
	public void BossAppear(BotOwner botBoss)
	{
		if (this.BossGroup == null)
		{
			this.BossGroup = new BossGroup(botBoss);
			Action<BotOwner> onBossSetted = this.OnBossSetted;
			if (onBossSetted == null)
			{
				return;
			}
			onBossSetted(botBoss);
		}
	}

	// Token: 0x060024B0 RID: 9392 RVA: 0x0018F42A File Offset: 0x0018D62A
	public bool ContainsEnemy(BotOwner bot)
	{
		return this.Enemies.ContainsKey(bot);
	}

	// Token: 0x060024B1 RID: 9393 RVA: 0x0018F438 File Offset: 0x0018D638
	public bool IsSuitable(WildSpawnType tested)
	{
		return BotSettingsRepoClass.IsSuitable(this.InitialBot.Profile.Info.Settings.Role, tested);
	}

	// Token: 0x060024B2 RID: 9394 RVA: 0x0030A220 File Offset: 0x00308420
	public void SetEnemyPos(IPlayer enemy, Vector3 enemyPos, Vector3 weaponRootLast, EEnemyPartVisibleType isVisibleOnlyBySense)
	{
		BotSettingsClass botSettingsClass;
		if (this.Enemies.TryGetValue(enemy, out botSettingsClass))
		{
			botSettingsClass.EnemyWeaponRootLastPos = weaponRootLast;
			botSettingsClass.EnemyLastPosition = enemyPos;
			if (isVisibleOnlyBySense == EEnemyPartVisibleType.Visible)
			{
				this.CurrentEnemies.GetVision();
				botSettingsClass.EnemyLastVisiblePosition = enemyPos;
			}
		}
	}

	// Token: 0x060024B3 RID: 9395 RVA: 0x0030A264 File Offset: 0x00308464
	public BotOwner ClosestMemberToPoint(Vector3 pos)
	{
		if (this.MembersCount == 0)
		{
			return null;
		}
		BotOwner result = null;
		float num = float.MaxValue;
		for (int i = 0; i < this.MembersCount; i++)
		{
			BotOwner botOwner = this.Members[i];
			float sqrMagnitude = (botOwner.Position - pos).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = botOwner;
			}
		}
		return result;
	}

	// Token: 0x060024B4 RID: 9396 RVA: 0x0030A2C4 File Offset: 0x003084C4
	public bool method_1(IPlayer player)
	{
		if (player.Profile.Info.Side != EPlayerSide.Usec)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(player.GroupId) && this.InitialBot.Profile.Info.Settings.Role.IsExUsec())
		{
			List<Player> allAlivePlayersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
			for (int i = 0; i < allAlivePlayersList.Count; i++)
			{
				Player player2 = allAlivePlayersList[i];
				if (player2.GroupId == player.GroupId && player2.Side != EPlayerSide.Usec)
				{
					return true;
				}
			}
		}
		return player.Profile.EftStats.OverallCounters.GetInt(new object[]
		{
			CounterTag.UsecRaidRemainKills
		}) > 0;
	}

	// Token: 0x060024B5 RID: 9397 RVA: 0x0030A384 File Offset: 0x00308584
	public void method_2(BotOwner member)
	{
		this.Members.Add(member);
		if (this.TargetMembersCount > 0 && !this.IsFull)
		{
			this.IsFull = (this.Members.Count >= this.TargetMembersCount);
		}
		if (!this.IsFirstMemberAdded)
		{
			this.IsFirstMemberAdded = true;
			foreach (IPlayer person in this.RecheckPersonsAfterInit)
			{
				this.AddEnemy(person, EBotEnemyCause.AddNewMember);
			}
		}
		Action<BotOwner> onMemberAdd = this.OnMemberAdd;
		if (onMemberAdd == null)
		{
			return;
		}
		onMemberAdd(member);
	}

	// Token: 0x060024B6 RID: 9398 RVA: 0x0030A434 File Offset: 0x00308634
	public void AddMember(BotOwner ally, bool onActivation)
	{
		if (this.Members.Contains(ally))
		{
			return;
		}
		if (ally == null || this.Allies.Contains(ally))
		{
			return;
		}
		if (ally.BotState != EBotState.Active)
		{
			return;
		}
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.Enemies)
		{
			ally.Memory.AddEnemy(keyValuePair.Key, keyValuePair.Value, onActivation);
		}
		if (ally.BotsGroup.BotZone == this.BotZone)
		{
			this.method_2(ally);
		}
		this.method_16();
	}

	// Token: 0x060024B7 RID: 9399 RVA: 0x0018F45A File Offset: 0x0018D65A
	public void method_3()
	{
		this.GroupMarkOfUnknown.ManualUpdate();
		this.GroupDangerAreas.ManualUpdate();
		this.method_8();
	}

	// Token: 0x060024B8 RID: 9400 RVA: 0x0030A4F4 File Offset: 0x003086F4
	public void method_4()
	{
		float num = 0f;
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.Enemies)
		{
			if (keyValuePair.Value.IsHaveSeen && keyValuePair.Value.EnemyLastSeenTimeSense > num)
			{
				num = keyValuePair.Value.EnemyLastSeenTimeSense;
			}
		}
		for (int i = 0; i < this.PlacesForCheck.Count; i++)
		{
			PlaceForCheck placeForCheck = this.PlacesForCheck[i];
			if (placeForCheck.CreatedTime > num)
			{
				num = placeForCheck.CreatedTime;
			}
		}
		this.IsLastPositionOld = this.method_5(num);
	}

	// Token: 0x060024B9 RID: 9401 RVA: 0x0030A5B4 File Offset: 0x003087B4
	public bool method_5(float newestPosition)
	{
		float num = Time.time - newestPosition;
		return num < 0f || num > LocalBotSettingsProviderClass.Core.LAST_SEEN_POS_LIFETIME;
	}

	// Token: 0x060024BA RID: 9402 RVA: 0x0030A5E0 File Offset: 0x003087E0
	public bool method_6(Vector3 pos, PlaceForCheck place2check)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		if (this.BotGame.BotsController.Bots.Count > 20)
		{
			if (this.NextCheckDestination < Time.time)
			{
				this.NextCheckDestination = Time.time + 1f;
				NavMesh.CalculatePath(pos, place2check.Position, -1, navMeshPath);
			}
		}
		else
		{
			NavMesh.CalculatePath(pos, place2check.Position, -1, navMeshPath);
		}
		if (place2check.Reacheble && navMeshPath.status == NavMeshPathStatus.PathComplete)
		{
			place2check.Reacheble = true;
			return true;
		}
		place2check.Reacheble = false;
		return Mathf.Abs(pos.y - place2check.BasePoint.y) <= LocalBotSettingsProviderClass.Core.VERTICAL_DIST_TO_IGNORE_SOUND;
	}

	// Token: 0x060024BB RID: 9403 RVA: 0x0030A690 File Offset: 0x00308890
	public bool method_7(PlaceForCheck place2check)
	{
		Vector3 pos = default(Vector3);
		ISpawnPoint spawnPoint = this.BotZone.SpawnPoints.FirstOrDefault<ISpawnPoint>();
		if (spawnPoint != null)
		{
			pos = spawnPoint.Position;
		}
		return this.method_6(pos, place2check);
	}

	// Token: 0x060024BC RID: 9404 RVA: 0x0018F478 File Offset: 0x0018D678
	public void method_8()
	{
		if (this.NextGetGoalTime < Time.time)
		{
			this.method_9();
		}
	}

	// Token: 0x060024BD RID: 9405 RVA: 0x0018F48D File Offset: 0x0018D68D
	public void method_9()
	{
		this.NextGetGoalTime = LocalBotSettingsProviderClass.Core.UPDATE_GOAL_TIMER_SEC + Time.time;
		this.method_10();
		this.method_12();
		this.method_4();
	}

	// Token: 0x060024BE RID: 9406 RVA: 0x0030A6C8 File Offset: 0x003088C8
	public void method_10()
	{
		Dictionary<IPlayer, List<BotOwner>> dictionary = new Dictionary<IPlayer, List<BotOwner>>();
		Dictionary<IPlayer, List<EnemyInfo>> dictionary2 = new Dictionary<IPlayer, List<EnemyInfo>>();
		for (int i = 0; i < this.Members.Count; i++)
		{
			BotOwner botOwner = this.Members[i];
			if (botOwner.Memory.GoalEnemy != null)
			{
				IPlayer person = botOwner.Memory.GoalEnemy.Person;
				List<BotOwner> list;
				if (!dictionary.TryGetValue(person, out list))
				{
					list = new List<BotOwner>();
					dictionary.Add(person, list);
				}
				List<EnemyInfo> list2;
				if (!dictionary2.TryGetValue(person, out list2))
				{
					list2 = new List<EnemyInfo>();
					dictionary2.Add(person, list2);
				}
				list.Add(botOwner);
				list2.Add(botOwner.Memory.GoalEnemy);
			}
		}
		int num = Mathf.Clamp((int)((float)this.Members.Count * LocalBotSettingsProviderClass.Core.PERCENT_PERSON_SEARCH) + 1, LocalBotSettingsProviderClass.Core.MIN_MAX_PERSON_SEARCH, 100);
		bool flag = true;
		foreach (KeyValuePair<IPlayer, List<BotOwner>> keyValuePair in dictionary)
		{
			EnemyInfo[] array = dictionary2[keyValuePair.Key].OrderBy(new Func<EnemyInfo, float>(BotsGroup.Class272.class272_0.method_2)).ToArray<EnemyInfo>();
			int num2 = 0;
			for (int j = 0; j < array.Length; j++)
			{
				EnemyInfo enemyInfo = array[j];
				bool flag2 = num2 < num;
				if (flag)
				{
					flag2 = (flag2 && enemyInfo.Owner.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Attack));
				}
				if (flag2)
				{
					num2++;
				}
				enemyInfo.CanISearch = flag2;
				if (flag2)
				{
					enemyInfo.SearchIndex = j;
				}
				else
				{
					enemyInfo.SearchIndex = -1;
				}
			}
		}
	}

	// Token: 0x060024BF RID: 9407 RVA: 0x0030A89C File Offset: 0x00308A9C
	public void method_11(PlaceForCheck placeForCheck)
	{
		this.PlacesForCheck.Add(placeForCheck);
		if (this.PlacesForCheck.Count == 1)
		{
			foreach (BotOwner bot in this.Members)
			{
				this.CalcGoalForBot(bot);
			}
		}
	}

	// Token: 0x060024C0 RID: 9408 RVA: 0x0018F4B7 File Offset: 0x0018D6B7
	public void method_12()
	{
		this.PlacesForCheck.RemoveAll(new Predicate<PlaceForCheck>(BotsGroup.Class272.class272_0.method_3));
	}

	// Token: 0x060024C1 RID: 9409 RVA: 0x0030A90C File Offset: 0x00308B0C
	public PlaceForCheck method_13(BotOwner owner, Vector3 suspectedPoint, PlaceForCheckType type, bool canUseCovrPoints = true)
	{
		PlaceForCheck placeForCheck = null;
		if (canUseCovrPoints)
		{
			CustomNavigationPoint closestPoint = owner.Covers.GetClosestPoint(suspectedPoint, null, false, 1000);
			if (closestPoint == null)
			{
				return new PlaceForCheck(suspectedPoint, type)
				{
					Reacheble = false
				};
			}
			Vector3 direction = closestPoint.Position - suspectedPoint;
			float magnitude = direction.magnitude;
			bool flag;
			if (flag = (magnitude < LocalBotSettingsProviderClass.Core.COVER_DIST_CLOSE))
			{
				flag = !Physics.Raycast(new Ray(suspectedPoint, direction), magnitude);
			}
			if (flag)
			{
				placeForCheck = new PlaceForCheck(closestPoint, suspectedPoint, type);
			}
		}
		if (placeForCheck == null)
		{
			placeForCheck = new PlaceForCheck(suspectedPoint, type);
		}
		return placeForCheck;
	}

	// Token: 0x060024C2 RID: 9410 RVA: 0x0030A99C File Offset: 0x00308B9C
	public List<PlaceForCheck> method_14(Vector3 pos, PlaceForCheck pfc = null)
	{
		List<PlaceForCheck> list = new List<PlaceForCheck>();
		if (pfc != null)
		{
			list.Add(pfc);
		}
		foreach (BotOwner botOwner in this.Members)
		{
			botOwner.Memory.RemovePlaceForCheck(list);
		}
		return list;
	}

	// Token: 0x060024C3 RID: 9411 RVA: 0x0030AA04 File Offset: 0x00308C04
	public List<BotSettingsClass> GetLastSeenPositions()
	{
		return this.Enemies.Where(new Func<KeyValuePair<IPlayer, BotSettingsClass>, bool>(BotsGroup.Class272.class272_0.method_4)).Select(new Func<KeyValuePair<IPlayer, BotSettingsClass>, BotSettingsClass>(BotsGroup.Class272.class272_0.method_5)).ToList<BotSettingsClass>();
	}

	// Token: 0x060024C4 RID: 9412 RVA: 0x0030AA64 File Offset: 0x00308C64
	public void method_15(PlaceForCheck place)
	{
		BotsGroup.Class275 @class = new BotsGroup.Class275();
		@class.place = place;
		this.PlacesForCheck.RemoveAll(new Predicate<PlaceForCheck>(@class.method_0));
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.Enemies)
		{
			if (!keyValuePair.Value.IsLastPositionChecked && @class.place.IsThisPointClose(keyValuePair.Value.EnemyLastPosition))
			{
				keyValuePair.Value.IsLastPositionChecked = true;
			}
		}
	}

	// Token: 0x060024C5 RID: 9413 RVA: 0x0030AB0C File Offset: 0x00308D0C
	public void method_16()
	{
		if (LocalBotSettingsProviderClass.Core.MAIN_TACTIC_ONLY_ATTACK)
		{
			using (List<BotOwner>.Enumerator enumerator = this.Members.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					BotOwner botOwner = enumerator.Current;
					this.method_17(botOwner, BotsGroup.BotCurrentTactic.Attack);
				}
				return;
			}
		}
		float num = this.Members.Sum(new Func<BotOwner, float>(BotsGroup.Class272.class272_0.method_6)) / (float)this.Members.Count;
		BotsGroup.BotCurrentTactic globalCurrentTactic = (this.GroupPower * num < this.Single_0) ? BotsGroup.BotCurrentTactic.Ambush : BotsGroup.BotCurrentTactic.Attack;
		foreach (BotOwner botOwner2 in this.Members)
		{
			this.method_17(botOwner2, globalCurrentTactic);
		}
	}

	// Token: 0x060024C6 RID: 9414 RVA: 0x0018F4E4 File Offset: 0x0018D6E4
	public void method_17(BotOwner botOwner, BotsGroup.BotCurrentTactic globalCurrentTactic)
	{
		if (!botOwner.BotFollower.HaveBoss)
		{
			botOwner.Tactic.SetTactic(globalCurrentTactic, false, -1f);
		}
	}

	// Token: 0x060024C7 RID: 9415 RVA: 0x0030AC04 File Offset: 0x00308E04
	public void Dispose()
	{
		this.CurrentEnemies.Dispose();
		foreach (BotOwner botOwner in this.Members)
		{
			botOwner.Dispose();
		}
		BossGroup bossGroup = this.BossGroup;
		if (bossGroup != null)
		{
			bossGroup.Dispose();
		}
		this.GroupMarkOfUnknown.Dispose();
		this.CoverPointMaster.Dispose();
		this.PlacesForCheck.Clear();
		this.Enemies.Clear();
		this.Allies.Clear();
		this.Neutrals.Clear();
		this.Members.Clear();
		this.GrenadeSmokePlaces.Clear();
		StaticManager.Instance.StaticUpdate -= this.method_3;
	}

	// Token: 0x060024C8 RID: 9416 RVA: 0x0030ACE0 File Offset: 0x00308EE0
	public bool ShallRevengeFor(IPlayer target)
	{
		if (target.Loyalty.CanBeFreeKilled)
		{
			return false;
		}
		if (!target.IsAI)
		{
			return target.Profile.Side == EPlayerSide.Savage && this.InitialBotMindSettings_1.REVENGE_FOR_SAVAGE_PLAYERS;
		}
		return this.InitialBotMindSettings_1.REVENGE_BOT_TYPES.Contains(target.AIData.BotOwner.Profile.Info.Settings.Role);
	}

	// Token: 0x060024C9 RID: 9417 RVA: 0x0018F505 File Offset: 0x0018D705
	public bool HaveBoss(out BotOwner botBoss)
	{
		if (this.BossGroup == null)
		{
			botBoss = null;
			return false;
		}
		botBoss = this.BossGroup.Boss;
		return botBoss != null;
	}

	// Token: 0x060024CA RID: 9418 RVA: 0x0030AD50 File Offset: 0x00308F50
	public bool HaveFollowTarget(IPlayer aggressor)
	{
		using (List<BotOwner>.Enumerator enumerator = this.Members.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.PlayerFollowData.IsFollower(aggressor))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060024CB RID: 9419 RVA: 0x0018F529 File Offset: 0x0018D729
	public BotOwner GetRandomMember()
	{
		return this.Members.RandomElement<BotOwner>();
	}

	// Token: 0x060024CD RID: 9421 RVA: 0x0018F53E File Offset: 0x0018D73E
	[CompilerGenerated]
	public void method_18(IPlayer obj)
	{
		this.RemoveEnemy(obj, EBotEnemyCause.death);
		obj.OnIPlayerDeadOrUnspawn -= this.method_18;
	}

	// Token: 0x040019C7 RID: 6599
	public readonly IBotGame BotGame;

	// Token: 0x040019C8 RID: 6600
	public Dictionary<IPlayer, BotSettingsClass> Enemies = new Dictionary<IPlayer, BotSettingsClass>(15);

	// Token: 0x040019C9 RID: 6601
	public Dictionary<IPlayer, BotSettingsClass> Neutrals = new Dictionary<IPlayer, BotSettingsClass>(10);

	// Token: 0x040019CA RID: 6602
	public EPlayerSide Side;

	// Token: 0x040019CC RID: 6604
	public BotCurrentEnemiesClass CurrentEnemies;

	// Token: 0x040019CD RID: 6605
	[NonSerialized]
	public List<BotOwner> Members = new List<BotOwner>();

	// Token: 0x040019CE RID: 6606
	[NonSerialized]
	public List<GClass578> GrenadeSmokePlaces = new List<GClass578>();

	// Token: 0x040019CF RID: 6607
	[NonSerialized]
	public float NextGetGoalTime = 2f;

	// Token: 0x040019D0 RID: 6608
	[NonSerialized]
	public float NextCheckDestination = 2f;

	// Token: 0x040019D1 RID: 6609
	[NonSerialized]
	public GClass573 GroupDangerAreas;

	// Token: 0x040019D2 RID: 6610
	[NonSerialized]
	public WildSpawnType DefWildSpawnType;

	// Token: 0x040019D3 RID: 6611
	[NonSerialized]
	public BotGlobalsMindSettings InitialBotMindSettings_1;

	// Token: 0x040019D4 RID: 6612
	[NonSerialized]
	public List<string> EnemyPlayerGroups = new List<string>();

	// Token: 0x040019D5 RID: 6613
	[NonSerialized]
	public bool EnemyByGroupsPmcPlayers;

	// Token: 0x040019D6 RID: 6614
	[NonSerialized]
	public bool EnemyByGroupsSavagePlayers;

	// Token: 0x040019D7 RID: 6615
	[NonSerialized]
	public BotOwner InitialBot;

	// Token: 0x040019D8 RID: 6616
	[NonSerialized]
	public bool IsFirstMemberAdded;

	// Token: 0x040019D9 RID: 6617
	[NonSerialized]
	public List<IPlayer> RecheckPersonsAfterInit = new List<IPlayer>();

	// Token: 0x040019FC RID: 6652
	[NonSerialized]
	public static int GroupsIds = 1;

	// Token: 0x020022D8 RID: 8920
	public enum BotCurrentTactic
	{
		// Token: 0x0400D1CF RID: 53711
		Attack,
		// Token: 0x0400D1D0 RID: 53712
		Ambush,
		// Token: 0x0400D1D1 RID: 53713
		Protect
	}

	// Token: 0x020022D9 RID: 8921
	[CompilerGenerated]
	[Serializable]
	public class Class272
	{
		// Token: 0x06010F37 RID: 69431 RVA: 0x00230626 File Offset: 0x0022E826
		public bool method_0(KeyValuePair<IPlayer, BotSettingsClass> player)
		{
			return player.Value.IsHaveSeen;
		}

		// Token: 0x06010F38 RID: 69432 RVA: 0x00230634 File Offset: 0x0022E834
		public float method_1(KeyValuePair<IPlayer, BotSettingsClass> player)
		{
			return player.Key.AIData.PowerOfEquipment;
		}

		// Token: 0x06010F39 RID: 69433 RVA: 0x00646A84 File Offset: 0x00644C84
		public float method_2(EnemyInfo info)
		{
			return (info.EnemyLastPosition - info.Owner.Transform.position).sqrMagnitude;
		}

		// Token: 0x06010F3A RID: 69434 RVA: 0x00230647 File Offset: 0x0022E847
		public bool method_3(PlaceForCheck placeForCheck)
		{
			return placeForCheck.IsOld();
		}

		// Token: 0x06010F3B RID: 69435 RVA: 0x0023064F File Offset: 0x0022E84F
		public bool method_4(KeyValuePair<IPlayer, BotSettingsClass> x)
		{
			return !x.Value.IsLastPositionChecked && x.Key.HealthController.IsAlive;
		}

		// Token: 0x06010F3C RID: 69436 RVA: 0x00230672 File Offset: 0x0022E872
		public BotSettingsClass method_5(KeyValuePair<IPlayer, BotSettingsClass> x)
		{
			return x.Value;
		}

		// Token: 0x06010F3D RID: 69437 RVA: 0x0023067B File Offset: 0x0022E87B
		public float method_6(BotOwner x)
		{
			return x.Tactic.AggressionCoef;
		}

		// Token: 0x0400D1D2 RID: 53714
		public static readonly BotsGroup.Class272 class272_0 = new BotsGroup.Class272();

		// Token: 0x0400D1D3 RID: 53715
		public static Func<KeyValuePair<IPlayer, BotSettingsClass>, bool> func_0;

		// Token: 0x0400D1D4 RID: 53716
		public static Func<KeyValuePair<IPlayer, BotSettingsClass>, float> func_1;

		// Token: 0x0400D1D5 RID: 53717
		public static Func<EnemyInfo, float> func_2;

		// Token: 0x0400D1D6 RID: 53718
		public static Predicate<PlaceForCheck> predicate_0;

		// Token: 0x0400D1D7 RID: 53719
		public static Func<KeyValuePair<IPlayer, BotSettingsClass>, bool> func_3;

		// Token: 0x0400D1D8 RID: 53720
		public static Func<KeyValuePair<IPlayer, BotSettingsClass>, BotSettingsClass> func_4;

		// Token: 0x0400D1D9 RID: 53721
		public static Func<BotOwner, float> func_5;
	}

	// Token: 0x020022DA RID: 8922
	[CompilerGenerated]
	public class Class273
	{
		// Token: 0x06010F3F RID: 69439 RVA: 0x00230690 File Offset: 0x0022E890
		public void method_0()
		{
			this.botsGroup_0.GrenadeSmokePlaces.Remove(this.place);
		}

		// Token: 0x0400D1DA RID: 53722
		public BotsGroup botsGroup_0;

		// Token: 0x0400D1DB RID: 53723
		public GClass578 place;
	}

	// Token: 0x020022DB RID: 8923
	[CompilerGenerated]
	public class Class274
	{
		// Token: 0x06010F41 RID: 69441 RVA: 0x00646AB4 File Offset: 0x00644CB4
		public void method_0(PlayerAIDataClass data)
		{
			if (!this.enemy.HealthController.IsAlive)
			{
				return;
			}
			this.botsGroup_0.RemoveEnemy(this.enemy, EBotEnemyCause.drunk);
			this.enemy.AIData.OnBecomeDrunk -= this.method_0;
		}

		// Token: 0x0400D1DC RID: 53724
		public BotsGroup botsGroup_0;

		// Token: 0x0400D1DD RID: 53725
		public IPlayer enemy;
	}

	// Token: 0x020022DC RID: 8924
	[CompilerGenerated]
	public class Class275
	{
		// Token: 0x06010F43 RID: 69443 RVA: 0x002306B9 File Offset: 0x0022E8B9
		public bool method_0(PlaceForCheck check)
		{
			return this.place.IsThisPointClose(check.BasePoint);
		}

		// Token: 0x0400D1DE RID: 53726
		public PlaceForCheck place;
	}
}
