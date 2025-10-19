using System;
using EFT;
using UnityEngine;

// Token: 0x02000352 RID: 850
public class GClass148 : GClass146
{
	// Token: 0x06001B39 RID: 6969 RVA: 0x00188DCA File Offset: 0x00186FCA
	public GClass148(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001B3A RID: 6970 RVA: 0x00188DD4 File Offset: 0x00186FD4
	public override bool ShallUseNow()
	{
		return this.Ginterface7_0 != null && this.BotOwner_0.BotFollower.HaveBoss && this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x06001B3B RID: 6971 RVA: 0x00188E02 File Offset: 0x00187002
	public override string Name()
	{
		return "FlSanFight";
	}

	// Token: 0x06001B3C RID: 6972 RVA: 0x002DDB68 File Offset: 0x002DBD68
	public override CustomNavigationPoint FindPointForFight(bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 == null)
		{
			checkCurrent = false;
		}
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		if (this.CustomNavigationPoint_0 != null)
		{
			if (!this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id))
			{
				checkCurrent = false;
			}
			else if (!GClass369.CanShootToTarget(shootPointClass, this.CustomNavigationPoint_0, this.BotOwner_0.LookSensor.Mask, false))
			{
				checkCurrent = false;
			}
		}
		Vector3 position;
		if (this.BotOwner_0.BotFollower.HaveBoss)
		{
			position = this.BotOwner_0.BotFollower.BossToFollow.Position;
		}
		else
		{
			position = this.BotOwner_0.Position;
		}
		CoverShootType shootType = CoverShootType.shoot;
		if (shootPointClass == null)
		{
			shootType = CoverShootType.hide;
		}
		PointsArrayType arrayType = base.method_14() ? PointsArrayType.covers : PointsArrayType.both;
		float maxDistSqr = this.Bool_5 ? 256f : 900f;
		int value = this.Bool_5 ? 6 : 14;
		CoverSearchData coverSearchData = new GClass384(15f, position, this.BotOwner_0, shootType, maxDistSqr, 0f, CoverSearchType.distToBot, shootPointClass, null, new Vector3?(position), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.both, true, null, new int?(value));
		coverSearchData.UseSelfFindPoint = checkCurrent;
		coverSearchData.ArrayType = arrayType;
		coverSearchData.UseLineCastToCover = true;
		CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, checkCurrent);
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(coverPointMain, true);
		this.Bool_4 = true;
		return coverPointMain;
	}

	// Token: 0x06001B3D RID: 6973 RVA: 0x00188E09 File Offset: 0x00187009
	public void SetCorePosition(Vector3 followersPositionValue)
	{
	}

	// Token: 0x06001B3E RID: 6974 RVA: 0x002DDCE8 File Offset: 0x002DBEE8
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.Bool_5 && base.method_17() && base.method_15())
		{
			Vector3 b = base.method_16();
			if ((this.BotOwner_0.Position - b).sqrMagnitude > this.Float_24)
			{
				return new AICoreActionEndStruct("FollwoerEnd", true);
			}
		}
		return base.EndHoldPosition();
	}

	// Token: 0x040012BB RID: 4795
	[NonSerialized]
	public const float Float_41 = 15f;
}
