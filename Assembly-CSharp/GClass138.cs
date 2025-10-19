using System;
using EFT;
using UnityEngine;

// Token: 0x02000348 RID: 840
public class GClass138 : GClass135
{
	// Token: 0x06001A7C RID: 6780 RVA: 0x001880CA File Offset: 0x001862CA
	public GClass138(BotOwner bot, int priority, bool canUseGreenPoints) : base(bot, priority, canUseGreenPoints, CoverLevel.Lay, false)
	{
	}

	// Token: 0x06001A7D RID: 6781 RVA: 0x002D8FC4 File Offset: 0x002D71C4
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.CurCustomCoverPoint != null)
		{
			return this.BotOwner_0.Memory.CurCustomCoverPoint;
		}
		if (this.CustomNavigationPoint_0 == null)
		{
			this.CustomNavigationPoint_0 = this.method_17(data);
		}
		return this.CustomNavigationPoint_0;
	}

	// Token: 0x06001A7E RID: 6782 RVA: 0x001880E2 File Offset: 0x001862E2
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x06001A7F RID: 6783 RVA: 0x001880E5 File Offset: 0x001862E5
	public override string Name()
	{
		return this.String_0;
	}

	// Token: 0x06001A80 RID: 6784 RVA: 0x001880ED File Offset: 0x001862ED
	public void SetInside(bool isIndoorZone)
	{
		this.Bool_7 = isIndoorZone;
	}

	// Token: 0x06001A81 RID: 6785 RVA: 0x002D9024 File Offset: 0x002D7224
	public override bool IsPointGood(CustomNavigationPoint cachedPoint)
	{
		int? placeId = GClass150.GetPlaceId(this.BotOwner_0);
		return (placeId == null || (cachedPoint != null && cachedPoint.PlaceId == placeId.Value)) && base.IsPointGood(cachedPoint);
	}

	// Token: 0x06001A82 RID: 6786 RVA: 0x002D9064 File Offset: 0x002D7264
	public CustomNavigationPoint method_17(CoverSearchData data)
	{
		float num = this.Bool_7 ? 10f : 25f;
		float minDistToFriend = this.Bool_7 ? 9f : (data.Bot.Settings.Cover.CHECK_CLOSEST_FRIEND_DIST * data.Bot.Settings.Cover.CHECK_CLOSEST_FRIEND_DIST);
		Vector3? closeFriendCover = this.BotOwner_0.Covers.ClosestFriendCoverPoint(this.Vector3_0);
		CoverPointMaster.GStruct10? gstruct = null;
		if (closeFriendCover != null)
		{
			gstruct = new CoverPointMaster.GStruct10?(new CoverPointMaster.GStruct10
			{
				MinDistToFriend = minDistToFriend,
				CoverPos = closeFriendCover.Value
			});
		}
		int? placeId = GClass150.GetPlaceId(this.BotOwner_0);
		if (!this.Bool_7)
		{
			float num2;
			CustomNavigationPoint customNavigationPoint = this.BotOwner_0.BotsGroup.CoverPointMaster.ClosestGreenPoint(this.Vector3_0, this.BotOwner_0, gstruct, placeId, out num2);
			if (customNavigationPoint != null && num2 < 900f)
			{
				return customNavigationPoint;
			}
		}
		CustomNavigationPoint curCustomCoverPoint = this.BotOwner_0.Memory.CurCustomCoverPoint;
		if (curCustomCoverPoint != null && curCustomCoverPoint.IsGoodInsideBuilding && (placeId == null || curCustomCoverPoint.PlaceId == placeId.Value))
		{
			return curCustomCoverPoint;
		}
		CustomNavigationPoint customNavigationPoint2 = this.BotOwner_0.Covers.FindHidePoint(this.Vector3_0, 0f, gstruct, true, placeId, false);
		if (customNavigationPoint2 != null)
		{
			return customNavigationPoint2;
		}
		customNavigationPoint2 = this.BotOwner_0.Covers.FindHidePoint(this.Vector3_0, 0f, gstruct, false, placeId, false);
		if (customNavigationPoint2 != null)
		{
			return customNavigationPoint2;
		}
		Vector3 position = this.BotOwner_0.Position;
		CoverSearchData coverSearchData = new CoverSearchData(position, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 16f, 0f, CoverSearchType.distToBot, null, closeFriendCover, new Vector3?(position), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, null, "Default");
		coverSearchData.CenterPos = position;
		if (this.Bool_7)
		{
			coverSearchData.UseAngCastToCover = true;
			coverSearchData.UseLineCastToCover = true;
		}
		coverSearchData.MinSDistToCarePos = num * num;
		coverSearchData.UseSelfFindPoint = false;
		return this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, true);
	}

	// Token: 0x04001244 RID: 4676
	[NonSerialized]
	public string String_0 = "StayAtPosOpt";

	// Token: 0x04001245 RID: 4677
	[NonSerialized]
	public bool Bool_7;
}
