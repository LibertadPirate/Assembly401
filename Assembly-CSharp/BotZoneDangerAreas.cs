using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000221 RID: 545
public class BotZoneDangerAreas
{
	// Token: 0x14000013 RID: 19
	// (add) Token: 0x06000D2A RID: 3370 RVA: 0x0029C7C4 File Offset: 0x0029A9C4
	// (remove) Token: 0x06000D2B RID: 3371 RVA: 0x0029C7FC File Offset: 0x0029A9FC
	public event Action<AIDangerArea> OnDangerAreaCreated;

	// Token: 0x14000014 RID: 20
	// (add) Token: 0x06000D2C RID: 3372 RVA: 0x0029C834 File Offset: 0x0029AA34
	// (remove) Token: 0x06000D2D RID: 3373 RVA: 0x0029C86C File Offset: 0x0029AA6C
	public event Action<AIDangerArea> OnDangerAreaRemoved;

	// Token: 0x06000D2E RID: 3374 RVA: 0x0017E54B File Offset: 0x0017C74B
	public void Init(BotZone zone)
	{
		this.ZoneOwner = zone;
	}

	// Token: 0x06000D2F RID: 3375 RVA: 0x0029C8A4 File Offset: 0x0029AAA4
	public void AddDanger(Vector3 point, float rad, float period = -1f)
	{
		BotZoneDangerAreas.Class156 @class = new BotZoneDangerAreas.Class156();
		@class.botZoneDangerAreas_0 = this;
		@class.area = new AIDangerArea(point, rad, period);
		this.ActiveAreas.Add(@class.area);
		Action<AIDangerArea> onDangerAreaCreated = this.OnDangerAreaCreated;
		if (onDangerAreaCreated != null)
		{
			onDangerAreaCreated(@class.area);
		}
		if (period > 0f)
		{
			@class.timer = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)period), false);
			this.Timers.Add(@class.timer);
			@class.timer.OnTimer += @class.method_0;
		}
	}

	// Token: 0x06000D30 RID: 3376 RVA: 0x0029C944 File Offset: 0x0029AB44
	public void BotDied(Vector3 position)
	{
		foreach (Vector3 vector in this.DeathPositions)
		{
			if ((vector - position).sqrMagnitude < 400f)
			{
				this.method_0(vector, position);
				this.DeathPositions.Remove(vector);
				return;
			}
		}
		this.DeathPositions.Add(position);
	}

	// Token: 0x06000D31 RID: 3377 RVA: 0x0017E554 File Offset: 0x0017C754
	public void Complete(AIDangerArea area)
	{
		if (this.ActiveAreas.Remove(area))
		{
			Action<AIDangerArea> onDangerAreaRemoved = this.OnDangerAreaRemoved;
			if (onDangerAreaRemoved == null)
			{
				return;
			}
			onDangerAreaRemoved(area);
		}
	}

	// Token: 0x06000D32 RID: 3378 RVA: 0x0029C9CC File Offset: 0x0029ABCC
	public void OnDrawGizmosSelected()
	{
		foreach (AIDangerArea aidangerArea in this.ActiveAreas)
		{
			aidangerArea.OnDrawGizmosSelected();
		}
	}

	// Token: 0x06000D33 RID: 3379 RVA: 0x0029CA20 File Offset: 0x0029AC20
	public void method_0(Vector3 p1, Vector3 p2)
	{
		Vector3 point = (p1 + p2) / 2f;
		this.AddDanger(point, 8f, 600f);
	}

	// Token: 0x06000D34 RID: 3380 RVA: 0x0029CA50 File Offset: 0x0029AC50
	public void Dispose()
	{
		foreach (GClass641.IBotTimer botTimer in this.Timers)
		{
			botTimer.Stop(false);
		}
		this.Timers.Clear();
	}

	// Token: 0x04000B65 RID: 2917
	[NonSerialized]
	public const float DANGER_AREA_RADIUS = 8f;

	// Token: 0x04000B66 RID: 2918
	[NonSerialized]
	public const float SDIST_TO_CREATE_AREA = 400f;

	// Token: 0x04000B67 RID: 2919
	[NonSerialized]
	public const float STANDART_DANGER_AREA_PERIOD_SEC = 600f;

	// Token: 0x04000B68 RID: 2920
	public BotZone ZoneOwner;

	// Token: 0x04000B69 RID: 2921
	public HashSet<AIDangerArea> ActiveAreas = new HashSet<AIDangerArea>();

	// Token: 0x04000B6A RID: 2922
	[NonSerialized]
	public HashSet<GClass641.IBotTimer> Timers = new HashSet<GClass641.IBotTimer>();

	// Token: 0x04000B6B RID: 2923
	[NonSerialized]
	public List<Vector3> DeathPositions = new List<Vector3>();

	// Token: 0x0200224D RID: 8781
	[CompilerGenerated]
	public class Class156
	{
		// Token: 0x06010DFB RID: 69115 RVA: 0x0022F7B3 File Offset: 0x0022D9B3
		public void method_0()
		{
			this.botZoneDangerAreas_0.Complete(this.area);
			this.botZoneDangerAreas_0.Timers.Remove(this.timer);
		}

		// Token: 0x0400D05D RID: 53341
		public BotZoneDangerAreas botZoneDangerAreas_0;

		// Token: 0x0400D05E RID: 53342
		public AIDangerArea area;

		// Token: 0x0400D05F RID: 53343
		public GClass641.IBotTimer timer;
	}
}
