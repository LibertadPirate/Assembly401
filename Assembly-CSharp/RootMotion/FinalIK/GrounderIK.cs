using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DBC RID: 3516
	[HelpURL("http://www.root-motion.com/finalikdox/html/page11.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Grounder/Grounder IK")]
	public class GrounderIK : Grounder
	{
		// Token: 0x06006C0C RID: 27660 RVA: 0x001C02AF File Offset: 0x001BE4AF
		[ContextMenu("User Manual")]
		public override void OpenUserManual()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page11.html");
		}

		// Token: 0x06006C0D RID: 27661 RVA: 0x001C02BB File Offset: 0x001BE4BB
		[ContextMenu("Scrpt Reference")]
		public override void OpenScriptReference()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_grounder_i_k.html");
		}

		// Token: 0x06006C0E RID: 27662 RVA: 0x001C02C7 File Offset: 0x001BE4C7
		public override void ResetPosition()
		{
			this.solver.Reset();
		}

		// Token: 0x06006C0F RID: 27663 RVA: 0x00434840 File Offset: 0x00432A40
		public bool method_2()
		{
			if (this.pelvis == null)
			{
				return false;
			}
			if (this.legs.Length == 0)
			{
				return false;
			}
			foreach (IK ik in this.legs)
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

		// Token: 0x06006C10 RID: 27664 RVA: 0x004348CC File Offset: 0x00432ACC
		public void OnDisable()
		{
			if (!this.initiated)
			{
				return;
			}
			for (int i = 0; i < this.legs.Length; i++)
			{
				if (this.legs[i] != null)
				{
					this.legs[i].GetIKSolver().IKPositionWeight = 0f;
				}
			}
		}

		// Token: 0x06006C11 RID: 27665 RVA: 0x0043491C File Offset: 0x00432B1C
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
				this.rootRotationWeight = Mathf.Clamp(this.rootRotationWeight, 0f, 1f);
				this.rootRotationSpeed = Mathf.Clamp(this.rootRotationSpeed, 0f, this.rootRotationSpeed);
				if (this.characterRoot != null && this.rootRotationSpeed > 0f && this.rootRotationWeight > 0f)
				{
					Vector3 vector = this.solver.GetLegsPlaneNormal();
					if (this.rootRotationWeight < 1f)
					{
						vector = Vector3.Slerp(Vector3.up, vector, this.rootRotationWeight);
					}
					Quaternion b = Quaternion.RotateTowards(Quaternion.FromToRotation(base.transform.up, Vector3.up) * this.characterRoot.rotation, Quaternion.FromToRotation(base.transform.up, vector) * this.characterRoot.rotation, this.maxRootRotationAngle);
					this.characterRoot.rotation = Quaternion.Lerp(this.characterRoot.rotation, b, Time.deltaTime * this.rootRotationSpeed);
				}
				return;
			}
			if (!this.method_2())
			{
				return;
			}
			this.method_3();
		}

		// Token: 0x06006C12 RID: 27666 RVA: 0x00434A84 File Offset: 0x00432C84
		public void method_3()
		{
			this.transform_0 = new Transform[this.legs.Length];
			this.quaternion_0 = new Quaternion[this.legs.Length];
			for (int i = 0; i < this.transform_0.Length; i++)
			{
				this.quaternion_0[i] = Quaternion.identity;
			}
			for (int j = 0; j < this.legs.Length; j++)
			{
				IKSolver.Point[] points = this.legs[j].GetIKSolver().GetPoints();
				this.transform_0[j] = points[points.Length - 1].transform;
				IKSolver iksolver = this.legs[j].GetIKSolver();
				iksolver.OnPreUpdate = (IKSolver.GDelegate47)Delegate.Combine(iksolver.OnPreUpdate, new IKSolver.GDelegate47(this.method_4));
				IKSolver iksolver2 = this.legs[j].GetIKSolver();
				iksolver2.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Combine(iksolver2.OnPostUpdate, new IKSolver.GDelegate47(this.method_6));
			}
			this.vector3_0 = this.pelvis.localPosition;
			this.solver.Initiate(base.transform, this.transform_0);
			this.initiated = true;
		}

		// Token: 0x06006C13 RID: 27667 RVA: 0x00434BA8 File Offset: 0x00432DA8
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
			this.solver.Update();
			for (int i = 0; i < this.legs.Length; i++)
			{
				this.method_5(i);
			}
			this.pelvis.position += this.solver.pelvis.IKOffset * this.weight;
			this.bool_0 = true;
			this.int_0 = 0;
			if (this.OnPostGrounder != null)
			{
				this.OnPostGrounder();
			}
		}

		// Token: 0x06006C14 RID: 27668 RVA: 0x00434CBC File Offset: 0x00432EBC
		public void method_5(int index)
		{
			this.quaternion_0[index] = this.transform_0[index].rotation;
			this.legs[index].GetIKSolver().IKPosition = this.solver.legs[index].IKPosition;
			this.legs[index].GetIKSolver().IKPositionWeight = this.weight;
		}

		// Token: 0x06006C15 RID: 27669 RVA: 0x00434D20 File Offset: 0x00432F20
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
			this.int_0++;
			if (this.int_0 < this.transform_0.Length)
			{
				return;
			}
			for (int i = 0; i < this.transform_0.Length; i++)
			{
				this.transform_0[i].rotation = Quaternion.Slerp(Quaternion.identity, this.solver.legs[i].rotationOffset, this.weight) * this.quaternion_0[i];
			}
			this.vector3_1 = this.pelvis.localPosition;
		}

		// Token: 0x06006C16 RID: 27670 RVA: 0x00434DC8 File Offset: 0x00432FC8
		public void OnDestroy()
		{
			if (this.initiated)
			{
				foreach (IK ik in this.legs)
				{
					if (ik != null)
					{
						IKSolver iksolver = ik.GetIKSolver();
						iksolver.OnPreUpdate = (IKSolver.GDelegate47)Delegate.Remove(iksolver.OnPreUpdate, new IKSolver.GDelegate47(this.method_4));
						IKSolver iksolver2 = ik.GetIKSolver();
						iksolver2.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Remove(iksolver2.OnPostUpdate, new IKSolver.GDelegate47(this.method_6));
					}
				}
			}
		}

		// Token: 0x04005EC2 RID: 24258
		public IK[] legs;

		// Token: 0x04005EC3 RID: 24259
		[Tooltip("The pelvis transform. Common ancestor of all the legs.")]
		public Transform pelvis;

		// Token: 0x04005EC4 RID: 24260
		[Tooltip("The root Transform of the character, with the rigidbody and the collider.")]
		public Transform characterRoot;

		// Token: 0x04005EC5 RID: 24261
		[Tooltip("The weight of rotating the character root to the ground normal (range: 0 - 1).")]
		[Range(0f, 1f)]
		public float rootRotationWeight;

		// Token: 0x04005EC6 RID: 24262
		[Tooltip("The speed of rotating the character root to the ground normal (range: 0 - inf).")]
		public float rootRotationSpeed = 5f;

		// Token: 0x04005EC7 RID: 24263
		[Tooltip("The maximum angle of root rotation (range: 0 - 90).")]
		public float maxRootRotationAngle = 45f;

		// Token: 0x04005EC8 RID: 24264
		private Transform[] transform_0 = new Transform[0];

		// Token: 0x04005EC9 RID: 24265
		private Quaternion[] quaternion_0 = new Quaternion[0];

		// Token: 0x04005ECA RID: 24266
		private Vector3 vector3_0;

		// Token: 0x04005ECB RID: 24267
		private Vector3 vector3_1;

		// Token: 0x04005ECC RID: 24268
		private int int_0;

		// Token: 0x04005ECD RID: 24269
		private bool bool_0;

		// Token: 0x04005ECE RID: 24270
		private float float_0;
	}
}
