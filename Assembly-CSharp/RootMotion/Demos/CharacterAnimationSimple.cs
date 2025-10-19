using System;
using UnityEngine;

namespace RootMotion.Demos
{
	// Token: 0x02000DA7 RID: 3495
	[RequireComponent(typeof(Animator))]
	public class CharacterAnimationSimple : CharacterAnimationBase
	{
		// Token: 0x06006B69 RID: 27497 RVA: 0x001BFAF9 File Offset: 0x001BDCF9
		public override void Start()
		{
			base.Start();
			this.animator_0 = base.GetComponentInChildren<Animator>();
		}

		// Token: 0x06006B6A RID: 27498 RVA: 0x004319E8 File Offset: 0x0042FBE8
		public override Vector3 GetPivotPoint()
		{
			if (this.pivotOffset == 0f)
			{
				return base.transform.position;
			}
			return base.transform.position + base.transform.forward * this.pivotOffset;
		}

		// Token: 0x06006B6B RID: 27499 RVA: 0x00431A34 File Offset: 0x0042FC34
		public void Update()
		{
			float num = this.moveSpeed.Evaluate(this.characterController.animState.moveDirection.z);
			this.animator_0.SetFloat("Speed", num);
			this.characterController.Move(this.characterController.transform.forward * Time.deltaTime * num);
		}

		// Token: 0x04005E1D RID: 24093
		[SerializeField]
		private CharacterThirdPerson characterController;

		// Token: 0x04005E1E RID: 24094
		[SerializeField]
		private float pivotOffset;

		// Token: 0x04005E1F RID: 24095
		[SerializeField]
		private AnimationCurve moveSpeed;

		// Token: 0x04005E20 RID: 24096
		private Animator animator_0;
	}
}
