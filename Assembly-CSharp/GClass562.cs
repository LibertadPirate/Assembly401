using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000407 RID: 1031
public class GClass562 : PatrolPointChooserBasic
{
	// Token: 0x0600219E RID: 8606 RVA: 0x0018D313 File Offset: 0x0018B513
	public GClass562(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600219F RID: 8607 RVA: 0x002FD9A0 File Offset: 0x002FBBA0
	public override PatrolPointContainer FindNextPoint(bool withSetting, bool withoutNext, int minSubTargets = -1, bool canCut = true, GDelegate4 pointFilter = null)
	{
		GClass562.Class256 @class = new GClass562.Class256();
		@class.gclass562_0 = this;
		@class.minSubTargets = minSubTargets;
		@class.pointFilter = pointFilter;
		bool flag = base.PointControl.Way.PatrolType == PatrolType.patrolling && canCut;
		PatrolPointContainer patrolPointContainer = null;
		if (withoutNext)
		{
			base.PointControl.SetReservedPatrolPoint(null, -1);
		}
		else
		{
			patrolPointContainer = base.GetTargetNext();
		}
		if (patrolPointContainer == null)
		{
			List<PatrolPoint> list = base.PointControl.Way.Points.Where(new Func<PatrolPoint, bool>(@class.method_0)).ToList<PatrolPoint>();
			list = this.method_3(list);
			if (list.Count > 0)
			{
				PatrolPoint patrolPoint = list.RandomElement<PatrolPoint>();
				if (patrolPoint != null)
				{
					patrolPointContainer = new PatrolPointContainer(patrolPoint);
				}
			}
		}
		if (patrolPointContainer != null)
		{
			if (flag && GClass856.IsTrue100(this.Owner.Settings.FileSettings.Patrol.CHANCE_TO_CUT_WAY_0_100))
			{
				base.PathDistCoef = GClass856.Random(this.Owner.Settings.FileSettings.Patrol.CUT_WAY_MIN_0_1, this.Owner.Settings.FileSettings.Patrol.CUT_WAY_MAX_0_1);
			}
			else
			{
				base.PathDistCoef = 1f;
			}
			base.WasCutted = (base.PathDistCoef < 0.95f);
			if (withSetting)
			{
				base.PointControl.SetTarget(patrolPointContainer, -1);
			}
			return patrolPointContainer;
		}
		IReadOnlyList<PatrolPoint> list2 = this.method_3(base.PointControl.Way.Points);
		if (!this.ErrorPrinted)
		{
			this.ErrorPrinted = true;
			string name = base.PointControl.Way.name;
			int maxPersons = base.PointControl.Way.MaxPersons;
			int count = base.PointControl.Way.Points.Count;
			BotZone botZone = this.Owner.BotsGroup.BotZone;
			this.ToString();
		}
		return new PatrolPointContainer(list2.RandomElement<PatrolPoint>());
	}

	// Token: 0x060021A0 RID: 8608 RVA: 0x002FDB6C File Offset: 0x002FBD6C
	public List<PatrolPoint> method_3(List<PatrolPoint> points)
	{
		List<PatrolPoint> list = new List<PatrolPoint>();
		int i = 0;
		IL_AE:
		while (i < points.Count)
		{
			PatrolPoint patrolPoint = points[i];
			bool flag = true;
			for (int j = 0; j < this.Owner.BotsGroup.MembersCount; j++)
			{
				BotOwner botOwner = this.Owner.BotsGroup.Member(j);
				PatrolPointContainer curPatrolPoint = botOwner.PatrollingData.CurPatrolPoint;
				if (!(botOwner == this.Owner) && curPatrolPoint != null)
				{
					float num = patrolPoint.Position.SqrDistance(curPatrolPoint.Position);
					if (num < this.Float_0 * this.Float_0 || num > this.Float_1 * this.Float_1)
					{
						flag = false;
						IL_A0:
						if (flag)
						{
							list.Add(patrolPoint);
						}
						i++;
						goto IL_AE;
					}
				}
			}
			goto IL_A0;
		}
		if (list.Count == 0)
		{
			return points;
		}
		return list;
	}

	// Token: 0x060021A1 RID: 8609 RVA: 0x002FDC40 File Offset: 0x002FBE40
	public override bool TryToFindWay(out PatrolWay way, out float delta)
	{
		List<PatrolWay> list2;
		if (GClass856.IsTrue100(this.Owner.Settings.FileSettings.Boss.CHANCE_USE_RESERVE_PATROL_100))
		{
			List<PatrolWay> list = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(this.method_4)).ToList<PatrolWay>();
			if (list.Count == 0)
			{
				list2 = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(GClass562.Class255.class255_0.method_0)).ToList<PatrolWay>();
			}
			else
			{
				list2 = list;
			}
		}
		else if (this.Owner.BotFollower.HaveBoss)
		{
			list2 = new List<PatrolWay>
			{
				this.Owner.BotFollower.BossToFollow.Player().AIData.BotOwner.PatrollingData.Way
			};
		}
		else
		{
			list2 = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(GClass562.Class255.class255_0.method_1)).ToList<PatrolWay>();
		}
		if (list2.Count == 0)
		{
			base.LogPatrolData();
			return base.TryToFindWay(out way, out delta);
		}
		way = list2.RandomElement<PatrolWay>();
		if (way == null)
		{
			way = this.Owner.BotsGroup.BotZone.PatrolWays.RandomElement<PatrolWay>();
		}
		delta = this.Owner.Settings.FileSettings.Patrol.CHANGE_WAY_TIME;
		if (way.PatrolType == PatrolType.reserved)
		{
			delta = this.Owner.Settings.FileSettings.Patrol.RESERVE_OUT_TIME;
		}
		this.NextChangeWay = Time.time + delta * GClass856.Random(0.6f, 1.4f);
		return true;
	}

	// Token: 0x060021A2 RID: 8610 RVA: 0x002FDE1C File Offset: 0x002FC01C
	[CompilerGenerated]
	public bool method_4(PatrolWay x)
	{
		return x.PatrolType == PatrolType.reserved && x.Points.Count >= this.Owner.Boss.Followers.Count && x.IsCloseToSelect(this.Owner, this.Owner.Settings.FileSettings.Patrol.CLOSE_TO_SELECT_RESERV_WAY);
	}

	// Token: 0x040017D8 RID: 6104
	[NonSerialized]
	public float Float_0 = 20f;

	// Token: 0x040017D9 RID: 6105
	[NonSerialized]
	public float Float_1 = 80f;

	// Token: 0x020022C4 RID: 8900
	[CompilerGenerated]
	[Serializable]
	public class Class255
	{
		// Token: 0x06010F09 RID: 69385 RVA: 0x0023045E File Offset: 0x0022E65E
		public bool method_0(PatrolWay x)
		{
			return x.PatrolType == PatrolType.boss;
		}

		// Token: 0x06010F0A RID: 69386 RVA: 0x00230469 File Offset: 0x0022E669
		public bool method_1(PatrolWay x)
		{
			return x.PatrolType == PatrolType.boss;
		}

		// Token: 0x0400D197 RID: 53655
		public static readonly GClass562.Class255 class255_0 = new GClass562.Class255();

		// Token: 0x0400D198 RID: 53656
		public static Func<PatrolWay, bool> func_0;

		// Token: 0x0400D199 RID: 53657
		public static Func<PatrolWay, bool> func_1;
	}

	// Token: 0x020022C5 RID: 8901
	[CompilerGenerated]
	public class Class256
	{
		// Token: 0x06010F0C RID: 69388 RVA: 0x006466F4 File Offset: 0x006448F4
		public bool method_0(PatrolPoint point)
		{
			return point.Owner == null && (point.transform.position - this.gclass562_0.Owner.Transform.position).sqrMagnitude > 4f && point.SubPointsCount > this.minSubTargets && point.IsFreeFor(this.gclass562_0.Owner) && (this.pointFilter == null || this.pointFilter(point));
		}

		// Token: 0x0400D19A RID: 53658
		public GClass562 gclass562_0;

		// Token: 0x0400D19B RID: 53659
		public int minSubTargets;

		// Token: 0x0400D19C RID: 53660
		public GDelegate4 pointFilter;
	}
}
