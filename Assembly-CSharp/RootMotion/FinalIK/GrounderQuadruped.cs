using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DBD RID: 3517
	[HelpURL("http://www.root-motion.com/finalikdox/html/page11.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder Quadruped")]
	public class GrounderQuadruped : Grounder
	{
		// Token: 0x06006C18 RID: 27672 RVA: 0x001C030A File Offset: 0x001BE50A
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page11.html");
		}

		// Token: 0x06006C19 RID: 27673 RVA: 0x001C0316 File Offset: 0x001BE516
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_quadruped.html");
		}

		// Token: 0x06006C1A RID: 27674 RVA: 0x001C0322 File Offset: 0x001BE522
		public override void ResetPosition()
		{
			this.solver.Reset();
			this.forelegSolver.Reset();
		}

		// Token: 0x06006C1B RID: 27675 RVA: 0x00434E50 File Offset: 0x00433050
		public bool method_2()
		{
			return !(this.pelvis == null) && !(this.lastSpineBone == null) && this.legs.Length != 0 && this.forelegs.Length != 0 && !(this.characterRoot == null) && this.method_3(this.legs) && this.method_3(this.forelegs);
		}

		// Token: 0x06006C1C RID: 27676 RVA: 0x00434EC4 File Offset: 0x004330C4
		public bool method_3(IK[] ikComponents)
		{
			foreach (IK ik in ikComponents)
			{
				if (ik == null)
				{
					return false;
				}
				if (ik is FullBodyBipedIK)
				{
					base.LogWarning("GrounderIK does not support FullBodyBipedIK, use CCDIK, FABRIK, LimbIK or TrigonometricIK instead. If you want to use FullBodyBipedIK, use the GrounderFBBIK component.");
					return false;
				}
				if (ik is FABRIKRoot)
				{
					base.LogWarning("GrounderIK does not support FABRIKRoot, use CCDIK, FABRIK, LimbIK or TrigonometricIK instead.");
					return false;
				}
				if (ik is AimIK)
				{
					base.LogWarning("GrounderIK does not support AimIK, use CCDIK, FABRIK, LimbIK or TrigonometricIK instead.");
					return false;
				}
			}
			return true;
		}

		// Token: 0x06006C1D RID: 27677 RVA: 0x00434F30 File Offset: 0x00433130
		public void OnDisable()
		{
			if (!this.initiated)
			{
				return;
			}
			for (int i = 0; i < this.gstruct147_0.Length; i++)
			{
				if (this.gstruct147_0[i].solver != null)
				{
					this.gstruct147_0[i].solver.IKPositionWeight = 0f;
				}
			}
		}

		// Token: 0x06006C1E RID: 27678 RVA: 0x00434F88 File Offset: 0x00433188
		public void Update()
		{
			this.weight = Mathf.Clamp(this.weight, 0f, 1f);
			if (this.weight <= 0f)
			{
				return;
			}
			this.bool_0 = false;
			if (this.initiated)
			{
				return;
			}
			if (!this.method_2())
			{
				return;
			}
			this.method_4();
		}

		// Token: 0x06006C1F RID: 27679 RVA: 0x00434FE0 File Offset: 0x004331E0
		public void method_4()
		{
			this.gstruct147_0 = new GrounderQuadruped.GStruct147[this.legs.Length + this.forelegs.Length];
			Transform[] array = this.method_5(this.legs, ref this.gstruct147_0, 0);
			Transform[] array2 = this.method_5(this.forelegs, ref this.gstruct147_0, this.legs.Length);
			this.vector3_0 = this.pelvis.localPosition;
			this.quaternion_0 = this.pelvis.localRotation;
			if (this.head != null)
			{
				this.quaternion_1 = this.head.localRotation;
			}
			this.transform_0 = new GameObject().transform;
			this.transform_0.parent = base.transform;
			this.transform_0.name = "Forefeet Root";
			this.solver.Initiate(base.transform, array);
			this.forelegSolver.Initiate(this.transform_0, array2);
			for (int i = 0; i < array.Length; i++)
			{
				this.gstruct147_0[i].leg = this.solver.legs[i];
			}
			for (int j = 0; j < array2.Length; j++)
			{
				this.gstruct147_0[j + this.legs.Length].leg = this.forelegSolver.legs[j];
			}
			this.initiated = true;
		}

		// Token: 0x06006C20 RID: 27680 RVA: 0x00435138 File Offset: 0x00433338
		public Transform[] method_5(IK[] ikComponents, ref GrounderQuadruped.GStruct147[] f, int indexOffset)
		{
			Transform[] array = new Transform[ikComponents.Length];
			for (int i = 0; i < ikComponents.Length; i++)
			{
				IKSolver.Point[] points = ikComponents[i].GetIKSolver().GetPoints();
				f[i + indexOffset] = new GrounderQuadruped.GStruct147(ikComponents[i].GetIKSolver(), points[points.Length - 1].transform);
				array[i] = f[i + indexOffset].transform;
				IKSolver solver = f[i + indexOffset].solver;
				solver.OnPreUpdate = (IKSolver.GDelegate47)Delegate.Combine(solver.OnPreUpdate, new IKSolver.GDelegate47(this.method_7));
				IKSolver solver2 = f[i + indexOffset].solver;
				solver2.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Combine(solver2.OnPostUpdate, new IKSolver.GDelegate47(this.method_10));
			}
			return array;
		}

		// Token: 0x06006C21 RID: 27681 RVA: 0x00435208 File Offset: 0x00433408
		public void LateUpdate()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			this.rootRotationWeight = Mathf.Clamp(this.rootRotationWeight, 0f, 1f);
			this.minRootRotation = Mathf.Clamp(this.minRootRotation, -90f, this.maxRootRotation);
			this.maxRootRotation = Mathf.Clamp(this.maxRootRotation, this.minRootRotation, 90f);
			this.rootRotationSpeed = Mathf.Clamp(this.rootRotationSpeed, 0f, this.rootRotationSpeed);
			this.maxLegOffset = Mathf.Clamp(this.maxLegOffset, 0f, this.maxLegOffset);
			this.maxForeLegOffset = Mathf.Clamp(this.maxForeLegOffset, 0f, this.maxForeLegOffset);
			this.maintainHeadRotationWeight = Mathf.Clamp(this.maintainHeadRotationWeight, 0f, 1f);
			this.method_6();
		}

		// Token: 0x06006C22 RID: 27682 RVA: 0x004352EC File Offset: 0x004334EC
		public void method_6()
		{
			if (this.rootRotationWeight <= 0f)
			{
				return;
			}
			if (this.rootRotationSpeed <= 0f)
			{
				return;
			}
			this.solver.rotateSolver = true;
			this.forelegSolver.rotateSolver = true;
			Vector3 forward = this.characterRoot.forward;
			Vector3 vector = -this.gravity;
			Vector3.OrthoNormalize(ref vector, ref forward);
			Quaternion quaternion = Quaternion.LookRotation(forward, -this.gravity);
			Vector3 point = this.forelegSolver.rootHit.point - this.solver.rootHit.point;
			Vector3 vector2 = Quaternion.Inverse(quaternion) * point;
			float num = Mathf.Atan2(vector2.y, vector2.z) * 57.29578f;
			num = Mathf.Clamp(num * this.rootRotationWeight, this.minRootRotation, this.maxRootRotation);
			this.float_0 = Mathf.Lerp(this.float_0, num, Time.deltaTime * this.rootRotationSpeed);
			this.characterRoot.rotation = Quaternion.Slerp(this.characterRoot.rotation, Quaternion.AngleAxis(-this.float_0, this.characterRoot.right) * quaternion, this.weight);
		}

		// Token: 0x06006C23 RID: 27683 RVA: 0x00435430 File Offset: 0x00433630
		public void method_7()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.weight <= 0f)
			{
				if (this.float_1 <= 0f)
				{
					return;
				}
				this.OnDisable();
			}
			this.float_1 = this.weight;
			if (this.bool_0)
			{
				return;
			}
			if (this.OnPreGrounder != null)
			{
				this.OnPreGrounder();
			}
			if (this.pelvis.localPosition != this.vector3_1)
			{
				this.vector3_0 = this.pelvis.localPosition;
			}
			else
			{
				this.pelvis.localPosition = this.vector3_0;
			}
			if (this.pelvis.localRotation != this.quaternion_2)
			{
				this.quaternion_0 = this.pelvis.localRotation;
			}
			else
			{
				this.pelvis.localRotation = this.quaternion_0;
			}
			if (this.head != null)
			{
				if (this.head.localRotation != this.quaternion_3)
				{
					this.quaternion_1 = this.head.localRotation;
				}
				else
				{
					this.head.localRotation = this.quaternion_1;
				}
			}
			for (int i = 0; i < this.gstruct147_0.Length; i++)
			{
				this.gstruct147_0[i].rotation = this.gstruct147_0[i].transform.rotation;
			}
			if (this.head != null)
			{
				this.quaternion_4 = this.head.rotation;
			}
			this.method_8();
			this.solver.Update();
			this.forelegSolver.Update();
			this.pelvis.position += this.solver.pelvis.IKOffset * this.weight;
			Vector3 fromDirection = this.lastSpineBone.position - this.pelvis.position;
			Vector3 toDirection = this.lastSpineBone.position + this.forelegSolver.root.up * Mathf.Clamp(this.forelegSolver.pelvis.heightOffset, float.NegativeInfinity, 0f) - this.solver.root.up * this.solver.pelvis.heightOffset - this.pelvis.position;
			Quaternion b = Quaternion.FromToRotation(fromDirection, toDirection);
			this.pelvis.rotation = Quaternion.Slerp(Quaternion.identity, b, this.weight) * this.pelvis.rotation;
			for (int j = 0; j < this.gstruct147_0.Length; j++)
			{
				this.method_9(this.gstruct147_0[j], (j < 2) ? this.maxLegOffset : this.maxForeLegOffset);
			}
			this.bool_0 = true;
			this.int_0 = 0;
			if (this.OnPostGrounder != null)
			{
				this.OnPostGrounder();
			}
		}

		// Token: 0x06006C24 RID: 27684 RVA: 0x0043571C File Offset: 0x0043391C
		public void method_8()
		{
			Vector3 a = Vector3.zero;
			for (int i = 0; i < this.forelegSolver.legs.Length; i++)
			{
				a += this.forelegSolver.legs[i].transform.position;
			}
			a /= (float)this.forelegs.Length;
			Vector3 vector = a - base.transform.position;
			Vector3 up = base.transform.up;
			Vector3 vector2 = vector;
			Vector3.OrthoNormalize(ref up, ref vector2);
			this.transform_0.position = base.transform.position + vector2.normalized * vector.magnitude;
		}

		// Token: 0x06006C25 RID: 27685 RVA: 0x004357D4 File Offset: 0x004339D4
		public void method_9(GrounderQuadruped.GStruct147 foot, float maxOffset)
		{
			Vector3 vector = foot.leg.IKPosition - foot.transform.position;
			foot.solver.IKPosition = foot.transform.position + Vector3.ClampMagnitude(vector, maxOffset);
			foot.solver.IKPositionWeight = this.weight;
		}

		// Token: 0x06006C26 RID: 27686 RVA: 0x00435830 File Offset: 0x00433A30
		public void method_10()
		{
			if (this.weight <= 0f)
			{
				return;
			}
			if (!base.enabled)
			{
				return;
			}
			this.int_0++;
			if (this.int_0 < this.gstruct147_0.Length)
			{
				return;
			}
			for (int i = 0; i < this.gstruct147_0.Length; i++)
			{
				this.gstruct147_0[i].transform.rotation = Quaternion.Slerp(Quaternion.identity, this.gstruct147_0[i].leg.rotationOffset, this.weight) * this.gstruct147_0[i].rotation;
			}
			if (this.head != null)
			{
				this.head.rotation = Quaternion.Lerp(this.head.rotation, this.quaternion_4, this.maintainHeadRotationWeight * this.weight);
			}
			this.vector3_1 = this.pelvis.localPosition;
			this.quaternion_2 = this.pelvis.localRotation;
			if (this.head != null)
			{
				this.quaternion_3 = this.head.localRotation;
			}
		}

		// Token: 0x06006C27 RID: 27687 RVA: 0x001C033A File Offset: 0x001BE53A
		public void OnDestroy()
		{
			if (this.initiated)
			{
				this.method_11(this.legs);
				this.method_11(this.forelegs);
			}
		}

		// Token: 0x06006C28 RID: 27688 RVA: 0x00435958 File Offset: 0x00433B58
		public void method_11(IK[] ikComponents)
		{
			foreach (IK ik in ikComponents)
			{
				if (ik != null)
				{
					IKSolver iksolver = ik.GetIKSolver();
					iksolver.OnPreUpdate = (IKSolver.GDelegate47)Delegate.Remove(iksolver.OnPreUpdate, new IKSolver.GDelegate47(this.method_7));
					IKSolver iksolver2 = ik.GetIKSolver();
					iksolver2.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Remove(iksolver2.OnPostUpdate, new IKSolver.GDelegate47(this.method_10));
				}
			}
		}

		// Token: 0x04005ECF RID: 24271
		[Tooltip("The Grounding solver for the forelegs.")]
		public Grounding forelegSolver = new Grounding();

		// Token: 0x04005ED0 RID: 24272
		[Tooltip("The weight of rotating the character root to the ground angle (range: 0 - 1).")]
		[Range(0f, 1f)]
		public float rootRotationWeight = 0.5f;

		// Token: 0x04005ED1 RID: 24273
		[Tooltip("The maximum angle of rotating the quadruped downwards (going downhill, range: -90 - 0).")]
		[Range(-90f, 0f)]
		public float minRootRotation = -25f;

		// Token: 0x04005ED2 RID: 24274
		[Tooltip("The maximum angle of rotating the quadruped upwards (going uphill, range: 0 - 90).")]
		[Range(0f, 90f)]
		public float maxRootRotation = 45f;

		// Token: 0x04005ED3 RID: 24275
		[Tooltip("The speed of interpolating the character root rotation (range: 0 - inf).")]
		public float rootRotationSpeed = 5f;

		// Token: 0x04005ED4 RID: 24276
		[Tooltip("The maximum IK offset for the legs (range: 0 - inf).")]
		public float maxLegOffset = 0.5f;

		// Token: 0x04005ED5 RID: 24277
		[Tooltip("The maximum IK offset for the forelegs (range: 0 - inf).")]
		public float maxForeLegOffset = 0.5f;

		// Token: 0x04005ED6 RID: 24278
		[Tooltip("The weight of maintaining the head's rotation as it was before solving the Grounding (range: 0 - 1).")]
		[Range(0f, 1f)]
		public float maintainHeadRotationWeight = 0.5f;

		// Token: 0x04005ED7 RID: 24279
		[Tooltip("The root Transform of the character, with the rigidbody and the collider.")]
		public Transform characterRoot;

		// Token: 0x04005ED8 RID: 24280
		[Tooltip("The pelvis transform. Common ancestor of both legs and the spine.")]
		public Transform pelvis;

		// Token: 0x04005ED9 RID: 24281
		[Tooltip("The last bone in the spine that is the common parent for both forelegs.")]
		public Transform lastSpineBone;

		// Token: 0x04005EDA RID: 24282
		[Tooltip("The head (optional, if you intend to maintain it's rotation).")]
		public Transform head;

		// Token: 0x04005EDB RID: 24283
		public IK[] legs;

		// Token: 0x04005EDC RID: 24284
		public IK[] forelegs;

		// Token: 0x04005EDD RID: 24285
		[HideInInspector]
		public Vector3 gravity = Vector3.down;

		// Token: 0x04005EDE RID: 24286
		private GrounderQuadruped.GStruct147[] gstruct147_0 = new GrounderQuadruped.GStruct147[0];

		// Token: 0x04005EDF RID: 24287
		private Vector3 vector3_0;

		// Token: 0x04005EE0 RID: 24288
		private Quaternion quaternion_0;

		// Token: 0x04005EE1 RID: 24289
		private Quaternion quaternion_1;

		// Token: 0x04005EE2 RID: 24290
		private Vector3 vector3_1;

		// Token: 0x04005EE3 RID: 24291
		private Quaternion quaternion_2;

		// Token: 0x04005EE4 RID: 24292
		private Quaternion quaternion_3;

		// Token: 0x04005EE5 RID: 24293
		private int int_0;

		// Token: 0x04005EE6 RID: 24294
		private bool bool_0;

		// Token: 0x04005EE7 RID: 24295
		private float float_0;

		// Token: 0x04005EE8 RID: 24296
		private Transform transform_0;

		// Token: 0x04005EE9 RID: 24297
		private Quaternion quaternion_4;

		// Token: 0x04005EEA RID: 24298
		private float float_1;

		// Token: 0x020027A3 RID: 10147
		public struct GStruct147
		{
			// Token: 0x06011D05 RID: 72965 RVA: 0x0023975A File Offset: 0x0023795A
			public GStruct147(IKSolver solver, Transform transform)
			{
				this.solver = solver;
				this.transform = transform;
				this.leg = null;
				this.rotation = transform.rotation;
			}

			// Token: 0x0400E5E5 RID: 58853
			public IKSolver solver;

			// Token: 0x0400E5E6 RID: 58854
			public Transform transform;

			// Token: 0x0400E5E7 RID: 58855
			public Quaternion rotation;

			// Token: 0x0400E5E8 RID: 58856
			public Grounding.Leg leg;
		}
	}
}
