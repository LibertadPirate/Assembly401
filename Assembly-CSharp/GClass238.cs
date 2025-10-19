using System;
using EFT;
using UnityEngine;

// Token: 0x0200015E RID: 350
public class GClass238 : GClass236
{
	// Token: 0x1700024D RID: 589
	// (get) Token: 0x060008DE RID: 2270 RVA: 0x0017B46A File Offset: 0x0017966A
	public override float NEXT_COVER_LONG
	{
		get
		{
			return 20f;
		}
	}

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x060008DF RID: 2271 RVA: 0x0017B471 File Offset: 0x00179671
	public override float NEXT_COVER_SHORT
	{
		get
		{
			return 15f;
		}
	}

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x060008E0 RID: 2272 RVA: 0x0017B478 File Offset: 0x00179678
	public override float STAY_AT_COVER_WITH_ENEMY
	{
		get
		{
			return 15f;
		}
	}

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0017B47F File Offset: 0x0017967F
	public override float ENEMY_VISIBLE_RECENTLY
	{
		get
		{
			return 6f;
		}
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x060008E2 RID: 2274 RVA: 0x0017B486 File Offset: 0x00179686
	public override float STAY_AT_COVER
	{
		get
		{
			return 20f;
		}
	}

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x060008E3 RID: 2275 RVA: 0x0017B48D File Offset: 0x0017968D
	public override float CHANCE_TO_COVER_SPRINT_ON_MIN_DIST_OR_LOWER
	{
		get
		{
			return -1f;
		}
	}

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x060008E4 RID: 2276 RVA: 0x0017B494 File Offset: 0x00179694
	public override float CHANCE_TO_COVER_SPRINT_ON_MAX_DIST_OR_HIGHER
	{
		get
		{
			return -1f;
		}
	}

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x060008E5 RID: 2277 RVA: 0x0017B49B File Offset: 0x0017969B
	public virtual float CHANCE_TO_SPRINT_ON_MIN_DIST_OR_LOWER
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x060008E6 RID: 2278 RVA: 0x0017B4A2 File Offset: 0x001796A2
	public virtual float CHANCE_TO_SPRINT_ON_MAX_DIST_OR_HIGHER
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x0017B4A9 File Offset: 0x001796A9
	public GClass238(BotOwner bot) : base(bot, 10f, 10f)
	{
	}

	// Token: 0x060008E8 RID: 2280 RVA: 0x0017B4BC File Offset: 0x001796BC
	public override void LookSimple()
	{
		this.BotObserveDataClass.SetVectorToLook(this.BotOwner_0.Position - this.BotOwner_0.Mover.CurrentCornerPoint);
		this.BotObserveDataClass.Update();
	}

	// Token: 0x060008E9 RID: 2281 RVA: 0x0028A46C File Offset: 0x0028866C
	public override void LookStaingAtSub()
	{
		if (this.Bool_0 && Time.time - this.BotOwner_0.Memory.ComeToCoverTime < 3f)
		{
			this.UpdateLookFromCover();
			return;
		}
		if (this.GroupPoint_0 != null)
		{
			GroupPoint groupPoint_ = this.GroupPoint_0;
			this.BotObserveDataClass.SetVectorToLook(-groupPoint_.WallDirection);
		}
		this.BotObserveDataClass.Update();
	}
}
