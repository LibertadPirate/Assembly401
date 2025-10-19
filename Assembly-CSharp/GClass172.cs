using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200036D RID: 877
public class GClass172 : GClass168
{
	// Token: 0x06001CC5 RID: 7365 RVA: 0x002E7B00 File Offset: 0x002E5D00
	public GClass172(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Float_3 = Time.time;
		this.List_0 = this.BotOwner_0.VoxelesPersonalData.Points(new Func<CustomNavigationPoint, bool>(this.method_20));
		int count = this.List_0.Count;
	}

	// Token: 0x06001CC6 RID: 7366 RVA: 0x002E7B50 File Offset: 0x002E5D50
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do && !base.method_12(8f))
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "first aid ptr", null);
			}
			if (base.method_12(30f))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goforheal", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal now", null);
		}
		else
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				if (this.AiplaceInfo_0 != null)
				{
					Vector3 position = this.AiplaceInfo_0.Collider.transform.position;
					Debug.DrawRay(position, Vector3.up * 200f, Color.red, 2f);
					this.BotOwner_0.BotsGroup.AddPointToSearch(position, 210f, this.BotOwner_0, false, false);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "holdOrCover", null);
			}
			if (base.method_15())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.teleportToCover, "tp1", null);
			}
			if (!this.BotOwner_0.Memory.BotCurrentCoverInfo.HaveCover)
			{
				this.BotOwner_0.BotAttackManager.TryPointGetting(this.method_19(), new Action<CustomNavigationPoint>(this.method_21), new Action(GClass172.Class230.class230_0.method_0));
			}
			if (!this.BotOwner_0.Memory.BotCurrentCoverInfo.HaveCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "RNC", null);
			}
			if ((this.BotOwner_0.Position - this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint.Position).magnitude > 8f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "RtoC", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.crawl, "CToc", null);
		}
	}

	// Token: 0x06001CC7 RID: 7367 RVA: 0x002E7D30 File Offset: 0x002E5F30
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (base.Nullable_0 != null && Time.time - this.Float_3 < 20f)
		{
			CustomNavigationPoint result;
			if (checkCurrent && data.Bot.IsCurrentPointGood(data.SearchType, data, out result))
			{
				return result;
			}
			if (this.List_0.Count > 0)
			{
				return this.List_0.RandomElement<CustomNavigationPoint>();
			}
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001CC8 RID: 7368 RVA: 0x0018A08E File Offset: 0x0018828E
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x06001CC9 RID: 7369 RVA: 0x0018A091 File Offset: 0x00188291
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001CCA RID: 7370 RVA: 0x0018A099 File Offset: 0x00188299
	public override string Name()
	{
		return "LayingPatrol";
	}

	// Token: 0x06001CCB RID: 7371 RVA: 0x002E7DA0 File Offset: 0x002E5FA0
	public override void OnActivate()
	{
		base.OnActivate();
		foreach (AIPlaceInfo aiplaceInfo in this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places)
		{
			AIPlaceInfoLogicZryachiy aiplaceInfoLogicZryachiy = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoLogicZryachiy;
			if (aiplaceInfoLogicZryachiy != null && aiplaceInfoLogicZryachiy.LookAtCenter)
			{
				this.AiplaceInfo_0 = aiplaceInfo;
				break;
			}
		}
	}

	// Token: 0x06001CCC RID: 7372 RVA: 0x002E7E34 File Offset: 0x002E6034
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Mover.DistDestination < 6f)
		{
			return new AICoreActionEndStruct("Close", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			if (!this.BotOwner_0.Medecine.FirstAid.Have2Do)
			{
				CustomNavigationPoint curCustomCoverPoint = this.BotOwner_0.Memory.CurCustomCoverPoint;
				this.BotOwner_0.Memory.CheckIsInCover2();
				if (!this.BotOwner_0.Memory.BotCurrentCoverInfo.HaveCover)
				{
					this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(curCustomCoverPoint, true);
				}
			}
			return new AICoreActionEndStruct("InCover", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionEndStruct("IsSpotted", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001CCD RID: 7373 RVA: 0x0018A0A0 File Offset: 0x001882A0
	public override AICoreActionEndStruct EndCrawlNode()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("inCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001CCE RID: 7374 RVA: 0x002E7F24 File Offset: 0x002E6124
	public override AICoreActionEndStruct EndLayNode()
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("layNIC", true);
		}
		if (base.Nullable_0 != null && this.BotOwner_0.Memory.CurCustomCoverPoint.PlaceId != base.Nullable_0.Value)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			return new AICoreActionEndStruct("wrong cover", true);
		}
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do && !base.method_12(8f))
		{
			return new AICoreActionEndStruct("mdc1", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001CCF RID: 7375 RVA: 0x0018A0C6 File Offset: 0x001882C6
	public override AICoreActionEndStruct EndHeal()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionEndStruct("EndHeal", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001CD0 RID: 7376 RVA: 0x002E7FEC File Offset: 0x002E61EC
	public CoverSearchData method_19()
	{
		return new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, 10000f, 0f, CoverSearchType.distToBot, null, null, null, ECheckSHootHide.shoot, new CoverSearchDefenceDataClass(0f), PointsArrayType.allWithBush, true, base.Nullable_0, null, "Default");
	}

	// Token: 0x06001CD1 RID: 7377 RVA: 0x002E8054 File Offset: 0x002E6254
	[CompilerGenerated]
	public bool method_20(CustomNavigationPoint x)
	{
		int placeId = x.PlaceId;
		int? nullable_ = base.Nullable_0;
		return placeId == nullable_.GetValueOrDefault() & nullable_ != null;
	}

	// Token: 0x06001CD2 RID: 7378 RVA: 0x0018A0F1 File Offset: 0x001882F1
	[CompilerGenerated]
	public void method_21(CustomNavigationPoint point)
	{
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(point, true);
	}

	// Token: 0x040013B3 RID: 5043
	[NonSerialized]
	public const int Int_3 = 6;

	// Token: 0x040013B4 RID: 5044
	[NonSerialized]
	public const int Int_4 = 8;

	// Token: 0x040013B5 RID: 5045
	[NonSerialized]
	public float Float_3;

	// Token: 0x040013B6 RID: 5046
	[NonSerialized]
	public AIPlaceInfo AiplaceInfo_0;

	// Token: 0x040013B7 RID: 5047
	[NonSerialized]
	public List<CustomNavigationPoint> List_0;

	// Token: 0x020022A6 RID: 8870
	[CompilerGenerated]
	[Serializable]
	public class Class230
	{
		// Token: 0x06010EBF RID: 69311 RVA: 0x00230166 File Offset: 0x0022E366
		public void method_0()
		{
		}

		// Token: 0x0400D14B RID: 53579
		public static readonly GClass172.Class230 class230_0 = new GClass172.Class230();

		// Token: 0x0400D14C RID: 53580
		public static Action action_0;
	}
}
