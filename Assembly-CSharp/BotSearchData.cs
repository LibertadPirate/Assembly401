using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020003AD RID: 941
public class BotSearchData : GClass429
{
	// Token: 0x06001E14 RID: 7700 RVA: 0x002ED6D8 File Offset: 0x002EB8D8
	public static BotSearchData Create(BotOwner bot)
	{
		WildSpawnType role = bot.Profile.Info.Settings.Role;
		if (role <= WildSpawnType.followerGluharScout)
		{
			if (role != WildSpawnType.bossKilla)
			{
				switch (role)
				{
				case WildSpawnType.cursedAssault:
					break;
				case WildSpawnType.bossGluhar:
				case WildSpawnType.followerGluharSecurity:
					goto IL_56;
				case WildSpawnType.followerGluharAssault:
				case WildSpawnType.followerGluharScout:
					return new GClass470(bot);
				default:
					goto IL_56;
				}
			}
			return new GClass471(bot);
		}
		if (role == WildSpawnType.bossTagillaAgro || role == WildSpawnType.tagillaHelperAgro)
		{
			return new GClass469(bot);
		}
		IL_56:
		return new BotSearchData(bot);
	}

	// Token: 0x170004E1 RID: 1249
	// (get) Token: 0x06001E15 RID: 7701 RVA: 0x0018AE88 File Offset: 0x00189088
	// (set) Token: 0x06001E16 RID: 7702 RVA: 0x0018AE90 File Offset: 0x00189090
	public BotSearchPoint SearchPoint { get; set; }

	// Token: 0x06001E17 RID: 7703 RVA: 0x0018AE99 File Offset: 0x00189099
	public BotSearchData([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001E18 RID: 7704 RVA: 0x0018AEA9 File Offset: 0x001890A9
	public virtual void Activate()
	{
	}

	// Token: 0x06001E19 RID: 7705 RVA: 0x002ED748 File Offset: 0x002EB948
	public void RefreshSearchPoint()
	{
		if (this.NextPosibleCheckTime > Time.time)
		{
			return;
		}
		this.BotOwner_0.Mover.Sprint(false, true);
		this.NextPosibleCheckTime = Time.time + 10f;
		BotSearchPoint nextSearchPoint = this.method_1();
		this.method_0(nextSearchPoint);
	}

	// Token: 0x06001E1A RID: 7706 RVA: 0x002ED794 File Offset: 0x002EB994
	public virtual void UpdateByNode()
	{
		this.RefreshSearchPoint();
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
		if (this.SearchPoint == null)
		{
			this.BotOwner_0.StopMove();
			return;
		}
		bool flag = true;
		float sqrMagnitude = (this.BotOwner_0.Transform.position - this.SearchPoint.Position).sqrMagnitude;
		float num;
		BotOwner closestFriend = this.BotOwner_0.Covers.GetClosestFriend(out num);
		if (sqrMagnitude < 1f)
		{
			this.method_4();
			return;
		}
		if (closestFriend != null && num < LocalBotSettingsProviderClass.Core.MIN_DIST_CLOSE_DEF)
		{
			float sqrMagnitude2 = (closestFriend.Transform.position - this.SearchPoint.Position).sqrMagnitude;
			flag = (sqrMagnitude < sqrMagnitude2);
		}
		if (!flag)
		{
			this.BotOwner_0.Mover.Sprint(false, true);
			this.BotOwner_0.StopMove();
			return;
		}
		Vector3 vector = this.BotOwner_0.Position - this.SearchPoint.Position;
		if (vector.y < this.BotOwner_0.Settings.FileSettings.Move.Y_APPROXIMATION)
		{
			vector.y = 0f;
		}
		if (vector.sqrMagnitude >= 4f)
		{
			if (this.NextPosibleGoRefresh < Time.time)
			{
				this.NextPosibleGoRefresh = Time.time + 4f;
				this.GoStraightCoverPoint(this.SearchPoint.Position);
			}
			return;
		}
		this.method_4();
	}

	// Token: 0x06001E1B RID: 7707 RVA: 0x002ED914 File Offset: 0x002EBB14
	public void GoStraightCoverPoint(Vector3 goTo)
	{
		this.BotOwner_0.Sprint(false, true);
		this.BotOwner_0.SetTargetMoveSpeed(1f);
		NavMeshPathStatus navMeshPathStatus = this.BotOwner_0.GoToPoint(goTo, false, -1f, true, false, true, false, false);
		this.IsReachableLast = (navMeshPathStatus == NavMeshPathStatus.PathComplete);
		this.Going = true;
		if (!this.IsReachableLast)
		{
			this.BotOwner_0.StopMove();
		}
		CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, null, false, 1000);
		if (closestPoint == null)
		{
			return;
		}
		if ((this.BotOwner_0.Position - closestPoint.Position).sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Cover.CLOSE_DIST_POINT_SQRT)
		{
			this.ClosePoint = closestPoint;
		}
		this.BotOwner_0.LookData.SetLookPointByHearing(this.ClosePoint);
	}

	// Token: 0x06001E1C RID: 7708 RVA: 0x002ED9F8 File Offset: 0x002EBBF8
	public void method_0(BotSearchPoint nextSearchPoint)
	{
		if (nextSearchPoint == null)
		{
			this.SearchPoint = null;
			return;
		}
		if (this.LastSearchPoint == null)
		{
			this.SearchPoint = nextSearchPoint;
			return;
		}
		if (this.LastSearchPoint.TypeSearch != nextSearchPoint.TypeSearch)
		{
			this.SearchPoint = nextSearchPoint;
			return;
		}
		if ((this.LastSearchPoint.Position - nextSearchPoint.Position).sqrMagnitude < 1f)
		{
			this.SearchPoint = null;
			return;
		}
		this.SearchPoint = nextSearchPoint;
	}

	// Token: 0x06001E1D RID: 7709 RVA: 0x002EDA70 File Offset: 0x002EBC70
	public BotSearchPoint method_1()
	{
		BotSearchPoint botSearchPoint = this.method_3();
		if (botSearchPoint != null)
		{
			return botSearchPoint;
		}
		return this.method_2();
	}

	// Token: 0x06001E1E RID: 7710 RVA: 0x002EDA90 File Offset: 0x002EBC90
	public BotSearchPoint method_2()
	{
		GoalTargetClass goalTarget = this.BotOwner_0.Memory.GoalTarget;
		if (!goalTarget.HavePlaceTarget())
		{
			return null;
		}
		if (goalTarget.GoalTarget.IsCome)
		{
			return null;
		}
		this.method_5();
		return new GClass539(goalTarget);
	}

	// Token: 0x06001E1F RID: 7711 RVA: 0x002EDAD4 File Offset: 0x002EBCD4
	public BotSearchPoint method_3()
	{
		Vector3? vector = null;
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			if (this.BotOwner_0.Memory.GoalEnemy.ShallKnowEnemyLate())
			{
				vector = new Vector3?(this.BotOwner_0.Memory.GoalEnemy.EnemyLastPosition);
			}
		}
		else if (this.BotOwner_0.Memory.LastEnemy != null && Time.time - this.LastCheckEnemyPos > 50f)
		{
			this.LastCheckEnemyPos = Time.time;
			vector = new Vector3?(this.BotOwner_0.Memory.LastEnemy.EnemyLastPosition);
		}
		if (vector != null)
		{
			return new BotSearchPoint(vector.Value, EBotSearchPoint.playerPosition);
		}
		return null;
	}

	// Token: 0x06001E20 RID: 7712 RVA: 0x002EDB94 File Offset: 0x002EBD94
	public void method_4()
	{
		BotSearchPoint searchPoint = this.SearchPoint;
		if (searchPoint != null)
		{
			searchPoint.Come();
		}
		this.BotOwner_0.SetPose(0.01f);
		this.BotOwner_0.StopMove();
		this.LastSearchPoint = this.SearchPoint;
		this.NextPosibleCheckTime = Time.time + 1f;
		this.SearchPoint = null;
	}

	// Token: 0x06001E21 RID: 7713 RVA: 0x0018AEAB File Offset: 0x001890AB
	public void method_5()
	{
		if (this.UpdatePointTimer < Time.time)
		{
			this.UpdatePointTimer = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
			this.Going = false;
		}
	}

	// Token: 0x06001E22 RID: 7714 RVA: 0x0018AEE7 File Offset: 0x001890E7
	public void Dispose()
	{
		this.LastSearchPoint = null;
		this.SearchPoint = null;
		this.ClosePoint = null;
	}

	// Token: 0x040015DC RID: 5596
	[NonSerialized]
	public bool Going;

	// Token: 0x040015DD RID: 5597
	[NonSerialized]
	public float UpdatePointTimer;

	// Token: 0x040015DE RID: 5598
	[NonSerialized]
	public bool IsReachableLast = true;

	// Token: 0x040015DF RID: 5599
	[NonSerialized]
	public CustomNavigationPoint ClosePoint;

	// Token: 0x040015E0 RID: 5600
	[NonSerialized]
	public float NextPosibleCheckTime;

	// Token: 0x040015E1 RID: 5601
	[NonSerialized]
	public float NextPosibleGoRefresh;

	// Token: 0x040015E2 RID: 5602
	[NonSerialized]
	public float LastCheckEnemyPos;

	// Token: 0x040015E4 RID: 5604
	[NonSerialized]
	public BotSearchPoint LastSearchPoint;
}
