using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020002E9 RID: 745
public class GClass52 : GClass51
{
	// Token: 0x06001651 RID: 5713 RVA: 0x00184BDA File Offset: 0x00182DDA
	public GClass52(BotOwner bot, int priority) : base(bot, priority, false)
	{
		base.method_15(this.Float_10, this.Float_11);
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x00184C18 File Offset: 0x00182E18
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.BotFollower.HaveBoss;
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x002C30BC File Offset: 0x002C12BC
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		base.method_15(this.Float_10, this.Float_11);
		CustomNavigationPoint result;
		if (this.method_18(out result))
		{
			return result;
		}
		Vector3 a = this.Vector3_0;
		if (this.BotOwner_0.BotFollower.HaveBoss)
		{
			a = this.BotOwner_0.BotFollower.BossToFollow.PositionOrTargetCover;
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

	// Token: 0x06001654 RID: 5716 RVA: 0x00184C2A File Offset: 0x00182E2A
	public override string Name()
	{
		return "BoarClPatrol";
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x002C318C File Offset: 0x002C138C
	public bool method_18(out CustomNavigationPoint customNavigationPoint)
	{
		Vector3 pos = this.BotOwner_0.BotFollower.BossToFollow.PositionOrTargetCover + this.Vector3_1;
		customNavigationPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(this.method_19), false, 100);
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
		if (this.Bool_4)
		{
			GroupPoint groupPoint = this.List_0.Where(new Func<GroupPoint, bool>(this.method_20)).RandomElement<GroupPoint>();
			if (groupPoint != null)
			{
				customNavigationPoint = groupPoint.GetById(this.BotOwner_0.Id);
				return true;
			}
		}
		customNavigationPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(this.method_21), false, 1000);
		return true;
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x002C3268 File Offset: 0x002C1468
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.Float_13 < Time.time)
		{
			this.Float_13 = Time.time + 5f;
			Vector3 positionOrTargetCover = this.BotOwner_0.BotFollower.BossToFollow.PositionOrTargetCover;
			CustomNavigationPoint customNavigationPoint;
			if ((this.BotOwner_0.Position - positionOrTargetCover).sqrMagnitude > this.Float_12 && this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.method_18(out customNavigationPoint))
			{
				float sqrMagnitude = (this.BotOwner_0.Memory.CurCustomCoverPoint.Position - positionOrTargetCover).sqrMagnitude;
				if ((customNavigationPoint.Position - positionOrTargetCover).sqrMagnitude < sqrMagnitude)
				{
					this.BotOwner_0.Memory.Spotted(false, null, null);
					this.BotOwner_0.Memory.SetCoverPoints(customNavigationPoint, "");
				}
			}
		}
		return base.EndHoldPosition();
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x00184C31 File Offset: 0x00182E31
	[CompilerGenerated]
	public bool method_19(GroupPoint point)
	{
		return point.IsFreeById(this.BotOwner_0.Id) && (!this.Bool_4 || point.Special.HasFlag(ECoverPointSpecial.forBoss));
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x00184C6B File Offset: 0x00182E6B
	[CompilerGenerated]
	public bool method_20(GroupPoint x)
	{
		return x.IsFreeById(this.BotOwner_0.Id);
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x00184C7E File Offset: 0x00182E7E
	[CompilerGenerated]
	public bool method_21(GroupPoint point)
	{
		return point.IsFreeById(this.BotOwner_0.Id);
	}

	// Token: 0x0400105F RID: 4191
	[NonSerialized]
	public float Float_10 = 1f;

	// Token: 0x04001060 RID: 4192
	[NonSerialized]
	public float Float_11 = 3f;

	// Token: 0x04001061 RID: 4193
	[NonSerialized]
	public float Float_12 = 100f;

	// Token: 0x04001062 RID: 4194
	[NonSerialized]
	public float Float_13;
}
