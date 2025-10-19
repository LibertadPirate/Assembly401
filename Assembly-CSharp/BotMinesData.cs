using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x020002A3 RID: 675
public class BotMinesData : GClass429
{
	// Token: 0x14000032 RID: 50
	// (add) Token: 0x06001284 RID: 4740 RVA: 0x002B2DC0 File Offset: 0x002B0FC0
	// (remove) Token: 0x06001285 RID: 4741 RVA: 0x002B2DF8 File Offset: 0x002B0FF8
	public event Action OnMinesStartCache;

	// Token: 0x14000033 RID: 51
	// (add) Token: 0x06001286 RID: 4742 RVA: 0x002B2E30 File Offset: 0x002B1030
	// (remove) Token: 0x06001287 RID: 4743 RVA: 0x002B2E68 File Offset: 0x002B1068
	public event Action OnMinesCacheCompleted;

	// Token: 0x17000440 RID: 1088
	// (get) Token: 0x06001288 RID: 4744 RVA: 0x0018222C File Offset: 0x0018042C
	// (set) Token: 0x06001289 RID: 4745 RVA: 0x00182234 File Offset: 0x00180434
	public Vector3 LastCacheCenter { get; set; }

	// Token: 0x17000441 RID: 1089
	// (get) Token: 0x0600128A RID: 4746 RVA: 0x0018223D File Offset: 0x0018043D
	// (set) Token: 0x0600128B RID: 4747 RVA: 0x00182245 File Offset: 0x00180445
	public bool Planting { get; set; }

	// Token: 0x17000442 RID: 1090
	// (get) Token: 0x0600128C RID: 4748 RVA: 0x0018224E File Offset: 0x0018044E
	public bool HaveUnplanted
	{
		get
		{
			return this.HaveUnplanted_1;
		}
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x002B2EA0 File Offset: 0x002B10A0
	public BotMinesData(BotOwner owner) : base(owner)
	{
		this.MinesRealtimePlaceFinder = new BotMinesRealtimePlaceFinder(owner);
	}

	// Token: 0x0600128E RID: 4750 RVA: 0x002B2EF4 File Offset: 0x002B10F4
	public void Activate()
	{
		List<AIMinePoint> minesSimple = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIMinesPositions.MinesSimple;
		this.HaveUnplanted_1 = (minesSimple.Count > 0);
	}

	// Token: 0x17000443 RID: 1091
	// (get) Token: 0x0600128F RID: 4751 RVA: 0x00182256 File Offset: 0x00180456
	// (set) Token: 0x06001290 RID: 4752 RVA: 0x0018225E File Offset: 0x0018045E
	public AIMinePoint LastPlanted { get; set; }

	// Token: 0x17000444 RID: 1092
	// (get) Token: 0x06001291 RID: 4753 RVA: 0x00182267 File Offset: 0x00180467
	// (set) Token: 0x06001292 RID: 4754 RVA: 0x0018226F File Offset: 0x0018046F
	public AIMinePoint CurrentActive { get; set; }

	// Token: 0x17000445 RID: 1093
	// (get) Token: 0x06001293 RID: 4755 RVA: 0x00182278 File Offset: 0x00180478
	public float LastPlantTime
	{
		get
		{
			return this._lastPlantTime;
		}
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x002B2F38 File Offset: 0x002B1138
	public void MinePlantedComplete(AIMinePoint point, bool succsec)
	{
		if (point == null)
		{
			return;
		}
		this.PlacedMinesInfo.Remove(point);
		if (this.PlacesMineSetted.Add(point.Id))
		{
			this.PlacesMineInfo.Add(point);
			if (this.CurrentActive != null && this.CurrentActive.Id == point.Id)
			{
				this.SetActive(null);
			}
			if (this.PlacedMinesInfo.Count == 0)
			{
				Action onMinesCacheCompleted = this.OnMinesCacheCompleted;
				if (onMinesCacheCompleted != null)
				{
					onMinesCacheCompleted();
				}
			}
			this._lastPlantTime = Time.time;
		}
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x002B2FD0 File Offset: 0x002B11D0
	public AIMinePoint FindClosestsUnplanted(Vector3 pos)
	{
		List<AIMinePoint> minesSimple = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIMinesPositions.MinesSimple;
		float num = float.MaxValue;
		AIMinePoint aiminePoint = null;
		foreach (AIMinePoint aiminePoint2 in minesSimple)
		{
			if (!this.PlacesMineSetted.Contains(aiminePoint2.Id) && aiminePoint2.CorePointInGame.ConnectionGroupId == this.BotOwner_0.Covers.ConnectionGroupId)
			{
				float sqrMagnitude = (pos - aiminePoint2.Position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					aiminePoint = aiminePoint2;
					Debug.DrawLine(aiminePoint2.Position, aiminePoint2.Position + Vector3.up * 40f, Color.green, 15f);
				}
			}
		}
		this.HaveUnplanted_1 = (aiminePoint != null);
		return aiminePoint;
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x002B30D8 File Offset: 0x002B12D8
	public AIMinePoint GetClosestsPlanted(Vector3 position)
	{
		float num = float.MaxValue;
		AIMinePoint result = null;
		foreach (AIMinePoint aiminePoint in this.PlacedMinesInfo)
		{
			float sqrMagnitude = (aiminePoint.Position - position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = aiminePoint;
			}
		}
		return result;
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x002B3150 File Offset: 0x002B1350
	public void CacheAllInRadius(Vector3 pos, float rad)
	{
		this.MaxMinesPerCach = GClass856.RandomInclude(8, 10);
		List<AIMinePoint> minesSimple = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIMinesPositions.MinesSimple;
		float num = rad * rad;
		List<AIMinePoint> list = new List<AIMinePoint>();
		foreach (AIMinePoint aiminePoint in minesSimple)
		{
			if (!this.PlacesMineSetted.Contains(aiminePoint.Id) && aiminePoint.CorePointInGame.ConnectionGroupId == this.BotOwner_0.StartCorePoint.ConnectionGroupId && (pos - aiminePoint.Position).sqrMagnitude < num)
			{
				list.Add(aiminePoint);
				Debug.DrawLine(aiminePoint.Position, aiminePoint.Position + Vector3.up * 40f, Color.green, 15f);
			}
		}
		list.Sort(new Comparison<AIMinePoint>(this.method_0));
		List<AIMinePoint> list2 = new List<AIMinePoint>();
		foreach (AIMinePoint aiminePoint2 in list)
		{
			bool flag = false;
			if (list2.Count > this.MaxMinesPerCach)
			{
				break;
			}
			if (aiminePoint2.Priority >= 1f)
			{
				goto IL_19F;
			}
			using (List<AIMinePoint>.Enumerator enumerator2 = list2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (GClass369.SDistHorizontal(enumerator2.Current.Position - aiminePoint2.Position) < 100f)
					{
						flag = true;
						break;
					}
				}
				goto IL_19F;
			}
			IL_192:
			list2.Add(aiminePoint2);
			continue;
			IL_19F:
			if (!flag)
			{
				goto IL_192;
			}
		}
		Action onMinesStartCache = this.OnMinesStartCache;
		if (onMinesStartCache != null)
		{
			onMinesStartCache();
		}
		this.LastCacheCenter = pos;
		this.PlacedMinesInfo = list2;
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x00182280 File Offset: 0x00180480
	public int method_0(AIMinePoint x, AIMinePoint y)
	{
		if (x.Priority > y.Priority)
		{
			return -1;
		}
		if (x.Priority < y.Priority)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x001822A3 File Offset: 0x001804A3
	public void Dispose()
	{
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x001822A5 File Offset: 0x001804A5
	public bool HaveAtCache()
	{
		return this.PlacedMinesInfo.Count > 0;
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x002B3360 File Offset: 0x002B1560
	public AIMinePoint GetClosestsFromCache(Vector3 ownerPosition)
	{
		if (this.PlacedMinesInfo.Count == 0)
		{
			return null;
		}
		AIMinePoint result = null;
		float num = float.MaxValue;
		foreach (AIMinePoint aiminePoint in this.PlacedMinesInfo)
		{
			if (!this.PlacesMineInfo.Contains(aiminePoint))
			{
				if (this.BotOwner_0.Memory.HaveEnemy)
				{
					float sqrMagnitude = (aiminePoint.Position - this.BotOwner_0.Memory.GoalEnemy.CurrPosition).sqrMagnitude;
					float num2;
					if (aiminePoint.HaveSafeRadius)
					{
						num2 = aiminePoint.SSafeRad;
					}
					else
					{
						num2 = 100f;
					}
					if (sqrMagnitude < num2)
					{
						continue;
					}
				}
				float sqrMagnitude2 = (aiminePoint.Position - ownerPosition).sqrMagnitude;
				if (sqrMagnitude2 < num)
				{
					num = sqrMagnitude2;
					result = aiminePoint;
				}
			}
		}
		return result;
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x001822B5 File Offset: 0x001804B5
	public void SetActive(AIMinePoint point)
	{
		this.CurrentActive = point;
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x001822BE File Offset: 0x001804BE
	public void ClearCache()
	{
		Action onMinesCacheCompleted = this.OnMinesCacheCompleted;
		if (onMinesCacheCompleted != null)
		{
			onMinesCacheCompleted();
		}
		this.PlacedMinesInfo.Clear();
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x002B3454 File Offset: 0x002B1654
	public void ManualUpdate()
	{
		if (this.Planting && Time.time - this.StartPlaneTime > 20f)
		{
			if (this.CurrentActive != null)
			{
				this.PlacesMineInfo.Add(this.CurrentActive);
			}
			this.CurrentActive = null;
			this.Planting = false;
		}
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x001822DC File Offset: 0x001804DC
	public bool IsPlanted(AIMinePoint closests)
	{
		return this.PlacesMineInfo.Contains(closests);
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x002B34AC File Offset: 0x002B16AC
	public void StartPlant(AIMinePoint place)
	{
		ThrowWeapItemClass potentialGrenade;
		if (this.GetFirstFragGrenade(out potentialGrenade))
		{
			this.method_1(place, potentialGrenade);
			return;
		}
		this.Planting = false;
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x002B34D4 File Offset: 0x002B16D4
	public bool GetFirstFragGrenade(out ThrowWeapItemClass grenade)
	{
		foreach (ThrowWeapItemClass throwWeapItemClass in this.BotOwner_0.GetPlayer.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment).OfType<ThrowWeapItemClass>().ToList<ThrowWeapItemClass>())
		{
			if (throwWeapItemClass.ThrowType == ThrowWeapType.frag_grenade)
			{
				grenade = throwWeapItemClass;
				return true;
			}
		}
		grenade = null;
		return false;
	}

	// Token: 0x060012A2 RID: 4770 RVA: 0x002B3558 File Offset: 0x002B1758
	public void method_1(AIMinePoint place, ThrowWeapItemClass potentialGrenade)
	{
		BotMinesData.Class187 @class = new BotMinesData.Class187();
		@class.botMinesData_0 = this;
		@class.place = place;
		if (this.Planting)
		{
			return;
		}
		@class.aiMinePoint = @class.place;
		this.StartPlaneTime = Time.time;
		Tuple<Vector3, Vector3> sidePoints = @class.place.GetSidePoints();
		if (TripwireSynchronizableObject.ValidateTripwirePosition(this.BotOwner_0.Position, sidePoints.Item1, sidePoints.Item2, true, false, true))
		{
			this.Planting = true;
			this.LastPlanted = @class.place;
			this.BotOwner_0.GetPlayer.InventoryController.PlantTripwire(potentialGrenade, null, sidePoints.Item1, sidePoints.Item2, new Callback(@class.method_0));
			return;
		}
		this.MinePlantedComplete(@class.place, false);
		this.Planting = false;
	}

	// Token: 0x060012A3 RID: 4771 RVA: 0x002B3620 File Offset: 0x002B1820
	public bool PlantHereNow(AIMinePoint place)
	{
		BotMinesData.Class188 @class = new BotMinesData.Class188();
		@class.botMinesData_0 = this;
		@class.place = place;
		ThrowWeapItemClass grenade;
		if (!this.GetFirstFragGrenade(out grenade))
		{
			return false;
		}
		Tuple<Vector3, Vector3> sidePoints = @class.place.GetSidePoints();
		this.BotOwner_0.GetPlayer.InventoryController.PlantTripwire(grenade, null, sidePoints.Item1, sidePoints.Item2, new Callback(@class.method_0));
		return true;
	}

	// Token: 0x060012A4 RID: 4772 RVA: 0x002B368C File Offset: 0x002B188C
	public bool PlantHereNow(Vector3 p1, Vector3 p2)
	{
		ThrowWeapItemClass grenade;
		if (!this.GetFirstFragGrenade(out grenade))
		{
			return false;
		}
		this.BotOwner_0.GetPlayer.InventoryController.PlantTripwire(grenade, null, p1, p2, new Callback(BotMinesData.Class186.class186_0.method_0));
		return true;
	}

	// Token: 0x04000E7E RID: 3710
	public BotMinesRealtimePlaceFinder MinesRealtimePlaceFinder;

	// Token: 0x04000E7F RID: 3711
	[NonSerialized]
	public HashSet<int> PlacesMineSetted = new HashSet<int>();

	// Token: 0x04000E80 RID: 3712
	[NonSerialized]
	public HashSet<AIMinePoint> PlacesMineInfo = new HashSet<AIMinePoint>();

	// Token: 0x04000E81 RID: 3713
	[NonSerialized]
	public List<AIMinePoint> PlacedMinesInfo = new List<AIMinePoint>();

	// Token: 0x04000E82 RID: 3714
	[NonSerialized]
	public int MaxMinesPerCach = 10;

	// Token: 0x04000E83 RID: 3715
	[NonSerialized]
	public const float DIST_BETWEEN_MINES = 10f;

	// Token: 0x04000E84 RID: 3716
	[NonSerialized]
	public const float SDIST_BETWEEN_MINES = 100f;

	// Token: 0x04000E85 RID: 3717
	[NonSerialized]
	public const float DIST_NOT_CLOSE_TO_ENEMY = 10f;

	// Token: 0x04000E86 RID: 3718
	[NonSerialized]
	public const float SDIST_NOT_CLOSE_TO_ENEMY = 100f;

	// Token: 0x04000E87 RID: 3719
	public const float SCLOSE_TO_MINE = 2.25f;

	// Token: 0x04000E8C RID: 3724
	[NonSerialized]
	public bool HaveUnplanted_1;

	// Token: 0x04000E8F RID: 3727
	public float _lastPlantTime = float.MinValue;

	// Token: 0x04000E90 RID: 3728
	[NonSerialized]
	public float StartPlaneTime;

	// Token: 0x02002272 RID: 8818
	[CompilerGenerated]
	[Serializable]
	public class Class186
	{
		// Token: 0x06010E4A RID: 69194 RVA: 0x0022FB0A File Offset: 0x0022DD0A
		public void method_0(IResult result)
		{
		}

		// Token: 0x0400D0CA RID: 53450
		public static readonly BotMinesData.Class186 class186_0 = new BotMinesData.Class186();

		// Token: 0x0400D0CB RID: 53451
		public static Callback callback_0;
	}

	// Token: 0x02002273 RID: 8819
	[CompilerGenerated]
	public class Class187
	{
		// Token: 0x06010E4C RID: 69196 RVA: 0x0022FB14 File Offset: 0x0022DD14
		public void method_0(IResult result)
		{
			this.botMinesData_0.LastPlanted = this.place;
			this.botMinesData_0.MinePlantedComplete(this.aiMinePoint, true);
			this.botMinesData_0.Planting = false;
		}

		// Token: 0x0400D0CC RID: 53452
		public BotMinesData botMinesData_0;

		// Token: 0x0400D0CD RID: 53453
		public AIMinePoint place;

		// Token: 0x0400D0CE RID: 53454
		public AIMinePoint aiMinePoint;
	}

	// Token: 0x02002274 RID: 8820
	[CompilerGenerated]
	public class Class188
	{
		// Token: 0x06010E4E RID: 69198 RVA: 0x0022FB4D File Offset: 0x0022DD4D
		public void method_0(IResult result)
		{
			this.botMinesData_0.MinePlantedComplete(this.place, true);
		}

		// Token: 0x0400D0CF RID: 53455
		public BotMinesData botMinesData_0;

		// Token: 0x0400D0D0 RID: 53456
		public AIMinePoint place;
	}
}
