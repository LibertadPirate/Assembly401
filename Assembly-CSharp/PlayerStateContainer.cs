using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000632 RID: 1586
[GAttribute19(typeof(GClass1335))]
public class PlayerStateContainer : StateMachineBehaviour, IPlayerStateContainerBehaviour, IStateBehaviour
{
	// Token: 0x170008AE RID: 2222
	// (get) Token: 0x0600357B RID: 13691 RVA: 0x0019A727 File Offset: 0x00198927
	// (set) Token: 0x0600357C RID: 13692 RVA: 0x0019A72F File Offset: 0x0019892F
	public bool DefaultState
	{
		get
		{
			return this.IsDefaultState;
		}
		set
		{
			this.IsDefaultState = value;
		}
	}

	// Token: 0x170008AF RID: 2223
	// (get) Token: 0x0600357D RID: 13693 RVA: 0x0019A738 File Offset: 0x00198938
	// (set) Token: 0x0600357E RID: 13694 RVA: 0x0019A740 File Offset: 0x00198940
	public EPlayerState PlayerStateName
	{
		get
		{
			return this.Name;
		}
		set
		{
			this.Name = value;
		}
	}

	// Token: 0x170008B0 RID: 2224
	// (get) Token: 0x0600357F RID: 13695 RVA: 0x0019A749 File Offset: 0x00198949
	// (set) Token: 0x06003580 RID: 13696 RVA: 0x0019A751 File Offset: 0x00198951
	public BaseMovementState EncapsulatedState { get; set; }

	// Token: 0x170008B1 RID: 2225
	// (get) Token: 0x06003581 RID: 13697 RVA: 0x0019A75A File Offset: 0x0019895A
	public int FullNameHash
	{
		get
		{
			return this.StateFullNameHash;
		}
	}

	// Token: 0x06003582 RID: 13698 RVA: 0x00343224 File Offset: 0x00341424
	public virtual void Init(Func<EPlayerState, int, bool, BaseMovementState> newStateFunc)
	{
		if (this.StateFullNameHash == 0)
		{
			throw new Exception("no StateFullNameHash for PlayerStateContainer: " + this.Name.ToString());
		}
		this.EncapsulatedState = newStateFunc(this.Name, this.StateFullNameHash, this.CreateUniqueMovementStateObject);
		if (this.EncapsulatedState == null)
		{
			return;
		}
		this.EncapsulatedState.RotationSpeedClamp = this.RotationSpeedClamp;
		this.EncapsulatedState.StateSensitivity = this.StateSensitivity;
		this.EncapsulatedState.CanInteract = this.CanInteract;
		this.EncapsulatedState.AnimationAuthority = this.AnimationAuthority;
		this.EncapsulatedState.AuthoritySpeed = this.AuthoritySpeed;
		this.EncapsulatedState.Name = this.Name;
		this.EncapsulatedState.AnimatorStateName = this.StateFullName;
		this.EncapsulatedState.AnimatorStateHash = this.StateFullNameHash;
		this.EncapsulatedState.AdditionalDirectionInfo = this.AdditionalDirectionInfo;
		this.EncapsulatedState.SmoothLerpAnimCurve = this.SmoothLerpAnimCurve;
		this.EncapsulatedState.StateLength = this.StateLength;
		this.EncapsulatedState.Type = this.Type;
	}

	// Token: 0x06003583 RID: 13699 RVA: 0x0019A762 File Offset: 0x00198962
	public void Deinit()
	{
		this.EncapsulatedState = null;
	}

	// Token: 0x06003584 RID: 13700 RVA: 0x00343350 File Offset: 0x00341550
	public sealed override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.EncapsulatedState != null)
		{
			this.EncapsulatedState.AnimatorStateHash = this.StateFullNameHash;
			this.EncapsulatedState.AnimatorStateName = this.StateFullName;
			this.EncapsulatedState.AdditionalDirectionInfo = this.AdditionalDirectionInfo;
			this.EncapsulatedState.SmoothLerpAnimCurve = this.SmoothLerpAnimCurve;
			this.EncapsulatedState.RotationSpeedClamp = this.RotationSpeedClamp;
			this.EncapsulatedState.StateSensitivity = this.StateSensitivity;
			this.EncapsulatedState.CanInteract = this.CanInteract;
			this.EncapsulatedState.Type = this.Type;
			this.EncapsulatedState.OnStateEnter(stateInfo.normalizedTime);
			this.EncapsulatedState.AssignAnimatorPose(this.FirstPersonPose);
			if (this.DisableRootMotion)
			{
				this.EncapsulatedState.DisableRootMotion = true;
			}
		}
	}

	// Token: 0x06003585 RID: 13701 RVA: 0x0019A76B File Offset: 0x0019896B
	public sealed override void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		BaseMovementState encapsulatedState = this.EncapsulatedState;
		if (encapsulatedState == null)
		{
			return;
		}
		encapsulatedState.OnStateMove(stateInfo.normalizedTime);
	}

	// Token: 0x06003586 RID: 13702 RVA: 0x0019A784 File Offset: 0x00198984
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (this.EncapsulatedState != null)
		{
			this.EncapsulatedState.OnStateExit(stateInfo.normalizedTime);
			if (this.DisableRootMotion)
			{
				this.EncapsulatedState.DisableRootMotion = false;
			}
		}
	}

	// Token: 0x04002970 RID: 10608
	public bool IsDefaultState;

	// Token: 0x04002971 RID: 10609
	public EPlayerState Name;

	// Token: 0x04002972 RID: 10610
	public EStateType Type;

	// Token: 0x04002973 RID: 10611
	public EMovementDirection AdditionalDirectionInfo;

	// Token: 0x04002974 RID: 10612
	public float RotationSpeedClamp = 99f;

	// Token: 0x04002975 RID: 10613
	public float StateSensitivity = 1f;

	// Token: 0x04002976 RID: 10614
	public bool CanInteract;

	// Token: 0x04002977 RID: 10615
	public bool DisableRootMotion;

	// Token: 0x04002978 RID: 10616
	public bool CreateUniqueMovementStateObject;

	// Token: 0x04002979 RID: 10617
	public float AnimationAuthority;

	// Token: 0x0400297A RID: 10618
	public float AuthoritySpeed = 4f;

	// Token: 0x0400297B RID: 10619
	public AnimationCurve SmoothLerpAnimCurve;

	// Token: 0x0400297C RID: 10620
	[HideInInspector]
	public string StateFullName;

	// Token: 0x0400297D RID: 10621
	[HideInInspector]
	public int StateFullNameHash;

	// Token: 0x0400297E RID: 10622
	[HideInInspector]
	public float StateLength;

	// Token: 0x0400297F RID: 10623
	public AnimatorPose FirstPersonPose;

	// Token: 0x04002980 RID: 10624
	[CompilerGenerated]
	private BaseMovementState baseMovementState_0;
}
