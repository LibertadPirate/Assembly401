using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x0200033F RID: 831
public class GClass129 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060019FC RID: 6652 RVA: 0x0018797C File Offset: 0x00185B7C
	public GClass129(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.Memory.OnGoalEnemyChanged += this.method_13;
	}

	// Token: 0x060019FD RID: 6653 RVA: 0x001879A2 File Offset: 0x00185BA2
	public override void Dispose()
	{
		this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.method_13;
		this.method_17();
		base.Dispose();
	}

	// Token: 0x060019FE RID: 6654 RVA: 0x002D6250 File Offset: 0x002D4450
	public void method_13(BotOwner obj)
	{
		this.method_17();
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.BotOwner_0.Memory.GoalEnemy.Person.ProfileId);
			if (alivePlayerByProfileID != null)
			{
				this.Action_2 = alivePlayerByProfileID.OnExitTriggerVisited.Subscribe(new Action(this.method_14));
			}
		}
	}

	// Token: 0x060019FF RID: 6655 RVA: 0x002D62C0 File Offset: 0x002D44C0
	public override AICoreActionEndStruct EndRunToCoverZigZag()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.CanShoot && goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("sav4", true);
		}
		return base.EndRunToCoverZigZag();
	}

	// Token: 0x06001A00 RID: 6656 RVA: 0x002D6300 File Offset: 0x002D4500
	public override AICoreActionEndStruct EndRunToCover()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.CanShoot && goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("sav5", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001A01 RID: 6657 RVA: 0x001879CC File Offset: 0x00185BCC
	public void method_14()
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			this.Int_1 = this.BotOwner_0.Memory.GoalEnemy.Person.Id;
			this.Bool_4 = true;
		}
	}

	// Token: 0x06001A02 RID: 6658 RVA: 0x002D6340 File Offset: 0x002D4540
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "BotLogicDec", null);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.CanShoot && goalEnemy.IsVisible)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "t11c", null);
		}
		AICoreActionEndStruct aicoreActionEndStruct;
		this.method_16(out aicoreActionEndStruct);
		if (goalEnemy.Distance <= 35f)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "gh9v1", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(GClass856.IsTrue100(50f) ? BotLogicDecision.runToCover : BotLogicDecision.runToCoverZigZag, "rtc4", null);
	}

	// Token: 0x06001A03 RID: 6659 RVA: 0x00187A07 File Offset: 0x00185C07
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null && this.BotOwner_0.Memory.GoalEnemy.Distance > 30f)
		{
			return this.CustomNavigationPoint_0;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001A04 RID: 6660 RVA: 0x00187A3D File Offset: 0x00185C3D
	public override AICoreActionEndStruct EndGoToPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A05 RID: 6661 RVA: 0x002D63EC File Offset: 0x002D45EC
	public void method_15()
	{
		if (Time.time - this.Float_3 < 6f)
		{
			return;
		}
		Vector3 pos;
		if (this.BotOwner_0.Memory.HaveEnemy)
		{
			GClass855.NormalizeFastSelf(this.BotOwner_0.Memory.GoalEnemy.CurrPosition - this.BotOwner_0.Position);
			pos = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		}
		else
		{
			pos = this.BotOwner_0.Position;
		}
		CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(this.method_18), false, 1000);
		this.CustomNavigationPoint_0 = closestPoint;
		this.Float_3 = Time.time;
	}

	// Token: 0x06001A06 RID: 6662 RVA: 0x00187A45 File Offset: 0x00185C45
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.Bool_4 && this.Int_1 == this.BotOwner_0.Memory.GoalEnemy.Person.Id;
	}

	// Token: 0x06001A07 RID: 6663 RVA: 0x002D64A8 File Offset: 0x002D46A8
	public override AICoreActionEndStruct EndHoldPosition()
	{
		AICoreActionEndStruct result;
		if (this.method_16(out result))
		{
			return result;
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (goalEnemy != null)
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return new AICoreActionEndStruct("CanShoot", true);
			}
			if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
			{
				return new AICoreActionEndStruct("CLOSEANDVIS", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A08 RID: 6664 RVA: 0x002D6560 File Offset: 0x002D4760
	public bool method_16(out AICoreActionEndStruct aiCoreActionEnd)
	{
		this.method_15();
		if (this.BotOwner_0.Memory.CurCustomCoverPoint == null)
		{
			aiCoreActionEnd = new AICoreActionEndStruct("noCv4", true);
			return true;
		}
		if (this.CustomNavigationPoint_0 == null)
		{
			aiCoreActionEnd = this.AICoreActionEndStruct_1;
			return true;
		}
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			aiCoreActionEnd = default(AICoreActionEndStruct);
			return false;
		}
		Vector3 currPosition = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		float magnitude = (this.BotOwner_0.Memory.CurCustomCoverPoint.Position - currPosition).magnitude;
		float magnitude2 = (this.CustomNavigationPoint_0.Position - currPosition).magnitude;
		float num = Mathf.Abs(magnitude);
		float num2 = Mathf.Abs(magnitude2);
		if (num2 < num)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
			aiCoreActionEnd = new AICoreActionEndStruct(string.Format("PrNx:{0}<{1}", num2, num), true);
			return true;
		}
		aiCoreActionEnd = default(AICoreActionEndStruct);
		return false;
	}

	// Token: 0x06001A09 RID: 6665 RVA: 0x00187A85 File Offset: 0x00185C85
	public void method_17()
	{
		if (this.Action_2 != null)
		{
			this.Action_2();
		}
		this.Bool_4 = false;
	}

	// Token: 0x06001A0A RID: 6666 RVA: 0x00187AA1 File Offset: 0x00185CA1
	public override string Name()
	{
		return "PrtPst";
	}

	// Token: 0x06001A0B RID: 6667 RVA: 0x00187AA8 File Offset: 0x00185CA8
	[CompilerGenerated]
	public bool method_18(GroupPoint x)
	{
		return !x.IsSpotted && x.IsFreeById(this.BotOwner_0.Id);
	}

	// Token: 0x04001205 RID: 4613
	[NonSerialized]
	public Action Action_2;

	// Token: 0x04001206 RID: 4614
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001207 RID: 4615
	[NonSerialized]
	public int Int_1;

	// Token: 0x04001208 RID: 4616
	[NonSerialized]
	public float Float_3;

	// Token: 0x04001209 RID: 4617
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;
}
