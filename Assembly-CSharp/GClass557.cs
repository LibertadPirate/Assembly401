using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000402 RID: 1026
public class GClass557 : PatrolPointChooserBasic
{
	// Token: 0x06002185 RID: 8581 RVA: 0x0018D1FF File Offset: 0x0018B3FF
	public GClass557(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06002186 RID: 8582 RVA: 0x002FD19C File Offset: 0x002FB39C
	public override PatrolPointContainer FindNextPoint(bool withSetting, bool withoutNext, int minSubTargets = -1, bool canCut = true, GDelegate4 pointFilter = null)
	{
		if (this.Owner.BotFollower.HaveBoss)
		{
			PatrolPoint patrolPosByIndex = this.Owner.BotFollower.BossToFollow.GetPatrolPosByIndex(this.Owner.BotFollower.Index);
			if (patrolPosByIndex != null)
			{
				return new PatrolPointContainer(patrolPosByIndex);
			}
		}
		return base.FindNextPoint(withSetting, withoutNext, this.Owner.Boss.Followers.Count, false, pointFilter);
	}

	// Token: 0x06002187 RID: 8583 RVA: 0x002FD214 File Offset: 0x002FB414
	public override bool TryToFindWay(out PatrolWay way, out float delta)
	{
		List<PatrolWay> list2;
		if (GClass856.IsTrue100(this.Owner.Settings.FileSettings.Boss.CHANCE_USE_RESERVE_PATROL_100))
		{
			List<PatrolWay> list = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(this.method_3)).ToList<PatrolWay>();
			if (list.Count == 0)
			{
				list2 = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(GClass557.Class254.class254_0.method_0)).ToList<PatrolWay>();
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
			list2 = this.Owner.BotsGroup.BotZone.PatrolWays.Where(new Func<PatrolWay, bool>(GClass557.Class254.class254_0.method_1)).ToList<PatrolWay>();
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

	// Token: 0x06002188 RID: 8584 RVA: 0x002FD3F0 File Offset: 0x002FB5F0
	[CompilerGenerated]
	public bool method_3(PatrolWay x)
	{
		return x.PatrolType == PatrolType.reserved && x.Points.Count >= this.Owner.Boss.Followers.Count && x.IsCloseToSelect(this.Owner, this.Owner.Settings.FileSettings.Patrol.CLOSE_TO_SELECT_RESERV_WAY);
	}

	// Token: 0x020022C3 RID: 8899
	[CompilerGenerated]
	[Serializable]
	public class Class254
	{
		// Token: 0x06010F05 RID: 69381 RVA: 0x00230434 File Offset: 0x0022E634
		public bool method_0(PatrolWay x)
		{
			return x.PatrolType == PatrolType.boss;
		}

		// Token: 0x06010F06 RID: 69382 RVA: 0x0023043F File Offset: 0x0022E63F
		public bool method_1(PatrolWay x)
		{
			return x.PatrolType == PatrolType.boss;
		}

		// Token: 0x0400D194 RID: 53652
		public static readonly GClass557.Class254 class254_0 = new GClass557.Class254();

		// Token: 0x0400D195 RID: 53653
		public static Func<PatrolWay, bool> func_0;

		// Token: 0x0400D196 RID: 53654
		public static Func<PatrolWay, bool> func_1;
	}
}
