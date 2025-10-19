using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200048E RID: 1166
public class GClass601 : GClass598
{
	// Token: 0x060026E1 RID: 9953 RVA: 0x0030EA24 File Offset: 0x0030CC24
	public static AIGreanageThrowData GetThrowTraectory(Vector3 placeToThrow, BotOwner executor, ThrowWeapType? throwType, Vector3? fromThrowPlace, List<AIGreandeAng> angsToTest = null)
	{
		if (angsToTest == null)
		{
			angsToTest = GClass601.List_0;
		}
		AIGreanageThrowData aigreanageThrowData = null;
		float maxThrowDistSqrt = executor.Settings.FileSettings.Grenade.MIN_THROW_GRENADE_DIST_SQRT;
		if (throwType != null)
		{
			ThrowWeapType? throwWeapType = throwType;
			if (throwWeapType.GetValueOrDefault() == ThrowWeapType.smoke_grenade & throwWeapType != null)
			{
				maxThrowDistSqrt = 0.1f;
			}
		}
		foreach (AIGreandeAng greandeAng in angsToTest)
		{
			aigreanageThrowData = GClass577.CanThrowGrenade2(executor.Position + BotOwner.STAY_HEIGHT, placeToThrow, executor.WeaponManager.Grenades, greandeAng, maxThrowDistSqrt);
			if (aigreanageThrowData != null && aigreanageThrowData.CanThrow)
			{
				aigreanageThrowData.GrenadeType = throwType;
				return aigreanageThrowData;
			}
		}
		CoverSearchData data = new CoverSearchData(executor.Position, executor.CoverSearchInfo, CoverShootType.grenade, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, 0f, CoverSearchType.shoot_toCover_toBot_Distances, new ShootPointClass(placeToThrow, 1f), null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(-1f), PointsArrayType.byShootType, true, null, null, "Default");
		if (fromThrowPlace == null)
		{
			CustomNavigationPoint coverPointMain = executor.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
			if (coverPointMain != null)
			{
				fromThrowPlace = new Vector3?(coverPointMain.FirePosition);
			}
		}
		else
		{
			fromThrowPlace = new Vector3?(fromThrowPlace.Value + BotOwner.STAY_HEIGHT);
		}
		if (fromThrowPlace != null)
		{
			foreach (AIGreandeAng greandeAng2 in angsToTest)
			{
				aigreanageThrowData = GClass577.CanThrowGrenade2(fromThrowPlace.Value, placeToThrow, executor.WeaponManager.Grenades, greandeAng2, maxThrowDistSqrt);
				if (aigreanageThrowData != null && aigreanageThrowData.CanThrow)
				{
					aigreanageThrowData.GrenadeType = throwType;
					return aigreanageThrowData;
				}
			}
		}
		return aigreanageThrowData;
	}

	// Token: 0x1700069E RID: 1694
	// (get) Token: 0x060026E2 RID: 9954 RVA: 0x00190999 File Offset: 0x0018EB99
	public override Vector3 PlaceToThrow
	{
		get
		{
			return base.ThrowData.Position;
		}
	}

	// Token: 0x060026E3 RID: 9955 RVA: 0x001909A6 File Offset: 0x0018EBA6
	public GClass601(IPlayer requester, Vector3 placeToThrow, ThrowWeapType? throwType = null) : base(requester)
	{
		this.Nullable_1 = throwType;
		base.CanExecuteByMyself = true;
		this.Vector3_0 = placeToThrow;
	}

	// Token: 0x060026E4 RID: 9956 RVA: 0x001909C4 File Offset: 0x0018EBC4
	public GClass601(IPlayer requester, AIGreanageThrowData throwData) : base(requester)
	{
		this.Nullable_1 = throwData.GrenadeType;
		base.CanExecuteByMyself = true;
		base.ThrowData = throwData;
	}

	// Token: 0x060026E5 RID: 9957 RVA: 0x0030EC24 File Offset: 0x0030CE24
	public override void Take(BotOwner executor)
	{
		if (base.ThrowData == null)
		{
			base.ThrowData = GClass601.GetThrowTraectory(this.Vector3_0, executor, this.Nullable_1, null, null);
		}
		float duration = 10f;
		GClass810.DebugPoint(this.Vector3_0, Color.magenta, 1.4f, duration, true);
		GClass810.DebugPoint(base.ThrowData.Position, Color.yellow, 1.2f, duration, true);
		GClass810.DebugPoint(base.ThrowData.Target, Color.green, 1f, duration, true);
		if (base.ThrowData != null && base.ThrowData.CanThrow)
		{
			base.ThrowFromPos = new Vector3?(base.ThrowData.Position);
			executor.WeaponManager.Grenades.SetThrowData(base.ThrowData);
			executor.WeaponManager.Grenades.OnGrenadeThrowComplete += base.method_0;
			base.Take(executor);
			return;
		}
		this.Dispose();
	}

	// Token: 0x04001B00 RID: 6912
	[NonSerialized]
	public static List<AIGreandeAng> List_0 = new List<AIGreandeAng>
	{
		AIGreandeAng.ang25,
		AIGreandeAng.ang45
	};

	// Token: 0x04001B01 RID: 6913
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001B02 RID: 6914
	[NonSerialized]
	public ThrowWeapType? Nullable_1;
}
