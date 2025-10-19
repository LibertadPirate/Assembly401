using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200114D RID: 4429
	public abstract class BaseMovementState
	{
		// Token: 0x17001551 RID: 5457
		// (get) Token: 0x06008BC5 RID: 35781 RVA: 0x001D5826 File Offset: 0x001D3A26
		// (set) Token: 0x06008BC6 RID: 35782 RVA: 0x001D582E File Offset: 0x001D3A2E
		public bool CanInteract { get; set; }

		// Token: 0x17001552 RID: 5458
		// (get) Token: 0x06008BC7 RID: 35783 RVA: 0x001D5837 File Offset: 0x001D3A37
		// (set) Token: 0x06008BC8 RID: 35784 RVA: 0x001D583F File Offset: 0x001D3A3F
		public virtual bool DisableRootMotion { get; set; }

		// Token: 0x06008BC9 RID: 35785
		public abstract void OnStateEnter(float stateInfoNormalizedTime);

		// Token: 0x06008BCA RID: 35786
		public abstract void OnStateExit(float stateInfoNormalizedTime);

		// Token: 0x06008BCB RID: 35787
		public abstract void OnStateMove(float stateInfoNormalizedTime);

		// Token: 0x06008BCC RID: 35788 RVA: 0x001D5848 File Offset: 0x001D3A48
		public virtual void ReEnter()
		{
		}

		// Token: 0x06008BCD RID: 35789 RVA: 0x001D584A File Offset: 0x001D3A4A
		public virtual void Enter(bool isFromSameState)
		{
		}

		// Token: 0x06008BCE RID: 35790 RVA: 0x001D584C File Offset: 0x001D3A4C
		public virtual void Exit(bool toSameState)
		{
		}

		// Token: 0x06008BCF RID: 35791
		public abstract void AssignAnimatorPose(AnimatorPose firstPersonPose);

		// Token: 0x06008BD0 RID: 35792 RVA: 0x001D584E File Offset: 0x001D3A4E
		public BaseMovementState()
		{
		}

		// Token: 0x04007399 RID: 29593
		public EStateType Type;

		// Token: 0x0400739A RID: 29594
		public EPlayerState Name;

		// Token: 0x0400739B RID: 29595
		public string AnimatorStateName;

		// Token: 0x0400739C RID: 29596
		public int AnimatorStateHash;

		// Token: 0x0400739D RID: 29597
		public float AnimationAuthority;

		// Token: 0x0400739E RID: 29598
		public float AuthoritySpeed = 4f;

		// Token: 0x0400739F RID: 29599
		public float StateLength;

		// Token: 0x040073A0 RID: 29600
		public float StateSensitivity = 1f;

		// Token: 0x040073A1 RID: 29601
		public EMovementDirection AdditionalDirectionInfo;

		// Token: 0x040073A2 RID: 29602
		public AnimationCurve SmoothLerpAnimCurve;

		// Token: 0x040073A3 RID: 29603
		public float RotationSpeedClamp = 99f;
	}
}
