using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DCA RID: 3530
	public class FBBIKArmBending : MonoBehaviour
	{
		// Token: 0x06006C89 RID: 27785 RVA: 0x00436460 File Offset: 0x00434660
		public void LateUpdate()
		{
			if (this.ik == null)
			{
				return;
			}
			if (!this.bool_0)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Combine(solver.OnPostUpdate, new IKSolver.GDelegate47(this.method_0));
				this.bool_0 = true;
			}
			if (this.ik.solver.leftHandEffector.target != null)
			{
				Vector3 left = Vector3.left;
				this.ik.solver.leftArmChain.bendConstraint.direction = this.ik.solver.leftHandEffector.target.rotation * left + this.ik.solver.leftHandEffector.target.rotation * this.bendDirectionOffsetLeft + this.ik.transform.rotation * this.characterSpaceBendOffsetLeft;
				this.ik.solver.leftArmChain.bendConstraint.weight = 1f;
			}
			if (this.ik.solver.rightHandEffector.target != null)
			{
				Vector3 right = Vector3.right;
				this.ik.solver.rightArmChain.bendConstraint.direction = this.ik.solver.rightHandEffector.target.rotation * right + this.ik.solver.rightHandEffector.target.rotation * this.bendDirectionOffsetRight + this.ik.transform.rotation * this.characterSpaceBendOffsetRight;
				this.ik.solver.rightArmChain.bendConstraint.weight = 1f;
			}
		}

		// Token: 0x06006C8A RID: 27786 RVA: 0x0043664C File Offset: 0x0043484C
		public void method_0()
		{
			if (this.ik == null)
			{
				return;
			}
			if (this.ik.solver.leftHandEffector.target != null)
			{
				this.ik.references.leftHand.rotation = this.ik.solver.leftHandEffector.target.rotation;
			}
			if (this.ik.solver.rightHandEffector.target != null)
			{
				this.ik.references.rightHand.rotation = this.ik.solver.rightHandEffector.target.rotation;
			}
		}

		// Token: 0x06006C8B RID: 27787 RVA: 0x001C07D6 File Offset: 0x001BE9D6
		public void OnDestroy()
		{
			if (this.ik != null)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Remove(solver.OnPostUpdate, new IKSolver.GDelegate47(this.method_0));
			}
		}

		// Token: 0x04005F0F RID: 24335
		public FullBodyBipedIK ik;

		// Token: 0x04005F10 RID: 24336
		public Vector3 bendDirectionOffsetLeft;

		// Token: 0x04005F11 RID: 24337
		public Vector3 bendDirectionOffsetRight;

		// Token: 0x04005F12 RID: 24338
		public Vector3 characterSpaceBendOffsetLeft;

		// Token: 0x04005F13 RID: 24339
		public Vector3 characterSpaceBendOffsetRight;

		// Token: 0x04005F14 RID: 24340
		private Quaternion quaternion_0;

		// Token: 0x04005F15 RID: 24341
		private Quaternion quaternion_1;

		// Token: 0x04005F16 RID: 24342
		private bool bool_0;
	}
}
