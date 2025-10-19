using System;
using EFT;
using UnityEngine;

// Token: 0x02000300 RID: 768
public abstract class GClass76 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001721 RID: 5921 RVA: 0x001856A2 File Offset: 0x001838A2
	public GClass76(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001722 RID: 5922 RVA: 0x002C71FC File Offset: 0x002C53FC
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_13(bool replaceShoot, GClass483 findPlaceToShoot, ShootPointClass shootToPoint)
	{
		if (this.CustomNavigationPoint_0 == null || !this.CustomNavigationPoint_0.CanIShootToEnemy)
		{
			this.method_15(this.GetShootPoint());
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			if (findPlaceToShoot.LastGoodPoint != null)
			{
				float sqrMagnitude = (findPlaceToShoot.LastGoodPoint.Value - this.BotOwner_0.Position).sqrMagnitude;
				Vector3 firePos = findPlaceToShoot.LastGoodPoint.Value + this.BotOwner_0.ShootData.WeaponRootOffset;
				if (GClass369.CanShootToTarget(shootToPoint, firePos, this.BotOwner_0.LookSensor.Mask, false))
				{
					if (sqrMagnitude < 2f)
					{
						if (replaceShoot)
						{
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "2some", null);
						}
						return this.method_14("2some");
					}
				}
				else
				{
					findPlaceToShoot.Drop();
				}
			}
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "noInCover", null);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint == this.CustomNavigationPoint_0 && this.BotOwner_0.Memory.CurCustomCoverPoint.CanIShootToEnemy)
		{
			if ((this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude > 2f)
			{
				this.BotOwner_0.Memory.CheckIsInCover2();
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "еtoCov", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "waitFroEnemy", null);
		}
		else
		{
			if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.CanIShootToEnemy)
			{
				float sqrMagnitude2 = (this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude;
				this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
				if (sqrMagnitude2 > 2f)
				{
					this.BotOwner_0.Memory.CheckIsInCover2();
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run2Hold", null);
				}
			}
			if (findPlaceToShoot.LastGoodPoint == null)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "attck1", null);
			}
			Vector3 firePos2 = findPlaceToShoot.LastGoodPoint.Value + this.BotOwner_0.ShootData.WeaponRootOffset;
			if (!GClass369.CanShootToTarget(shootToPoint, firePos2, this.BotOwner_0.LookSensor.Mask, false))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "wait4point", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "2some", new GClass30(findPlaceToShoot.LastGoodPoint.Value));
		}
	}

	// Token: 0x06001723 RID: 5923 RVA: 0x001856BC File Offset: 0x001838BC
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_14(string cause)
	{
		this.Float_6 = Time.time + 5f;
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, cause, null);
	}

	// Token: 0x06001724 RID: 5924 RVA: 0x002C74A0 File Offset: 0x002C56A0
	public void method_15(ShootPointClass curShootPoint)
	{
		if (this.CustomNavigationPoint_0 != null && this.ShootPointClass != null && (this.ShootPointClass.Point - curShootPoint.Point).sqrMagnitude > 1f)
		{
			this.ShootPointClass = null;
			this.CustomNavigationPoint_0 = null;
		}
		if (this.Float_4 > Time.time)
		{
			return;
		}
		this.Float_4 = Time.time + 3f;
		this.method_16(curShootPoint);
	}

	// Token: 0x06001725 RID: 5925
	public abstract ShootPointClass GetShootPoint();

	// Token: 0x06001726 RID: 5926 RVA: 0x002C7518 File Offset: 0x002C5718
	public void method_16(ShootPointClass posibleTarget)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		Vector3 vector = goalEnemy.CurrPosition - (float)this.Int_2 * GClass855.NormalizeFast(goalEnemy.Direction);
		bool isInCover = this.BotOwner_0.Memory.IsInCover;
		CoverSearchData coverSearchData = new CoverSearchData(vector, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, 2500f, 0f, CoverSearchType.distToBot, posibleTarget, null, null, ECheckSHootHide.shoot, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, null, "Default");
		coverSearchData.ArrayType = PointsArrayType.allWithBush;
		coverSearchData.MinSDistToCarePos = 1600f;
		this.CustomNavigationPoint_0 = null;
		CustomNavigationPoint customNavigationPoint = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, false);
		if (customNavigationPoint != null)
		{
			bool flag = (goalEnemy.CurrPosition - customNavigationPoint.Position).sqrMagnitude < (float)(this.Int_1 * this.Int_1);
			Debug.DrawRay(customNavigationPoint.Position, Vector3.up * 10f, Color.green, 2f);
			if (flag)
			{
				customNavigationPoint = this.BotOwner_0.Covers.GetFreeClosePoint(vector, (float)this.Int_1, false);
				Debug.DrawRay(customNavigationPoint.Position, Vector3.up * 10f, Color.yellow, 2f);
			}
			else
			{
				Debug.DrawRay(customNavigationPoint.Position, Vector3.up * 20f, Color.green, 2f);
			}
			this.CustomNavigationPoint_0 = customNavigationPoint;
			if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.CanIShootToEnemy)
			{
				this.ShootPointClass = posibleTarget;
			}
		}
	}

	// Token: 0x06001727 RID: 5927 RVA: 0x002C76D8 File Offset: 0x002C58D8
	public override AICoreActionEndStruct EndLayNode()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (base.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (!this.BotOwner_0.BotLay.IsLay)
		{
			return new AICoreActionEndStruct("!Lay", true);
		}
		if (goalEnemy != null && !goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!CanShoot", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001728 RID: 5928 RVA: 0x001856D7 File Offset: 0x001838D7
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null)
		{
			return this.CustomNavigationPoint_0;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x040010B5 RID: 4277
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040010B6 RID: 4278
	[NonSerialized]
	public const float Float_3 = 30f;

	// Token: 0x040010B7 RID: 4279
	[NonSerialized]
	public int Int_1 = 40;

	// Token: 0x040010B8 RID: 4280
	[NonSerialized]
	public int Int_2 = 60;

	// Token: 0x040010B9 RID: 4281
	[NonSerialized]
	public float Float_4;

	// Token: 0x040010BA RID: 4282
	[NonSerialized]
	public float Float_5;

	// Token: 0x040010BB RID: 4283
	[NonSerialized]
	public float Float_6;

	// Token: 0x040010BC RID: 4284
	[NonSerialized]
	public ShootPointClass ShootPointClass;
}
