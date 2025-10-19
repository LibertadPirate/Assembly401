using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200048D RID: 1165
public class GClass600 : GClass598
{
	// Token: 0x060026DB RID: 9947 RVA: 0x0030E7E4 File Offset: 0x0030C9E4
	[CanBeNull]
	public static ThrowGrenadePlace FindPlace(Player playerToThrow)
	{
		ThrowGrenadePlace[] array = playerToThrow.AIData.PlaceInfo.GrenadePlaces.Where(new Func<ThrowGrenadePlace, bool>(GClass600.Class283.class283_0.method_0)).ToArray<ThrowGrenadePlace>();
		if (array.Length == 0)
		{
			return null;
		}
		Vector3 position = playerToThrow.Position;
		IPositionPoint[] points = array;
		int nearEntity = GClass369.GetNearEntity(position, points);
		if (nearEntity < 0)
		{
			return null;
		}
		return array[nearEntity];
	}

	// Token: 0x1700069C RID: 1692
	// (get) Token: 0x060026DC RID: 9948 RVA: 0x00190948 File Offset: 0x0018EB48
	public Player Player_0 { get; }

	// Token: 0x1700069D RID: 1693
	// (get) Token: 0x060026DD RID: 9949 RVA: 0x00190950 File Offset: 0x0018EB50
	public override Vector3 PlaceToThrow
	{
		get
		{
			return this.Vector3_0;
		}
	}

	// Token: 0x060026DE RID: 9950 RVA: 0x00190958 File Offset: 0x0018EB58
	public GClass600(Player requester, Player targetToThrow, bool onlyCached, Action callbackFinish) : base(requester)
	{
		this.Action_0 = callbackFinish;
		this.Bool_0 = onlyCached;
		base.CanExecuteByMyself = true;
		this.Player_0 = targetToThrow;
	}

	// Token: 0x060026DF RID: 9951 RVA: 0x0030E84C File Offset: 0x0030CA4C
	public override void Take(BotOwner executor)
	{
		if (this.Player_0.AIData.PlaceInfo != null && this.Player_0.AIData.PlaceInfo.GrenadePlaces.Length != 0)
		{
			ThrowGrenadePlace throwGrenadePlace = GClass600.FindPlace(this.Player_0);
			this.Vector3_0 = this.Player_0.AIData.PlaceInfo.transform.position;
			base.ThrowFromPos = new Vector3?(throwGrenadePlace.From.position);
			base.ThrowData = throwGrenadePlace.GetData();
			executor.WeaponManager.Grenades.OnGrenadeThrowComplete += base.method_0;
			base.Take(executor);
			return;
		}
		if (this.Bool_0)
		{
			this.Dispose();
			return;
		}
		Vector3 position = this.Player_0.Position;
		CoverSearchData data = new CoverSearchData(executor.Position, executor.CoverSearchInfo, CoverShootType.grenade, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, 0f, CoverSearchType.shoot_toCover_toBot_Distances, new ShootPointClass(position, 1f), null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(executor.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
		CustomNavigationPoint coverPointMain = executor.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
		if (coverPointMain != null)
		{
			this.Vector3_0 = position;
			base.ThrowFromPos = new Vector3?(coverPointMain.FirePosition);
			AIGreanageThrowData throwData = GClass577.CanThrowGrenade2(coverPointMain.FirePosition, position, executor.WeaponManager.Grenades, AIGreandeAng.ang45, executor.Settings.FileSettings.Grenade.MIN_THROW_GRENADE_DIST_SQRT);
			base.ThrowData = throwData;
			executor.WeaponManager.Grenades.OnGrenadeThrowComplete += base.method_0;
			base.Take(executor);
			return;
		}
		this.Dispose();
	}

	// Token: 0x060026E0 RID: 9952 RVA: 0x0019097E File Offset: 0x0018EB7E
	public override void Dispose()
	{
		if (this.Action_0 != null)
		{
			this.Action_0();
		}
		base.Dispose();
	}

	// Token: 0x04001AFC RID: 6908
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001AFD RID: 6909
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001AFE RID: 6910
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04001AFF RID: 6911
	[CompilerGenerated]
	[NonSerialized]
	public Player Player_0_1;

	// Token: 0x020022E2 RID: 8930
	[CompilerGenerated]
	[Serializable]
	public class Class283
	{
		// Token: 0x06010F51 RID: 69457 RVA: 0x00230756 File Offset: 0x0022E956
		public bool method_0(ThrowGrenadePlace x)
		{
			return x.IsNowValid();
		}

		// Token: 0x0400D1E6 RID: 53734
		public static readonly GClass600.Class283 class283_0 = new GClass600.Class283();

		// Token: 0x0400D1E7 RID: 53735
		public static Func<ThrowGrenadePlace, bool> func_0;
	}
}
