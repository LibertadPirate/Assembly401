using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000324 RID: 804
public abstract class GClass102 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004B6 RID: 1206
	// (get) Token: 0x060018C4 RID: 6340 RVA: 0x0018682D File Offset: 0x00184A2D
	// (set) Token: 0x060018C5 RID: 6341 RVA: 0x00186835 File Offset: 0x00184A35
	public GInterface6 GInterface6_0 { get; set; }

	// Token: 0x060018C6 RID: 6342 RVA: 0x0018683E File Offset: 0x00184A3E
	public GClass102(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060018C7 RID: 6343 RVA: 0x00186848 File Offset: 0x00184A48
	public void SetCarePosition(Vector3 lootPosition)
	{
		this.Vector3_0 = lootPosition;
	}

	// Token: 0x060018C8 RID: 6344 RVA: 0x00186851 File Offset: 0x00184A51
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		data.CarePositions = this.GetCarePos(data.CarePositions);
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x060018C9 RID: 6345 RVA: 0x002D047C File Offset: 0x002CE67C
	public HashSet<Vector3> GetCarePos(HashSet<Vector3> prevPositions)
	{
		HashSet<Vector3> hashSet = prevPositions;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.ShallAttack())
		{
			if (goalEnemy == null)
			{
				hashSet.Add(this.Vector3_0);
			}
			else if (this.Nullable_1 != null)
			{
				hashSet = new HashSet<Vector3>
				{
					this.Nullable_1.Value
				};
			}
		}
		else if (goalEnemy != null && Time.time - goalEnemy.TimeLastSeen > this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_TAKE_CARE_ABOULT_ENEMY_DELTA && !this.method_14())
		{
			hashSet.Clear();
			hashSet.Add(this.Vector3_0);
			hashSet.Add(goalEnemy.EnemyLastPositionReal);
		}
		return hashSet;
	}

	// Token: 0x060018CA RID: 6346 RVA: 0x0018686E File Offset: 0x00184A6E
	public void method_13(GInterface6 bossData)
	{
		this.GInterface6_0 = bossData;
		GInterface6 ginterface6_ = this.GInterface6_0;
		this.GInterface6_0.OnThrowRequest += this.method_15;
	}

	// Token: 0x060018CB RID: 6347
	public abstract bool ShallAttack();

	// Token: 0x060018CC RID: 6348 RVA: 0x002D0534 File Offset: 0x002CE734
	public bool method_14()
	{
		bool result;
		if (!(result = this.GInterface6_0.ISeeEnemy()))
		{
			foreach (BotOwner botOwner in this.GInterface6_0.FollowersPositions().Keys)
			{
				if (botOwner.Memory.GoalEnemy != null && botOwner.Memory.GoalEnemy.IsVisible)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	// Token: 0x060018CD RID: 6349 RVA: 0x002D05C0 File Offset: 0x002CE7C0
	public void method_15()
	{
		if (this.GInterface6_0.CanStartSuppress() && this.BotOwner_0.Memory.GoalEnemy != null)
		{
			this.GInterface6_0.SupressRequestTaken();
			this.BotOwner_0.SuppressShoot.Init(this.BotOwner_0.Memory.GoalEnemy, null);
			base.CalcActionNextFrame(new BotLogicDecision?(BotLogicDecision.suppressFire));
		}
	}

	// Token: 0x060018CE RID: 6350 RVA: 0x00186895 File Offset: 0x00184A95
	public override void Dispose()
	{
		if (this.GInterface6_0 != null)
		{
			this.GInterface6_0.OnThrowRequest -= this.method_15;
		}
		base.Dispose();
	}

	// Token: 0x04001184 RID: 4484
	[NonSerialized]
	public Vector3? Nullable_1;

	// Token: 0x04001185 RID: 4485
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001186 RID: 4486
	[CompilerGenerated]
	[NonSerialized]
	public GInterface6 Ginterface6_0;
}
