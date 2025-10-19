using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DBB RID: 3515
	[HelpURL("https://www.youtube.com/watch?v=9MiZiaJorws&index=6&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Full Body Biped")]
	public class GrounderFBBIK : Grounder
	{
		// Token: 0x06006BFE RID: 27646 RVA: 0x001C0210 File Offset: 0x001BE410
		[ContextMenu("TUTORIAL VIDEO")]
		public void method_2()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=9MiZiaJorws&index=6&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06006BFF RID: 27647 RVA: 0x001C021C File Offset: 0x001BE41C
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page11.html");
		}

		// Token: 0x06006C00 RID: 27648 RVA: 0x001C0228 File Offset: 0x001BE428
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_f_b_b_i_k.html");
		}

		// Token: 0x06006C01 RID: 27649 RVA: 0x001C0234 File Offset: 0x001BE434
		public override void ResetPosition()
		{
			this.solver.Reset();
			this.vector3_0 = Vector3.zero;
		}

		// Token: 0x06006C02 RID: 27650 RVA: 0x001C024C File Offset: 0x001BE44C
		public bool method_3()
		{
			return !(this.ik == null) && this.ik.solver.initiated;
		}

		// Token: 0x06006C03 RID: 27651 RVA: 0x001C0273 File Offset: 0x001BE473
		public void Update()
		{
		}

		// Token: 0x06006C04 RID: 27652 RVA: 0x001C0275 File Offset: 0x001BE475
		public void FixedUpdate()
		{
		}

		// Token: 0x06006C05 RID: 27653 RVA: 0x001C0277 File Offset: 0x001BE477
		public void LateUpdate()
		{
		}

		// Token: 0x06006C06 RID: 27654 RVA: 0x0043447C File Offset: 0x0043267C
		public void Initiate()
		{
			this.ik.solver.leftLegMapping.maintainRotationWeight = 1f;
			this.ik.solver.rightLegMapping.maintainRotationWeight = 1f;
			this.transform_0 = new Transform[2];
			this.transform_0[0] = this.ik.solver.leftFootEffector.bone;
			this.transform_0[1] = this.ik.solver.rightFootEffector.bone;
			IKSolverFullBodyBiped solver = this.ik.solver;
			solver.OnPreUpdate = (IKSolver.GDelegate47)Delegate.Combine(solver.OnPreUpdate, new IKSolver.GDelegate47(this.method_4));
			this.solver.Initiate(this.ik.references.root, this.transform_0);
			this.initiated = true;
		}

		// Token: 0x06006C07 RID: 27655 RVA: 0x00434558 File Offset: 0x00432758
		public void method_4()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (this.OnPreGrounder != null)
			{
				this.OnPreGrounder();
			}
			this.solver.Update();
			this.ik.references.pelvis.position += this.solver.pelvis.IKOffset * this.weight;
			this.method_5(this.ik.solver.leftFootEffector, this.solver.legs[0]);
			this.method_5(this.ik.solver.rightFootEffector, this.solver.legs[1]);
			if (this.spineBend != 0f)
			{
				this.spineSpeed = Mathf.Clamp(this.spineSpeed, 0f, this.spineSpeed);
				Vector3 a = base.GetSpineOffsetTarget() * this.weight;
				this.vector3_0 = Vector3.Lerp(this.vector3_0, a * this.spineBend, Time.deltaTime * this.spineSpeed);
				Vector3 a2 = this.ik.references.root.up * this.vector3_0.magnitude;
				for (int i = 0; i < this.spine.Length; i++)
				{
					this.ik.solver.GetEffector(this.spine[i].effectorType).positionOffset += this.vector3_0 * this.spine[i].horizontalWeight + a2 * this.spine[i].verticalWeight;
				}
			}
			if (this.OnPostGrounder != null)
			{
				this.OnPostGrounder();
			}
		}

		// Token: 0x06006C08 RID: 27656 RVA: 0x00434724 File Offset: 0x00432924
		public void method_5(IKEffector effector, Grounding.Leg leg)
		{
			effector.positionOffset += (leg.IKPosition - effector.bone.position) * this.weight;
			effector.bone.rotation = Quaternion.Slerp(Quaternion.identity, leg.rotationOffset, this.weight) * effector.bone.rotation;
		}

		// Token: 0x06006C09 RID: 27657 RVA: 0x00434794 File Offset: 0x00432994
		public void OnDrawGizmosSelected()
		{
			if (this.ik == null)
			{
				this.ik = base.GetComponent<FullBodyBipedIK>();
			}
			if (this.ik == null)
			{
				this.ik = base.GetComponentInParent<FullBodyBipedIK>();
			}
			if (this.ik == null)
			{
				this.ik = base.GetComponentInChildren<FullBodyBipedIK>();
			}
		}

		// Token: 0x06006C0A RID: 27658 RVA: 0x004347F0 File Offset: 0x004329F0
		public void OnDestroy()
		{
			if (this.initiated && this.ik != null)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPreUpdate = (IKSolver.GDelegate47)Delegate.Remove(solver.OnPreUpdate, new IKSolver.GDelegate47(this.method_4));
			}
		}

		// Token: 0x04005EBB RID: 24251
		[Tooltip("Reference to the FBBIK componet.")]
		public FullBodyBipedIK ik;

		// Token: 0x04005EBC RID: 24252
		[Tooltip("The amount of spine bending towards upward slopes.")]
		public float spineBend = 2f;

		// Token: 0x04005EBD RID: 24253
		[Tooltip("The interpolation speed of spine bending.")]
		public float spineSpeed = 3f;

		// Token: 0x04005EBE RID: 24254
		public GrounderFBBIK.SpineEffector[] spine = new GrounderFBBIK.SpineEffector[0];

		// Token: 0x04005EBF RID: 24255
		private Transform[] transform_0 = new Transform[2];

		// Token: 0x04005EC0 RID: 24256
		private Vector3 vector3_0;

		// Token: 0x04005EC1 RID: 24257
		private bool bool_0;

		// Token: 0x020027A2 RID: 10146
		[Serializable]
		public class SpineEffector
		{
			// Token: 0x0400E5E2 RID: 58850
			[Tooltip("The type of the effector.")]
			public FullBodyBipedEffector effectorType;

			// Token: 0x0400E5E3 RID: 58851
			[Tooltip("The weight of horizontal bend offset towards the slope.")]
			public float horizontalWeight = 1f;

			// Token: 0x0400E5E4 RID: 58852
			[Tooltip("The vertical bend offset weight.")]
			public float verticalWeight;
		}
	}
}
