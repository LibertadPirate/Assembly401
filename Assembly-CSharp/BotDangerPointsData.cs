using System;
using System.Collections.Generic;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000280 RID: 640
public class BotDangerPointsData : GClass429
{
	// Token: 0x17000406 RID: 1030
	// (get) Token: 0x0600112F RID: 4399 RVA: 0x002AC12C File Offset: 0x002AA32C
	public bool IsPanic
	{
		get
		{
			if (this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Protect) && !this.BotOwner_0.Settings.FileSettings.Mind.CAN_PANIC_IS_PROTECT)
			{
				return false;
			}
			bool result;
			if ((result = this.HaveDangePoints) && this.ExpireTime < Time.time)
			{
				result = false;
				this.method_0();
			}
			return result;
		}
	}

	// Token: 0x17000407 RID: 1031
	// (get) Token: 0x06001130 RID: 4400 RVA: 0x00181247 File Offset: 0x0017F447
	public bool HaveDangePoints
	{
		get
		{
			return this.PanicType != PanicType.none;
		}
	}

	// Token: 0x06001131 RID: 4401 RVA: 0x00181255 File Offset: 0x0017F455
	public BotDangerPointsData([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x00181265 File Offset: 0x0017F465
	public void SetAllDangerNull()
	{
		if (this.place != null)
		{
			this.method_0();
		}
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x002AC18C File Offset: 0x002AA38C
	public void AddPointOfDanger(PlaceForCheck placeForCheck, bool realDanger)
	{
		if (!this.BotOwner_0.Memory.IsPeace)
		{
			return;
		}
		bool flag = false;
		this.realDanger = realDanger;
		if (this.place == null)
		{
			this.PanicType = PanicType.run;
			float sqrMagnitude = (placeForCheck.Position - this.BotOwner_0.Transform.position).sqrMagnitude;
			float num = this.BotOwner_0.Settings.Current.CurrentLayChance;
			if (sqrMagnitude > this.BotOwner_0.Settings.FileSettings.Lay.MIN_CAN_LAY_DIST_SQRT && sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Lay.MAX_CAN_LAY_DIST_SQRT)
			{
				CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, null, false, 1000);
				if (closestPoint == null)
				{
					return;
				}
				if ((closestPoint.Position - this.BotOwner_0.Position).sqrMagnitude < 225f)
				{
					num /= 2f;
				}
			}
			bool flag2 = this.BotOwner_0.Boss.IamBoss || this.BotOwner_0.BotFollower.HaveBoss;
			float num2 = GClass856.Random(this.BotOwner_0.Settings.FileSettings.Mind.DANGER_EXPIRE_TIME_MIN, this.BotOwner_0.Settings.FileSettings.Mind.DANGER_EXPIRE_TIME_MAX);
			this.ExpireTime = Time.time + num2;
			if (realDanger)
			{
				GClass1881<PanicType> gclass = new GClass1881<PanicType>(new KeyValuePair<PanicType, float>[]
				{
					new KeyValuePair<PanicType, float>(PanicType.lay, num),
					new KeyValuePair<PanicType, float>(PanicType.run, this.BotOwner_0.Settings.FileSettings.Mind.PANIC_RUN_WEIGHT),
					new KeyValuePair<PanicType, float>(PanicType.sit, this.BotOwner_0.Settings.FileSettings.Mind.PANIC_SIT_WEIGHT)
				});
				if (!flag2)
				{
					PanicType panicType = gclass.Random();
					switch (panicType)
					{
					case PanicType.run:
						flag = true;
						break;
					case PanicType.lay:
						this.BotOwner_0.BotLay.TryLay();
						break;
					}
					this.PanicType = panicType;
				}
			}
			else if (!flag2)
			{
				GClass1881<PanicType> gclass = new GClass1881<PanicType>(new KeyValuePair<PanicType, float>[]
				{
					new KeyValuePair<PanicType, float>(PanicType.sit, this.BotOwner_0.Settings.FileSettings.Mind.PANIC_SIT_WEIGHT_PEACE),
					new KeyValuePair<PanicType, float>(PanicType.none, this.BotOwner_0.Settings.FileSettings.Mind.PANIC_NONE_WEIGHT)
				});
				this.PanicType = gclass.Random();
			}
			this.PanicPower = GClass856.Random(0f, 1f);
		}
		this.place = placeForCheck;
		if (flag && !this.BotOwner_0.Memory.IsInCover)
		{
			this.BotOwner_0.Memory.TryGetInCoverSay();
		}
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x00181275 File Offset: 0x0017F475
	public void CheckDangerPoints(float maxLifetime)
	{
		if (this.HaveDangePoints && this.place != null && Time.time - this.place.CreatedTime > maxLifetime)
		{
			this.SetAllDangerNull();
		}
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x001812A1 File Offset: 0x0017F4A1
	public void method_0()
	{
		this.PanicType = PanicType.none;
		this.place = null;
	}

	// Token: 0x04000D7F RID: 3455
	public PlaceForCheck place;

	// Token: 0x04000D80 RID: 3456
	public bool realDanger;

	// Token: 0x04000D81 RID: 3457
	public float ExpireTime;

	// Token: 0x04000D82 RID: 3458
	public PanicType PanicType = PanicType.none;

	// Token: 0x04000D83 RID: 3459
	public float PanicPower;
}
