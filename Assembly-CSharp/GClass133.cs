using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000346 RID: 838
public class GClass133 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001A55 RID: 6741 RVA: 0x00187F36 File Offset: 0x00186136
	public GClass133(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Float_3 = Time.time + 5f;
	}

	// Token: 0x06001A56 RID: 6742 RVA: 0x002D8094 File Offset: 0x002D6294
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26> result;
		if (this.method_13(out result))
		{
			return result;
		}
		this.BotOwner_0.PatrollingData.SetTargetMoveSpeed();
		this.BotOwner_0.PatrollingData.PointChooser.ShallChangeWay(false);
		PatrolWay way;
		if (this.BotOwner_0.BotFollower.HaveBoss)
		{
			way = this.BotOwner_0.BotFollower.BossToFollow.PatrollingData.Way;
		}
		else
		{
			if (this.BotOwner_0.PatrollingData.Way == null)
			{
				this.BotOwner_0.PatrollingData.PointChooser.ChooseStartWay();
			}
			way = this.BotOwner_0.PatrollingData.Way;
		}
		if (!this.BotOwner_0.Boss.IamBoss && this.BotOwner_0.BotFollower.HaveBoss)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.followerPatrol, "BossFollow", null);
		}
		if (way != null && way.PatrolType == PatrolType.reserved && this.BotOwner_0.Settings.FileSettings.Patrol.CAN_CHOOSE_RESERV)
		{
			this.BotOwner_0.PatrollingData.ComeToPoint();
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.alternativePatrol, "RESER", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.simplePatrol, "Basic", null);
	}

	// Token: 0x06001A57 RID: 6743 RVA: 0x002D81CC File Offset: 0x002D63CC
	public bool method_13(out AICoreActionResultStruct<BotLogicDecision, GClass26> aiCoreActionResult)
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do && !this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			if (this.BotOwner_0.SmokeGrenade.IsInSmoke)
			{
				aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "PeaceSmoke", null);
				return true;
			}
			if (this.BotOwner_0.PeaceHardAim.HaveActions())
			{
				aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.peaceHardAim, "PeaceHardAi", null);
				return true;
			}
			if (this.BotOwner_0.PeaceLook.HaveActions())
			{
				aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.peaceLook, "PeaceLook", null);
				return true;
			}
			if (this.BotOwner_0.SecondWeaponData.HaveActions())
			{
				aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.watchSecondWeapon, "Look2ndWeap", null);
				return true;
			}
			if (!this.method_15())
			{
				if (this.BotOwner_0.FriendlyTilt.HaveActions())
				{
					aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.friendlyTilt, "FriendlyTil", null);
					return true;
				}
				if (this.BotOwner_0.EatDrinkData.HaveActions())
				{
					aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.eatDrink, "EatDrinkDat", null);
					return true;
				}
				if (this.BotOwner_0.PatrollingData.LootData.HaveActions(400f, 1) && this.BotOwner_0.Mover.HasPathAndNoComplete)
				{
					aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToLootPointNode, "LootTime", null);
					return true;
				}
				if (this.BotOwner_0.SecondWeaponData.HaveActions())
				{
					aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.watchSecondWeapon, "Look2ndWeap", null);
					return true;
				}
				if (this.BotOwner_0.Gesture.HaveRequest())
				{
					aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.gesture, "Gesture", null);
					return true;
				}
				if (this.BotOwner_0.PeacefulActions.HaveActions())
				{
					aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.peaceful, "Peaceful", null);
					return true;
				}
			}
			aiCoreActionResult = this.Gstruct8_0;
			return false;
		}
		else
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "first aid", null);
				return true;
			}
			if (base.method_12(20f))
			{
				aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goforheal", null);
				return true;
			}
			aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal now", null);
			return true;
		}
	}

	// Token: 0x06001A58 RID: 6744 RVA: 0x002D8428 File Offset: 0x002D6628
	public override void ManualUpdate()
	{
		if (this.Float_3 >= Time.time)
		{
			return;
		}
		BotUnderbarrelLauncherController underbarrelLauncherController = this.BotOwner_0.WeaponManager.UnderbarrelLauncherController;
		if (!underbarrelLauncherController.NeedToReload())
		{
			this.method_14();
			return;
		}
		this.Float_3 = Time.time + GClass856.Random(4f, 6f);
		if (underbarrelLauncherController.IsActive)
		{
			underbarrelLauncherController.TryReload(new Callback(this.method_17));
			return;
		}
		underbarrelLauncherController.TryEnableReloadDisable(new Action(this.method_14));
	}

	// Token: 0x06001A59 RID: 6745 RVA: 0x002D84AC File Offset: 0x002D66AC
	public void method_14()
	{
		if ((float)this.BotOwner_0.WeaponManager.Reload.BulletCount / (float)this.BotOwner_0.WeaponManager.Reload.MaxBulletCount < 0.6f)
		{
			this.Float_3 = Time.time + GClass856.Random(4f, 6f);
			this.BotOwner_0.WeaponManager.Reload.TryReload();
		}
	}

	// Token: 0x06001A5A RID: 6746 RVA: 0x00187F51 File Offset: 0x00186151
	public bool method_15()
	{
		return this.BotOwner_0.Boss.IamBoss || this.BotOwner_0.BotFollower.HaveBoss;
	}

	// Token: 0x06001A5B RID: 6747 RVA: 0x00187F77 File Offset: 0x00186177
	public override AICoreActionEndStruct EndLayNode()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A5C RID: 6748 RVA: 0x00187F7F File Offset: 0x0018617F
	public override string Name()
	{
		return "PatrolAssault";
	}

	// Token: 0x06001A5D RID: 6749 RVA: 0x00187F86 File Offset: 0x00186186
	public override AICoreActionEndStruct EndWatchSecondWeapon()
	{
		if (this.BotOwner_0.SecondWeaponData.HaveActions())
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A5E RID: 6750 RVA: 0x00187FA7 File Offset: 0x001861A7
	public override bool ShallUseNow()
	{
		this.BotOwner_0.PriorityAxeTarget.FindTarget();
		return true;
	}

	// Token: 0x06001A5F RID: 6751 RVA: 0x00187FBA File Offset: 0x001861BA
	public override AICoreActionEndStruct EndHeal()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionEndStruct("EndHeal", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A60 RID: 6752 RVA: 0x002D8520 File Offset: 0x002D6720
	public override AICoreActionEndStruct EndSimplePatrol()
	{
		string reason;
		if (this.method_16(out reason))
		{
			return new AICoreActionEndStruct(reason, true);
		}
		if (this.BotOwner_0.PatrollingData.Way.PatrolType == PatrolType.reserved)
		{
			if (!this.BotOwner_0.Settings.FileSettings.Patrol.CAN_CHOOSE_RESERV)
			{
				this.BotOwner_0.Settings.FileSettings.Patrol.CAN_CHOOSE_RESERV = true;
			}
			return new AICoreActionEndStruct("way is alt", true);
		}
		if (this.BotOwner_0.BotFollower.HaveBoss && !this.BotOwner_0.Boss.IamBoss)
		{
			return new AICoreActionEndStruct("new boss", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A61 RID: 6753 RVA: 0x00187FE5 File Offset: 0x001861E5
	public override AICoreActionEndStruct EndPeaceful()
	{
		if (this.BotOwner_0.PeacefulActions.HaveActions())
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A62 RID: 6754 RVA: 0x002D85D0 File Offset: 0x002D67D0
	public override AICoreActionEndStruct EndAlternativePatrol()
	{
		string reason;
		if (this.method_16(out reason))
		{
			return new AICoreActionEndStruct(reason, true);
		}
		if (this.BotOwner_0.PatrollingData.Way.PatrolType == PatrolType.reserved)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("no alt way", true);
	}

	// Token: 0x06001A63 RID: 6755 RVA: 0x002D861C File Offset: 0x002D681C
	public override AICoreActionEndStruct EndFollowerPatrolItem()
	{
		if (this.BotOwner_0.Boss.IamBoss)
		{
			return new AICoreActionEndStruct("IamBoss", true);
		}
		if (!this.BotOwner_0.BotFollower.HaveBoss)
		{
			return new AICoreActionEndStruct("no boss", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A64 RID: 6756 RVA: 0x00188006 File Offset: 0x00186206
	public override AICoreActionEndStruct EndSearch()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A65 RID: 6757 RVA: 0x002D866C File Offset: 0x002D686C
	public bool method_16(out string reason)
	{
		if (!this.method_15())
		{
			if (this.BotOwner_0.EatDrinkData.HaveActions())
			{
				reason = "eatDrink";
				return true;
			}
			if (this.BotOwner_0.FriendlyTilt.HaveActions())
			{
				reason = "FriendlyTil";
				return true;
			}
			if (this.BotOwner_0.Gesture.HaveRequest())
			{
				reason = "Gesture";
				return true;
			}
			if (this.BotOwner_0.SecondWeaponData.HaveActions())
			{
				reason = "Watch2ndWeap";
				return true;
			}
			if (this.BotOwner_0.PeacefulActions.HaveActions())
			{
				reason = "PeacefulAction";
				return true;
			}
			if (this.BotOwner_0.PatrollingData.LootData.HaveActions(400f, 1) && this.BotOwner_0.Mover.HasPathAndNoComplete)
			{
				reason = "LootData";
				return true;
			}
		}
		if (this.BotOwner_0.PeaceLook.HaveActions())
		{
			reason = "peaceLook";
			return true;
		}
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do && !this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			reason = null;
			return false;
		}
		reason = "mustHeal";
		return true;
	}

	// Token: 0x06001A66 RID: 6758 RVA: 0x0018800E File Offset: 0x0018620E
	public override AICoreActionEndStruct EndGoToLootPointNode()
	{
		if (!this.BotOwner_0.PatrollingData.LootData.HaveActions(400f, 1))
		{
			return new AICoreActionEndStruct("noLootD", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A67 RID: 6759 RVA: 0x0018803F File Offset: 0x0018623F
	[CompilerGenerated]
	public void method_17(IResult _)
	{
		this.method_14();
	}

	// Token: 0x04001239 RID: 4665
	[NonSerialized]
	public float Float_3;
}
