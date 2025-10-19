using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.MovingPlatforms;
using UnityEngine;

// Token: 0x02000403 RID: 1027
public class GClass558 : PatrolPointChooserBasic
{
	// Token: 0x06002189 RID: 8585 RVA: 0x002FD450 File Offset: 0x002FB650
	public GClass558(BotOwner owner, IGetProfileData data, string name, string nameAlt) : base(owner)
	{
		this.String_0 = nameAlt;
		this.String_1 = name;
		GClass435 gclass = owner.Boss.BossLogic as GClass435;
		if (gclass != null && gclass.HaveTrainInfo)
		{
			BotEventHandler instance = Singleton<BotEventHandler>.Instance;
			if (instance != null)
			{
				instance.OnTrainCome += this.method_3;
			}
		}
	}

	// Token: 0x0600218A RID: 8586 RVA: 0x002FD4AC File Offset: 0x002FB6AC
	public override void Dispose()
	{
		BotEventHandler instance = Singleton<BotEventHandler>.Instance;
		if (instance != null)
		{
			instance.OnTrainCome -= this.method_3;
		}
		base.Dispose();
	}

	// Token: 0x0600218B RID: 8587 RVA: 0x002FD4DC File Offset: 0x002FB6DC
	public override PatrolPointContainer FindNextPoint(bool withSetting, bool withoutNext, int minSubTargets = -1, bool canCut = true, GDelegate4 pointFilter = null)
	{
		float num = float.MaxValue;
		PatrolPoint patrolPoint = null;
		foreach (PatrolPoint patrolPoint2 in base.PointControl.Way.Points)
		{
			if (patrolPoint2.IsFreeFor(this.Owner))
			{
				float sqrMagnitude = (patrolPoint2.Position - this.Owner.Position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					patrolPoint = patrolPoint2;
				}
			}
		}
		if (patrolPoint == null)
		{
			this.method_4();
			patrolPoint = base.PointControl.Way.Points.RandomElement<PatrolPoint>();
		}
		return new PatrolPointContainer(patrolPoint);
	}

	// Token: 0x0600218C RID: 8588 RVA: 0x0018D208 File Offset: 0x0018B408
	public override bool IsWaySuitableByNameId(string nameTest)
	{
		if (this.Bool_0)
		{
			return this.String_0 == nameTest;
		}
		return this.String_1 == nameTest;
	}

	// Token: 0x0600218D RID: 8589 RVA: 0x002FD5A0 File Offset: 0x002FB7A0
	public override bool TryToFindWay(out PatrolWay way, out float delta)
	{
		List<PatrolWay> list = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(this.method_5)).ToList<PatrolWay>();
		if (list.Count == 0)
		{
			this.method_4();
			return base.TryToFindWay(out way, out delta);
		}
		way = list.RandomElement<PatrolWay>();
		delta = this.Owner.Settings.FileSettings.Patrol.CHANGE_WAY_TIME;
		if (way.PatrolType == PatrolType.reserved)
		{
			delta = this.Owner.Settings.FileSettings.Patrol.RESERVE_OUT_TIME;
		}
		this.NextChangeWay = Time.time + delta * GClass856.Random(0.6f, 1.4f);
		return true;
	}

	// Token: 0x0600218E RID: 8590 RVA: 0x002FD65C File Offset: 0x002FB85C
	public void method_3(Locomotive.ETravelState obj)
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

	// Token: 0x0600218F RID: 8591 RVA: 0x0018D22B File Offset: 0x0018B42B
	public void method_4()
	{
	}

	// Token: 0x06002190 RID: 8592 RVA: 0x002FD6B0 File Offset: 0x002FB8B0
	[CompilerGenerated]
	public bool method_5(PatrolWay x)
	{
		return x.PatrolType == PatrolType.boss && x.CanBeUsedByRole(this.Owner.Profile.Info.Settings.Role) && x.Suitable(this.Owner, this.IgetProfileData_0);
	}

	// Token: 0x040017D0 RID: 6096
	[NonSerialized]
	public string String_0;

	// Token: 0x040017D1 RID: 6097
	[NonSerialized]
	public string String_1;

	// Token: 0x040017D2 RID: 6098
	[NonSerialized]
	public IGetProfileData IgetProfileData_0;

	// Token: 0x040017D3 RID: 6099
	[NonSerialized]
	public bool Bool_0;
}
