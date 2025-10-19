using System;
using EFT;
using UnityEngine;

// Token: 0x02000276 RID: 630
public class BotAmbushData : GClass429
{
	// Token: 0x060010BE RID: 4286 RVA: 0x00180CCD File Offset: 0x0017EECD
	public BotAmbushData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x00180CD6 File Offset: 0x0017EED6
	public bool TryGetAmbushPoint(out CustomNavigationPoint ambushPoint)
	{
		if (this.CoverInMiddle != null && this.CoverInMiddle.IsSpotted)
		{
			this.CoverInMiddle = null;
			ambushPoint = null;
			return false;
		}
		if (this.CoverInMiddle != null)
		{
			ambushPoint = this.CoverInMiddle;
			return true;
		}
		ambushPoint = null;
		return false;
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x00180D0F File Offset: 0x0017EF0F
	public void SetCoverAtMiddle(CustomNavigationPoint coverInMiddle)
	{
		this.CoverInMiddle = coverInMiddle;
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x002AAB64 File Offset: 0x002A8D64
	public CoverSearchData GetCoverSearchData()
	{
		Vector3 position = this.BotOwner_0.Transform.position;
		Vector3 b = this.BotOwner_0.Position;
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			b = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		}
		else if (this.BotOwner_0.Memory.GoalTarget.GoalTarget != null)
		{
			b = this.BotOwner_0.Memory.GoalTarget.GoalTarget.Position;
		}
		Vector3 centerPos = (this.BotOwner_0.Position + b) / 2f;
		return new CoverSearchData(centerPos, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, 4f, 0f, CoverSearchType.distToToCenter, null, null, new Vector3?(position), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL, 999), PointsArrayType.byShootType, true, null, null, "Default")
		{
			MinSDistToCarePos = 0f,
			CenterPos = centerPos,
			searchLabel = "Ambush",
			shootType = CoverShootType.hide,
			CheckShootHide = ECheckSHootHide.shootAndHide,
			coverSearchDefenceData = 
			{
				minDefenceLevel = this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL,
				maxDangerLevel = 1
			}
		};
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x00180D18 File Offset: 0x0017EF18
	public bool HaveCover()
	{
		return this.CoverInMiddle != null;
	}

	// Token: 0x04000D5D RID: 3421
	[NonSerialized]
	public const int MAX_AMBUSH_DANGER_LEVEL = 1;

	// Token: 0x04000D5E RID: 3422
	[NonSerialized]
	public CustomNavigationPoint CoverInMiddle;
}
