using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200024D RID: 589
public class BewareArtillery : GClass429
{
	// Token: 0x06000E93 RID: 3731 RVA: 0x0017F746 File Offset: 0x0017D946
	public BewareArtillery(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x0017F74F File Offset: 0x0017D94F
	public void UpdateByNode()
	{
		this.method_0();
		this.BotOwner_0.BotRun.RunAwayGrenade(-1f);
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x002A2548 File Offset: 0x002A0748
	public void method_0()
	{
		bool flag = false;
		if (this.BotOwner_0.Memory.BotCurrentCoverInfo.HaveCover)
		{
			if (this.CoverSaveAndHasPathLastCheckTime < Time.time)
			{
				CustomNavigationPoint covPoint = this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint;
				if (this.IsCoverSafe(covPoint))
				{
					this.CoverSaveAndHasPathLastCheckTime = Time.time + 0.5f;
					if (!covPoint.IsFreeById(this.BotOwner_0.Id) && !this.BotOwner_0.Mover.HasPathAndNoComplete)
					{
						this.BotOwner_0.GoToPoint(covPoint);
					}
				}
				else
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		if (this.LastFindNewCoverTime >= Time.time)
		{
			return;
		}
		this.LastFindNewCoverTime = Time.time + UnityEngine.Random.Range(10f, 15f);
		ValueTuple<string, GClass1875> closestZone = this.BotOwner_0.ArtilleryDangerPlace.GetClosestZone();
		if (!string.IsNullOrEmpty(closestZone.Item1) && closestZone.Item2 != null)
		{
			CoverSearchData data = new CoverSearchData(closestZone.Item2.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, closestZone.Item2.RadiusSqr + 100f, closestZone.Item2.RadiusSqr, CoverSearchType.distToToCenter, null, null, null, ECheckSHootHide.hide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, null, "Default");
			CustomNavigationPoint customNavigationPoint = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
			if (customNavigationPoint == null || !customNavigationPoint.IsFreeById(this.BotOwner_0.Id) || !this.IsCoverSafe(customNavigationPoint))
			{
				Vector3 a = GClass855.NormalizeFastSelf(this.BotOwner_0.Position - this.BotOwner_0.ArtilleryDangerPlace.GetAveragePositionOfAllZonesCenters());
				customNavigationPoint = this.BotOwner_0.Covers.FindHidePoint(this.BotOwner_0.Position + a * this.BotOwner_0.ArtilleryDangerPlace.MaxDangerRadius, -1f, null, false, null, false);
			}
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(customNavigationPoint, true);
			this.BotOwner_0.GoToPoint(customNavigationPoint);
			return;
		}
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x002A2788 File Offset: 0x002A0988
	public bool IsCoverSafe(CustomNavigationPoint cover)
	{
		if (this.LineCastResult.Item1 > Time.time)
		{
			return this.LineCastResult.Item2;
		}
		this.LineCastResult.Item1 = Time.time + 2f;
		foreach (KeyValuePair<string, List<CustomNavigationPoint>> keyValuePair in this.BotOwner_0.ArtilleryDangerPlace.ActiveZonesSpottedCovers)
		{
			GClass1875 gclass;
			if (this.BotOwner_0.BotsController.ArtilleryZonesController.TryGetZoneById(keyValuePair.Key, out gclass))
			{
				this.LineCastResult.Item2 = Physics.Linecast(gclass.Position, cover.Position + Vector3.up, LayerMaskClass.HighPolyWithTerrainMask);
				if (!this.LineCastResult.Item2)
				{
					return false;
				}
			}
		}
		return this.LineCastResult.Item2;
	}

	// Token: 0x04000C6C RID: 3180
	[TupleElementNames(new string[]
	{
		"nextCheck",
		"lastResult"
	})]
	[NonSerialized]
	public ValueTuple<float, bool> LineCastResult;

	// Token: 0x04000C6D RID: 3181
	[NonSerialized]
	public bool LastSafeResult;

	// Token: 0x04000C6E RID: 3182
	[NonSerialized]
	public float CoverSaveAndHasPathLastCheckTime;

	// Token: 0x04000C6F RID: 3183
	[NonSerialized]
	public float LastFindNewCoverTime;
}
