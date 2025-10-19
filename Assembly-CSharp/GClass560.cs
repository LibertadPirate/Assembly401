using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000405 RID: 1029
public class GClass560 : PatrolPointChooserBasic
{
	// Token: 0x06002197 RID: 8599 RVA: 0x0018D264 File Offset: 0x0018B464
	public GClass560(BotOwner owner, IGetProfileData data) : base(owner)
	{
		this.IgetProfileData_0 = data;
	}

	// Token: 0x06002198 RID: 8600 RVA: 0x0018D274 File Offset: 0x0018B474
	public override PatrolPointContainer FindNextPoint(bool withSetting, bool withoutNext, int minSubTargets = -1, bool canCut = true, GDelegate4 pointFilter = null)
	{
		return base.FindNextPoint(withSetting, withoutNext, this.Owner.Boss.Followers.Count, false, pointFilter);
	}

	// Token: 0x06002199 RID: 8601 RVA: 0x002FD864 File Offset: 0x002FBA64
	public override bool TryToFindWay(out PatrolWay way, out float delta)
	{
		List<PatrolWay> list = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(this.method_3)).ToList<PatrolWay>();
		if (list.Count == 0)
		{
			base.LogPatrolData();
			return base.TryToFindWay(out way, out delta);
		}
		way = list.RandomElement<PatrolWay>();
		delta = this.Owner.Settings.FileSettings.Patrol.CHANGE_WAY_TIME;
		this.NextChangeWay = Time.time + delta * GClass856.Random(0.6f, 1.4f);
		return true;
	}

	// Token: 0x0600219A RID: 8602 RVA: 0x0018D296 File Offset: 0x0018B496
	[CompilerGenerated]
	public bool method_3(PatrolWay x)
	{
		return x.HaveFreeSpace() && x.CanBeUsedByRole(this.Owner.Profile.Info.Settings.Role) && x.Suitable(this.Owner, this.IgetProfileData_0);
	}

	// Token: 0x040017D7 RID: 6103
	[NonSerialized]
	public IGetProfileData IgetProfileData_0;
}
