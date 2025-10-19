using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DF7 RID: 3575
	public class ShoulderRotator : MonoBehaviour
	{
		// Token: 0x06006ECE RID: 28366 RVA: 0x00444ABC File Offset: 0x00442CBC
		public void Start()
		{
			this.fullBodyBipedIK_0 = base.GetComponent<FullBodyBipedIK>();
			if (this.fullBodyBipedIK_0 == null)
			{
				this.fullBodyBipedIK_0 = base.GetComponentInChildren<FullBodyBipedIK>();
			}
			IKSolverFullBodyBiped solver = this.fullBodyBipedIK_0.solver;
			solver.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Combine(solver.OnPostUpdate, new IKSolver.GDelegate47(this.method_0));
		}

		// Token: 0x06006ECF RID: 28367 RVA: 0x00444B1C File Offset: 0x00442D1C
		public void method_0()
		{
			if (this.fullBodyBipedIK_0 == null)
			{
				return;
			}
			if (this.fullBodyBipedIK_0.solver.IKPositionWeight <= 0f)
			{
				return;
			}
			if (this.bool_0)
			{
				this.bool_0 = false;
				return;
			}
			this.method_1(FullBodyBipedChain.LeftArm, this.weight, this.offset);
			this.method_1(FullBodyBipedChain.RightArm, this.weight, this.offset);
			this.bool_0 = true;
			this.fullBodyBipedIK_0.solver.Update();
		}

		// Token: 0x06006ED0 RID: 28368 RVA: 0x00444BA0 File Offset: 0x00442DA0
		public void method_1(FullBodyBipedChain chain, float weight, float offset)
		{
			Quaternion b = Quaternion.FromToRotation(this.method_2(chain).swingDirection, this.fullBodyBipedIK_0.solver.GetEndEffector(chain).position - this.method_2(chain).transform.position);
			Vector3 vector = this.fullBodyBipedIK_0.solver.GetEndEffector(chain).position - this.fullBodyBipedIK_0.solver.GetLimbMapping(chain).bone1.position;
			float num = this.fullBodyBipedIK_0.solver.GetChain(chain).nodes[0].length + this.fullBodyBipedIK_0.solver.GetChain(chain).nodes[1].length;
			float num2 = vector.magnitude / num - 1f + offset;
			num2 = Mathf.Clamp(num2 * weight, 0f, 1f);
			Quaternion lhs = Quaternion.Lerp(Quaternion.identity, b, num2 * this.fullBodyBipedIK_0.solver.GetEndEffector(chain).positionWeight * this.fullBodyBipedIK_0.solver.IKPositionWeight);
			this.fullBodyBipedIK_0.solver.GetLimbMapping(chain).parentBone.rotation = lhs * this.fullBodyBipedIK_0.solver.GetLimbMapping(chain).parentBone.rotation;
		}

		// Token: 0x06006ED1 RID: 28369 RVA: 0x001C1E76 File Offset: 0x001C0076
		public IKMapping.BoneMap method_2(FullBodyBipedChain chain)
		{
			return this.fullBodyBipedIK_0.solver.GetLimbMapping(chain).GetBoneMap(IKMappingLimb.BoneMapType.Parent);
		}

		// Token: 0x06006ED2 RID: 28370 RVA: 0x001C1E8F File Offset: 0x001C008F
		public void OnDestroy()
		{
			if (this.fullBodyBipedIK_0 != null)
			{
				IKSolverFullBodyBiped solver = this.fullBodyBipedIK_0.solver;
				solver.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Remove(solver.OnPostUpdate, new IKSolver.GDelegate47(this.method_0));
			}
		}

		// Token: 0x040060CB RID: 24779
		[Tooltip("Weight of shoulder rotation")]
		public float weight = 1.5f;

		// Token: 0x040060CC RID: 24780
		[Tooltip("The greater the offset, the sooner the shoulder will start rotating")]
		public float offset = 0.2f;

		// Token: 0x040060CD RID: 24781
		private FullBodyBipedIK fullBodyBipedIK_0;

		// Token: 0x040060CE RID: 24782
		private bool bool_0;
	}
}
