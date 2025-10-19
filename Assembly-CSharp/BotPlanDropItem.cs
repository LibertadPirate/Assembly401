using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200044E RID: 1102
public class BotPlanDropItem : GClass429
{
	// Token: 0x060023D0 RID: 9168 RVA: 0x0018EC60 File Offset: 0x0018CE60
	public BotPlanDropItem(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060023D1 RID: 9169 RVA: 0x00306920 File Offset: 0x00304B20
	public void Activate()
	{
		if (this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places == null)
		{
			this.HavePlace = false;
			return;
		}
		AIPlaceInfo aiplaceInfo = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AIPlaceInfoHolder.Places.FirstOrDefault(new Func<AIPlaceInfo, bool>(BotPlanDropItem.Class266.class266_0.method_0));
		if (aiplaceInfo != null)
		{
			AIPlaceWithPoint aiplaceWithPoint = aiplaceInfo as AIPlaceWithPoint;
			this.PointToDrop = aiplaceWithPoint.Point.transform.position;
			this.HavePlace = true;
		}
	}

	// Token: 0x060023D2 RID: 9170 RVA: 0x0018EC69 File Offset: 0x0018CE69
	public bool WantDropItem()
	{
		if (!this.HavePlace)
		{
			return false;
		}
		if (this.ItemToDrop != null)
		{
			return true;
		}
		if (this.NextPossibleDropTime < Time.time)
		{
			this.method_0();
		}
		return false;
	}

	// Token: 0x060023D3 RID: 9171 RVA: 0x003069D4 File Offset: 0x00304BD4
	public void ManualUpdate()
	{
		if (!this.HavePlace)
		{
			return;
		}
		if (Time.time - this.ComeTime < 3f)
		{
			this.BotOwner_0.StopMove();
			return;
		}
		if (this.ItemToDrop == null)
		{
			return;
		}
		Vector3 vector = this.PointToDrop - this.BotOwner_0.Position;
		if (vector.y < 0.5f && vector.sqrMagnitude < 1f)
		{
			this.ComeTime = Time.time;
			this.BotOwner_0.StopMove();
			this.method_1();
			return;
		}
		this.BotOwner_0.Steering.LookToMovingDirection();
		if (this.PeriodGo < Time.time)
		{
			this.PeriodGo = Time.time + 5f;
			this.BotOwner_0.GoToPoint(this.PointToDrop, true, -1f, false, true, true, false, false);
		}
	}

	// Token: 0x060023D4 RID: 9172 RVA: 0x00306AAC File Offset: 0x00304CAC
	public void method_0()
	{
		if (this.BotOwner_0.ExternalItemsController.HaveItemsToDrop() && this.Period < Time.time)
		{
			this.Period = Time.time + 30f;
			this.ItemToDrop = this.BotOwner_0.ExternalItemsController.GetRandomItemToDrop();
		}
	}

	// Token: 0x060023D5 RID: 9173 RVA: 0x0018EC93 File Offset: 0x0018CE93
	public void method_1()
	{
		this.BotOwner_0.ItemDropper.SetItemToDropNext(this.ItemToDrop);
		this.ItemToDrop = null;
		this.NextPossibleDropTime = Time.time + 30f;
		this.BotOwner_0.ItemDropper.TryDoDrop();
	}

	// Token: 0x04001954 RID: 6484
	[NonSerialized]
	public const float DROP_ITEM_PERIOD = 30f;

	// Token: 0x04001955 RID: 6485
	[NonSerialized]
	public const float FIND_ITEM_PERIOD = 30f;

	// Token: 0x04001956 RID: 6486
	[NonSerialized]
	public float Period;

	// Token: 0x04001957 RID: 6487
	[NonSerialized]
	public float PeriodGo;

	// Token: 0x04001958 RID: 6488
	[NonSerialized]
	public Vector3 PointToDrop;

	// Token: 0x04001959 RID: 6489
	[CanBeNull]
	[NonSerialized]
	public string ItemToDrop;

	// Token: 0x0400195A RID: 6490
	[NonSerialized]
	public float NextPossibleDropTime;

	// Token: 0x0400195B RID: 6491
	[NonSerialized]
	public bool HavePlace;

	// Token: 0x0400195C RID: 6492
	[NonSerialized]
	public float ComeTime;

	// Token: 0x020022D2 RID: 8914
	[CompilerGenerated]
	[Serializable]
	public class Class266
	{
		// Token: 0x06010F26 RID: 69414 RVA: 0x00230582 File Offset: 0x0022E782
		public bool method_0(AIPlaceInfo x)
		{
			return x is AIPlaceWithPoint;
		}

		// Token: 0x0400D1C3 RID: 53699
		public static readonly BotPlanDropItem.Class266 class266_0 = new BotPlanDropItem.Class266();

		// Token: 0x0400D1C4 RID: 53700
		public static Func<AIPlaceInfo, bool> func_0;
	}
}
