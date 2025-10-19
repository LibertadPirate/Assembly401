using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x0200032A RID: 810
public class GClass110 : GClass109
{
	// Token: 0x0600190D RID: 6413 RVA: 0x002D1938 File Offset: 0x002CFB38
	public GClass110(BotOwner bot, int priority) : base(bot, priority)
	{
		bool canChangeToMeleeWeapons = this.BotOwner_0.WeaponManager.Selector.CanChangeToMeleeWeapons;
		this.Gclass453_0 = new GClass453<GClass441>(bot);
		this.Gclass453_0.FindBoss(null);
		this.BotOwner_0.Memory.OnGoalEnemyChanged += this.method_19;
	}

	// Token: 0x0600190E RID: 6414 RVA: 0x002D1998 File Offset: 0x002CFB98
	public void method_19(BotOwner obj)
	{
		if (obj == null)
		{
			this.Bool_4 = false;
			this.Gclass453_0.BossLogic.AssaultCanKill = false;
			return;
		}
		if (this.Float_11 < Time.time)
		{
			this.Bool_4 = false;
			this.Gclass453_0.BossLogic.AssaultCanKill = false;
		}
	}

	// Token: 0x0600190F RID: 6415 RVA: 0x00186B2A File Offset: 0x00184D2A
	public override void Dispose()
	{
		this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.method_19;
		base.Dispose();
	}

	// Token: 0x06001910 RID: 6416 RVA: 0x002D19EC File Offset: 0x002CFBEC
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (Time.time < this.Float_16 + 1f)
		{
			if (this.BotOwner_0.Memory.GoalEnemy.CanShoot)
			{
				return base.method_15("shtFar1");
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "gteFar1", null);
		}
		else
		{
			if (this.Bool_4)
			{
				return base.method_16(this.BotOwner_0.Memory.GoalEnemy, "atkf1");
			}
			AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
			if (aicoreActionResultStruct != null)
			{
				if (aicoreActionResultStruct.Value.Action == BotLogicDecision.shootFromCover)
				{
					this.method_24();
				}
				return aicoreActionResultStruct.Value;
			}
			return base.method_13();
		}
	}

	// Token: 0x06001911 RID: 6417 RVA: 0x002D1A94 File Offset: 0x002CFC94
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		data.PlaceInfo = this.Gclass453_0.BossLogic.AreaId;
		if (this.CustomNavigationPoint_0 != null && (!this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id) || this.CustomNavigationPoint_0.IsSpotted))
		{
			this.CustomNavigationPoint_0 = null;
		}
		if (this.CustomNavigationPoint_0 != null)
		{
			return this.CustomNavigationPoint_0;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null)
		{
			Vector3 centerPos = (this.BotOwner_0.Position + goalEnemy.CurrPosition) * 0.5f;
			data.CenterPos = centerPos;
		}
		else
		{
			data.CenterPos = this.BotOwner_0.Position;
		}
		data.SearchType = CoverSearchType.distToToCenter;
		CustomNavigationPoint customNavigationPoint = base.FindPoint(data, p, checkCurrent);
		if (customNavigationPoint == null)
		{
			data.CheckShootHide = ECheckSHootHide.hide;
			data.ArrayType = PointsArrayType.covers;
			customNavigationPoint = base.FindPoint(data, p, checkCurrent);
		}
		return customNavigationPoint;
	}

	// Token: 0x06001912 RID: 6418 RVA: 0x00186B4E File Offset: 0x00184D4E
	public void UpdateLastFarShotTime()
	{
		this.Float_16 = Time.time;
		if (this.BotOwner_0.Brain.BaseBrain.CurLayerInfo == this)
		{
			this.BotOwner_0.Brain.BaseBrain.CalcActionNextFrame();
		}
	}

	// Token: 0x06001913 RID: 6419 RVA: 0x00186B88 File Offset: 0x00184D88
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x06001914 RID: 6420 RVA: 0x00186B9A File Offset: 0x00184D9A
	public override string Name()
	{
		return "KolontayFight";
	}

	// Token: 0x06001915 RID: 6421 RVA: 0x00186BA1 File Offset: 0x00184DA1
	public override AICoreActionEndStruct EndRunToCover()
	{
		AICoreActionEndStruct aicoreActionEndStruct = this.method_20();
		if (aicoreActionEndStruct.Value)
		{
			this.Gclass453_0.BossLogic.SecutiryMovingClose = false;
		}
		return aicoreActionEndStruct;
	}

	// Token: 0x06001916 RID: 6422 RVA: 0x002D1B78 File Offset: 0x002CFD78
	public AICoreActionEndStruct method_20()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (!this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionEndStruct("CanSprintPl", true);
		}
		if (base.method_14())
		{
			this.Float_4 = Time.time;
			return new AICoreActionEndStruct("CvrNtFnd", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001917 RID: 6423 RVA: 0x002D1BE4 File Offset: 0x002CFDE4
	public void method_21()
	{
		if (this.Float_13 > Time.time)
		{
			return;
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return;
		}
		if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime < 2f)
		{
			return;
		}
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		Vector3 pos = (shootPointClass != null) ? ((shootPointClass.Point + this.BotOwner_0.Position) * 0.5f) : this.BotOwner_0.Position;
		this.Float_13 = 3f + Time.time;
		this.CustomNavigationPoint_0 = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(this.method_26), false, 1000);
		if (this.CustomNavigationPoint_0 != null && (!this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id) || this.CustomNavigationPoint_0.IsSpotted))
		{
			this.CustomNavigationPoint_0 = null;
		}
	}

	// Token: 0x06001918 RID: 6424 RVA: 0x002D1CDC File Offset: 0x002CFEDC
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		this.BotOwner_0.BotLight.Stroboscope.EnableFor(1f);
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		string str;
		if (this.method_23(false, out str) && this.Float_8 < Time.time)
		{
			return new AICoreActionEndStruct(str + "2", true);
		}
		if (!goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!enemy.CanS", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001919 RID: 6425 RVA: 0x002D1D68 File Offset: 0x002CFF68
	public override AICoreActionEndStruct EndShootFromCover()
	{
		this.BotOwner_0.BotLight.Stroboscope.EnableFor(1f);
		string str;
		if (this.method_23(false, out str) && this.Float_8 < Time.time)
		{
			return new AICoreActionEndStruct(str + "1", true);
		}
		return base.EndShootFromCover();
	}

	// Token: 0x0600191A RID: 6426 RVA: 0x002D1DC0 File Offset: 0x002CFFC0
	public CoverSearchData method_22()
	{
		int num = 75;
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		Vector3 centerPos = (shootPointClass != null) ? ((shootPointClass.Point + this.BotOwner_0.Position) * 0.5f) : this.BotOwner_0.Position;
		int num2 = num * num;
		return new CoverSearchData(centerPos, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, (float)num2, 0f, CoverSearchType.distToToCenter, shootPointClass, null, null, ECheckSHootHide.hide, new CoverSearchDefenceDataClass(-1f), PointsArrayType.byShootType, true, null, null, "Default");
	}

	// Token: 0x0600191B RID: 6427 RVA: 0x002D1E64 File Offset: 0x002D0064
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.CanShoot && goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("sgt", true);
		}
		this.method_21();
		float num = 999f;
		if (this.BotOwner_0.Memory.IsInCover)
		{
			num = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
			if (!this.BotOwner_0.Memory.CurCustomCoverPoint.IsFreeById(this.BotOwner_0.Id))
			{
				return new AICoreActionEndStruct("notFree", true);
			}
		}
		if (!this.BotOwner_0.Memory.IsInCover && base.method_12(5f))
		{
			return new AICoreActionEndStruct("hitted", true);
		}
		if (num > 6f)
		{
			bool flag = Vector3.Dot(goalEnemy.Person.LookDirection, goalEnemy.Direction) > 0f;
			float num2 = Mathf.Abs(this.BotOwner_0.Position.y - goalEnemy.CurrPosition.y);
			string str;
			if (this.method_23(false, out str))
			{
				return new AICoreActionEndStruct(str + "3", true);
			}
			if (flag && num2 < 1f && this.CustomNavigationPoint_0 != this.BotOwner_0.Memory.CurCustomCoverPoint && Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal < 5f)
			{
				this.Gclass453_0.BossLogic.SecutiryMovingClose = true;
				this.BotOwner_0.Memory.Spotted(false, null, null);
				return new AICoreActionEndStruct("moveToNext", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600191C RID: 6428 RVA: 0x002D2018 File Offset: 0x002D0218
	public bool method_23(bool fromDesicion, out string info)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.Distance > 15f)
		{
			info = null;
			return false;
		}
		if (base.method_17())
		{
			info = null;
			return false;
		}
		if (goalEnemy.Distance > 5f && Time.time - this.BotOwner_0.Memory.LastTimeHit < 1f)
		{
			info = null;
			return false;
		}
		if (Mathf.Abs(this.BotOwner_0.Position.y - goalEnemy.CurrPosition.y) > 1f)
		{
			info = null;
			return false;
		}
		bool flag = Vector3.Dot(goalEnemy.Person.LookDirection, goalEnemy.Direction) > 0f && Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal < 5f;
		bool flag2 = false;
		string text = null;
		if (flag)
		{
			text = "Dot";
			flag2 = true;
		}
		if (!flag2 && this.WantMeleeAssault(out text))
		{
			flag2 = true;
		}
		if (flag2)
		{
			if (!fromDesicion)
			{
				this.method_24();
				this.method_25();
			}
			info = text;
			return true;
		}
		info = null;
		return false;
	}

	// Token: 0x0600191D RID: 6429 RVA: 0x00186BC2 File Offset: 0x00184DC2
	public override void ManualUpdate()
	{
		base.ManualUpdate();
	}

	// Token: 0x0600191E RID: 6430 RVA: 0x00186BCA File Offset: 0x00184DCA
	public void method_24()
	{
		this.Gclass453_0.BossLogic.AssaultCanKill = true;
	}

	// Token: 0x0600191F RID: 6431 RVA: 0x00186BDD File Offset: 0x00184DDD
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		return base.EndOneMeleeAttack();
	}

	// Token: 0x06001920 RID: 6432 RVA: 0x00186BE5 File Offset: 0x00184DE5
	public void method_25()
	{
		this.Gclass453_0.BossLogic.AssaultCanKill = true;
		this.Bool_4 = true;
		this.Float_11 = Time.time + 60f;
	}

	// Token: 0x06001921 RID: 6433 RVA: 0x002D2124 File Offset: 0x002D0324
	public bool WantMeleeAssault(out string info)
	{
		if (this.Float_12 > Time.time)
		{
			info = this.String_0;
			return this.Bool_5;
		}
		this.Float_12 = Time.time + 1f;
		string string_;
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			info = (string_ = "MeReload");
			this.String_0 = string_;
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || this.Gclass459_0.EnemySprintingNow())
		{
			info = (string_ = "sprint");
			this.String_0 = string_;
			return false;
		}
		if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 5f)
		{
			info = (string_ = "tooLate");
			this.String_0 = string_;
			return false;
		}
		Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(goalEnemy.Person.ProfileId);
		Player.FirearmController firearmController = alivePlayerByProfileID.HandsController as Player.FirearmController;
		if (firearmController != null && firearmController.IsInReloadOperation())
		{
			this.Bool_5 = true;
			info = (string_ = "ReloadOp");
			this.String_0 = string_;
			return this.Bool_5;
		}
		if (alivePlayerByProfileID.HandsController as Player.MedsController != null)
		{
			this.Bool_5 = true;
			info = (string_ = "Meds");
			this.String_0 = string_;
			return this.Bool_5;
		}
		if (alivePlayerByProfileID.HandsController.IsInInteraction())
		{
			this.Bool_5 = true;
			info = "Interact";
			return this.Bool_5;
		}
		if (firearmController != null && firearmController.IsInventoryOpen())
		{
			this.Bool_5 = true;
			info = (string_ = "Interact");
			this.String_0 = string_;
			return this.Bool_5;
		}
		info = (string_ = "noVal2");
		this.String_0 = string_;
		return false;
	}

	// Token: 0x06001922 RID: 6434 RVA: 0x002D22D0 File Offset: 0x002D04D0
	[CompilerGenerated]
	public bool method_26(GroupPoint point)
	{
		return !point.IsSpotted && point.IsFreeById(this.BotOwner_0.Id) && (this.Gclass453_0.BossLogic.AreaId == null || point.PlaceId == this.Gclass453_0.BossLogic.AreaId.Value);
	}

	// Token: 0x0400119E RID: 4510
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400119F RID: 4511
	[NonSerialized]
	public float Float_10;

	// Token: 0x040011A0 RID: 4512
	[NonSerialized]
	public float Float_11;

	// Token: 0x040011A1 RID: 4513
	[NonSerialized]
	public GClass453<GClass441> Gclass453_0;

	// Token: 0x040011A2 RID: 4514
	[NonSerialized]
	public float Float_12;

	// Token: 0x040011A3 RID: 4515
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040011A4 RID: 4516
	[NonSerialized]
	public float Float_13;

	// Token: 0x040011A5 RID: 4517
	[NonSerialized]
	public string String_0;

	// Token: 0x040011A6 RID: 4518
	[NonSerialized]
	public const float Float_14 = 5f;

	// Token: 0x040011A7 RID: 4519
	[NonSerialized]
	public const float Float_15 = 1f;

	// Token: 0x040011A8 RID: 4520
	[NonSerialized]
	public float Float_16;

	// Token: 0x040011A9 RID: 4521
	[NonSerialized]
	public const float Float_17 = 1f;
}
