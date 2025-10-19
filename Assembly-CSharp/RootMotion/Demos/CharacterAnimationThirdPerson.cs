using System;
using UnityEngine;

namespace RootMotion.Demos
{
	// Token: 0x02000DA8 RID: 3496
	[RequireComponent(typeof(Animator))]
	public class CharacterAnimationThirdPerson : CharacterAnimationBase
	{
		// Token: 0x06006B6D RID: 27501 RVA: 0x001BFB15 File Offset: 0x001BDD15
		public override void Start()
		{
			base.Start();
			this.animator = base.GetComponent<Animator>();
			this.vector3_2 = base.transform.forward;
		}

		// Token: 0x06006B6E RID: 27502 RVA: 0x001BFB3A File Offset: 0x001BDD3A
		public override Vector3 GetPivotPoint()
		{
			return this.animator.pivotPosition;
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06006B6F RID: 27503 RVA: 0x00431AA0 File Offset: 0x0042FCA0
		public override bool animationGrounded
		{
			get
			{
				return this.animator.GetCurrentAnimatorStateInfo(0).IsName("Grounded Directional") || this.animator.GetCurrentAnimatorStateInfo(0).IsName("Grounded Strafe");
			}
		}

		// Token: 0x06006B70 RID: 27504 RVA: 0x00431AE4 File Offset: 0x0042FCE4
		public virtual void Update()
		{
			if (Time.deltaTime == 0f)
			{
				return;
			}
			if (this.characterController.animState.jump)
			{
				float value = (float)((Mathf.Repeat(this.animator.GetCurrentAnimatorStateInfo(0).normalizedTime + this.runCycleLegOffset, 1f) < 0f) ? 1 : -1) * this.characterController.animState.moveDirection.z;
				this.animator.SetFloat("JumpLeg", value);
			}
			float num = -base.GetAngleFromForward(this.vector3_2);
			this.vector3_2 = base.transform.forward;
			num *= this.turnSensitivity * 0.01f;
			num = Mathf.Clamp(num / Time.deltaTime, -1f, 1f);
			this.animator.SetFloat("Turn", Mathf.Lerp(this.animator.GetFloat("Turn"), num, Time.deltaTime * this.turnSpeed));
			this.animator.SetFloat("Forward", this.characterController.animState.moveDirection.z);
			this.animator.SetFloat("Right", this.characterController.animState.moveDirection.x);
			this.animator.SetBool("Crouch", this.characterController.animState.crouch);
			this.animator.SetBool("OnGround", this.characterController.animState.onGround);
			this.animator.SetBool("IsStrafing", this.characterController.animState.isStrafing);
			if (!this.characterController.animState.onGround)
			{
				this.animator.SetFloat("Jump", this.characterController.animState.yVelocity);
			}
			if (this.characterController.animState.onGround && this.characterController.animState.moveDirection.z > 0f)
			{
				this.animator.speed = this.animSpeedMultiplier;
				return;
			}
			this.animator.speed = 1f;
		}

		// Token: 0x06006B71 RID: 27505 RVA: 0x001BFB47 File Offset: 0x001BDD47
		public void OnAnimatorMove()
		{
			this.characterController.Move(this.animator.deltaPosition);
		}

		// Token: 0x04005E21 RID: 24097
		public CharacterThirdPerson characterController;

		// Token: 0x04005E22 RID: 24098
		[SerializeField]
		private float turnSensitivity = 0.2f;

		// Token: 0x04005E23 RID: 24099
		[SerializeField]
		private float turnSpeed = 5f;

		// Token: 0x04005E24 RID: 24100
		[SerializeField]
		private float runCycleLegOffset = 0.2f;

		// Token: 0x04005E25 RID: 24101
		[Range(0.1f, 3f)]
		[SerializeField]
		private float animSpeedMultiplier = 1f;

		// Token: 0x04005E26 RID: 24102
		protected Animator animator;

		// Token: 0x04005E27 RID: 24103
		private Vector3 vector3_2;

		// Token: 0x04005E28 RID: 24104
		private const string string_0 = "Grounded Directional";

		// Token: 0x04005E29 RID: 24105
		private const string string_1 = "Grounded Strafe";
	}
}
