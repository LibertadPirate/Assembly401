using System;
using EFT;
using UnityEngine;

// Token: 0x020002FE RID: 766
public class GClass75 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x0600170B RID: 5899 RVA: 0x0018555F File Offset: 0x0018375F
	public GClass75(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600170C RID: 5900 RVA: 0x00185574 File Offset: 0x00183774
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.PatrollingData.ExfiltrationData.HaveActions())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToExfiltrationPointNode, "gotoExit", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "holdExf", null);
	}

	// Token: 0x0600170D RID: 5901 RVA: 0x001855A7 File Offset: 0x001837A7
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600170E RID: 5902 RVA: 0x002C6968 File Offset: 0x002C4B68
	public bool method_13()
	{
		if (this.BotOwner_0.Boss.IamBoss || this.BotOwner_0.BotFollower == null || this.BotOwner_0.BotFollower.BossToFollow == null)
		{
			return this.BotOwner_0.Exfiltration.WannaLeave();
		}
		IPlayer player = this.BotOwner_0.BotFollower.BossToFollow.Player();
		if (player != null && player.AIData != null && !(player.AIData.BotOwner == null) && player.AIData.BotOwner.Exfiltration != null)
		{
			return player.AIData.BotOwner.Exfiltration.WannaLeave();
		}
		return this.BotOwner_0.Exfiltration.WannaLeave();
	}

	// Token: 0x0600170F RID: 5903 RVA: 0x001855AF File Offset: 0x001837AF
	public bool method_14()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x06001710 RID: 5904 RVA: 0x002C6A28 File Offset: 0x002C4C28
	public override bool ShallUseNow()
	{
		int result2;
		if (this.method_13() && !this.method_14() && this.BotOwner_0.PatrollingData.ExfiltrationData.HaveActions())
		{
			int result;
			if (Time.time >= this.Float_4 + 25f && Time.time <= this.Float_4 + 60f)
			{
				if ((result = (result2 = (this.BotOwner_0.Exfiltration.BotInExfiltrationArea() ? 1 : 0))) == 0)
				{
					goto IL_A4;
				}
			}
			else
			{
				result = 1;
			}
			if (this.BotOwner_0.Position.SqrDistance(this.Vector3_0) > 1f)
			{
				this.Vector3_0 = this.BotOwner_0.Position;
				this.Float_4 = Time.time;
			}
			return result != 0;
		}
		result2 = 0;
		IL_A4:
		this.BotOwner_0.Exfiltration.ResetLeaveTime();
		return result2 != 0;
	}

	// Token: 0x06001711 RID: 5905 RVA: 0x001855C1 File Offset: 0x001837C1
	public override string Name()
	{
		return "Exfiltration";
	}

	// Token: 0x06001712 RID: 5906 RVA: 0x001855C8 File Offset: 0x001837C8
	public override AICoreActionEndStruct EndGoToExfiltrationPointNode()
	{
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x040010A7 RID: 4263
	[NonSerialized]
	public const float Float_3 = 1f;

	// Token: 0x040010A8 RID: 4264
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040010A9 RID: 4265
	[NonSerialized]
	public float Float_4 = float.MinValue;
}
