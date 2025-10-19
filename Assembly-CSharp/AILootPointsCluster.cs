using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using JsonType;
using UnityEngine;

// Token: 0x0200020D RID: 525
[Serializable]
public class AILootPointsCluster
{
	// Token: 0x1700033D RID: 829
	// (get) Token: 0x06000C7C RID: 3196 RVA: 0x0017DE9C File Offset: 0x0017C09C
	public int CentralPointId
	{
		get
		{
			return this._centralPointId;
		}
	}

	// Token: 0x1700033E RID: 830
	// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0017DEA4 File Offset: 0x0017C0A4
	public Vector3 CenterPosition
	{
		get
		{
			return this._centerPosition;
		}
	}

	// Token: 0x1700033F RID: 831
	// (get) Token: 0x06000C7E RID: 3198 RVA: 0x0017DEAC File Offset: 0x0017C0AC
	// (set) Token: 0x06000C7F RID: 3199 RVA: 0x0017DEB4 File Offset: 0x0017C0B4
	public bool CenterRebalanced { get; set; }

	// Token: 0x17000340 RID: 832
	// (get) Token: 0x06000C80 RID: 3200 RVA: 0x0017DEBD File Offset: 0x0017C0BD
	public int PointsCount
	{
		get
		{
			return this.LootPoints.Count;
		}
	}

	// Token: 0x17000341 RID: 833
	// (get) Token: 0x06000C81 RID: 3201 RVA: 0x0017DECA File Offset: 0x0017C0CA
	public int ClusterId
	{
		get
		{
			return this._clusterId;
		}
	}

	// Token: 0x17000342 RID: 834
	// (get) Token: 0x06000C82 RID: 3202 RVA: 0x0017DED2 File Offset: 0x0017C0D2
	public float SquareRadius
	{
		get
		{
			return this._squareRadius;
		}
	}

	// Token: 0x17000343 RID: 835
	// (get) Token: 0x06000C83 RID: 3203 RVA: 0x0017DEDA File Offset: 0x0017C0DA
	public float Radius
	{
		get
		{
			return this._radius;
		}
	}

	// Token: 0x17000344 RID: 836
	// (get) Token: 0x06000C84 RID: 3204 RVA: 0x0017DEE2 File Offset: 0x0017C0E2
	public float EvaluatedCostRuntime
	{
		get
		{
			return this.EvaluatedCostRuntime_1;
		}
	}

	// Token: 0x17000345 RID: 837
	// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0017DEEA File Offset: 0x0017C0EA
	// (set) Token: 0x06000C86 RID: 3206 RVA: 0x0017DEF2 File Offset: 0x0017C0F2
	public bool Inited { get; set; }

	// Token: 0x17000346 RID: 838
	// (get) Token: 0x06000C87 RID: 3207 RVA: 0x0017DEFB File Offset: 0x0017C0FB
	// (set) Token: 0x06000C88 RID: 3208 RVA: 0x0017DF03 File Offset: 0x0017C103
	public bool Looted { get; set; }

	// Token: 0x17000347 RID: 839
	// (get) Token: 0x06000C89 RID: 3209 RVA: 0x0017DF0C File Offset: 0x0017C10C
	public BotsGroup ReservedForGroup
	{
		get
		{
			return this.ReservedForGroup_1;
		}
	}

	// Token: 0x17000348 RID: 840
	// (get) Token: 0x06000C8A RID: 3210 RVA: 0x0017DF14 File Offset: 0x0017C114
	public int ConnectionGroup
	{
		get
		{
			return this._connectionGroup;
		}
	}

	// Token: 0x17000349 RID: 841
	// (get) Token: 0x06000C8B RID: 3211 RVA: 0x0017DF1C File Offset: 0x0017C11C
	public BotZone BotZone
	{
		get
		{
			return this._botZone;
		}
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x002996B8 File Offset: 0x002978B8
	public AILootPointsCluster(AILootPoint centralPoint, float radius)
	{
		this.PointsCoordSum = Vector3.zero;
		AILootPointsCluster.NextClusterId++;
		this._clusterId = AILootPointsCluster.NextClusterId;
		this._squareRadius = radius * radius;
		this._radius = radius;
		this._centralPointId = centralPoint.Id;
		this.LootPoints.Add(centralPoint);
		this._centerPosition = centralPoint.Position;
		this._connectionGroup = centralPoint.CorePointInGame.ConnectionGroupId;
		if (this._connectionGroup <= 0)
		{
			Debug.LogError("loot cluster init error");
		}
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x00299764 File Offset: 0x00297964
	public AILootPointsCluster(int centralPointId, Vector3 centerPosition, float radius, int connectionGroup)
	{
		this.PointsCoordSum = Vector3.zero;
		AILootPointsCluster.NextClusterId++;
		this._clusterId = AILootPointsCluster.NextClusterId;
		this._squareRadius = radius * radius;
		this._radius = radius;
		this._centralPointId = centralPointId;
		this._centerPosition = centerPosition;
		this._connectionGroup = connectionGroup;
		if (this._connectionGroup <= 0)
		{
			Debug.LogError("loot cluster init error");
		}
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x0017DF24 File Offset: 0x0017C124
	public void LinkToBotZone(BotZone botZone)
	{
		this._botZone = botZone;
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x002997F0 File Offset: 0x002979F0
	public void CollectActualSpawnedLoot(List<LootItemPositionClass> allLoot)
	{
		this.EvaluatedCostRuntime_1 = 0f;
		for (int i = 0; i < allLoot.Count; i++)
		{
			LootItemPositionClass lootItemPositionClass = allLoot[i];
			if (lootItemPositionClass.Position.SqrDistance(this._centerPosition) <= this._squareRadius)
			{
				this.EvaluatedCostRuntime_1 += this.method_0(lootItemPositionClass.Item);
			}
		}
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x0017DF2D File Offset: 0x0017C12D
	public float method_0(Item item)
	{
		if (!item.CanBePickedUp)
		{
			return 0f;
		}
		return (float)(Singleton<HandbookClass>.Instance.GetBasePrice(item.TemplateId) * (double)item.StackObjectsCount);
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x0017DF56 File Offset: 0x0017C156
	public bool IsPointInClusterArea(AILootPoint pointToCheck)
	{
		return Mathf.Abs(this._centerPosition.y - pointToCheck.Position.y) <= 6f && pointToCheck.Position.SqrDistance(this._centerPosition) < this.SquareRadius;
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x00299854 File Offset: 0x00297A54
	public float Evaluate(BotOwner owner)
	{
		float num = this.EvaluatedCostRuntime_1;
		float num2 = Vector3.Distance(owner.Position, this._centerPosition);
		int num3 = 8;
		float num4 = 0.9f;
		int num5 = 0;
		while ((float)num5 < num2)
		{
			num *= num4;
			num5 += num3;
		}
		return num;
	}

	// Token: 0x06000C93 RID: 3219 RVA: 0x00299898 File Offset: 0x00297A98
	public int CalcRarityScore()
	{
		int num = 0;
		foreach (AILootPoint ailootPoint in this.LootPoints)
		{
			if (ailootPoint.LootSpawn != null)
			{
				switch (ailootPoint.LootSpawn.Rarity)
				{
				case ELootRarity.Not_exist:
					break;
				case ELootRarity.Common:
					num++;
					break;
				case ELootRarity.Rare:
					num += 5;
					break;
				case ELootRarity.Superrare:
					num += 10;
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
			else if (ailootPoint.LootableContainer)
			{
				int num2 = 0;
				foreach (GClass3709 gclass in ailootPoint.LootableContainer.Trees)
				{
					num2 += gclass.Quantity;
				}
				num += (int)((float)num2 * 0.5f);
			}
		}
		return num;
	}

	// Token: 0x06000C94 RID: 3220 RVA: 0x00299990 File Offset: 0x00297B90
	public void RebalanceCluster()
	{
		Vector3 b = this.PointsCoordSum / (float)this.LootPoints.Count;
		float num = float.MaxValue;
		AILootPoint ailootPoint = null;
		for (int i = 0; i < this.LootPoints.Count; i++)
		{
			AILootPoint ailootPoint2 = this.LootPoints[i];
			float num2 = ailootPoint2.Position.SqrDistance(b);
			if (num2 < num)
			{
				num = num2;
				ailootPoint = ailootPoint2;
			}
		}
		if (ailootPoint != null && this._centralPointId != ailootPoint.Id)
		{
			this._centralPointId = ailootPoint.Id;
			this._centerPosition = ailootPoint.Position;
			this.CenterRebalanced = true;
		}
	}

	// Token: 0x06000C95 RID: 3221 RVA: 0x0017DF96 File Offset: 0x0017C196
	public void MarkLooted()
	{
		this.Looted = true;
	}

	// Token: 0x06000C96 RID: 3222 RVA: 0x00299A2C File Offset: 0x00297C2C
	public void AddPoint(AILootPoint lootPoint)
	{
		if (this.ConnectionGroup > 0 && lootPoint.CorePointInGame.ConnectionGroupId != this.ConnectionGroup)
		{
			Debug.LogError(string.Format("Wrong set connection group;{0} != {1} ", lootPoint.CorePointInGame.ConnectionGroupId, this.ConnectionGroup));
		}
		this.LootPoints.Add(lootPoint);
		lootPoint.ClusterId = this._clusterId;
		this.PointsCoordSum += lootPoint.Position;
	}

	// Token: 0x06000C97 RID: 3223 RVA: 0x0017DF9F File Offset: 0x0017C19F
	public void ReserveForGroup(BotsGroup group)
	{
		if (group.BossGroup != null)
		{
			this.ReservedForGroup_1 = group;
			return;
		}
		this.ReservedForGroup_1 = null;
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x00299AB0 File Offset: 0x00297CB0
	public bool CheckClusterInBossZone(BotsGroup group)
	{
		IBotGame instance = Singleton<IBotGame>.Instance;
		BotsController botsController = (instance != null) ? instance.BotsController : null;
		if (!(this._botZone == null) && botsController != null)
		{
			foreach (BotOwner botOwner in botsController.Bots.BotOwners)
			{
				if (botOwner.Boss.IamBoss && botOwner.SpawnBotZone == this._botZone && botOwner.BotsGroup != group)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x0017DFB8 File Offset: 0x0017C1B8
	public void DrawGizmos()
	{
		Gizmos.DrawSphere(this._centerPosition, this.Radius * 0.2f);
	}

	// Token: 0x04000AEC RID: 2796
	[NonSerialized]
	public List<AILootPoint> LootPoints = new List<AILootPoint>();

	// Token: 0x04000AED RID: 2797
	[SerializeField]
	public int _centralPointId;

	// Token: 0x04000AEE RID: 2798
	[SerializeField]
	public Vector3 _centerPosition;

	// Token: 0x04000AEF RID: 2799
	[NonSerialized]
	public Vector3 PointsCoordSum = Vector3.zero;

	// Token: 0x04000AF1 RID: 2801
	[SerializeField]
	public int _clusterId;

	// Token: 0x04000AF2 RID: 2802
	[SerializeField]
	public float _squareRadius;

	// Token: 0x04000AF3 RID: 2803
	[SerializeField]
	public float _radius;

	// Token: 0x04000AF4 RID: 2804
	[NonSerialized]
	public float EvaluatedCostRuntime_1;

	// Token: 0x04000AF5 RID: 2805
	[NonSerialized]
	public static int NextClusterId;

	// Token: 0x04000AF6 RID: 2806
	[NonSerialized]
	public const float SEPARATE_CLUSTERS_Y_DIST = 6f;

	// Token: 0x04000AF9 RID: 2809
	[NonSerialized]
	public BotsGroup ReservedForGroup_1;

	// Token: 0x04000AFA RID: 2810
	[SerializeField]
	public int _connectionGroup = -1;

	// Token: 0x04000AFB RID: 2811
	[SerializeField]
	public BotZone _botZone;
}
