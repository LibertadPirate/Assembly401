using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using EFT;
using UnityEngine;

// Token: 0x02000401 RID: 1025
public class PatrolPointChooserBasic
{
	// Token: 0x17000588 RID: 1416
	// (get) Token: 0x06002170 RID: 8560 RVA: 0x0018D16D File Offset: 0x0018B36D
	// (set) Token: 0x06002171 RID: 8561 RVA: 0x0018D175 File Offset: 0x0018B375
	public bool WasCutted { get; set; }

	// Token: 0x17000589 RID: 1417
	// (get) Token: 0x06002172 RID: 8562 RVA: 0x0018D17E File Offset: 0x0018B37E
	// (set) Token: 0x06002173 RID: 8563 RVA: 0x0018D186 File Offset: 0x0018B386
	public float PathDistCoef { get; set; } = 1f;

	// Token: 0x1700058A RID: 1418
	// (get) Token: 0x06002174 RID: 8564 RVA: 0x0018D18F File Offset: 0x0018B38F
	public GClass504 PointControl
	{
		get
		{
			return this.Owner.PatrollingData.PointControl;
		}
	}

	// Token: 0x1700058B RID: 1419
	// (get) Token: 0x06002175 RID: 8565 RVA: 0x0018D1A1 File Offset: 0x0018B3A1
	public GClass509 PathControl
	{
		get
		{
			return this.Owner.PatrollingData.PatrolPathControl;
		}
	}

	// Token: 0x06002176 RID: 8566 RVA: 0x0018D1B3 File Offset: 0x0018B3B3
	public PatrolPointChooserBasic(BotOwner owner)
	{
		this.Owner = owner;
		this.CanChangeWays = (this.Owner.BotsGroup.BotZone.PatrolWays.Length > 1);
	}

	// Token: 0x06002177 RID: 8567 RVA: 0x002FC864 File Offset: 0x002FAA64
	public virtual void ChooseStartWay()
	{
		List<PatrolWay> list;
		if (this.Owner.Settings.FileSettings.Patrol.TRY_CHOOSE_RESERV_WAY_ON_START)
		{
			list = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(PatrolPointChooserBasic.Class251.class251_0.method_0)).ToList<PatrolWay>();
			if (list.Count == 0)
			{
				string.Concat(new string[]
				{
					"THIS bot need a RESERV type patrol way to start. But he can't find anyone!! ",
					this.Owner.Profile.Info.Settings.Role.ToString(),
					"  zone:",
					this.Owner.BotsGroup.BotZone.NameZone,
					".HOW TO FIX: Add patrol patrol reserve way to this zone."
				});
				list = this.Owner.BotsGroup.BotZone.PatrolWays.ToList<PatrolWay>();
			}
		}
		else
		{
			PatrolWay way;
			float num;
			if (this.TryToFindWay(out way, out num))
			{
				this.NextChangeWay = Time.time + num * GClass856.Random(0.6f, 1.4f);
				this.PointControl.SetWay(way, new GDelegate5(this.FindNextPoint), null);
				return;
			}
			if (this.Owner.PatrollingData.Way != null)
			{
				this.LogPatrolData();
			}
			list = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(PatrolPointChooserBasic.Class251.class251_0.method_1)).ToList<PatrolWay>();
		}
		if (list.Count == 0)
		{
			this.LogPatrolData();
			list = this.Owner.BotsGroup.BotZone.PatrolWays.ToList<PatrolWay>();
		}
		this.PointControl.SetWay(list.RandomElement<PatrolWay>(), new GDelegate5(this.FindNextPoint), null);
	}

	// Token: 0x06002178 RID: 8568 RVA: 0x002FCA48 File Offset: 0x002FAC48
	public PatrolPointContainer FindPointForFollower(BotOwner follower, PatrolWay way)
	{
		PatrolPointChooserBasic.Class252 @class = new PatrolPointChooserBasic.Class252();
		@class.follower = follower;
		PatrolPointContainer patrolPointContainer;
		if (way.PatrolType == PatrolType.reserved)
		{
			List<PatrolPoint> list = way.Points.Where(new Func<PatrolPoint, bool>(@class.method_0)).ToList<PatrolPoint>();
			if (list.Count > 0)
			{
				PatrolPoint patrolPoint = list.Where(new Func<PatrolPoint, bool>(PatrolPointChooserBasic.Class251.class251_0.method_2)).RandomElement<PatrolPoint>();
				if (patrolPoint != null)
				{
					patrolPointContainer = new PatrolPointContainer(patrolPoint);
					@class.follower.PatrollingData.PointControl.SetTarget(patrolPointContainer, -1);
					return patrolPointContainer;
				}
				patrolPoint = list.RandomElement<PatrolPoint>();
				patrolPointContainer = new PatrolPointContainer(patrolPoint);
				@class.follower.PatrollingData.PointControl.SetTarget(patrolPointContainer, -1);
				return patrolPointContainer;
			}
		}
		patrolPointContainer = this.Owner.PatrollingData.CurPatrolPoint;
		@class.follower.PatrollingData.PointControl.SetTarget(patrolPointContainer, @class.follower.BotFollower.Index);
		return patrolPointContainer;
	}

	// Token: 0x06002179 RID: 8569 RVA: 0x002FCB48 File Offset: 0x002FAD48
	public virtual PatrolPointContainer FindNextPoint(bool withSetting, bool withoutNext, int minSubTargets = -1, bool canCut = true, GDelegate4 pointFilter = null)
	{
		PatrolPointChooserBasic.Class253 @class = new PatrolPointChooserBasic.Class253();
		@class.patrolPointChooserBasic_0 = this;
		@class.minSubTargets = minSubTargets;
		@class.pointFilter = pointFilter;
		bool flag = this.PointControl.Way.PatrolType == PatrolType.patrolling && canCut;
		PatrolPointContainer patrolPointContainer = null;
		if (withoutNext)
		{
			this.PointControl.SetReservedPatrolPoint(null, -1);
		}
		else
		{
			patrolPointContainer = this.GetTargetNext();
		}
		if (patrolPointContainer == null)
		{
			List<PatrolPoint> list = this.PointControl.Way.Points.Where(new Func<PatrolPoint, bool>(@class.method_0)).ToList<PatrolPoint>();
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
				this.PathDistCoef = GClass856.Random(this.Owner.Settings.FileSettings.Patrol.CUT_WAY_MIN_0_1, this.Owner.Settings.FileSettings.Patrol.CUT_WAY_MAX_0_1);
			}
			else
			{
				this.PathDistCoef = 1f;
			}
			this.WasCutted = (this.PathDistCoef < 0.95f);
			if (withSetting)
			{
				this.PointControl.SetTarget(patrolPointContainer, -1);
			}
			return patrolPointContainer;
		}
		IReadOnlyList<PatrolPoint> points = this.PointControl.Way.Points;
		if (!this.ErrorPrinted)
		{
			this.ErrorPrinted = true;
			string name = this.PointControl.Way.name;
			int maxPersons = this.PointControl.Way.MaxPersons;
			int count = this.PointControl.Way.Points.Count;
			BotZone botZone = this.Owner.BotsGroup.BotZone;
			this.ToString();
		}
		return new PatrolPointContainer(points.RandomElement<PatrolPoint>());
	}

	// Token: 0x0600217A RID: 8570 RVA: 0x002FCD08 File Offset: 0x002FAF08
	public void Disable()
	{
		if (this.PointControl.PatrolPoint != null)
		{
			this.PointControl.PatrolPoint.TargetPoint.SetOwner(null);
		}
		if (this.PointControl.Way != null)
		{
			this.PointControl.Way.RemoveMe(this.Owner);
		}
	}

	// Token: 0x0600217B RID: 8571 RVA: 0x002FCD64 File Offset: 0x002FAF64
	public virtual void ShallChangeWay(bool force = false)
	{
		if (!this.CanChangeWays)
		{
			return;
		}
		if (this.NextChangeWay < Time.time || force)
		{
			PatrolWay way;
			float num;
			if (this.TryToFindWay(out way, out num))
			{
				this.PointControl.SetWay(way, new GDelegate5(this.FindNextPoint), null);
			}
			this.NextChangeWay = Time.time + num * GClass856.Random(0.6f, 1.4f);
		}
	}

	// Token: 0x0600217C RID: 8572 RVA: 0x002FCDD0 File Offset: 0x002FAFD0
	public void NextPointDecision(Action callback)
	{
		PatrolPointContainer patrolPointContainer = this.FindNextPoint(false, false, -1, true, null);
		if (patrolPointContainer == null || patrolPointContainer.TargetPoint == null)
		{
			return;
		}
		Vector3[] array = this.Owner.Mover.CalcPath(patrolPointContainer.Position);
		Vector3 a;
		if (array != null && array.Length >= 2)
		{
			a = array[1];
		}
		else
		{
			a = patrolPointContainer.Position;
		}
		if (Vector3.Dot(a - this.Owner.Transform.position, this.Owner.LookDirection) > 0f)
		{
			this.PointControl.SetTarget(patrolPointContainer, -1);
			return;
		}
		callback();
		this.PointControl.SetReservedPatrolPoint(patrolPointContainer, -1);
	}

	// Token: 0x0600217D RID: 8573 RVA: 0x0018D1ED File Offset: 0x0018B3ED
	public virtual bool IsWaySuitableByNameId(string nameId)
	{
		return false;
	}

	// Token: 0x0600217E RID: 8574 RVA: 0x002FCE80 File Offset: 0x002FB080
	public void LogPatrolData()
	{
		if (!GClass399.Instance.IsTraceEnable())
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder("all ways data:");
		int num = 1;
		foreach (PatrolWay patrolWay in this.Owner.BotsGroup.BotZone.PatrolWays)
		{
			bool flag = patrolWay.HaveFreeSpace();
			int num2 = patrolWay.UsersCount();
			int maxPersons = patrolWay.MaxPersons;
			PatrolType patrolType = patrolWay.PatrolType;
			stringBuilder.Append(string.Format("\nway:{0} {1} haveFreeSpace:{2}  type:{3}  count:{4}/{5}", new object[]
			{
				num,
				patrolWay.name,
				flag,
				patrolType.ToString(),
				num2,
				maxPersons
			}));
			num++;
		}
	}

	// Token: 0x0600217F RID: 8575 RVA: 0x002FCF58 File Offset: 0x002FB158
	public virtual bool TryToFindWay(out PatrolWay way, out float delta)
	{
		way = null;
		delta = this.Owner.Settings.FileSettings.Patrol.CHANGE_WAY_TIME;
		if (GClass856.IsTrue100(this.Owner.Settings.FileSettings.Patrol.CHANCE_TO_CHANGE_WAY_0_100))
		{
			return false;
		}
		List<PatrolWay> list;
		if (this.Owner.Settings.FileSettings.Patrol.USE_ONLY_RESERV)
		{
			list = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(this.method_0)).ToList<PatrolWay>();
		}
		else if (this.Owner.Settings.FileSettings.Patrol.CAN_CHOOSE_RESERV)
		{
			list = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(this.method_1)).ToList<PatrolWay>();
		}
		else
		{
			list = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(this.method_2)).ToList<PatrolWay>();
		}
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

	// Token: 0x06002180 RID: 8576 RVA: 0x0018D1F0 File Offset: 0x0018B3F0
	public PatrolPointContainer GetTargetNext()
	{
		return this.PointControl.GetPreferableNext();
	}

	// Token: 0x06002181 RID: 8577 RVA: 0x0018D1FD File Offset: 0x0018B3FD
	public virtual void Dispose()
	{
	}

	// Token: 0x06002182 RID: 8578 RVA: 0x002FD088 File Offset: 0x002FB288
	[CompilerGenerated]
	public bool method_0(PatrolWay x)
	{
		return x.HaveFreeSpace() && x.CanBeUsedByRole(this.Owner.Profile.Info.Settings.Role) && x != this.PointControl.Way && x.PatrolType == PatrolType.reserved;
	}

	// Token: 0x06002183 RID: 8579 RVA: 0x002FD0E0 File Offset: 0x002FB2E0
	[CompilerGenerated]
	public bool method_1(PatrolWay x)
	{
		return x.HaveFreeSpace() && x.CanBeUsedByRole(this.Owner.Profile.Info.Settings.Role) && x != this.PointControl.Way && x.PatrolType != PatrolType.boss;
	}

	// Token: 0x06002184 RID: 8580 RVA: 0x002FD138 File Offset: 0x002FB338
	[CompilerGenerated]
	public bool method_2(PatrolWay x)
	{
		return x.HaveFreeSpace() && x != this.PointControl.Way && x.CanBeUsedByRole(this.Owner.Profile.Info.Settings.Role) && x.PatrolType != PatrolType.reserved && x.PatrolType != PatrolType.boss;
	}

	// Token: 0x040017C9 RID: 6089
	[NonSerialized]
	public const float NEXT_POINT_DIST_SQRT = 4f;

	// Token: 0x040017CA RID: 6090
	[NonSerialized]
	public BotOwner Owner;

	// Token: 0x040017CB RID: 6091
	[NonSerialized]
	public float NextChangeWay;

	// Token: 0x040017CC RID: 6092
	[NonSerialized]
	public bool CanChangeWays;

	// Token: 0x040017CD RID: 6093
	[NonSerialized]
	public bool ErrorPrinted;

	// Token: 0x020022C0 RID: 8896
	[CompilerGenerated]
	[Serializable]
	public class Class251
	{
		// Token: 0x06010EFC RID: 69372 RVA: 0x002303CA File Offset: 0x0022E5CA
		public bool method_0(PatrolWay x)
		{
			return x.HaveFreeSpace() && x.PatrolType == PatrolType.reserved;
		}

		// Token: 0x06010EFD RID: 69373 RVA: 0x002303DF File Offset: 0x0022E5DF
		public bool method_1(PatrolWay x)
		{
			return x.HaveFreeSpace() && x.PatrolType != PatrolType.reserved;
		}

		// Token: 0x06010EFE RID: 69374 RVA: 0x002303F7 File Offset: 0x0022E5F7
		public bool method_2(PatrolPoint x)
		{
			return !x.CanUseByBoss;
		}

		// Token: 0x0400D18C RID: 53644
		public static readonly PatrolPointChooserBasic.Class251 class251_0 = new PatrolPointChooserBasic.Class251();

		// Token: 0x0400D18D RID: 53645
		public static Func<PatrolWay, bool> func_0;

		// Token: 0x0400D18E RID: 53646
		public static Func<PatrolWay, bool> func_1;

		// Token: 0x0400D18F RID: 53647
		public static Func<PatrolPoint, bool> func_2;
	}

	// Token: 0x020022C1 RID: 8897
	[CompilerGenerated]
	public class Class252
	{
		// Token: 0x06010F00 RID: 69376 RVA: 0x0023040A File Offset: 0x0022E60A
		public bool method_0(PatrolPoint x)
		{
			return x.IsFreeFor(this.follower);
		}

		// Token: 0x0400D190 RID: 53648
		public BotOwner follower;
	}

	// Token: 0x020022C2 RID: 8898
	[CompilerGenerated]
	public class Class253
	{
		// Token: 0x06010F02 RID: 69378 RVA: 0x0064666C File Offset: 0x0064486C
		public bool method_0(PatrolPoint point)
		{
			return point.Owner == null && (point.transform.position - this.patrolPointChooserBasic_0.Owner.Transform.position).sqrMagnitude > 4f && point.SubPointsCount > this.minSubTargets && point.IsFreeFor(this.patrolPointChooserBasic_0.Owner) && (this.pointFilter == null || this.pointFilter(point));
		}

		// Token: 0x0400D191 RID: 53649
		public PatrolPointChooserBasic patrolPointChooserBasic_0;

		// Token: 0x0400D192 RID: 53650
		public int minSubTargets;

		// Token: 0x0400D193 RID: 53651
		public GDelegate4 pointFilter;
	}
}
