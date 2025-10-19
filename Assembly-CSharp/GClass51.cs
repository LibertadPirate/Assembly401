using System;
using EFT;
using UnityEngine;

// Token: 0x020002E6 RID: 742
public abstract class GClass51 : GClass50
{
	// Token: 0x06001636 RID: 5686 RVA: 0x002C2558 File Offset: 0x002C0758
	public GClass51(BotOwner bot, int priority, bool canUseStationary) : base(bot, priority)
	{
		this.method_15(this.Float_6, this.Float_7);
		this.Bool_5 = canUseStationary;
	}

	// Token: 0x06001637 RID: 5687 RVA: 0x002C25D0 File Offset: 0x002C07D0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "first aid", null);
			}
			if (base.method_12(20f))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goforheal", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal now", null);
		}
		else if (this.Bool_5 && !this.BotOwner_0.Boss.IamBoss && this.Bool_6 && this.Float_9 < Time.time && this.StationaryWeaponLink_0 != null && this.BotOwner_0.WeaponManager.Stationary.CurLink != null && this.method_16(this.StationaryWeaponLink_0))
		{
			if (!this.BotOwner_0.WeaponManager.Stationary.IsClose())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToStationary, "runToSt", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromStationary, "atStationary", null);
		}
		else
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "holdOrCover", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "toC", null);
		}
	}

	// Token: 0x06001638 RID: 5688 RVA: 0x00184AB5 File Offset: 0x00182CB5
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x06001639 RID: 5689 RVA: 0x002C2708 File Offset: 0x002C0908
	public void method_15(float minDistToBoss, float maxDistToBoss)
	{
		if (this.Bool_7)
		{
			return;
		}
		if (this.BotOwner_0.Boss.IamBoss && minDistToBoss > 0f && maxDistToBoss > 0f)
		{
			float x = GClass856.Random(minDistToBoss, maxDistToBoss) * (float)GClass856.RandomSing();
			float z = GClass856.Random(minDistToBoss, maxDistToBoss) * (float)GClass856.RandomSing();
			this.Vector3_1 = new Vector3(x, 0f, z);
			this.Bool_7 = true;
			return;
		}
		if (this.BotOwner_0.BotFollower.HaveBoss)
		{
			float index = (float)this.BotOwner_0.BotFollower.Index;
			int followersTargetCount = this.BotOwner_0.BotFollower.FollowersTargetCount;
			float angDegree = index / (float)followersTargetCount * 360f;
			Vector3 b = new Vector3(1f, 0f, 0f);
			this.Vector3_1 = GClass855.RotateOnAngUp(b, angDegree) * GClass856.GreateRandom(this.Float_5);
			this.Bool_7 = true;
		}
	}

	// Token: 0x0600163A RID: 5690 RVA: 0x00184AB8 File Offset: 0x00182CB8
	public override void OnActivate()
	{
		this.method_17();
		base.OnActivate();
	}

	// Token: 0x0600163B RID: 5691 RVA: 0x002C27F4 File Offset: 0x002C09F4
	public override AICoreActionEndStruct EndShootFromStationary()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionEndStruct("needHeal", true);
		}
		StationaryWeaponLink curLink = this.BotOwner_0.WeaponManager.Stationary.CurLink;
		if (curLink == null)
		{
			return new AICoreActionEndStruct("linkNull", true);
		}
		if (!curLink.HaveAmmo())
		{
			return new AICoreActionEndStruct("no ammo", true);
		}
		if (base.method_12(4f))
		{
			this.Float_9 = Time.time + 360f;
			return new AICoreActionEndStruct("get hit", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600163C RID: 5692 RVA: 0x002C2894 File Offset: 0x002C0A94
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Boss.IamBoss && base.method_12(4f))
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			return new AICoreActionEndStruct("get hit", true);
		}
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionEndStruct("needHeal", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (this.BotOwner_0.WeaponManager.Stationary.HaveLink && this.method_16(this.StationaryWeaponLink_0))
		{
			return new AICoreActionEndStruct("stationary", true);
		}
		this.method_17();
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600163D RID: 5693 RVA: 0x002C2984 File Offset: 0x002C0B84
	public bool method_16(StationaryWeaponLink link)
	{
		if (!this.Bool_5)
		{
			return false;
		}
		bool result = true;
		if (link != null && !link.CanTakeByPrevDeath(9999f))
		{
			result = false;
			if ((this.BotOwner_0.Memory.GoalEnemy != null && Time.time - this.BotOwner_0.Memory.GoalEnemy.GroupInfo.LastShootTime < 3f) || (this.BotOwner_0.Memory.LastEnemy != null && Time.time - this.BotOwner_0.Memory.LastEnemy.GroupInfo.LastShootTime < 3f))
			{
				result = true;
			}
		}
		return result;
	}

	// Token: 0x0600163E RID: 5694 RVA: 0x002C2A30 File Offset: 0x002C0C30
	public void method_17()
	{
		if (this.BotOwner_0.Boss.IamBoss)
		{
			return;
		}
		if (!this.Bool_5)
		{
			return;
		}
		if (this.Float_8 > Time.time)
		{
			return;
		}
		this.Float_8 = Time.time + 14f;
		if (this.BotOwner_0.WeaponManager.Stationary.HaveLink)
		{
			return;
		}
		if (!this.BotOwner_0.WeaponManager.Stationary.TryFindClosests(this.Vector3_0, false, out this.StationaryWeaponLink_0))
		{
			return;
		}
		if ((this.Vector3_0 - this.StationaryWeaponLink_0.Position).sqrMagnitude > this.Float_3)
		{
			return;
		}
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink == null)
		{
			if (!this.StationaryWeaponLink_0.IsFree(this.BotOwner_0.Id))
			{
				this.StationaryWeaponLink_0 = null;
				return;
			}
			this.BotOwner_0.WeaponManager.Stationary.SetTargetStationary(this.StationaryWeaponLink_0);
		}
		this.Bool_6 = true;
	}

	// Token: 0x0600163F RID: 5695 RVA: 0x00184AC6 File Offset: 0x00182CC6
	public override void ManualUpdate()
	{
		this.BotOwner_0.PatrollingData.TryToTalk(true);
		base.ManualUpdate();
	}

	// Token: 0x04001048 RID: 4168
	[NonSerialized]
	public bool Bool_5 = true;

	// Token: 0x04001049 RID: 4169
	[NonSerialized]
	public float Float_3 = 3600f;

	// Token: 0x0400104A RID: 4170
	[NonSerialized]
	public float Float_4 = 14f;

	// Token: 0x0400104B RID: 4171
	[NonSerialized]
	public float Float_5 = 15f;

	// Token: 0x0400104C RID: 4172
	[NonSerialized]
	public float Float_6 = 4f;

	// Token: 0x0400104D RID: 4173
	[NonSerialized]
	public float Float_7 = 9f;

	// Token: 0x0400104E RID: 4174
	[NonSerialized]
	public Vector3 Vector3_1 = Vector3.zero;

	// Token: 0x0400104F RID: 4175
	[NonSerialized]
	public StationaryWeaponLink StationaryWeaponLink_0;

	// Token: 0x04001050 RID: 4176
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x04001051 RID: 4177
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x04001052 RID: 4178
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001053 RID: 4179
	[NonSerialized]
	public float Float_9;
}
