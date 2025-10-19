using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DCB RID: 3531
	public class FBBIKHeadEffector : MonoBehaviour
	{
		// Token: 0x06006C8D RID: 27789 RVA: 0x00436700 File Offset: 0x00434900
		public void Awake()
		{
			IKSolverFullBodyBiped solver = this.ik.solver;
			solver.OnPreRead = (IKSolver.GDelegate47)Delegate.Combine(solver.OnPreRead, new IKSolver.GDelegate47(this.method_2));
			IKSolverFullBodyBiped solver2 = this.ik.solver;
			solver2.OnPreIteration = (IKSolver.GDelegate48)Delegate.Combine(solver2.OnPreIteration, new IKSolver.GDelegate48(this.method_5));
			IKSolverFullBodyBiped solver3 = this.ik.solver;
			solver3.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Combine(solver3.OnPostUpdate, new IKSolver.GDelegate47(this.method_6));
			IKSolverFullBodyBiped solver4 = this.ik.solver;
			solver4.OnStoreDefaultLocalState = (IKSolver.GDelegate47)Delegate.Combine(solver4.OnStoreDefaultLocalState, new IKSolver.GDelegate47(this.method_0));
			IKSolverFullBodyBiped solver5 = this.ik.solver;
			solver5.OnFixTransforms = (IKSolver.GDelegate47)Delegate.Combine(solver5.OnFixTransforms, new IKSolver.GDelegate47(this.method_1));
			this.quaternion_1 = Quaternion.Inverse(this.ik.references.root.rotation) * this.ik.references.head.rotation;
		}

		// Token: 0x06006C8E RID: 27790 RVA: 0x00436824 File Offset: 0x00434A24
		public void method_0()
		{
			foreach (FBBIKHeadEffector.BendBone bendBone in this.bendBones)
			{
				if (bendBone != null)
				{
					bendBone.StoreDefaultLocalState();
				}
			}
			this.quaternion_2 = new Quaternion[this.CCDBones.Length];
			for (int j = 0; j < this.CCDBones.Length; j++)
			{
				if (this.CCDBones[j] != null)
				{
					this.quaternion_2[j] = this.CCDBones[j].localRotation;
				}
			}
			this.vector3_7 = this.ik.references.head.localPosition;
			this.quaternion_3 = this.ik.references.head.localRotation;
			this.vector3_8 = new Vector3[this.stretchBones.Length];
			this.quaternion_4 = new Quaternion[this.stretchBones.Length];
			for (int k = 0; k < this.stretchBones.Length; k++)
			{
				if (this.stretchBones[k] != null)
				{
					this.vector3_8[k] = this.stretchBones[k].localPosition;
					this.quaternion_4[k] = this.stretchBones[k].localRotation;
				}
			}
			this.vector3_9 = new Vector3[this.chestBones.Length];
			this.quaternion_5 = new Quaternion[this.chestBones.Length];
			for (int l = 0; l < this.chestBones.Length; l++)
			{
				if (this.chestBones[l] != null)
				{
					this.vector3_9[l] = this.chestBones[l].localPosition;
					this.quaternion_5[l] = this.chestBones[l].localRotation;
				}
			}
			this.int_0 = this.bendBones.Length;
			this.int_1 = this.CCDBones.Length;
			this.int_2 = this.stretchBones.Length;
			this.int_3 = this.chestBones.Length;
		}

		// Token: 0x06006C8F RID: 27791 RVA: 0x00436A18 File Offset: 0x00434C18
		public void method_1()
		{
			if (!this.ik.enabled)
			{
				return;
			}
			foreach (FBBIKHeadEffector.BendBone bendBone in this.bendBones)
			{
				if (bendBone != null)
				{
					bendBone.FixTransforms();
				}
			}
			for (int j = 0; j < this.CCDBones.Length; j++)
			{
				if (this.CCDBones[j] != null)
				{
					this.CCDBones[j].localRotation = this.quaternion_2[j];
				}
			}
			this.ik.references.head.localPosition = this.vector3_7;
			this.ik.references.head.localRotation = this.quaternion_3;
			for (int k = 0; k < this.stretchBones.Length; k++)
			{
				if (this.stretchBones[k] != null)
				{
					this.stretchBones[k].localPosition = this.vector3_8[k];
					this.stretchBones[k].localRotation = this.quaternion_4[k];
				}
			}
			for (int l = 0; l < this.chestBones.Length; l++)
			{
				if (this.chestBones[l] != null)
				{
					this.chestBones[l].localPosition = this.vector3_9[l];
					this.chestBones[l].localRotation = this.quaternion_5[l];
				}
			}
		}

		// Token: 0x06006C90 RID: 27792 RVA: 0x00436B84 File Offset: 0x00434D84
		public void method_2()
		{
			if (!base.enabled)
			{
				return;
			}
			if (!this.ik.enabled)
			{
				return;
			}
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			if (this.ik.solver.iterations == 0)
			{
				return;
			}
			if (this.int_0 != this.bendBones.Length || this.int_1 != this.CCDBones.Length || this.int_2 != this.stretchBones.Length || this.int_3 != this.chestBones.Length)
			{
				this.method_0();
			}
			this.method_7();
			this.method_3();
			this.method_4();
			this.vector3_0 = base.transform.position - this.ik.references.head.position;
			this.float_0 = Vector3.Distance(this.ik.references.leftUpperArm.position, this.ik.references.rightUpperArm.position);
			this.float_1 = Vector3.Distance(this.ik.references.head.position, this.ik.references.leftUpperArm.position);
			this.float_2 = Vector3.Distance(this.ik.references.head.position, this.ik.references.rightUpperArm.position);
			this.vector3_1 = this.ik.solver.rootNode.position - this.ik.references.head.position;
			this.vector3_3 = this.ik.references.leftThigh.position - this.ik.references.head.position;
			this.vector3_4 = this.ik.references.rightThigh.position - this.ik.references.head.position;
			this.vector3_5 = this.ik.references.leftUpperArm.position + this.vector3_0 * this.bodyWeight;
			this.vector3_6 = this.ik.references.rightUpperArm.position + this.vector3_0 * this.bodyWeight;
			this.quaternion_0 = Quaternion.LookRotation(this.ik.references.head.position - this.ik.references.leftUpperArm.position, this.ik.references.rightUpperArm.position - this.ik.references.leftUpperArm.position);
			if (this.OnPostHeadEffectorFK != null)
			{
				this.OnPostHeadEffectorFK();
			}
		}

		// Token: 0x06006C91 RID: 27793 RVA: 0x00436E68 File Offset: 0x00435068
		public void method_3()
		{
			float num = this.bendWeight * this.ik.solver.IKPositionWeight;
			if (num <= 0f)
			{
				return;
			}
			if (this.bendBones.Length == 0)
			{
				return;
			}
			Quaternion quaternion = base.transform.rotation * Quaternion.Inverse(this.ik.references.root.rotation * this.quaternion_1);
			quaternion = GClass1463.ClampRotation(quaternion, this.bodyClampWeight, 2);
			float num2 = 1f / (float)this.bendBones.Length;
			for (int i = 0; i < this.bendBones.Length; i++)
			{
				if (this.bendBones[i].transform != null)
				{
					this.bendBones[i].transform.rotation = Quaternion.Lerp(Quaternion.identity, quaternion, num2 * this.bendBones[i].weight * num) * this.bendBones[i].transform.rotation;
				}
			}
		}

		// Token: 0x06006C92 RID: 27794 RVA: 0x00436F64 File Offset: 0x00435164
		public void method_4()
		{
			float num = this.CCDWeight * this.ik.solver.IKPositionWeight;
			if (num <= 0f)
			{
				return;
			}
			for (int i = this.CCDBones.Length - 1; i > -1; i--)
			{
				Quaternion quaternion = Quaternion.FromToRotation(this.ik.references.head.position - this.CCDBones[i].position, base.transform.position - this.CCDBones[i].position) * this.CCDBones[i].rotation;
				float num2 = Mathf.Lerp((float)((this.CCDBones.Length - i) / this.CCDBones.Length), 1f, this.roll);
				float num3 = Quaternion.Angle(Quaternion.identity, quaternion);
				num3 = Mathf.Lerp(0f, num3, (this.damper - num3) / this.damper);
				this.CCDBones[i].rotation = Quaternion.RotateTowards(this.CCDBones[i].rotation, quaternion, num3 * num * num2);
			}
		}

		// Token: 0x06006C93 RID: 27795 RVA: 0x00437080 File Offset: 0x00435280
		public void method_5(int iteration)
		{
			if (!base.enabled)
			{
				return;
			}
			if (!this.ik.enabled)
			{
				return;
			}
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			if (this.ik.solver.iterations == 0)
			{
				return;
			}
			this.vector3_5 = base.transform.position + (this.vector3_5 - base.transform.position).normalized * this.float_1;
			this.vector3_6 = base.transform.position + (this.vector3_6 - base.transform.position).normalized * this.float_2;
			this.method_10(ref this.vector3_5, ref this.vector3_6, this.float_0);
			this.method_9(this.ik.solver.leftShoulderEffector, this.vector3_5, this.positionWeight * this.ik.solver.IKPositionWeight, this.ik.solver.leftShoulderEffector.positionOffset);
			this.method_9(this.ik.solver.rightShoulderEffector, this.vector3_6, this.positionWeight * this.ik.solver.IKPositionWeight, this.ik.solver.rightShoulderEffector.positionOffset);
			Quaternion to = Quaternion.LookRotation(base.transform.position - this.vector3_5, this.vector3_6 - this.vector3_5);
			Quaternion quaternion = GClass1463.FromToRotation(this.quaternion_0, to);
			Vector3 b = quaternion * this.vector3_1;
			this.method_9(this.ik.solver.bodyEffector, base.transform.position + b, this.positionWeight * this.ik.solver.IKPositionWeight, this.ik.solver.bodyEffector.positionOffset - this.ik.solver.pullBodyOffset);
			Quaternion rotation = Quaternion.Lerp(Quaternion.identity, quaternion, this.thighWeight);
			Vector3 b2 = rotation * this.vector3_3;
			Vector3 b3 = rotation * this.vector3_4;
			this.method_9(this.ik.solver.leftThighEffector, base.transform.position + b2, this.positionWeight * this.ik.solver.IKPositionWeight, this.ik.solver.bodyEffector.positionOffset - this.ik.solver.pullBodyOffset + this.ik.solver.leftThighEffector.positionOffset);
			this.method_9(this.ik.solver.rightThighEffector, base.transform.position + b3, this.positionWeight * this.ik.solver.IKPositionWeight, this.ik.solver.bodyEffector.positionOffset - this.ik.solver.pullBodyOffset + this.ik.solver.rightThighEffector.positionOffset);
		}

		// Token: 0x06006C94 RID: 27796 RVA: 0x004373CC File Offset: 0x004355CC
		public void method_6()
		{
			if (!base.enabled)
			{
				return;
			}
			if (!this.ik.enabled)
			{
				return;
			}
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			this.method_8();
			Quaternion quaternion = GClass1463.FromToRotation(this.ik.references.head.rotation, base.transform.rotation);
			quaternion = GClass1463.ClampRotation(quaternion, this.headClampWeight, 2);
			this.ik.references.head.rotation = Quaternion.Lerp(Quaternion.identity, quaternion, this.rotationWeight * this.ik.solver.IKPositionWeight) * this.ik.references.head.rotation;
		}

		// Token: 0x06006C95 RID: 27797 RVA: 0x0043748C File Offset: 0x0043568C
		public void method_7()
		{
			float num = this.chestDirectionWeight * this.ik.solver.IKPositionWeight;
			if (num <= 0f)
			{
				return;
			}
			bool flag = false;
			this.chestDirection = GClass1464.ClampDirection(this.chestDirection, this.ik.references.root.forward, 0.45f, 2, out flag);
			if (this.chestDirection == Vector3.zero)
			{
				return;
			}
			Quaternion quaternion = Quaternion.FromToRotation(this.ik.references.root.forward, this.chestDirection);
			quaternion = Quaternion.Lerp(Quaternion.identity, quaternion, num * (1f / (float)this.chestBones.Length));
			foreach (Transform transform in this.chestBones)
			{
				transform.rotation = quaternion * transform.rotation;
			}
		}

		// Token: 0x06006C96 RID: 27798 RVA: 0x00437570 File Offset: 0x00435770
		public void method_8()
		{
			float num = this.postStretchWeight * this.ik.solver.IKPositionWeight;
			if (num > 0f)
			{
				Vector3 a = Vector3.ClampMagnitude(base.transform.position - this.ik.references.head.position, this.maxStretch);
				a *= num;
				this.stretchDamper = Mathf.Max(this.stretchDamper, 0f);
				if (this.stretchDamper > 0f)
				{
					a /= (1f + a.magnitude) * (1f + this.stretchDamper);
				}
				for (int i = 0; i < this.stretchBones.Length; i++)
				{
					if (this.stretchBones[i] != null)
					{
						this.stretchBones[i].position += a / (float)this.stretchBones.Length;
					}
				}
			}
			if (this.fixHead && this.ik.solver.IKPositionWeight > 0f)
			{
				this.ik.references.head.position = base.transform.position;
			}
		}

		// Token: 0x06006C97 RID: 27799 RVA: 0x001C081A File Offset: 0x001BEA1A
		public void method_9(IKEffector effector, Vector3 position, float weight, Vector3 offset)
		{
			effector.GetNode(this.ik.solver).solverPosition = Vector3.Lerp(effector.GetNode(this.ik.solver).solverPosition, position + offset, weight);
		}

		// Token: 0x06006C98 RID: 27800 RVA: 0x004376A8 File Offset: 0x004358A8
		public void method_10(ref Vector3 pos1, ref Vector3 pos2, float nominalDistance)
		{
			Vector3 a = pos2 - pos1;
			float magnitude = a.magnitude;
			if (magnitude == nominalDistance)
			{
				return;
			}
			if (magnitude == 0f)
			{
				return;
			}
			float num = 1f;
			num *= 1f - nominalDistance / magnitude;
			Vector3 b = a * num * 0.5f;
			pos1 += b;
			pos2 -= b;
		}

		// Token: 0x06006C99 RID: 27801 RVA: 0x00437728 File Offset: 0x00435928
		public void OnDestroy()
		{
			if (this.ik != null)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPreRead = (IKSolver.GDelegate47)Delegate.Remove(solver.OnPreRead, new IKSolver.GDelegate47(this.method_2));
				IKSolverFullBodyBiped solver2 = this.ik.solver;
				solver2.OnPreIteration = (IKSolver.GDelegate48)Delegate.Remove(solver2.OnPreIteration, new IKSolver.GDelegate48(this.method_5));
				IKSolverFullBodyBiped solver3 = this.ik.solver;
				solver3.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Remove(solver3.OnPostUpdate, new IKSolver.GDelegate47(this.method_6));
				IKSolverFullBodyBiped solver4 = this.ik.solver;
				solver4.OnStoreDefaultLocalState = (IKSolver.GDelegate47)Delegate.Remove(solver4.OnStoreDefaultLocalState, new IKSolver.GDelegate47(this.method_0));
				IKSolverFullBodyBiped solver5 = this.ik.solver;
				solver5.OnFixTransforms = (IKSolver.GDelegate47)Delegate.Remove(solver5.OnFixTransforms, new IKSolver.GDelegate47(this.method_1));
			}
		}

		// Token: 0x04005F17 RID: 24343
		[Tooltip("Reference to the FBBIK component.")]
		public FullBodyBipedIK ik;

		// Token: 0x04005F18 RID: 24344
		[GAttribute20("Position")]
		[Tooltip("Master weight for positioning the head.")]
		[Range(0f, 1f)]
		public float positionWeight = 1f;

		// Token: 0x04005F19 RID: 24345
		[Tooltip("The weight of moving the body along with the head")]
		[Range(0f, 1f)]
		public float bodyWeight = 0.8f;

		// Token: 0x04005F1A RID: 24346
		[Tooltip("The weight of moving the thighs along with the head")]
		[Range(0f, 1f)]
		public float thighWeight = 0.8f;

		// Token: 0x04005F1B RID: 24347
		[GAttribute20("Rotation")]
		[Tooltip("The weight of rotating the head bone after solving")]
		[Range(0f, 1f)]
		public float rotationWeight;

		// Token: 0x04005F1C RID: 24348
		[Tooltip("Clamping the rotation of the body")]
		[Range(0f, 1f)]
		public float bodyClampWeight = 0.5f;

		// Token: 0x04005F1D RID: 24349
		[Tooltip("Clamping the rotation of the head")]
		[Range(0f, 1f)]
		public float headClampWeight = 0.5f;

		// Token: 0x04005F1E RID: 24350
		[Tooltip("The master weight of bending/twisting the spine to the rotation of the head effector. This is similar to CCD, but uses the rotation of the head effector not the position.")]
		[Range(0f, 1f)]
		public float bendWeight = 1f;

		// Token: 0x04005F1F RID: 24351
		[Tooltip("The bones to use for bending.")]
		public FBBIKHeadEffector.BendBone[] bendBones = new FBBIKHeadEffector.BendBone[0];

		// Token: 0x04005F20 RID: 24352
		[GAttribute20("CCD")]
		[Tooltip("Optional. The master weight of the CCD (Cyclic Coordinate Descent) IK effect that bends the spine towards the head effector before FBBIK solves.")]
		[Range(0f, 1f)]
		public float CCDWeight = 1f;

		// Token: 0x04005F21 RID: 24353
		[Tooltip("The weight of rolling the bones in towards the target")]
		[Range(0f, 1f)]
		public float roll;

		// Token: 0x04005F22 RID: 24354
		[Tooltip("Smoothing the CCD effect.")]
		[Range(0f, 1000f)]
		public float damper = 500f;

		// Token: 0x04005F23 RID: 24355
		[Tooltip("Bones to use for the CCD pass. Assign spine and/or neck bones.")]
		public Transform[] CCDBones = new Transform[0];

		// Token: 0x04005F24 RID: 24356
		[GAttribute20("Stretching")]
		[Tooltip("Stretching the spine/neck to help reach the target. This is useful for making sure the head stays locked relative to the VR headset. NB! Stretching is done after FBBIK has solved so if you have the hand effectors pinned and spine bones included in the 'Stretch Bones', the hands might become offset from their target positions.")]
		[Range(0f, 1f)]
		public float postStretchWeight = 1f;

		// Token: 0x04005F25 RID: 24357
		[Tooltip("Stretch magnitude limit.")]
		public float maxStretch = 0.1f;

		// Token: 0x04005F26 RID: 24358
		[Tooltip("If > 0, dampers the stretching effect.")]
		public float stretchDamper;

		// Token: 0x04005F27 RID: 24359
		[Tooltip("If true, will fix head position to this Transform no matter what. Good for making sure the head will not budge away from the VR headset")]
		public bool fixHead;

		// Token: 0x04005F28 RID: 24360
		[Tooltip("Bones to use for stretching. The more bones you add, the less noticable the effect.")]
		public Transform[] stretchBones = new Transform[0];

		// Token: 0x04005F29 RID: 24361
		[GAttribute20("Chest Direction")]
		public Vector3 chestDirection = Vector3.forward;

		// Token: 0x04005F2A RID: 24362
		[Range(0f, 1f)]
		public float chestDirectionWeight = 1f;

		// Token: 0x04005F2B RID: 24363
		public Transform[] chestBones;

		// Token: 0x04005F2C RID: 24364
		public IKSolver.GDelegate47 OnPostHeadEffectorFK;

		// Token: 0x04005F2D RID: 24365
		private Vector3 vector3_0;

		// Token: 0x04005F2E RID: 24366
		private Vector3 vector3_1;

		// Token: 0x04005F2F RID: 24367
		private Vector3 vector3_2;

		// Token: 0x04005F30 RID: 24368
		private Vector3 vector3_3;

		// Token: 0x04005F31 RID: 24369
		private Vector3 vector3_4;

		// Token: 0x04005F32 RID: 24370
		private Vector3 vector3_5;

		// Token: 0x04005F33 RID: 24371
		private Vector3 vector3_6;

		// Token: 0x04005F34 RID: 24372
		private float float_0;

		// Token: 0x04005F35 RID: 24373
		private float float_1;

		// Token: 0x04005F36 RID: 24374
		private float float_2;

		// Token: 0x04005F37 RID: 24375
		private Quaternion quaternion_0;

		// Token: 0x04005F38 RID: 24376
		private Quaternion quaternion_1;

		// Token: 0x04005F39 RID: 24377
		private Quaternion[] quaternion_2 = new Quaternion[0];

		// Token: 0x04005F3A RID: 24378
		private Vector3 vector3_7;

		// Token: 0x04005F3B RID: 24379
		private Quaternion quaternion_3;

		// Token: 0x04005F3C RID: 24380
		private Vector3[] vector3_8 = new Vector3[0];

		// Token: 0x04005F3D RID: 24381
		private Quaternion[] quaternion_4 = new Quaternion[0];

		// Token: 0x04005F3E RID: 24382
		private Vector3[] vector3_9 = new Vector3[0];

		// Token: 0x04005F3F RID: 24383
		private Quaternion[] quaternion_5 = new Quaternion[0];

		// Token: 0x04005F40 RID: 24384
		private int int_0;

		// Token: 0x04005F41 RID: 24385
		private int int_1;

		// Token: 0x04005F42 RID: 24386
		private int int_2;

		// Token: 0x04005F43 RID: 24387
		private int int_3;

		// Token: 0x020027A7 RID: 10151
		[Serializable]
		public class BendBone
		{
			// Token: 0x06011D2E RID: 73006 RVA: 0x002399C9 File Offset: 0x00237BC9
			public BendBone()
			{
			}

			// Token: 0x06011D2F RID: 73007 RVA: 0x002399E7 File Offset: 0x00237BE7
			public BendBone(Transform transform, float weight)
			{
				this.transform = transform;
				this.weight = weight;
			}

			// Token: 0x06011D30 RID: 73008 RVA: 0x00239A13 File Offset: 0x00237C13
			public void StoreDefaultLocalState()
			{
				this.DefaultLocalRotation = this.transform.localRotation;
			}

			// Token: 0x06011D31 RID: 73009 RVA: 0x00239A26 File Offset: 0x00237C26
			public void FixTransforms()
			{
				this.transform.localRotation = this.DefaultLocalRotation;
			}

			// Token: 0x0400E604 RID: 58884
			[Tooltip("Assign spine and/or neck bones.")]
			public Transform transform;

			// Token: 0x0400E605 RID: 58885
			[Tooltip("The weight of rotating this bone.")]
			[Range(0f, 1f)]
			public float weight = 0.5f;

			// Token: 0x0400E606 RID: 58886
			[NonSerialized]
			public Quaternion DefaultLocalRotation = Quaternion.identity;
		}
	}
}
