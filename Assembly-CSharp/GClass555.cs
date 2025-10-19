using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020003FD RID: 1021
public class GClass555 : PatrolPointChooserBasic
{
	// Token: 0x06002158 RID: 8536 RVA: 0x0018D0D3 File Offset: 0x0018B2D3
	public GClass555(BotOwner owner, IGetProfileData data, string name) : base(owner)
	{
		this.IgetProfileData_0 = data;
		this.String_0 = name;
		owner.PatrollingData.PointChooser.ShallChangeWay(true);
	}

	// Token: 0x06002159 RID: 8537 RVA: 0x0018D0FB File Offset: 0x0018B2FB
	public override PatrolPointContainer FindNextPoint(bool withSetting, bool withoutNext, int minSubTargets = -1, bool canCut = true, GDelegate4 pointFilter = null)
	{
		return base.FindNextPoint(withSetting, withoutNext, this.Owner.Boss.Followers.Count, false, pointFilter);
	}

	// Token: 0x0600215A RID: 8538 RVA: 0x0018D11D File Offset: 0x0018B31D
	public override bool IsWaySuitableByNameId(string nameId)
	{
		return this.String_0 == nameId;
	}

	// Token: 0x0600215B RID: 8539 RVA: 0x002FC434 File Offset: 0x002FA634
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

	// Token: 0x0600215C RID: 8540 RVA: 0x0018D12B File Offset: 0x0018B32B
	public virtual string GetDebugName()
	{
		return this.String_0;
	}

	// Token: 0x0600215D RID: 8541 RVA: 0x002FC4C8 File Offset: 0x002FA6C8
	[CompilerGenerated]
	public bool method_3(PatrolWay x)
	{
		return x.HaveFreeSpace(this.Owner) && x.CanBeUsedByRole(this.Owner.Profile.Info.Settings.Role) && x.Suitable(this.Owner, this.IgetProfileData_0) && x.PatrolType != PatrolType.reserved;
	}

	// Token: 0x040017C4 RID: 6084
	[NonSerialized]
	public IGetProfileData IgetProfileData_0;

	// Token: 0x040017C5 RID: 6085
	[NonSerialized]
	public string String_0;
}
