using System;
using UnityEngine;

// Token: 0x020003AB RID: 939
public class GClass539 : BotSearchPoint
{
	// Token: 0x06001E0F RID: 7695 RVA: 0x002ED66C File Offset: 0x002EB86C
	public GClass539(GoalTargetClass goalTarget) : base(goalTarget.GoalTarget.Position, EBotSearchPoint.mapPosition)
	{
		CustomNavigationPoint point = goalTarget.GoalTarget.Point;
		Vector3 position;
		if (goalTarget.GoalTarget.Reacheble)
		{
			position = goalTarget.GoalTarget.BasePoint;
		}
		else if (point != null)
		{
			position = point.Position;
		}
		else
		{
			position = goalTarget.GoalTarget.BasePoint;
		}
		this.Position = position;
		this.GoalTargetClass = goalTarget;
	}

	// Token: 0x06001E10 RID: 7696 RVA: 0x0018AE22 File Offset: 0x00189022
	public override void Come()
	{
		if (this.GoalTargetClass.HavePlaceTarget())
		{
			this.GoalTargetClass.GoalTarget.IsCome = true;
		}
		base.Come();
	}

	// Token: 0x040015D9 RID: 5593
	[NonSerialized]
	public GoalTargetClass GoalTargetClass;
}
