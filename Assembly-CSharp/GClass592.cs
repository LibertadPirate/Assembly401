using System;
using EFT;
using UnityEngine;

// Token: 0x02000484 RID: 1156
public class GClass592 : BotRequest
{
	// Token: 0x0600268B RID: 9867 RVA: 0x00190569 File Offset: 0x0018E769
	public GClass592(Player requester) : base(requester, BotRequestType.followMe)
	{
	}

	// Token: 0x17000692 RID: 1682
	// (get) Token: 0x0600268C RID: 9868 RVA: 0x0019057E File Offset: 0x0018E77E
	public override EBotRequestMode RequestMode
	{
		get
		{
			return EBotRequestMode.Peace;
		}
	}

	// Token: 0x0600268D RID: 9869 RVA: 0x0030DBBC File Offset: 0x0030BDBC
	public override bool CanStartExecute(BotOwner executor)
	{
		if (executor.WeaponManager.Stationary.Taken)
		{
			return false;
		}
		if (executor.Memory.GoalEnemy != null)
		{
			return false;
		}
		if (!executor.LoyaltyData.CanApply(this.Requester))
		{
			return false;
		}
		bool flag = base.CanStartExecute(executor);
		if (flag)
		{
			this.StartExecuterPosition = executor.Position;
			this.Float_0 = Time.time;
		}
		return flag;
	}

	// Token: 0x0600268E RID: 9870 RVA: 0x0030DC24 File Offset: 0x0030BE24
	public override bool CanProceed()
	{
		this.EndIfCantExecute = false;
		if (!(this.Executor != null))
		{
			return true;
		}
		if (this.method_0())
		{
			this.EndIfCantExecute = true;
			return false;
		}
		if (this.IsExecuterTooFar())
		{
			this.EndIfCantExecute = true;
			return false;
		}
		return this.Executor.Memory.GoalEnemy == null || (!this.Executor.Memory.GoalEnemy.IsVisible && Time.time - this.Executor.Memory.GoalEnemy.TimeLastSeen >= 10f);
	}

	// Token: 0x0600268F RID: 9871 RVA: 0x00190581 File Offset: 0x0018E781
	public override void PlayerDestroy(Player player)
	{
	}

	// Token: 0x06002690 RID: 9872 RVA: 0x0030DCC0 File Offset: 0x0030BEC0
	public Vector3 CurTragte()
	{
		if (this.Executor.Mover.HasPathAndNoComplete && this.Executor.Mover.TargetPoint != null)
		{
			return this.Executor.Mover.TargetPoint.Value;
		}
		return this.Executor.Position;
	}

	// Token: 0x06002691 RID: 9873 RVA: 0x0030DD20 File Offset: 0x0030BF20
	public bool IsExecuterFar()
	{
		return (this.Requester.Position - this.CurTragte()).sqrMagnitude > 64f;
	}

	// Token: 0x06002692 RID: 9874 RVA: 0x0030DD54 File Offset: 0x0030BF54
	public bool IsExecuterTooFar()
	{
		return (this.Requester.Position - this.Executor.Position).sqrMagnitude > 2500f;
	}

	// Token: 0x06002693 RID: 9875 RVA: 0x00190583 File Offset: 0x0018E783
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return new AICoreActionEndStruct("foFollow", true);
	}

	// Token: 0x06002694 RID: 9876 RVA: 0x00190590 File Offset: 0x0018E790
	public override bool CanRequest(BotOwner requester)
	{
		return true;
	}

	// Token: 0x06002695 RID: 9877 RVA: 0x0030DD8C File Offset: 0x0030BF8C
	public bool method_0()
	{
		return this.Float_0 >= 0f && Time.time - this.Float_0 >= 5f && (this.StartExecuterPosition - this.Executor.Position).sqrMagnitude > 40000f;
	}

	// Token: 0x04001ADB RID: 6875
	public const float EXECUTER_FAR_SQRT = 64f;

	// Token: 0x04001ADC RID: 6876
	public const float MAX_SQRT_DIST = 2500f;

	// Token: 0x04001ADD RID: 6877
	public const float MAX_SQRT_DIST_FROM_TAKE_POINT = 40000f;

	// Token: 0x04001ADE RID: 6878
	public Vector3 StartExecuterPosition;

	// Token: 0x04001ADF RID: 6879
	[NonSerialized]
	public float Float_0 = -1f;
}
