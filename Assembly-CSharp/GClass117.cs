using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000335 RID: 821
public class GClass117 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004BB RID: 1211
	// (get) Token: 0x06001990 RID: 6544 RVA: 0x00187253 File Offset: 0x00185453
	public AILootPointsCluster AILootPointsCluster_0
	{
		get
		{
			return this.BotOwner_0.PatrollingData.LootData.TargetLootCluster;
		}
	}

	// Token: 0x06001991 RID: 6545 RVA: 0x0018726A File Offset: 0x0018546A
	public GClass117(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001992 RID: 6546 RVA: 0x002D4000 File Offset: 0x002D2200
	public bool method_13()
	{
		return (Time.time > this.BotOwner_0.PatrollingData.LootData.BeginLootClusterTime + 120f && this.BotOwner_0.PatrollingData.LootData.ClusterLootingNow()) || (this.AILootPointsCluster_0 != null && this.AILootPointsCluster_0.Looted);
	}

	// Token: 0x06001993 RID: 6547 RVA: 0x002D4060 File Offset: 0x002D2260
	public BotOwner GetLeader(BotOwner target)
	{
		if (target.BotsGroup.BossGroup != null)
		{
			return target.BotsGroup.BossGroup.Boss;
		}
		if (target.BotsGroup.BossGroup == null)
		{
			return target;
		}
		BotOwner result = target.BotsGroup.Member(0);
		for (int i = 0; i < target.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = target.BotsGroup.Member(i);
			if (i % 5 == 0)
			{
				result = botOwner;
			}
			if (botOwner == target)
			{
				return result;
			}
		}
		return target;
	}

	// Token: 0x06001994 RID: 6548 RVA: 0x0018728A File Offset: 0x0018548A
	public BotOwner GetLeader()
	{
		return this.GetLeader(this.BotOwner_0);
	}

	// Token: 0x06001995 RID: 6549 RVA: 0x00187298 File Offset: 0x00185498
	public bool IAmLeader()
	{
		return this.BotOwner_0.Boss.IamBoss || this.GetLeader() == this.BotOwner_0;
	}

	// Token: 0x06001996 RID: 6550 RVA: 0x002D40E0 File Offset: 0x002D22E0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		this.Bool_7 = false;
		this.Bool_6 = false;
		if (this.Bool_9)
		{
			this.BotOwner_0.GoToSomePointData.SetPoint(this.AILootPointsCluster_0.CenterPosition);
			this.Bool_9 = false;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "Stucked", null);
		}
		this.Bool_9 = false;
		if (this.BotOwner_0.Memory.HaveEnemy)
		{
			this.HoldFor(UnityEngine.Random.Range(5f, 10f));
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "enemyAmbush", null);
		}
		if (!this.BotOwner_0.PatrollingData.LootData.AllGroupWantLootCluster() && this.AILootPointsCluster_0 != null && !this.AILootPointsCluster_0.Looted)
		{
			this.Bool_6 = true;
			this.HoldFor(UnityEngine.Random.Range(5f, 10f));
			this.method_14();
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "waitGroup", null);
		}
		if (this.AILootPointsCluster_0 == null || this.method_13())
		{
			if (this.AILootPointsCluster_0 != null && this.method_13() && this.BotOwner_0.PatrollingData.LootData.ClusterLootingNow() && !this.AILootPointsCluster_0.Looted && this.Bool_5)
			{
				this.BotOwner_0.PatrollingData.LootData.StopLootCluster();
				this.AILootPointsCluster_0.MarkLooted();
			}
			if (this.IAmLeader())
			{
				this.Bool_5 = false;
				List<AILootPointsCluster> list = this.method_17(this.BotOwner_0.Settings.FileSettings.Patrol.LOOT_PATROL_POTENTIAL_CLUSTERS_AMOUNT);
				if (list.Count > 0)
				{
					this.BotOwner_0.PatrollingData.LootData.StopLootCluster();
					AILootPointsCluster randomItem = list.GetRandomItem<AILootPointsCluster>();
					this.BotOwner_0.PatrollingData.LootData.SetTargetLootCluster(randomItem);
					if (this.AILootPointsCluster_0 != null)
					{
						this.AILootPointsCluster_0.ReserveForGroup(this.BotOwner_0.BotsGroup);
					}
				}
			}
			else
			{
				this.BotOwner_0.PatrollingData.LootData.StopLootCluster();
				BotOwner leader = this.GetLeader();
				if (leader.PatrollingData.LootData.TargetLootCluster == null || leader.PatrollingData.LootData.TargetLootCluster.Looted)
				{
					this.HoldFor(1f);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "waitLeader", null);
				}
				this.Bool_5 = false;
				this.BotOwner_0.PatrollingData.LootData.SetTargetLootCluster(leader.PatrollingData.LootData.TargetLootCluster);
			}
		}
		if (this.AILootPointsCluster_0 == null)
		{
			this.HoldFor(UnityEngine.Random.Range(5f, 10f));
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "hold", null);
		}
		if (!this.method_21(1.2f) && !this.Bool_5)
		{
			if (this.method_21(4f))
			{
				this.BotOwner_0.GoToSomePointData.SetPoint(this.AILootPointsCluster_0.CenterPosition);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "GoToLootClstrNr", null);
			}
			if (this.Bool_8)
			{
				if (this.BotOwner_0.Memory.IsInCover)
				{
					BotMemoryClass memory = this.BotOwner_0.Memory;
					bool byHit = false;
					float? secToBeSpotted = new float?(1f);
					memory.Spotted(byHit, null, secToBeSpotted);
				}
				this.BotOwner_0.GoToSomePointData.SetPoint(this.AILootPointsCluster_0.CenterPosition);
				this.Float_5 = float.MaxValue;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "GoToLootClstr1", null);
			}
			this.Bool_8 = true;
			this.Float_5 = float.MaxValue;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPointTactical, "GoToLootClstr2", null);
		}
		else
		{
			this.Bool_5 = true;
			if (!this.BotOwner_0.PatrollingData.LootData.HaveActions(this.AILootPointsCluster_0.CenterPosition, this.AILootPointsCluster_0.SquareRadius * 2f, 3) && !this.BotOwner_0.PatrollingData.LootData.HaveActions(this.BotOwner_0.Position, this.AILootPointsCluster_0.SquareRadius * 2f, 4))
			{
				if (this.BotOwner_0.Memory.IsInCover)
				{
					BotMemoryClass memory2 = this.BotOwner_0.Memory;
					bool byHit2 = false;
					float? secToBeSpotted = new float?(1f);
					memory2.Spotted(byHit2, null, secToBeSpotted);
				}
				this.HoldFor(UnityEngine.Random.Range(5f, 10f));
				this.Bool_7 = true;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "holdNoLoot", null);
			}
			if (!this.BotOwner_0.PatrollingData.LootData.ClusterLootingNow())
			{
				this.BotOwner_0.PatrollingData.LootData.BeginLootCluster();
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToLootPointNode, "Looting", null);
		}
	}

	// Token: 0x06001997 RID: 6551 RVA: 0x002D45B4 File Offset: 0x002D27B4
	public void method_14()
	{
		if (this.BotOwner_0.PatrollingData.LootData.AllGroupWantLootCluster())
		{
			return;
		}
		BotOwner leader = this.GetLeader(this.BotOwner_0);
		if (leader == null)
		{
			return;
		}
		if (leader.PatrollingData.LootData.TargetLootCluster == null || leader.PatrollingData.LootData.TargetLootCluster.Looted)
		{
			List<AILootPointsCluster> list = this.method_17(this.BotOwner_0.Settings.FileSettings.Patrol.LOOT_PATROL_POTENTIAL_CLUSTERS_AMOUNT);
			if (list.Count == 0)
			{
				return;
			}
			AILootPointsCluster randomItem = list.GetRandomItem<AILootPointsCluster>();
			leader.PatrollingData.LootData.SetTargetLootCluster(randomItem);
		}
		for (int i = 1; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			leader = this.GetLeader(botOwner);
			botOwner.PatrollingData.LootData.SetTargetLootCluster(leader.PatrollingData.LootData.TargetLootCluster);
		}
	}

	// Token: 0x06001998 RID: 6552 RVA: 0x002D46B4 File Offset: 0x002D28B4
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.BotOwner_0.PatrollingData.LootData.TargetLootCluster == null)
		{
			return base.FindPoint(data, p, checkCurrent);
		}
		if (!this.Bool_6 && !this.Bool_7)
		{
			data.CenterPos = this.BotOwner_0.PatrollingData.LootData.TargetLootCluster.CenterPosition;
			this.CustomNavigationPoint_0 = base.FindPoint(data, p, checkCurrent);
			return this.CustomNavigationPoint_0;
		}
		this.CustomNavigationPoint_0 = null;
		data.CenterPos = this.BotOwner_0.Position;
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001999 RID: 6553 RVA: 0x002D474C File Offset: 0x002D294C
	public CustomNavigationPoint FindPointFromFullMapPatrolLayer(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_1 != null && !this.CustomNavigationPoint_1.IsSpotted)
		{
			return this.CustomNavigationPoint_1;
		}
		if (this.AicorePoint_0 == null)
		{
			AICorePointHolder aicorePointsHolder = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AICorePointsHolder;
			CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, new Func<GroupPoint, bool>(GClass117.Class221.class221_0.method_0), false, 1000);
			if (closestPoint != null)
			{
				this.AicorePoint_0 = aicorePointsHolder.GetCorePoint(closestPoint.GroupPoint.CorePointId);
			}
		}
		if (this.AicorePoint_0 != null)
		{
			if (this.AicorePoint_0.ConnectionsAtNet.Count > 0)
			{
				AICorePoint aicorePoint = this.AicorePoint_0.ConnectionsAtNet.RandomElement<AICorePoint>();
				if (aicorePoint != null)
				{
					this.AicorePoint_0 = aicorePoint;
				}
			}
			float a = 10f;
			float b = 20f;
			float x = GClass856.Random(10f, b) * (float)GClass856.RandomSing();
			float z = GClass856.Random(a, b) * (float)GClass856.RandomSing();
			Vector3 b2 = new Vector3(x, 0f, z);
			CustomNavigationPoint closestPoint2 = this.BotOwner_0.Covers.GetClosestPoint(this.AicorePoint_0.Position + b2, new Func<GroupPoint, bool>(GClass117.Class221.class221_0.method_1), false, 1000);
			if (closestPoint2 != null)
			{
				if (this.CustomNavigationPoint_1 == null || this.CustomNavigationPoint_1.Id != closestPoint2.Id)
				{
					this.Float_7 = Time.time;
				}
				this.CustomNavigationPoint_1 = closestPoint2;
				return this.CustomNavigationPoint_1;
			}
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x0600199A RID: 6554 RVA: 0x001872BF File Offset: 0x001854BF
	public bool method_15(AILootPointsCluster cluster)
	{
		return this.BotOwner_0.Settings.FileSettings.Mind.CAN_LOOT_BOSS_CLUSTER || !cluster.CheckClusterInBossZone(this.BotOwner_0.BotsGroup);
	}

	// Token: 0x0600199B RID: 6555 RVA: 0x002D4910 File Offset: 0x002D2B10
	public AILootPointsCluster method_16()
	{
		List<AILootPointsCluster> lootPointClusters = Singleton<IBotGame>.Instance.BotsController.CoversData.Patrols.LootPointClusters;
		int num = -1;
		double num2 = 0.0;
		for (int i = 0; i < lootPointClusters.Count; i++)
		{
			AILootPointsCluster ailootPointsCluster = lootPointClusters[i];
			if (!this.method_18(ailootPointsCluster) && this.method_15(ailootPointsCluster))
			{
				float num3 = ailootPointsCluster.Evaluate(this.BotOwner_0);
				if ((double)num3 > num2)
				{
					num2 = (double)num3;
					num = i;
				}
			}
		}
		if (num < lootPointClusters.Count && num >= 0)
		{
			return lootPointClusters[num];
		}
		return null;
	}

	// Token: 0x0600199C RID: 6556 RVA: 0x002D49A4 File Offset: 0x002D2BA4
	public List<AILootPointsCluster> method_17(int amount)
	{
		List<AILootPointsCluster> list = new List<AILootPointsCluster>();
		List<AILootPointsCluster> lootPointClusters = Singleton<IBotGame>.Instance.BotsController.CoversData.Patrols.LootPointClusters;
		if (amount == 1)
		{
			list.Add(this.method_16());
			return list;
		}
		Dictionary<float, AILootPointsCluster> dictionary = new Dictionary<float, AILootPointsCluster>();
		for (int i = 0; i < lootPointClusters.Count; i++)
		{
			AILootPointsCluster ailootPointsCluster = lootPointClusters[i];
			if (!this.method_18(ailootPointsCluster) && this.method_15(ailootPointsCluster))
			{
				float key = ailootPointsCluster.Evaluate(this.BotOwner_0);
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, ailootPointsCluster);
				}
			}
		}
		List<float> list2 = dictionary.Keys.ToList<float>();
		list2.Sort();
		for (int j = list2.Count - 1; j >= 0; j--)
		{
			list.Add(dictionary[list2[j]]);
			if (list.Count >= amount)
			{
				break;
			}
		}
		if (list.Count < amount)
		{
			list.Clear();
			list.Add(this.method_16());
			return list;
		}
		return list;
	}

	// Token: 0x0600199D RID: 6557 RVA: 0x002D4AA4 File Offset: 0x002D2CA4
	public bool method_18(AILootPointsCluster cluster)
	{
		if (cluster.ConnectionGroup == this.BotOwner_0.StartCorePoint.ConnectionGroupId && !cluster.Looted)
		{
			if (cluster.ReservedForGroup == null || cluster.ReservedForGroup == this.BotOwner_0.BotsGroup)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600199E RID: 6558 RVA: 0x001872F3 File Offset: 0x001854F3
	public bool method_19()
	{
		return this.BotOwner_0.KeepZoneOnSpawn && GClass1891.PastTime < this.BotOwner_0.Settings.FileSettings.Mind.KEEP_ZONE_ON_SPAWN_TIME_SEC;
	}

	// Token: 0x0600199F RID: 6559 RVA: 0x002D4AF4 File Offset: 0x002D2CF4
	public bool method_20()
	{
		if (Time.time < this.Float_4)
		{
			return this.Bool_4;
		}
		List<AILootPointsCluster> lootPointClusters = Singleton<IBotGame>.Instance.BotsController.CoversData.Patrols.LootPointClusters;
		if (lootPointClusters == null)
		{
			return false;
		}
		for (int i = 0; i < lootPointClusters.Count; i++)
		{
			AILootPointsCluster ailootPointsCluster = lootPointClusters[i];
			if (!ailootPointsCluster.Looted && (ailootPointsCluster.ReservedForGroup == null || ailootPointsCluster.ReservedForGroup == this.BotOwner_0.BotsGroup) && ailootPointsCluster.EvaluatedCostRuntime >= 0.1f && (this.BotOwner_0.Settings.FileSettings.Mind.CAN_LOOT_BOSS_CLUSTER || !ailootPointsCluster.CheckClusterInBossZone(this.BotOwner_0.BotsGroup)))
			{
				this.Bool_4 = true;
				this.Float_4 = Time.time + 10f;
				return true;
			}
		}
		this.Bool_4 = false;
		this.Float_4 = Time.time + 10f;
		return false;
	}

	// Token: 0x060019A0 RID: 6560 RVA: 0x00187325 File Offset: 0x00185525
	public bool method_21(float sqrRadiusMultiplier = 1f)
	{
		return this.AILootPointsCluster_0 != null && this.BotOwner_0.Position.SqrDistance(this.AILootPointsCluster_0.CenterPosition) < this.AILootPointsCluster_0.SquareRadius * sqrRadiusMultiplier;
	}

	// Token: 0x060019A1 RID: 6561 RVA: 0x002D4BE0 File Offset: 0x002D2DE0
	public override AICoreActionEndStruct EndGoToPoint()
	{
		if (this.Bool_9)
		{
			float num = 0f;
			if (this.CustomNavigationPoint_0 != null)
			{
				num = (this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude;
			}
			if (num > this.Float_5)
			{
				this.Float_6 = Time.time;
			}
			else if (Time.time > this.Float_6 + 120f)
			{
				if (this.BotOwner_0.Mover.CurrentState == EBotMoverState.NearDoor)
				{
					this.Float_6 = Time.time;
					return this.AICoreActionEndStruct_1;
				}
				this.Bool_9 = false;
				return new AICoreActionEndStruct("TryTactical", true);
			}
		}
		if (this.method_21(0.25f))
		{
			this.Bool_9 = false;
			return new AICoreActionEndStruct("InCluster", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060019A2 RID: 6562 RVA: 0x002D4CD0 File Offset: 0x002D2ED0
	public override AICoreActionEndStruct EndGoToLootPointNode()
	{
		if (this.method_13())
		{
			if (!this.BotOwner_0.PatrollingData.LootData.HaveActions(400f, 1))
			{
				return new AICoreActionEndStruct("noLootD", true);
			}
			return this.AICoreActionEndStruct_1;
		}
		else
		{
			if (this.BotOwner_0.PatrollingData.LootData.AllGroupWantLootCluster() && !this.Bool_5)
			{
				return new AICoreActionEndStruct("wantLoot", true);
			}
			if (!this.BotOwner_0.PatrollingData.LootData.HaveActions(this.AILootPointsCluster_0.SquareRadius * 2f, 4))
			{
				return new AICoreActionEndStruct("noLootD", true);
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x060019A3 RID: 6563 RVA: 0x002D4D7C File Offset: 0x002D2F7C
	public override AICoreActionEndStruct EndGoToCoverPointTactical()
	{
		if (this.CustomNavigationPoint_0 != null)
		{
			float sqrMagnitude = (this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude;
			if (sqrMagnitude < this.Float_5)
			{
				this.Float_5 = sqrMagnitude;
				this.Float_6 = Time.time;
			}
			if (this.BotOwner_0.Memory.IsInCover && sqrMagnitude < 5f)
			{
				this.Float_5 = float.MaxValue;
				this.Bool_9 = true;
				return new AICoreActionEndStruct("TargetReached", true);
			}
		}
		if (Time.time > this.Float_6 + 40f)
		{
			if (this.BotOwner_0.Mover.CurrentState == EBotMoverState.NearDoor)
			{
				this.Float_6 = Time.time;
				return this.AICoreActionEndStruct_1;
			}
			this.Bool_9 = true;
			return new AICoreActionEndStruct("Stuck", true);
		}
		else
		{
			if (this.method_21(1.25f))
			{
				return new AICoreActionEndStruct("InCluster", true);
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x060019A4 RID: 6564 RVA: 0x002D4E74 File Offset: 0x002D3074
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.method_13())
		{
			return new AICoreActionEndStruct("TimeExp", true);
		}
		if (this.BotOwner_0.PatrollingData.LootData.AllGroupWantLootCluster() && !this.Bool_5 && this.AILootPointsCluster_0 != null)
		{
			return new AICoreActionEndStruct("WantLoot", true);
		}
		if (this.Bool_6 && this.BotOwner_0.PatrollingData.LootData.TargetLootCluster != null && this.BotOwner_0.PatrollingData.LootData.TargetLootCluster.Looted)
		{
			return new AICoreActionEndStruct("Looted", true);
		}
		if ((base.method_7() || !this.Bool_2) && this.AILootPointsCluster_0 != null && this.BotOwner_0.PatrollingData.LootData.HaveActions(this.AILootPointsCluster_0.SquareRadius * 2f, 4))
		{
			return new AICoreActionEndStruct("haveLoot", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060019A5 RID: 6565 RVA: 0x0018735B File Offset: 0x0018555B
	public override bool ShallUseNow()
	{
		return !this.method_19() && this.method_20();
	}

	// Token: 0x060019A6 RID: 6566 RVA: 0x0018736D File Offset: 0x0018556D
	public override string Name()
	{
		return "LootPatrol";
	}

	// Token: 0x040011D3 RID: 4563
	[NonSerialized]
	public const int Int_1 = 5;

	// Token: 0x040011D4 RID: 4564
	[NonSerialized]
	public const float Float_3 = 120f;

	// Token: 0x040011D5 RID: 4565
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040011D6 RID: 4566
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040011D7 RID: 4567
	[NonSerialized]
	public float Float_4;

	// Token: 0x040011D8 RID: 4568
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x040011D9 RID: 4569
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x040011DA RID: 4570
	[NonSerialized]
	public bool Bool_8;

	// Token: 0x040011DB RID: 4571
	[NonSerialized]
	public float Float_5 = float.MaxValue;

	// Token: 0x040011DC RID: 4572
	[NonSerialized]
	public float Float_6;

	// Token: 0x040011DD RID: 4573
	[NonSerialized]
	public bool Bool_9;

	// Token: 0x040011DE RID: 4574
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040011DF RID: 4575
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_1;

	// Token: 0x040011E0 RID: 4576
	[NonSerialized]
	public AICorePoint AicorePoint_0;

	// Token: 0x040011E1 RID: 4577
	[NonSerialized]
	public float Float_7 = 120f;

	// Token: 0x0200229B RID: 8859
	[CompilerGenerated]
	[Serializable]
	public class Class221
	{
		// Token: 0x06010EAA RID: 69290 RVA: 0x002300D1 File Offset: 0x0022E2D1
		public bool method_0(GroupPoint point)
		{
			return !point.IsSpotted && point.CoverType == CoverType.Wall;
		}

		// Token: 0x06010EAB RID: 69291 RVA: 0x002300E6 File Offset: 0x0022E2E6
		public bool method_1(GroupPoint point)
		{
			return !point.IsSpotted && point.CoverType == CoverType.Wall;
		}

		// Token: 0x0400D12C RID: 53548
		public static readonly GClass117.Class221 class221_0 = new GClass117.Class221();

		// Token: 0x0400D12D RID: 53549
		public static Func<GroupPoint, bool> func_0;

		// Token: 0x0400D12E RID: 53550
		public static Func<GroupPoint, bool> func_1;
	}
}
