using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200027E RID: 638
public class BotDangerArea : GClass429
{
	// Token: 0x06001127 RID: 4391 RVA: 0x00181221 File Offset: 0x0017F421
	public BotDangerArea(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x002ABEC8 File Offset: 0x002AA0C8
	public void Activate()
	{
		if (!this.BotOwner_0.Settings.FileSettings.Cover.USE_DANGER_AREAS)
		{
			return;
		}
		this.BotOwner_0.BotsGroup.BotZone.ZoneDangerAreas.OnDangerAreaCreated += this.method_4;
		this.BotOwner_0.BotsGroup.BotZone.ZoneDangerAreas.OnDangerAreaRemoved += this.method_2;
		this.method_0(this.BotOwner_0.BotsGroup.BotZone.ZoneDangerAreas.ActiveAreas);
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x002ABF60 File Offset: 0x002AA160
	public void method_0(HashSet<AIDangerArea> activeAreas)
	{
		foreach (AIDangerArea aiDangerArea in activeAreas)
		{
			this.method_1(aiDangerArea);
		}
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x002ABFB0 File Offset: 0x002AA1B0
	public void method_1(AIDangerArea aiDangerArea)
	{
		Vector3 point = aiDangerArea.Point;
		List<CustomNavigationPoint> list = new List<CustomNavigationPoint>();
		this.BlockedCovers.Add(aiDangerArea.Id, list);
		if (this.BotOwner_0.Covers == null)
		{
			return;
		}
		List<CustomNavigationPoint> closePoints = this.BotOwner_0.BotsGroup.CoverPointMaster.GetClosePoints(point, this.BotOwner_0, aiDangerArea.Rad);
		for (int i = 0; i < closePoints.Count; i++)
		{
			CustomNavigationPoint customNavigationPoint = closePoints[i];
			if (Mathf.Abs((customNavigationPoint.Position - point).y) < 3f)
			{
				customNavigationPoint.Block();
				list.Add(customNavigationPoint);
			}
		}
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x00181235 File Offset: 0x0017F435
	public void method_2(AIDangerArea obj)
	{
		this.method_3(obj);
	}

	// Token: 0x0600112C RID: 4396 RVA: 0x002AC054 File Offset: 0x002AA254
	public void method_3(AIDangerArea aiDangerArea)
	{
		foreach (CustomNavigationPoint customNavigationPoint in this.BlockedCovers[aiDangerArea.Id])
		{
			customNavigationPoint.Unblock();
		}
		this.BlockedCovers.Remove(aiDangerArea.Id);
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x0018123E File Offset: 0x0017F43E
	public void method_4(AIDangerArea obj)
	{
		this.method_1(obj);
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x002AC0C4 File Offset: 0x002AA2C4
	public void Dispose()
	{
		if (this.BotOwner_0.BotsGroup != null)
		{
			this.BotOwner_0.BotsGroup.BotZone.ZoneDangerAreas.OnDangerAreaCreated -= this.method_4;
			this.BotOwner_0.BotsGroup.BotZone.ZoneDangerAreas.OnDangerAreaRemoved -= this.method_2;
		}
	}

	// Token: 0x04000D77 RID: 3447
	[NonSerialized]
	public const float HORIZONTAL_POSIBLE_OFFSET = 3f;

	// Token: 0x04000D78 RID: 3448
	[NonSerialized]
	public float NextCheckAssaultPosibility;

	// Token: 0x04000D79 RID: 3449
	[NonSerialized]
	public Dictionary<int, List<CustomNavigationPoint>> BlockedCovers = new Dictionary<int, List<CustomNavigationPoint>>();
}
