using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x0200033E RID: 830
public class GClass127 : GClass125
{
	// Token: 0x060019EC RID: 6636 RVA: 0x002D5994 File Offset: 0x002D3B94
	public GClass127(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass25_0 = new GClass25(5f, new Action(this.method_16), false);
	}

	// Token: 0x060019ED RID: 6637 RVA: 0x002D59E8 File Offset: 0x002D3BE8
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = Time.time - this.BotOwner_0.Memory.UnderFireTime < 5f;
		bool flag2 = goalEnemy.Distance < 70f;
		bool flag3 = Time.time - this.BotOwner_0.ShootData.LastTriggerPressd < 4f;
		if (base.method_15())
		{
			base.method_14();
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "clsSht", null);
		}
		if (flag2 && flag && this.BotOwner_0.Memory.IsInCover && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 2f)
		{
			this.method_18();
			if (this.CustomNavigationPoint_0 != null)
			{
				this.BotOwner_0.Memory.Spotted(false, null, null);
				this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "hitNear", null);
			}
		}
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			if (flag2 && this.BotOwner_0.Memory.IsInCover && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 4f && (flag3 || flag))
			{
				this.method_18();
				if (this.CustomNavigationPoint_0 != null)
				{
					this.BotOwner_0.Memory.Spotted(false, null, null);
					this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goNear", null);
				}
			}
			base.method_14();
			return aicoreActionResultStruct.Value;
		}
		if (goalEnemy.IsVisible)
		{
			if (goalEnemy.Distance < 70f && (flag || Time.time - this.BotOwner_0.Brain.Agent.LastPeriod < 5f))
			{
				this.method_18();
				if (this.CustomNavigationPoint_0 != null)
				{
					this.BotOwner_0.Memory.Spotted(false, null, null);
					this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "hitNear", null);
				}
			}
			base.method_14();
			return this.method_19("uk87");
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "dfgh4", null);
		}
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "lspf", null);
		}
		base.method_13();
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hkd4", null);
	}

	// Token: 0x060019EE RID: 6638 RVA: 0x001878AE File Offset: 0x00185AAE
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x060019EF RID: 6639 RVA: 0x002D5CB0 File Offset: 0x002D3EB0
	public override AICoreActionEndStruct EndShootFromCover()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (Time.time - this.BotOwner_0.ShootData.LastTriggerPressd < 4f && goalEnemy.Distance < 50f)
		{
			this.method_18();
			if (this.CustomNavigationPoint_0 != null)
			{
				return new AICoreActionEndStruct("goBetter", true);
			}
		}
		return base.EndShootFromCover();
	}

	// Token: 0x060019F0 RID: 6640 RVA: 0x001878B9 File Offset: 0x00185AB9
	public void method_16()
	{
		this.BotOwner_0.MinesData.MinesRealtimePlaceFinder.TryFindAndPlant();
	}

	// Token: 0x060019F1 RID: 6641 RVA: 0x002D5D1C File Offset: 0x002D3F1C
	public void method_17()
	{
		AIMinePoint aiminePoint = this.BotOwner_0.MinesData.FindClosestsUnplanted(this.BotOwner_0.Position);
		if (aiminePoint == null)
		{
			return;
		}
		if ((aiminePoint.Position - this.BotOwner_0.Position).sqrMagnitude >= this.Float_7)
		{
			return;
		}
		bool flag = true;
		foreach (Player player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
		{
			if (!player.IsAI && (aiminePoint.Position - player.Position).sqrMagnitude < 81f)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		this.BotOwner_0.MinesData.PlantHereNow(aiminePoint);
	}

	// Token: 0x060019F2 RID: 6642 RVA: 0x001878D0 File Offset: 0x00185AD0
	public override void ManualUpdate()
	{
		base.ManualUpdate();
		this.Gclass25_0.Update();
	}

	// Token: 0x060019F3 RID: 6643 RVA: 0x002D5E04 File Offset: 0x002D4004
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.Distance < 50f)
		{
			this.method_18();
			if (this.BotOwner_0.Memory.CurCustomCoverPoint == null)
			{
				return new AICoreActionEndStruct("noC", true);
			}
			if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.Id != this.BotOwner_0.Memory.CurCustomCoverPoint.Id)
			{
				this.BotOwner_0.Memory.Spotted(false, null, null);
				this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
				return new AICoreActionEndStruct("tCl", true);
			}
		}
		base.method_13();
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("CanShoot", true);
		}
		if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
		{
			return new AICoreActionEndStruct("CLOSEANDVIS", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060019F4 RID: 6644 RVA: 0x002D5F5C File Offset: 0x002D415C
	public void method_18()
	{
		GClass127.Class222 @class = new GClass127.Class222();
		@class.gclass127_0 = this;
		if (Time.time - this.Float_4 < 4f)
		{
			return;
		}
		this.Float_4 = Time.time;
		Vector3 vector;
		if (this.BotOwner_0.Memory.HaveEnemy)
		{
			Vector3 a = GClass855.NormalizeFastSelf(this.BotOwner_0.Memory.GoalEnemy.Direction);
			vector = this.BotOwner_0.Memory.GoalEnemy.CurrPosition - a * 60f;
		}
		else
		{
			vector = this.BotOwner_0.Position;
		}
		@class.enemy = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(vector, new Func<GroupPoint, bool>(@class.method_0), false, 60);
		this.CustomNavigationPoint_0 = closestPoint;
		if (this.CustomNavigationPoint_0 != null)
		{
			Debug.DrawRay(vector, Vector3.up * 20f, Color.yellow, 10f);
			Debug.DrawRay(this.CustomNavigationPoint_0.Position, Vector3.up * 30f, Color.red, 10f);
		}
	}

	// Token: 0x060019F5 RID: 6645 RVA: 0x001878E3 File Offset: 0x00185AE3
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (Time.time - this.BotOwner_0.Brain.Agent.LastPeriod > 5f)
		{
			return new AICoreActionEndStruct("dlt", true);
		}
		return base.EndShootFromPlace();
	}

	// Token: 0x060019F6 RID: 6646 RVA: 0x0018791B File Offset: 0x00185B1B
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_19(string info)
	{
		if (this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, info, null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, info, null);
	}

	// Token: 0x060019F7 RID: 6647 RVA: 0x00187946 File Offset: 0x00185B46
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060019F8 RID: 6648 RVA: 0x002D608C File Offset: 0x002D428C
	public override AICoreActionEndStruct EndDogFight()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (!goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("!visible", true);
		}
		if (goalEnemy.VisibleType == EEnemyPartVisibleType.Visible)
		{
			return this.AICoreActionEndStruct_1;
		}
		if (Time.time - goalEnemy.LastChangeVisionTypeTime < 1f)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("!enemy.V", true);
	}

	// Token: 0x060019F9 RID: 6649 RVA: 0x0018794E File Offset: 0x00185B4E
	public override bool ShallUseNow()
	{
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			return false;
		}
		this.method_20();
		return this.Bool_4;
	}

	// Token: 0x060019FA RID: 6650 RVA: 0x002D6104 File Offset: 0x002D4304
	public void method_20()
	{
		if (this.Float_6 > Time.time)
		{
			return;
		}
		this.Float_6 = Time.time + 3f;
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			this.Bool_4 = false;
			return;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (Time.time - goalEnemy.PersonalLastSeenTime > 40f)
		{
			this.Bool_4 = false;
			return;
		}
		Vector3 currPosition = goalEnemy.CurrPosition;
		int num = 0;
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
		{
			if ((keyValuePair.Value.CurrPosition - currPosition).sqrMagnitude < this.Float_8 && (keyValuePair.Value.CurrPosition - this.BotOwner_0.Position).sqrMagnitude < this.Float_9)
			{
				num++;
			}
		}
		bool flag = num > 1;
		if (this.Bool_4 != flag)
		{
			this.Bool_4 = flag;
			if (this.Bool_4)
			{
				this.Float_6 = Time.time + 35f;
			}
		}
	}

	// Token: 0x060019FB RID: 6651 RVA: 0x00187975 File Offset: 0x00185B75
	public override string Name()
	{
		return "PrtFMN";
	}

	// Token: 0x040011F4 RID: 4596
	[NonSerialized]
	public float Float_4;

	// Token: 0x040011F5 RID: 4597
	[NonSerialized]
	public float Float_5;

	// Token: 0x040011F6 RID: 4598
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040011F7 RID: 4599
	[NonSerialized]
	public float Float_6;

	// Token: 0x040011F8 RID: 4600
	[NonSerialized]
	public float Float_7 = 400f;

	// Token: 0x040011F9 RID: 4601
	[NonSerialized]
	public float Float_8 = 2500f;

	// Token: 0x040011FA RID: 4602
	[NonSerialized]
	public float Float_9 = 4900f;

	// Token: 0x040011FB RID: 4603
	[NonSerialized]
	public const float Float_10 = 4f;

	// Token: 0x040011FC RID: 4604
	[NonSerialized]
	public const float Float_11 = 5f;

	// Token: 0x040011FD RID: 4605
	[NonSerialized]
	public const float Float_12 = 5f;

	// Token: 0x040011FE RID: 4606
	[NonSerialized]
	public const float Float_13 = 50f;

	// Token: 0x040011FF RID: 4607
	public const float IF_SEEN_ENEMY_TOO_LATE_NO_MINES = 40f;

	// Token: 0x04001200 RID: 4608
	[NonSerialized]
	public const float Float_14 = 2500f;

	// Token: 0x04001201 RID: 4609
	[NonSerialized]
	public const float Float_15 = 70f;

	// Token: 0x04001202 RID: 4610
	[NonSerialized]
	public const float Float_16 = 60f;

	// Token: 0x04001203 RID: 4611
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x04001204 RID: 4612
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0200229C RID: 8860
	[CompilerGenerated]
	public class Class222
	{
		// Token: 0x06010EAD RID: 69293 RVA: 0x00645A94 File Offset: 0x00643C94
		public bool method_0(GroupPoint x)
		{
			return (x.Position - this.enemy).sqrMagnitude <= 2500f && !x.IsSpotted && x.IsFreeById(this.gclass127_0.BotOwner_0.Id);
		}

		// Token: 0x0400D12F RID: 53551
		public Vector3 enemy;

		// Token: 0x0400D130 RID: 53552
		public GClass127 gclass127_0;
	}
}
