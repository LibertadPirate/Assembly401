using System;
using EFT;
using UnityEngine;

// Token: 0x02001165 RID: 4453
public class GClass1447 : GClass1446, IDisposable
{
	// Token: 0x06008CDB RID: 36059 RVA: 0x001D666A File Offset: 0x001D486A
	public static GClass1447 Create(Animator animator, MovementContext movementContext)
	{
		GClass1447 gclass = new GClass1447();
		gclass.SetAnimator(animator);
		gclass.method_2(movementContext);
		return gclass;
	}

	// Token: 0x06008CDC RID: 36060 RVA: 0x001D667F File Offset: 0x001D487F
	public void method_2(MovementContext movementContext)
	{
		if (this.MovementContext_0 != null)
		{
			this.MovementContext_0.OnClientAnimatorStateIndexChanged -= this.method_3;
		}
		this.MovementContext_0 = movementContext;
		this.MovementContext_0.OnClientAnimatorStateIndexChanged += this.method_3;
	}

	// Token: 0x06008CDD RID: 36061 RVA: 0x001D66BE File Offset: 0x001D48BE
	public void Dispose()
	{
		if (this.MovementContext_0 != null)
		{
			this.MovementContext_0.OnClientAnimatorStateIndexChanged -= this.method_3;
		}
	}

	// Token: 0x06008CDE RID: 36062 RVA: 0x004A0EF0 File Offset: 0x0049F0F0
	public void method_3(int oldStateHashIndex, int newStateHashIndex)
	{
		int stateHash = this.MovementContext_0.GetStateHash(newStateHashIndex);
		BaseMovementState baseMovementState_ = this.BaseMovementState_0;
		if (baseMovementState_ != null)
		{
			baseMovementState_.OnStateExit(this.Float_0);
		}
		BaseMovementState baseMovementState_2 = this.MovementContext_0.States[this.MovementContext_0.GetStateNameByHash(stateHash)];
		this.BaseMovementState_0 = baseMovementState_2;
		this.BaseMovementState_0.AnimatorStateHash = stateHash;
		this.method_4(stateHash);
		this.Float_0 = 0f;
		this.BaseMovementState_0.OnStateEnter(this.Float_0);
	}

	// Token: 0x06008CDF RID: 36063 RVA: 0x001D66DF File Offset: 0x001D48DF
	public void method_4(int hash)
	{
		this.Animator_0.Play(hash, 0, 0f);
		this.Animator_0.Update(0f);
	}

	// Token: 0x06008CE0 RID: 36064 RVA: 0x004A0F74 File Offset: 0x0049F174
	public override void Update(float deltaTime)
	{
		this.Float_1 = 0f;
		if (this.BaseMovementState_0 != null)
		{
			if (deltaTime <= 0f)
			{
				Debug.LogError("deltaTime <= 0: " + this.BaseMovementState_0.Name.ToString() + " , " + this.BaseMovementState_0.AnimatorStateName);
			}
			this.Float_0 += deltaTime;
			if (this.BaseMovementState_0.StateLength > 0f)
			{
				this.Float_1 = this.Float_0 / this.BaseMovementState_0.StateLength;
			}
			else
			{
				Debug.LogError("state length is zero: " + this.BaseMovementState_0.Name.ToString() + " , " + this.BaseMovementState_0.AnimatorStateName);
			}
			this.BaseMovementState_0.OnStateMove(this.Float_1);
		}
	}

	// Token: 0x06008CE1 RID: 36065 RVA: 0x004A1054 File Offset: 0x0049F254
	public override AnimatorStateInfoWrapper GetCurrentAnimatorStateInfo(int layerIndex)
	{
		AnimatorStateInfoWrapper currentAnimatorStateInfo = base.GetCurrentAnimatorStateInfo(layerIndex);
		return new AnimatorStateInfoWrapper(currentAnimatorStateInfo.fullPathHash, this.Float_1, currentAnimatorStateInfo.loop, currentAnimatorStateInfo.shortNameHash, currentAnimatorStateInfo.nameHash, currentAnimatorStateInfo.length, currentAnimatorStateInfo.speed);
	}

	// Token: 0x04007447 RID: 29767
	[NonSerialized]
	public MovementContext MovementContext_0;

	// Token: 0x04007448 RID: 29768
	[NonSerialized]
	public const int Int_0 = 0;

	// Token: 0x04007449 RID: 29769
	[NonSerialized]
	public BaseMovementState BaseMovementState_0;

	// Token: 0x0400744A RID: 29770
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400744B RID: 29771
	[NonSerialized]
	public float Float_1;
}
