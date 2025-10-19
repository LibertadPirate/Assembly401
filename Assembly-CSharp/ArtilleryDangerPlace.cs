using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000469 RID: 1129
public class ArtilleryDangerPlace : GClass429
{
	// Token: 0x170005FB RID: 1531
	// (get) Token: 0x060024EC RID: 9452 RVA: 0x0018F686 File Offset: 0x0018D886
	public bool IsActive
	{
		get
		{
			return this.ActiveZonesSpottedCovers.Count != 0;
		}
	}

	// Token: 0x170005FC RID: 1532
	// (get) Token: 0x060024ED RID: 9453 RVA: 0x0018F696 File Offset: 0x0018D896
	public float MaxDangerRadius
	{
		get
		{
			return this.MaxActiveZoneRadius;
		}
	}

	// Token: 0x060024EE RID: 9454 RVA: 0x0018F69E File Offset: 0x0018D89E
	public ArtilleryDangerPlace(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060024EF RID: 9455 RVA: 0x0018F6BD File Offset: 0x0018D8BD
	public bool ShallEnd()
	{
		return !this.IsActive;
	}

	// Token: 0x060024F0 RID: 9456 RVA: 0x0018F6C8 File Offset: 0x0018D8C8
	public bool ShallRunAway()
	{
		return this.IsActive;
	}

	// Token: 0x060024F1 RID: 9457 RVA: 0x0030B5F4 File Offset: 0x003097F4
	public void ManualUpdate()
	{
		if (this.BotOwner_0.BotsController.ArtilleryZonesController.ActiveZonesOnMap.Count == 0)
		{
			return;
		}
		if (Time.time <= this.LastCheckTime)
		{
			return;
		}
		this.LastCheckTime = Time.time + GClass856.Random(1f, 2f);
		this.method_0();
		this.method_2();
		this.method_3();
	}

	// Token: 0x060024F2 RID: 9458 RVA: 0x0018F6D0 File Offset: 0x0018D8D0
	public void Dispose()
	{
		this.ActiveZonesSpottedCovers.Clear();
		this.ZonesToRemove.Clear();
	}

	// Token: 0x060024F3 RID: 9459 RVA: 0x0018F6E8 File Offset: 0x0018D8E8
	public void OnArtilleryEnd(string zoneId)
	{
		this.ZonesToRemove.Add(zoneId);
		this.ActiveZonesSpottedCovers.Remove(zoneId);
	}

	// Token: 0x060024F4 RID: 9460 RVA: 0x0030B65C File Offset: 0x0030985C
	[return: TupleElementNames(new string[]
	{
		"zoneId",
		"zoneData"
	})]
	public ValueTuple<string, GClass1875> GetClosestZone()
	{
		if (this.ActiveZonesSpottedCovers.Count == 0)
		{
			return new ValueTuple<string, GClass1875>(string.Empty, null);
		}
		if (this.ActiveZonesSpottedCovers.Count == 1)
		{
			KeyValuePair<string, List<CustomNavigationPoint>> keyValuePair = this.ActiveZonesSpottedCovers.First<KeyValuePair<string, List<CustomNavigationPoint>>>();
			return new ValueTuple<string, GClass1875>(keyValuePair.Key, this.BotOwner_0.BotsController.ArtilleryZonesController.GetZoneById(keyValuePair.Key));
		}
		float num = float.MaxValue;
		string item = string.Empty;
		GClass1875 item2 = null;
		foreach (KeyValuePair<string, List<CustomNavigationPoint>> keyValuePair2 in this.ActiveZonesSpottedCovers)
		{
			GClass1875 gclass;
			if (this.BotOwner_0.BotsController.ArtilleryZonesController.TryGetZoneById(keyValuePair2.Key, out gclass))
			{
				float num2 = this.BotOwner_0.Position.SqrDistance(gclass.Position);
				if (num2 < num)
				{
					num = num2;
					item = keyValuePair2.Key;
					item2 = gclass;
				}
			}
		}
		return new ValueTuple<string, GClass1875>(item, item2);
	}

	// Token: 0x060024F5 RID: 9461 RVA: 0x0030B768 File Offset: 0x00309968
	public void method_0()
	{
		foreach (KeyValuePair<string, GClass1875> keyValuePair in this.BotOwner_0.BotsController.ArtilleryZonesController.ActiveZonesOnMap)
		{
			if (!this.ActiveZonesSpottedCovers.ContainsKey(keyValuePair.Key) && this.BotOwner_0.Position.SqrDistance(keyValuePair.Value.Position) < keyValuePair.Value.RadiusSqr)
			{
				this.method_1(keyValuePair.Key, keyValuePair.Value);
			}
		}
	}

	// Token: 0x060024F6 RID: 9462 RVA: 0x0030B818 File Offset: 0x00309A18
	public void method_1(string zoneId, GClass1875 zoneData)
	{
		this.BotOwner_0.BotTalk.Say(EPhraseTrigger.GetInCover, true, null);
		this.ActiveZonesSpottedCovers[zoneId] = this.BotOwner_0.Covers.GetClosePoints(this.BotOwner_0.Position, zoneData.Radius).Where(new Func<CustomNavigationPoint, bool>(ArtilleryDangerPlace.Class277.class277_0.method_0)).ToList<CustomNavigationPoint>();
		foreach (CustomNavigationPoint customNavigationPoint in this.ActiveZonesSpottedCovers[zoneId])
		{
			customNavigationPoint.Spotted(2f);
		}
		this.method_4();
	}

	// Token: 0x060024F7 RID: 9463 RVA: 0x0030B8EC File Offset: 0x00309AEC
	public void method_2()
	{
		foreach (KeyValuePair<string, List<CustomNavigationPoint>> keyValuePair in this.ActiveZonesSpottedCovers)
		{
			foreach (CustomNavigationPoint customNavigationPoint in keyValuePair.Value)
			{
				customNavigationPoint.Spotted(2f);
			}
		}
	}

	// Token: 0x060024F8 RID: 9464 RVA: 0x0030B980 File Offset: 0x00309B80
	public void method_3()
	{
		if (this.ZonesToRemove.Count == 0)
		{
			return;
		}
		for (int i = this.ZonesToRemove.Count - 1; i >= 0; i--)
		{
			this.ActiveZonesSpottedCovers.Remove(this.ZonesToRemove[i]);
			this.ZonesToRemove.RemoveAt(i);
		}
		this.method_4();
	}

	// Token: 0x060024F9 RID: 9465 RVA: 0x0030B9E0 File Offset: 0x00309BE0
	public void method_4()
	{
		float num = 0f;
		foreach (KeyValuePair<string, List<CustomNavigationPoint>> keyValuePair in this.ActiveZonesSpottedCovers)
		{
			GClass1875 gclass;
			if (this.BotOwner_0.BotsController.ArtilleryZonesController.TryGetZoneById(keyValuePair.Key, out gclass) && gclass.Radius > num)
			{
				num = gclass.Radius;
			}
		}
		this.MaxActiveZoneRadius = num;
	}

	// Token: 0x060024FA RID: 9466 RVA: 0x0030BA6C File Offset: 0x00309C6C
	public Vector3 GetAveragePositionOfAllZonesCenters()
	{
		if (this.ActiveZonesSpottedCovers.Count == 0)
		{
			return Vector3.zero;
		}
		int num = 0;
		Vector3 a = Vector3.zero;
		foreach (KeyValuePair<string, List<CustomNavigationPoint>> keyValuePair in this.ActiveZonesSpottedCovers)
		{
			GClass1875 gclass;
			if (this.BotOwner_0.BotsController.ArtilleryZonesController.TryGetZoneById(keyValuePair.Key, out gclass))
			{
				a += gclass.Position;
				num++;
			}
		}
		return a / (float)num;
	}

	// Token: 0x04001A24 RID: 6692
	public Dictionary<string, List<CustomNavigationPoint>> ActiveZonesSpottedCovers = new Dictionary<string, List<CustomNavigationPoint>>();

	// Token: 0x04001A25 RID: 6693
	[NonSerialized]
	public float LastCheckTime;

	// Token: 0x04001A26 RID: 6694
	[NonSerialized]
	public List<string> ZonesToRemove = new List<string>();

	// Token: 0x04001A27 RID: 6695
	[NonSerialized]
	public float MaxActiveZoneRadius;

	// Token: 0x020022DE RID: 8926
	[CompilerGenerated]
	[Serializable]
	public class Class277
	{
		// Token: 0x06010F48 RID: 69448 RVA: 0x00230701 File Offset: 0x0022E901
		public bool method_0(CustomNavigationPoint coverPoint)
		{
			return coverPoint.EnvironmentType == EnvironmentType.Outdoor;
		}

		// Token: 0x0400D1E1 RID: 53729
		public static readonly ArtilleryDangerPlace.Class277 class277_0 = new ArtilleryDangerPlace.Class277();

		// Token: 0x0400D1E2 RID: 53730
		public static Func<CustomNavigationPoint, bool> func_0;
	}
}
