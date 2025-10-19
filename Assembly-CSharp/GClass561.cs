using System;
using EFT;

// Token: 0x02000406 RID: 1030
public class GClass561 : PatrolPointChooserBasic
{
	// Token: 0x0600219B RID: 8603 RVA: 0x0018D2D6 File Offset: 0x0018B4D6
	public GClass561(BotOwner owner) : base(owner)
	{
		this.Owner = owner;
		this.CanChangeWays = (this.Owner.BotsGroup.BotZone.PatrolWays.Length > 1);
	}

	// Token: 0x0600219C RID: 8604 RVA: 0x002FD8F8 File Offset: 0x002FBAF8
	public override PatrolPointContainer FindNextPoint(bool withSetting, bool withoutNext, int minSubTargets = -1, bool canCut = true, GDelegate4 pointFilter = null)
	{
		if (this.Owner.PatrollingData.PointControl.PatrolPoint != null)
		{
			return this.Owner.PatrollingData.PointControl.PatrolPoint;
		}
		PatrolWay way = this.Owner.BotFollower.BossToFollow.PatrollingData.Way;
		this.Owner.PatrollingData.PointControl.SetTarget(this.Owner.BotFollower.BossToFollow.PatrollingData.PointChooser.FindPointForFollower(this.Owner, way), -1);
		return this.Owner.PatrollingData.PointControl.PatrolPoint;
	}

	// Token: 0x0600219D RID: 8605 RVA: 0x0018D306 File Offset: 0x0018B506
	public override bool TryToFindWay(out PatrolWay way, out float delta)
	{
		way = null;
		delta = 0f;
		return false;
	}
}
