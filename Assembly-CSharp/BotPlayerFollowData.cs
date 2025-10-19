using System;
using Comfort.Common;
using EFT;
using EFT.Game.Spawning;
using UnityEngine;

// Token: 0x0200028E RID: 654
public class BotPlayerFollowData : GClass429
{
	// Token: 0x17000417 RID: 1047
	// (get) Token: 0x06001192 RID: 4498 RVA: 0x001815A4 File Offset: 0x0017F7A4
	// (set) Token: 0x06001193 RID: 4499 RVA: 0x001815AC File Offset: 0x0017F7AC
	public bool HaveFound { get; set; }

	// Token: 0x17000418 RID: 1048
	// (get) Token: 0x06001194 RID: 4500 RVA: 0x001815B5 File Offset: 0x0017F7B5
	public bool HaveToFollow
	{
		get
		{
			return this.ToFollow != null;
		}
	}

	// Token: 0x17000419 RID: 1049
	// (get) Token: 0x06001195 RID: 4501 RVA: 0x001815C0 File Offset: 0x0017F7C0
	public string FollowGroupId
	{
		get
		{
			return this.ToFollow.GroupId;
		}
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x001815CD File Offset: 0x0017F7CD
	public BotPlayerFollowData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x002AEDC8 File Offset: 0x002ACFC8
	public void UpdateFromNode()
	{
		Vector3 vector = this.ToFollow.Position + GClass855.NormalizeFastSelf(this.ToFollow.LookDirection) * 1f + this.Offset;
		float sqrMagnitude = (vector - this.LastPlayerConnectionPlace).sqrMagnitude;
		float num = Time.time - this.LastPlayerConnectionTime;
		if (sqrMagnitude < this.SDIST_CHECK && num < this.PERIOD_CHECK)
		{
			if (this.NextRefreshGoTo > Time.time)
			{
				return;
			}
			this.NextRefreshGoTo = Time.time + 4f;
			if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && (this.BotOwner_0.Memory.CurCustomCoverPoint.Position - this.BotOwner_0.Position).sqrMagnitude > 2f)
			{
				this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.BotOwner_0.Memory.CurCustomCoverPoint, true);
				this.BotOwner_0.Mover.GoToPoint(this.BotOwner_0.Memory.CurCustomCoverPoint, false, false);
			}
			return;
		}
		else
		{
			this.BotOwner_0.SetTargetMoveSpeed(1f);
			if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, true, null))
			{
				if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.StrategyType == PointWithNeighborType.ambush)
				{
					this.BotOwner_0.SetPose(0.1f);
				}
				else
				{
					this.BotOwner_0.SetPose(1f);
				}
				this.BotOwner_0.StopMove();
			}
			else
			{
				this.BotOwner_0.SetPose(1f);
			}
			this.method_4();
			if (!this.SprintNow || !this.BotOwner_0.HasPathAndNotComplete)
			{
				this.BotOwner_0.LookData.SetLookPointByHearing(null);
			}
			this.BotOwner_0.Sprint(this.SprintNow, true);
			this.LastPlayerConnectionTime = Time.time;
			this.LastPlayerConnectionPlace = vector;
			CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(vector, null, false, 1000);
			if (closestPoint == null)
			{
				return;
			}
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(closestPoint, true);
			if (this.NextRefreshGoTo > Time.time)
			{
				return;
			}
			this.NextRefreshGoTo = Time.time + 4f;
			this.BotOwner_0.Mover.GoToPoint(closestPoint, false, false);
			return;
		}
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x002AF050 File Offset: 0x002AD250
	public void SetToFollow(IPlayer player)
	{
		if (this.HaveFound)
		{
			return;
		}
		this.HaveFound = true;
		this.ToFollow = player;
		this.BotOwner_0.BotsGroup.RemoveEnemy(this.ToFollow, EBotEnemyCause.doFollow);
		IPlayersCollection players = this.BotOwner_0.BotsGroup.BotGame.BotsController.Players;
		if (!player.GroupId.IsNullOrEmpty<char>())
		{
			foreach (IPlayer player2 in players)
			{
				if (player2.GroupId == player.GroupId)
				{
					this.BotOwner_0.BotsGroup.RemoveEnemy(player2, EBotEnemyCause.doFollow2);
				}
			}
		}
		this.BotOwner_0.Memory.OnAddEnemy += this.method_2;
		Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.ToFollow.ProfileId).GetPlayer.BeingHitAction += this.method_3;
		this.ToFollow.HealthController.DiedEvent += this.method_5;
		this.BotOwner_0.BotsGroup.BotGame.BotsController.Bots.OnPlayerRemove += this.method_0;
		this.BotOwner_0.BotsGroup.Lock();
	}

	// Token: 0x06001199 RID: 4505 RVA: 0x002AF1B0 File Offset: 0x002AD3B0
	public bool IsEnoughtDist()
	{
		return (this.BotOwner_0.Position - this.ToFollow.Position).sqrMagnitude < this.SDIST_NOT_TO_FOLLOW;
	}

	// Token: 0x0600119A RID: 4506 RVA: 0x00181602 File Offset: 0x0017F802
	public bool IsFollower(IPlayer player)
	{
		return this.HaveToFollow && player.Id == this.ToFollow.Id;
	}

	// Token: 0x0600119B RID: 4507 RVA: 0x00181621 File Offset: 0x0017F821
	public void method_0(Player person)
	{
		if (!this.HaveFound)
		{
			return;
		}
		this.method_1(person);
	}

	// Token: 0x0600119C RID: 4508 RVA: 0x002AF1E8 File Offset: 0x002AD3E8
	public void method_1(IPlayer person)
	{
		if (this.ToFollow != null && person != null && this.ToFollow.Id == person.Id)
		{
			this.BotOwner_0.Memory.OnAddEnemy -= this.method_2;
			this.HaveFound = false;
			this.method_6();
		}
	}

	// Token: 0x0600119D RID: 4509 RVA: 0x002AF23C File Offset: 0x002AD43C
	public void method_2(IPlayer person)
	{
		if (!this.HaveFound)
		{
			return;
		}
		if (this.ToFollow != null && this.ToFollow.Id == person.Id)
		{
			this.BotOwner_0.Memory.OnAddEnemy -= this.method_2;
			this.HaveFound = false;
			this.method_6();
		}
	}

	// Token: 0x0600119E RID: 4510 RVA: 0x002AF298 File Offset: 0x002AD498
	public void method_3(DamageInfoStruct damageInfo, EBodyPart eBodyPart, float val)
	{
		if (damageInfo.Player == null)
		{
			return;
		}
		if (this.ToFollow != null && damageInfo.Player.iPlayer.Id == this.ToFollow.Id)
		{
			return;
		}
		this.BotOwner_0.BotsGroup.AddEnemy(damageInfo.Player.iPlayer, EBotEnemyCause.followGetHit);
		EnemyInfo enemyInfo;
		if (this.BotOwner_0.EnemiesController.EnemyInfos.TryGetValue(damageInfo.Player.iPlayer, out enemyInfo))
		{
			enemyInfo.SetVisible(true);
		}
	}

	// Token: 0x0600119F RID: 4511 RVA: 0x002AF320 File Offset: 0x002AD520
	public void method_4()
	{
		if (Time.time - this.SetSprintTime > 4f)
		{
			if (!this.SprintNow)
			{
				if ((this.ToFollow.Position - this.BotOwner_0.Position).sqrMagnitude > this.SDIST_SPRINT)
				{
					this.SetSprintTime = Time.time;
					this.SprintNow = true;
					return;
				}
			}
			else
			{
				if ((this.ToFollow.Position - this.BotOwner_0.Position).sqrMagnitude < this.SDIST_SPRINT)
				{
					this.SetSprintTime = Time.time;
					this.SprintNow = true;
					return;
				}
				this.SetSprintTime = Time.time;
				this.SprintNow = false;
			}
		}
	}

	// Token: 0x060011A0 RID: 4512 RVA: 0x00181633 File Offset: 0x0017F833
	public void method_5(EDamageType obj)
	{
		this.method_1(this.ToFollow);
	}

	// Token: 0x060011A1 RID: 4513 RVA: 0x002AF3DC File Offset: 0x002AD5DC
	public void method_6()
	{
		if (this.ToFollow != null)
		{
			Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.ToFollow.ProfileId).GetPlayer.BeingHitAction -= this.method_3;
			this.ToFollow.HealthController.DiedEvent -= this.method_5;
			this.ToFollow = null;
		}
	}

	// Token: 0x060011A2 RID: 4514 RVA: 0x00181641 File Offset: 0x0017F841
	public void Dispose()
	{
		this.method_1(this.ToFollow);
	}

	// Token: 0x04000DEE RID: 3566
	[NonSerialized]
	public Vector3 Offset;

	// Token: 0x04000DEF RID: 3567
	[NonSerialized]
	public Vector3 LastPlayerConnectionPlace;

	// Token: 0x04000DF0 RID: 3568
	[NonSerialized]
	public float LastPlayerConnectionTime;

	// Token: 0x04000DF1 RID: 3569
	[NonSerialized]
	public float SetSprintTime;

	// Token: 0x04000DF2 RID: 3570
	[NonSerialized]
	public float NextRefreshGoTo;

	// Token: 0x04000DF3 RID: 3571
	[NonSerialized]
	public IPlayer ToFollow;

	// Token: 0x04000DF4 RID: 3572
	[NonSerialized]
	public bool SprintNow;

	// Token: 0x04000DF5 RID: 3573
	[NonSerialized]
	public float SDIST_NOT_TO_FOLLOW = 10000f;

	// Token: 0x04000DF6 RID: 3574
	[NonSerialized]
	public float SDIST_CHECK = 25f;

	// Token: 0x04000DF7 RID: 3575
	[NonSerialized]
	public float SDIST_SPRINT = 25f;

	// Token: 0x04000DF8 RID: 3576
	[NonSerialized]
	public float PERIOD_CHECK = 5.5f;
}
