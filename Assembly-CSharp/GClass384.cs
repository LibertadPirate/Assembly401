using System;
using EFT;
using UnityEngine;

// Token: 0x02000120 RID: 288
public class GClass384 : CoverSearchData
{
	// Token: 0x060007A4 RID: 1956 RVA: 0x0028521C File Offset: 0x0028341C
	public GClass384(float prefDist, Vector3 centerPos, BotOwner bot, CoverShootType shootType, float maxDistSqr, float minDistSqr, CoverSearchType searchType, ShootPointClass shoot2point, Vector3? closeFriendCover, Vector3? pointToBeClose, ECheckSHootHide CheckShootHide, CoverSearchDefenceDataClass coverSearchDefenceData, PointsArrayType arrayType = PointsArrayType.byShootType, bool useSelfFindPoint = true, int? placeInfo = null, int? maxIterations = null) : base(centerPos, bot.CoverSearchInfo, shootType, maxDistSqr, minDistSqr, searchType, shoot2point, closeFriendCover, pointToBeClose, CheckShootHide, coverSearchDefenceData, arrayType, useSelfFindPoint, placeInfo, maxIterations, "Default")
	{
		this.Float_0 = prefDist;
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x0028525C File Offset: 0x0028345C
	public override float CalcPowerOnlyDistToBot(GroupPoint point)
	{
		float preferedDist = Mathf.Abs(base.DistToBot(point) - this.Float_0);
		return base.CalcDist(point, preferedDist);
	}

	// Token: 0x040006D7 RID: 1751
	[NonSerialized]
	public float Float_0;
}
