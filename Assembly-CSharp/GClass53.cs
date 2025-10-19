using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020002EB RID: 747
public class GClass53 : GClass51
{
	// Token: 0x0600165F RID: 5727 RVA: 0x00184CA8 File Offset: 0x00182EA8
	public GClass53(BotOwner bot, int priority) : base(bot, priority, true)
	{
		base.method_15(this.Float_6, this.Float_7);
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x00184CC5 File Offset: 0x00182EC5
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x06001661 RID: 5729 RVA: 0x002C359C File Offset: 0x002C179C
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		base.method_15(this.Float_6, this.Float_7);
		CustomNavigationPoint result;
		if (this.method_18(out result))
		{
			return result;
		}
		Vector3 a = this.Vector3_0;
		if (this.BotOwner_0.BotFollower.HaveBoss)
		{
			Vector3 positionOrTargetCover = this.BotOwner_0.BotFollower.BossToFollow.PositionOrTargetCover;
			if ((this.Vector3_0 - positionOrTargetCover).magnitude < 30f)
			{
				a = positionOrTargetCover;
			}
		}
		data.CenterPos = a + this.Vector3_1;
		Debug.DrawRay(data.CenterPos, Vector3.up * 15f, this.BotOwner_0.Boss.IamBoss ? Color.yellow : Color.green, 14f);
		data.SearchType = CoverSearchType.distToToCenter;
		data.ArrayType = PointsArrayType.allWithBush;
		CustomNavigationPoint customNavigationPoint = base.FindPoint(data, p, checkCurrent);
		if (customNavigationPoint == null)
		{
			customNavigationPoint = base.FindPoint(data, p, checkCurrent);
		}
		return customNavigationPoint;
	}

	// Token: 0x06001662 RID: 5730 RVA: 0x00184CC8 File Offset: 0x00182EC8
	public override string Name()
	{
		return "BoarPatrol";
	}

	// Token: 0x06001663 RID: 5731 RVA: 0x002C368C File Offset: 0x002C188C
	public bool method_18(out CustomNavigationPoint customNavigationPoint)
	{
		Vector3 pos = this.Vector3_1 + this.Vector3_0;
		if (this.BotOwner_0.Boss.IamBoss)
		{
			customNavigationPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(this.method_19), false, 300);
			if (customNavigationPoint != null)
			{
				if (!this.Bool_4)
				{
					return true;
				}
				if (customNavigationPoint.Special.HasFlag(ECoverPointSpecial.forBoss))
				{
					return true;
				}
			}
		}
		customNavigationPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(this.method_20), false, 300);
		if (customNavigationPoint != null)
		{
			if (!this.Bool_4)
			{
				return true;
			}
			if (customNavigationPoint.Special.HasFlag(ECoverPointSpecial.forFollowers))
			{
				return true;
			}
		}
		if (this.Bool_4)
		{
			GroupPoint groupPoint = this.List_0.Where(new Func<GroupPoint, bool>(this.method_21)).RandomElement<GroupPoint>();
			if (groupPoint != null)
			{
				customNavigationPoint = groupPoint.GetById(this.BotOwner_0.Id);
				return true;
			}
		}
		customNavigationPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(this.method_22), false, 1000);
		return true;
	}

	// Token: 0x06001664 RID: 5732 RVA: 0x00184CCF File Offset: 0x00182ECF
	[CompilerGenerated]
	public bool method_19(GroupPoint point)
	{
		return point.IsFreeById(this.BotOwner_0.Id) && (!this.Bool_4 || point.Special.HasFlag(ECoverPointSpecial.forBoss));
	}

	// Token: 0x06001665 RID: 5733 RVA: 0x00184D09 File Offset: 0x00182F09
	[CompilerGenerated]
	public bool method_20(GroupPoint point)
	{
		return point.IsFreeById(this.BotOwner_0.Id) && (!this.Bool_4 || point.Special.HasFlag(ECoverPointSpecial.forFollowers));
	}

	// Token: 0x06001666 RID: 5734 RVA: 0x00184D43 File Offset: 0x00182F43
	[CompilerGenerated]
	public bool method_21(GroupPoint x)
	{
		return x.IsFreeById(this.BotOwner_0.Id);
	}

	// Token: 0x06001667 RID: 5735 RVA: 0x00184D56 File Offset: 0x00182F56
	[CompilerGenerated]
	public bool method_22(GroupPoint point)
	{
		return point.IsFreeById(this.BotOwner_0.Id);
	}
}
