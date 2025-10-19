using System;
using EFT;

// Token: 0x02000349 RID: 841
public class GClass139 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001A83 RID: 6787 RVA: 0x001880F6 File Offset: 0x001862F6
	public GClass139(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001A84 RID: 6788 RVA: 0x002D9294 File Offset: 0x002D7494
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		BotRequestType botRequestType = this.BotOwner_0.BotRequestController.CurRequest.BotRequestType;
		if (botRequestType != BotRequestType.followMe)
		{
			switch (botRequestType)
			{
			case BotRequestType.goToPoint:
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "goToPoint", null);
			case BotRequestType.doorOpen:
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.doorOpen, "doorOpen", null);
			case BotRequestType.getInCover:
				if (this.BotOwner_0.Memory.IsInCover)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "holdPositio", null);
				}
				if (!this.BotOwner_0.CanSprintPlayer)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "go", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run", null);
			case BotRequestType.wait:
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "holdPositio", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "Error", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.followMeRequest, "flwMRP", null);
	}

	// Token: 0x06001A85 RID: 6789 RVA: 0x002D9378 File Offset: 0x002D7578
	public override string Name()
	{
		if (this.BotOwner_0.BotRequestController.CurRequest != null)
		{
			return "PcReq:" + this.BotOwner_0.BotRequestController.CurRequest.BotRequestType.ToString();
		}
		return "PeacecReqNull";
	}

	// Token: 0x06001A86 RID: 6790 RVA: 0x00188100 File Offset: 0x00186300
	public override bool ShallUseNow()
	{
		return this.method_13();
	}

	// Token: 0x06001A87 RID: 6791 RVA: 0x00188108 File Offset: 0x00186308
	public override AICoreActionEndStruct EndSuppressFire()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.suppressionFire)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A88 RID: 6792 RVA: 0x00188138 File Offset: 0x00186338
	public override AICoreActionEndStruct EndSuppressGrenade()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.throwGrenade)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A89 RID: 6793 RVA: 0x00188168 File Offset: 0x00186368
	public override AICoreActionEndStruct EndRunAndThrowGrenadeFromPlace()
	{
		if (this.BotOwner_0.BotRequestController.HaveActivatedRequests() && this.BotOwner_0.BotRequestController.CurRequest is GClass599)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A8A RID: 6794 RVA: 0x002D93C8 File Offset: 0x002D75C8
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.BotRequestController.CurRequest == null)
		{
			return this.AICoreActionEndStruct;
		}
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest.BotRequestType != BotRequestType.hold)
		{
			if (curRequest.BotRequestType != BotRequestType.hide)
			{
				return this.BotOwner_0.BotRequestController.CurRequest.EndHoldPosition();
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A8B RID: 6795 RVA: 0x001881A0 File Offset: 0x001863A0
	public override AICoreActionEndStruct EndGoToPoint()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.goToPoint)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A8C RID: 6796 RVA: 0x001881D0 File Offset: 0x001863D0
	public override AICoreActionEndStruct EndRunToCover()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.followMe)
		{
			return new AICoreActionEndStruct("followMeR", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001A8D RID: 6797 RVA: 0x00188205 File Offset: 0x00186405
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.attackClose)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A8E RID: 6798 RVA: 0x00188235 File Offset: 0x00186435
	public override AICoreActionEndStruct EndDoorOpenRequest()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.doorOpen)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A8F RID: 6799 RVA: 0x00188265 File Offset: 0x00186465
	public override AICoreActionEndStruct EndWarnPlayer()
	{
		if (this.BotOwner_0.WarnData.WarnPlayerRequest != null)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A90 RID: 6800 RVA: 0x00188286 File Offset: 0x00186486
	public override AICoreActionEndStruct EndFollowMeRequest()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.followMe)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A91 RID: 6801 RVA: 0x002D9430 File Offset: 0x002D7630
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		BotRequest curRequest2 = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest2 != null && curRequest2.BotRequestType == BotRequestType.followMe)
		{
			return new AICoreActionEndStruct("followMe1", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001A92 RID: 6802 RVA: 0x001882B6 File Offset: 0x001864B6
	public override AICoreActionEndStruct EndRunToStationary()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		return base.EndRunToStationary();
	}

	// Token: 0x06001A93 RID: 6803 RVA: 0x001882EC File Offset: 0x001864EC
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x06001A94 RID: 6804 RVA: 0x00188322 File Offset: 0x00186522
	public override AICoreActionEndStruct EndSimplePatrol()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		return base.EndSimplePatrol();
	}

	// Token: 0x06001A95 RID: 6805 RVA: 0x00188358 File Offset: 0x00186558
	public override AICoreActionEndStruct EndAlternativePatrol()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		return base.EndAlternativePatrol();
	}

	// Token: 0x06001A96 RID: 6806 RVA: 0x0018838E File Offset: 0x0018658E
	public override AICoreActionEndStruct EndAttackMoving()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		return base.EndAttackMoving();
	}

	// Token: 0x06001A97 RID: 6807 RVA: 0x001883C4 File Offset: 0x001865C4
	public override AICoreActionEndStruct EndLayNode()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A98 RID: 6808 RVA: 0x002D94A0 File Offset: 0x002D76A0
	public bool method_13()
	{
		if (this.BotOwner_0.BotRequestController.CurRequest == null)
		{
			return false;
		}
		if (this.BotOwner_0.BotRequestController.CurRequest.CanProceed())
		{
			return true;
		}
		if (this.BotOwner_0.BotRequestController.CurRequest.EndIfCantExecute)
		{
			this.BotOwner_0.BotRequestController.CurRequest.Dispose();
		}
		return false;
	}
}
