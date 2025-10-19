using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000FE7 RID: 4071
public class GClass1874
{
	// Token: 0x06007E44 RID: 32324 RVA: 0x001CC45F File Offset: 0x001CA65F
	public GClass1874(BotsController botsController)
	{
		this.BotsController_0 = botsController;
		this.String_0 = "BotArtilleryZonesController";
	}

	// Token: 0x06007E45 RID: 32325 RVA: 0x0046F860 File Offset: 0x0046DA60
	public void Activate()
	{
		BotEventHandler instance = Singleton<BotEventHandler>.Instance;
		if (instance != null)
		{
			instance.OnArtilleryStart += this.method_1;
			instance.OnArtilleryEnd += this.method_2;
			instance.OnArtilleryStartWithTimer += this.method_3;
		}
	}

	// Token: 0x06007E46 RID: 32326 RVA: 0x0046F8AC File Offset: 0x0046DAAC
	public void ManualUpdate()
	{
		if (this.ActiveZonesOnMap.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, GClass1875> keyValuePair in this.ActiveZonesOnMap)
		{
			if (keyValuePair.Value.StartTime > 0f && Time.time > keyValuePair.Value.StartTime + keyValuePair.Value.Duration)
			{
				this.method_5(keyValuePair.Key);
			}
		}
		this.method_0();
	}

	// Token: 0x06007E47 RID: 32327 RVA: 0x0046F950 File Offset: 0x0046DB50
	public void Dispose()
	{
		BotEventHandler instance = Singleton<BotEventHandler>.Instance;
		if (instance != null)
		{
			instance.OnArtilleryStart -= this.method_1;
			instance.OnArtilleryEnd -= this.method_2;
			instance.OnArtilleryStartWithTimer -= this.method_3;
		}
	}

	// Token: 0x06007E48 RID: 32328 RVA: 0x0046F99C File Offset: 0x0046DB9C
	public GClass1875 GetZoneById(string zoneId)
	{
		GClass1875 result;
		if (!this.ActiveZonesOnMap.TryGetValue(zoneId, out result))
		{
			return GClass1874.DefaultZoneData;
		}
		return result;
	}

	// Token: 0x06007E49 RID: 32329 RVA: 0x001CC48F File Offset: 0x001CA68F
	public bool TryGetZoneById(string zoneId, out GClass1875 zoneData)
	{
		return this.ActiveZonesOnMap.TryGetValue(zoneId, out zoneData);
	}

	// Token: 0x06007E4A RID: 32330 RVA: 0x0046F9C0 File Offset: 0x0046DBC0
	public void method_0()
	{
		if (this.List_0.Count == 0)
		{
			return;
		}
		for (int i = this.List_0.Count - 1; i >= 0; i--)
		{
			this.ActiveZonesOnMap.Remove(this.List_0[i]);
			this.List_0.RemoveAt(i);
		}
	}

	// Token: 0x06007E4B RID: 32331 RVA: 0x001CC49E File Offset: 0x001CA69E
	public void method_1(string zoneId, Vector3 position, float radius)
	{
		if (string.IsNullOrEmpty(zoneId))
		{
			return;
		}
		this.method_4(zoneId, position, radius, -1f, -1f);
	}

	// Token: 0x06007E4C RID: 32332 RVA: 0x001CC4BC File Offset: 0x001CA6BC
	public void method_2(string zoneId, Vector3 position, float radius)
	{
		if (string.IsNullOrEmpty(zoneId))
		{
			return;
		}
		this.method_5(zoneId);
	}

	// Token: 0x06007E4D RID: 32333 RVA: 0x0046FA18 File Offset: 0x0046DC18
	public void method_3(Vector3 position, float radius, float duration)
	{
		GClass1874.Class1154 @class = new GClass1874.Class1154();
		@class.position = position;
		@class.radius = radius;
		if (Time.time - this.Float_0 < 1f)
		{
			foreach (KeyValuePair<string, GClass1875> keyValuePair in this.ActiveZonesOnMap)
			{
				if (keyValuePair.Value.Position.SqrDistance(@class.position) < 1f)
				{
					return;
				}
			}
		}
		if (this.BotsController_0.Bots.BotOwners.Any(new Func<BotOwner, bool>(@class.method_0)))
		{
			this.method_4("_legacy_temporal_zone_" + UnityEngine.Random.Range(0, int.MaxValue).ToString(), @class.position, @class.radius, Time.time, duration);
		}
	}

	// Token: 0x06007E4E RID: 32334 RVA: 0x0046FB04 File Offset: 0x0046DD04
	public void method_4(string zoneId, Vector3 position, float radius, float startTime = -1f, float duration = -1f)
	{
		GClass1875 gclass;
		if (this.ActiveZonesOnMap.TryGetValue(zoneId, out gclass))
		{
			gclass.Position = position;
			gclass.Radius = radius;
			gclass.RadiusSqr = radius * radius;
			gclass.StartTime = startTime;
			gclass.Duration = duration;
			return;
		}
		this.ActiveZonesOnMap[zoneId] = new GClass1875(position, radius, radius * radius, startTime, duration);
	}

	// Token: 0x06007E4F RID: 32335 RVA: 0x0046FB64 File Offset: 0x0046DD64
	public void method_5(string zoneId)
	{
		foreach (BotOwner botOwner in this.BotsController_0.Bots.BotOwners)
		{
			botOwner.ArtilleryDangerPlace.OnArtilleryEnd(zoneId);
		}
		this.List_0.Add(zoneId);
	}

	// Token: 0x04006AEE RID: 27374
	public static readonly GClass1875 DefaultZoneData = new GClass1875(Vector3.zero, 0f, 0f, -1f, -1f);

	// Token: 0x04006AEF RID: 27375
	public Dictionary<string, GClass1875> ActiveZonesOnMap = new Dictionary<string, GClass1875>();

	// Token: 0x04006AF0 RID: 27376
	[NonSerialized]
	public BotsController BotsController_0;

	// Token: 0x04006AF1 RID: 27377
	[NonSerialized]
	public float Float_0;

	// Token: 0x04006AF2 RID: 27378
	[NonSerialized]
	public List<string> List_0 = new List<string>();

	// Token: 0x04006AF3 RID: 27379
	[NonSerialized]
	public string String_0;

	// Token: 0x02002934 RID: 10548
	[CompilerGenerated]
	public class Class1154
	{
		// Token: 0x0601223D RID: 74301 RVA: 0x0023D475 File Offset: 0x0023B675
		public bool method_0(BotOwner owner)
		{
			return owner.Position.SqrDistance(this.position) < this.radius * this.radius;
		}

		// Token: 0x0400EC51 RID: 60497
		public Vector3 position;

		// Token: 0x0400EC52 RID: 60498
		public float radius;
	}
}
