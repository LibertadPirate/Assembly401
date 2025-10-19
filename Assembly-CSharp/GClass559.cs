using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000404 RID: 1028
public class GClass559 : PatrolPointChooserBasic
{
	// Token: 0x06002191 RID: 8593 RVA: 0x002FD6FC File Offset: 0x002FB8FC
	public GClass559(BotOwner owner, IGetProfileData data, string nameAlt) : base(owner)
	{
		this.String_0 = nameAlt;
		this.Gclass436_0 = (owner.Boss.BossLogic as GClass436);
		if (this.Gclass436_0 != null && this.Gclass436_0.HaveSecurityInfo)
		{
			this.Gclass436_0.OnAlarmChange += this.method_3;
		}
	}

	// Token: 0x06002192 RID: 8594 RVA: 0x0018D22D File Offset: 0x0018B42D
	public override bool IsWaySuitableByNameId(string nameTest)
	{
		return !this.Gclass436_0.AlarmActivated || this.String_0 == nameTest;
	}

	// Token: 0x06002193 RID: 8595 RVA: 0x002FD75C File Offset: 0x002FB95C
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

	// Token: 0x06002194 RID: 8596 RVA: 0x0018D24A File Offset: 0x0018B44A
	public void method_3(bool obj)
	{
		this.Owner.PatrollingData.PointChooser.ShallChangeWay(true);
	}

	// Token: 0x06002195 RID: 8597 RVA: 0x0018D262 File Offset: 0x0018B462
	public void method_4()
	{
	}

	// Token: 0x06002196 RID: 8598 RVA: 0x002FD818 File Offset: 0x002FBA18
	[CompilerGenerated]
	public bool method_5(PatrolWay x)
	{
		return x.PatrolType == PatrolType.boss && x.CanBeUsedByRole(this.Owner.Profile.Info.Settings.Role) && x.Suitable(this.Owner, this.IgetProfileData_0);
	}

	// Token: 0x040017D4 RID: 6100
	[NonSerialized]
	public string String_0;

	// Token: 0x040017D5 RID: 6101
	[NonSerialized]
	public IGetProfileData IgetProfileData_0;

	// Token: 0x040017D6 RID: 6102
	[NonSerialized]
	public GClass436 Gclass436_0;
}
