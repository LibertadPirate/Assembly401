using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.MovingPlatforms;

// Token: 0x020003FE RID: 1022
public class GClass556 : GClass555
{
	// Token: 0x0600215E RID: 8542 RVA: 0x002FC528 File Offset: 0x002FA728
	public GClass556(BotOwner owner, IGetProfileData data, string name, string nameAlt, IBossToFollow bossToFollow) : base(owner, data, name)
	{
		this.IbossToFollow_0 = bossToFollow;
		this.String_1 = nameAlt;
		if (this.IbossToFollow_0.IsAI)
		{
			GClass435 gclass = this.IbossToFollow_0.Player().AIData.BotOwner.Boss.BossLogic as GClass435;
			if (gclass != null && gclass.HaveTrainInfo)
			{
				BotEventHandler instance = Singleton<BotEventHandler>.Instance;
				if (instance != null)
				{
					instance.OnTrainCome += this.method_6;
				}
			}
		}
	}

	// Token: 0x0600215F RID: 8543 RVA: 0x002FC5A8 File Offset: 0x002FA7A8
	public override PatrolPointContainer FindNextPoint(bool withSetting, bool withoutNext, int minSubTargets = -1, bool canCut = true, GDelegate4 pointFilter = null)
	{
		if (this.Owner.Profile.Info.Settings.Role != WildSpawnType.followerGluharSecurity)
		{
			PatrolPointContainer patrolPointContainer = this.method_4();
			base.PointControl.SetTarget(patrolPointContainer, -1);
			return patrolPointContainer;
		}
		return base.FindNextPoint(withSetting, withoutNext, this.Owner.Boss.Followers.Count, false, pointFilter);
	}

	// Token: 0x06002160 RID: 8544 RVA: 0x0018D133 File Offset: 0x0018B333
	public override bool IsWaySuitableByNameId(string nameId)
	{
		if (this.Bool_0)
		{
			return this.String_1 == nameId;
		}
		return this.String_0 == nameId;
	}

	// Token: 0x06002161 RID: 8545 RVA: 0x002FC60C File Offset: 0x002FA80C
	public override bool TryToFindWay(out PatrolWay way, out float delta)
	{
		way = null;
		delta = this.Owner.Settings.FileSettings.Patrol.CHANGE_WAY_TIME;
		List<PatrolWay> list = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(this.method_7)).ToList<PatrolWay>();
		if (list.Count == 0)
		{
			return false;
		}
		PatrolWay patrolWay = list.RandomElement<PatrolWay>();
		if (patrolWay != null)
		{
			way = patrolWay;
			return true;
		}
		return false;
	}

	// Token: 0x06002162 RID: 8546 RVA: 0x0018D156 File Offset: 0x0018B356
	public override string GetDebugName()
	{
		if (this.Bool_0)
		{
			return this.String_1;
		}
		return this.String_0;
	}

	// Token: 0x06002163 RID: 8547 RVA: 0x002FC684 File Offset: 0x002FA884
	public override void Dispose()
	{
		BotEventHandler instance = Singleton<BotEventHandler>.Instance;
		if (instance != null)
		{
			instance.OnTrainCome -= this.method_6;
		}
		base.Dispose();
	}

	// Token: 0x06002164 RID: 8548 RVA: 0x002FC6B4 File Offset: 0x002FA8B4
	public PatrolPointContainer method_4()
	{
		PatrolPointContainer patrolPointContainer = this.method_5();
		if (patrolPointContainer == null)
		{
			PatrolWay way;
			float num;
			if (this.TryToFindWay(out way, out num))
			{
				base.PointControl.SetWay(way, new GDelegate5(base.FindNextPoint), null);
			}
			patrolPointContainer = this.method_5();
			if (patrolPointContainer == null)
			{
				patrolPointContainer = new PatrolPointContainer(base.PointControl.Way.Points.RandomElement<PatrolPoint>());
			}
		}
		return patrolPointContainer;
	}

	// Token: 0x06002165 RID: 8549 RVA: 0x002FC718 File Offset: 0x002FA918
	public PatrolPointContainer method_5()
	{
		float num = float.MaxValue;
		PatrolPointContainer result = null;
		foreach (PatrolPoint patrolPoint in base.PointControl.Way.Points)
		{
			if (patrolPoint.IsFreeFor(this.Owner))
			{
				float sqrMagnitude = (patrolPoint.Position - this.IbossToFollow_0.PatrollingData.CurTargetPoint).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = new PatrolPointContainer(patrolPoint);
				}
			}
		}
		return result;
	}

	// Token: 0x06002166 RID: 8550 RVA: 0x002FC7BC File Offset: 0x002FA9BC
	public void method_6(Locomotive.ETravelState obj)
	{
		if (obj == Locomotive.ETravelState.OnRouteToDestination)
		{
			this.Bool_0 = true;
			this.Owner.PatrollingData.PointChooser.ShallChangeWay(true);
			return;
		}
		if (obj != Locomotive.ETravelState.OnRouteBack)
		{
			return;
		}
		this.Bool_0 = false;
		this.Owner.PatrollingData.PointChooser.ShallChangeWay(true);
	}

	// Token: 0x06002167 RID: 8551 RVA: 0x002FC810 File Offset: 0x002FAA10
	[CompilerGenerated]
	public bool method_7(PatrolWay x)
	{
		return x.HaveFreeSpace() && x.CanBeUsedByRole(this.Owner.Profile.Info.Settings.Role) && x.PatrolType == PatrolType.boss && x.Suitable(this.Owner, this.IgetProfileData_0);
	}

	// Token: 0x040017C6 RID: 6086
	[NonSerialized]
	public string String_1;

	// Token: 0x040017C7 RID: 6087
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040017C8 RID: 6088
	[NonSerialized]
	public IBossToFollow IbossToFollow_0;
}
