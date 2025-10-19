using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DBA RID: 3514
	[HelpURL("http://www.root-motion.com/finalikdox/html/page11.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Biped")]
	public class GrounderBipedIK : Grounder
	{
		// Token: 0x06006BF2 RID: 27634 RVA: 0x001C012C File Offset: 0x001BE32C
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page11.html");
		}

		// Token: 0x06006BF3 RID: 27635 RVA: 0x001C0138 File Offset: 0x001BE338
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_biped_i_k.html");
		}

		// Token: 0x06006BF4 RID: 27636 RVA: 0x001C0144 File Offset: 0x001BE344
		public override void ResetPosition()
		{
			this.solver.Reset();
			this.vector3_2 = Vector3.zero;
		}

		// Token: 0x06006BF5 RID: 27637 RVA: 0x00433F44 File Offset: 0x00432144
		public bool method_2()
		{
			return !(this.ik == null) && this.ik.solvers.leftFoot.initiated && this.ik.solvers.rightFoot.initiated;
		}

		// Token: 0x06006BF6 RID: 27638 RVA: 0x00433F94 File Offset: 0x00432194
		public void Update()
		{
			this.weight = Mathf.Clamp(this.weight, 0f, 1f);
			if (this.weight <= 0f)
			{
				return;
			}
			if (this.initiated)
			{
				return;
			}
			if (!this.method_2())
			{
				return;
			}
			this.method_3();
		}

		// Token: 0x06006BF7 RID: 27639 RVA: 0x00433FE4 File Offset: 0x004321E4
		public void method_3()
		{
			this.transform_0 = new Transform[2];
			this.quaternion_0 = new Quaternion[2];
			this.transform_0[0] = this.ik.references.leftFoot;
			this.transform_0[1] = this.ik.references.rightFoot;
			this.quaternion_0[0] = Quaternion.identity;
			this.quaternion_0[1] = Quaternion.identity;
			IKSolverFABRIK spine = this.ik.solvers.spine;
			spine.OnPreUpdate = (IKSolver.GDelegate47)Delegate.Combine(spine.OnPreUpdate, new IKSolver.GDelegate47(this.method_4));
			IKSolverLimb rightFoot = this.ik.solvers.rightFoot;
			rightFoot.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Combine(rightFoot.OnPostUpdate, new IKSolver.GDelegate47(this.method_6));
			this.vector3_0 = this.ik.references.pelvis.localPosition;
			this.solver.Initiate(this.ik.references.root, this.transform_0);
			this.initiated = true;
		}

		// Token: 0x06006BF8 RID: 27640 RVA: 0x001C015C File Offset: 0x001BE35C
		public void OnDisable()
		{
			if (!this.initiated)
			{
				return;
			}
			this.ik.solvers.leftFoot.IKPositionWeight = 0f;
			this.ik.solvers.rightFoot.IKPositionWeight = 0f;
		}

		// Token: 0x06006BF9 RID: 27641 RVA: 0x00434100 File Offset: 0x00432300
		public void method_4()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.weight <= 0f)
			{
				if (this.float_0 <= 0f)
				{
					return;
				}
				this.OnDisable();
			}
			this.float_0 = this.weight;
			if (this.OnPreGrounder != null)
			{
				this.OnPreGrounder();
			}
			if (this.ik.references.pelvis.localPosition != this.vector3_1)
			{
				this.vector3_0 = this.ik.references.pelvis.localPosition;
			}
			else
			{
				this.ik.references.pelvis.localPosition = this.vector3_0;
			}
			this.solver.Update();
			this.ik.references.pelvis.position += this.solver.pelvis.IKOffset * this.weight;
			this.method_5(this.ik.solvers.leftFoot, 0);
			this.method_5(this.ik.solvers.rightFoot, 1);
			if (this.spineBend != 0f && this.ik.references.spine.Length != 0)
			{
				this.spineSpeed = Mathf.Clamp(this.spineSpeed, 0f, this.spineSpeed);
				Vector3 a = base.GetSpineOffsetTarget() * this.weight;
				this.vector3_2 = Vector3.Lerp(this.vector3_2, a * this.spineBend, Time.deltaTime * this.spineSpeed);
				Quaternion rotation = this.ik.references.leftUpperArm.rotation;
				Quaternion rotation2 = this.ik.references.rightUpperArm.rotation;
				Vector3 up = this.solver.up;
				Quaternion lhs = Quaternion.FromToRotation(up, up + this.vector3_2);
				this.ik.references.spine[0].rotation = lhs * this.ik.references.spine[0].rotation;
				this.ik.references.leftUpperArm.rotation = rotation;
				this.ik.references.rightUpperArm.rotation = rotation2;
			}
			if (this.OnPostGrounder != null)
			{
				this.OnPostGrounder();
			}
		}

		// Token: 0x06006BFA RID: 27642 RVA: 0x001C019B File Offset: 0x001BE39B
		public void method_5(IKSolverLimb limb, int index)
		{
			this.quaternion_0[index] = this.transform_0[index].rotation;
			limb.IKPosition = this.solver.legs[index].IKPosition;
			limb.IKPositionWeight = this.weight;
		}

		// Token: 0x06006BFB RID: 27643 RVA: 0x00434360 File Offset: 0x00432560
		public void method_6()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			for (int i = 0; i < this.transform_0.Length; i++)
			{
				this.transform_0[i].rotation = Quaternion.Slerp(Quaternion.identity, this.solver.legs[i].rotationOffset, this.weight) * this.quaternion_0[i];
			}
			this.vector3_1 = this.ik.references.pelvis.localPosition;
		}

		// Token: 0x06006BFC RID: 27644 RVA: 0x004343F4 File Offset: 0x004325F4
		public void OnDestroy()
		{
			if (this.initiated && this.ik != null)
			{
				IKSolverFABRIK spine = this.ik.solvers.spine;
				spine.OnPreUpdate = (IKSolver.GDelegate47)Delegate.Remove(spine.OnPreUpdate, new IKSolver.GDelegate47(this.method_4));
				IKSolverLimb rightFoot = this.ik.solvers.rightFoot;
				rightFoot.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Remove(rightFoot.OnPostUpdate, new IKSolver.GDelegate47(this.method_6));
			}
		}

		// Token: 0x04005EB2 RID: 24242
		[Tooltip("The BipedIK componet.")]
		public BipedIK ik;

		// Token: 0x04005EB3 RID: 24243
		[Tooltip("The amount of spine bending towards upward slopes.")]
		public float spineBend = 7f;

		// Token: 0x04005EB4 RID: 24244
		[Tooltip("The interpolation speed of spine bending.")]
		public float spineSpeed = 3f;

		// Token: 0x04005EB5 RID: 24245
		private Transform[] transform_0 = new Transform[2];

		// Token: 0x04005EB6 RID: 24246
		private Quaternion[] quaternion_0 = new Quaternion[2];

		// Token: 0x04005EB7 RID: 24247
		private Vector3 vector3_0;

		// Token: 0x04005EB8 RID: 24248
		private Vector3 vector3_1;

		// Token: 0x04005EB9 RID: 24249
		private Vector3 vector3_2;

		// Token: 0x04005EBA RID: 24250
		private float float_0;
	}
}
