using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020002FF RID: 767
public class GClass63 : GClass62
{
	// Token: 0x06001713 RID: 5907 RVA: 0x001855D0 File Offset: 0x001837D0
	public GClass63([NotNull] BotOwner owner, int priority) : base(owner, priority)
	{
		this.Gclass466_0 = (this.BotOwner_0.WeaponManager.Selector as GClass466);
	}

	// Token: 0x06001714 RID: 5908 RVA: 0x002C6AEC File Offset: 0x002C4CEC
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.List_1.Count > 0)
		{
			this.BotOwner_0.SuppressShoot.InitToPoints(this.List_1.ToList<Vector3>(), null);
			float delay = (float)this.List_1.Count * 2f;
			foreach (Vector3 position in this.List_1)
			{
				Singleton<BotEventHandler>.Instance.ArtilleryStart(position, 20f, delay);
			}
			this.Float_11 = Time.time + 60f;
			this.List_1.Clear();
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "grSuppress", null);
		}
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (this.Nullable_0 != null)
		{
			BotLogicDecision value = this.Nullable_0.Value;
			this.Nullable_0 = null;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(value, "Next logic", null);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && !goalEnemy.IsVisible)
		{
			if (this.BotOwner_0.SmokeGrenade.ShallShoot())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootToSmoke, "StM", null);
			}
			if (this.BotOwner_0.SmokeGrenade.IsInSmoke)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "IsInSmoke", null);
			}
		}
		return this.method_33();
	}

	// Token: 0x06001715 RID: 5909 RVA: 0x0018560B File Offset: 0x0018380B
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null)
		{
			return this.CustomNavigationPoint_0;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001716 RID: 5910 RVA: 0x002C6C60 File Offset: 0x002C4E60
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && (!goalEnemy.IsVisible || !goalEnemy.CanShoot))
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("enemy.CanSh", true);
	}

	// Token: 0x06001717 RID: 5911 RVA: 0x002C6CA4 File Offset: 0x002C4EA4
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (base.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (!goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!enemy.CanS", true);
		}
		if (!goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("!vision", true);
		}
		ShootPointClass posibleTarget = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		base.method_22(base.method_20(), posibleTarget);
		if (this.BotOwner_0.WeaponManager.Reload.Reloading && this.CustomNavigationPoint_0 != null)
		{
			return new AICoreActionEndStruct("!reloading", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001718 RID: 5912 RVA: 0x00185625 File Offset: 0x00183825
	public override AICoreActionEndStruct EndSuppressFire()
	{
		if (this.BotOwner_0.SuppressShoot.Complete)
		{
			return new AICoreActionEndStruct("SComplete", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001719 RID: 5913 RVA: 0x002C6D58 File Offset: 0x002C4F58
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.method_36())
		{
			return new AICoreActionEndStruct("massSpr", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal < 2f)
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("smb seen", true);
		}
		return base.EndHoldPosition();
	}

	// Token: 0x0600171A RID: 5914 RVA: 0x0018564B File Offset: 0x0018384B
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (this.method_36())
		{
			return new AICoreActionEndStruct("massSpr", true);
		}
		return base.EndShootFromCover();
	}

	// Token: 0x0600171B RID: 5915 RVA: 0x002C6DBC File Offset: 0x002C4FBC
	public BotLogicDecision method_32()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		this.NavMeshPath_0 = new NavMeshPath();
		if (NavMesh.CalculatePath(this.BotOwner_0.Position, goalEnemy.CurrPosition, -1, this.NavMeshPath_0))
		{
			float num = this.NavMeshPath_0.CalculatePathLength();
			if (goalEnemy.Distance * 2.5f <= num)
			{
				return BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemyZigZag);
			}
		}
		float sqrMagnitude = (this.Vector3_1 - goalEnemy.CurrPosition).sqrMagnitude;
		if (Time.time - this.Float_13 >= 20f && sqrMagnitude >= 4f)
		{
			return this.method_35(goalEnemy);
		}
		return BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemyZigZag);
	}

	// Token: 0x0600171C RID: 5916 RVA: 0x002C6E7C File Offset: 0x002C507C
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_33()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		ShootPointClass posibleTarget = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		float num = Time.time - goalEnemy.TimeLastSeenReal;
		if (!goalEnemy.IsVisible && num > this.BotOwner_0.Settings.FileSettings.Boss.KILLA_START_SEARCH_SEC)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.search, "KILLASTARTS", null);
		}
		base.method_22(base.method_20(), posibleTarget);
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "StartD", null);
		}
		return this.method_34();
	}

	// Token: 0x0600171D RID: 5917 RVA: 0x002C6F10 File Offset: 0x002C5110
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_34()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "Wannashoot5", null);
		}
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "ShootFromPl8", null);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			float num = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
			float num2 = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_HOLD_DELAY - num;
			if (num2 > 0f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(num2), "bossKillaHo", null);
			}
		}
		if (this.Bool_2)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "MidDistendH", null);
		}
		if (!goalEnemy.IsVisible && Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 30f)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSEATTACK_DELAY), "KILLA_CLOSEATTACK_TIMES", null);
		}
		if (!goalEnemy.CanShoot || !goalEnemy.IsVisible)
		{
			if (base.method_9())
			{
				if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.CanIShootToEnemy)
				{
					this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "toSFC", null);
				}
			}
			else if (this.BotOwner_0.WeaponManager.Reload.TryReload() && this.BotOwner_0.Memory.IsInCover)
			{
				this.HoldFor(2f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "waitReload", null);
			}
		}
		if (!this.BotOwner_0.Memory.GoalEnemy.IsSuppressed() && goalEnemy.ShallISuppress())
		{
			return base.method_30(false, this.method_32());
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_32(), "EnemiesSupp", null);
	}

	// Token: 0x0600171E RID: 5918 RVA: 0x00185667 File Offset: 0x00183867
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return new AICoreActionEndStruct("inFight", true);
	}

	// Token: 0x0600171F RID: 5919 RVA: 0x00185674 File Offset: 0x00183874
	public BotLogicDecision method_35(EnemyInfo enemy)
	{
		this.Float_13 = Time.time;
		this.BotOwner_0.SuppressShoot.Init(enemy, null);
		this.Vector3_1 = enemy.CurrPosition;
		return BotLogicDecision.suppressFire;
	}

	// Token: 0x06001720 RID: 5920 RVA: 0x002C7114 File Offset: 0x002C5314
	public bool method_36()
	{
		if (this.Float_11 > Time.time)
		{
			return false;
		}
		this.Float_11 = Time.time + 10f;
		if (this.Gclass466_0.EquipmentSlot != EquipmentSlot.SecondPrimaryWeapon)
		{
			return false;
		}
		int num = 0;
		this.List_1.Clear();
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
		{
			if (keyValuePair.Value.IsVisible)
			{
				num++;
				this.List_1.Add(keyValuePair.Value.CurrPosition);
			}
		}
		if (num > this.BotOwner_0.Settings.FileSettings.Boss.BIG_PIPE_ARTILLERY_COUNT)
		{
			return true;
		}
		this.List_1.Clear();
		return false;
	}

	// Token: 0x040010AA RID: 4266
	[NonSerialized]
	public const float Float_7 = 4f;

	// Token: 0x040010AB RID: 4267
	[NonSerialized]
	public const float Float_8 = 60f;

	// Token: 0x040010AC RID: 4268
	[NonSerialized]
	public const float Float_9 = 10f;

	// Token: 0x040010AD RID: 4269
	[NonSerialized]
	public const float Float_10 = 10f;

	// Token: 0x040010AE RID: 4270
	[NonSerialized]
	public GClass466 Gclass466_0;

	// Token: 0x040010AF RID: 4271
	[NonSerialized]
	public List<Vector3> List_1 = new List<Vector3>();

	// Token: 0x040010B0 RID: 4272
	[NonSerialized]
	public NavMeshPath NavMeshPath_0;

	// Token: 0x040010B1 RID: 4273
	[NonSerialized]
	public float Float_11;

	// Token: 0x040010B2 RID: 4274
	[NonSerialized]
	public float Float_12 = -10f;

	// Token: 0x040010B3 RID: 4275
	[NonSerialized]
	public float Float_13;

	// Token: 0x040010B4 RID: 4276
	[NonSerialized]
	public Vector3 Vector3_1;
}
