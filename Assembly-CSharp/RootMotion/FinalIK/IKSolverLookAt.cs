using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DDE RID: 3550
	[Serializable]
	public class IKSolverLookAt : IKSolver
	{
		// Token: 0x06006D98 RID: 28056 RVA: 0x001C11BF File Offset: 0x001BF3BF
		public void SetLookAtWeight(float weight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
		}

		// Token: 0x06006D99 RID: 28057 RVA: 0x001C11D7 File Offset: 0x001BF3D7
		public void SetLookAtWeight(float weight, float bodyWeight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
			this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
		}

		// Token: 0x06006D9A RID: 28058 RVA: 0x0043EB44 File Offset: 0x0043CD44
		public void SetLookAtWeight(float weight, float bodyWeight, float headWeight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
			this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
			this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
		}

		// Token: 0x06006D9B RID: 28059 RVA: 0x0043EB94 File Offset: 0x0043CD94
		public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
			this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
			this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
			this.eyesWeight = Mathf.Clamp(eyesWeight, 0f, 1f);
		}

		// Token: 0x06006D9C RID: 28060 RVA: 0x0043EBFC File Offset: 0x0043CDFC
		public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
			this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
			this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
			this.eyesWeight = Mathf.Clamp(eyesWeight, 0f, 1f);
			this.clampWeight = Mathf.Clamp(clampWeight, 0f, 1f);
			this.clampWeightHead = this.clampWeight;
			this.clampWeightEyes = this.clampWeight;
		}

		// Token: 0x06006D9D RID: 28061 RVA: 0x0043EC94 File Offset: 0x0043CE94
		public void SetLookAtWeight(float weight, float bodyWeight = 0f, float headWeight = 1f, float eyesWeight = 0.5f, float clampWeight = 0.5f, float clampWeightHead = 0.5f, float clampWeightEyes = 0.3f)
		{
			this.IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
			this.bodyWeight = Mathf.Clamp(bodyWeight, 0f, 1f);
			this.headWeight = Mathf.Clamp(headWeight, 0f, 1f);
			this.eyesWeight = Mathf.Clamp(eyesWeight, 0f, 1f);
			this.clampWeight = Mathf.Clamp(clampWeight, 0f, 1f);
			this.clampWeightHead = Mathf.Clamp(clampWeightHead, 0f, 1f);
			this.clampWeightEyes = Mathf.Clamp(clampWeightEyes, 0f, 1f);
		}

		// Token: 0x06006D9E RID: 28062 RVA: 0x0043ED40 File Offset: 0x0043CF40
		public override void StoreDefaultLocalState()
		{
			for (int i = 0; i < this.spine.Length; i++)
			{
				this.spine[i].StoreDefaultLocalState();
			}
			for (int j = 0; j < this.eyes.Length; j++)
			{
				this.eyes[j].StoreDefaultLocalState();
			}
			if (this.head != null && this.head.transform != null)
			{
				this.head.StoreDefaultLocalState();
			}
		}

		// Token: 0x06006D9F RID: 28063 RVA: 0x0043EDB4 File Offset: 0x0043CFB4
		public override void FixTransforms()
		{
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			for (int i = 0; i < this.spine.Length; i++)
			{
				this.spine[i].FixTransform();
			}
			for (int j = 0; j < this.eyes.Length; j++)
			{
				this.eyes[j].FixTransform();
			}
			if (this.head != null && this.head.transform != null)
			{
				this.head.FixTransform();
			}
		}

		// Token: 0x06006DA0 RID: 28064 RVA: 0x0043EE38 File Offset: 0x0043D038
		public override bool IsValid(ref string message)
		{
			if (!this.Boolean_0)
			{
				message = "IKSolverLookAt spine setup is invalid. Can't initiate solver.";
				return false;
			}
			if (!this.Boolean_2)
			{
				message = "IKSolverLookAt head transform is null. Can't initiate solver.";
				return false;
			}
			if (!this.Boolean_4)
			{
				message = "IKSolverLookAt eyes setup is invalid. Can't initiate solver.";
				return false;
			}
			if (this.Boolean_1 && this.Boolean_3 && this.Boolean_5)
			{
				message = "IKSolverLookAt eyes setup is invalid. Can't initiate solver.";
				return false;
			}
			IKSolver.Bone[] bones = this.spine;
			Transform transform = IKSolver.ContainsDuplicateBone(bones);
			if (transform != null)
			{
				message = transform.name + " is represented multiple times in a single IK chain. Can't initiate solver.";
				return false;
			}
			bones = this.eyes;
			Transform transform2 = IKSolver.ContainsDuplicateBone(bones);
			if (transform2 != null)
			{
				message = transform2.name + " is represented multiple times in a single IK chain. Can't initiate solver.";
				return false;
			}
			return true;
		}

		// Token: 0x06006DA1 RID: 28065 RVA: 0x0043EEF0 File Offset: 0x0043D0F0
		public override IKSolver.Point[] GetPoints()
		{
			IKSolver.Point[] array = new IKSolver.Point[this.spine.Length + this.eyes.Length + ((this.head.transform != null) ? 1 : 0)];
			for (int i = 0; i < this.spine.Length; i++)
			{
				array[i] = this.spine[i];
			}
			int num = 0;
			for (int j = this.spine.Length; j < array.Length; j++)
			{
				array[j] = this.eyes[num];
				num++;
			}
			if (this.head.transform != null)
			{
				array[array.Length - 1] = this.head;
			}
			return array;
		}

		// Token: 0x06006DA2 RID: 28066 RVA: 0x0043EF94 File Offset: 0x0043D194
		public override IKSolver.Point GetPoint(Transform transform)
		{
			foreach (IKSolverLookAt.LookAtBone lookAtBone in this.spine)
			{
				if (lookAtBone.transform == transform)
				{
					return lookAtBone;
				}
			}
			foreach (IKSolverLookAt.LookAtBone lookAtBone2 in this.eyes)
			{
				if (lookAtBone2.transform == transform)
				{
					return lookAtBone2;
				}
			}
			if (this.head.transform == transform)
			{
				return this.head;
			}
			return null;
		}

		// Token: 0x06006DA3 RID: 28067 RVA: 0x001C1205 File Offset: 0x001BF405
		public bool SetChain(Transform[] spine, Transform head, Transform[] eyes, Transform root)
		{
			this.method_4(spine, ref this.spine);
			this.head = new IKSolverLookAt.LookAtBone(head);
			this.method_4(eyes, ref this.eyes);
			base.Initiate(root);
			return base.initiated;
		}

		// Token: 0x06006DA4 RID: 28068 RVA: 0x0043F010 File Offset: 0x0043D210
		public override void OnInitiate()
		{
			if (this.FirstInitiation || !Application.isPlaying)
			{
				if (this.spine.Length != 0)
				{
					this.IKPosition = this.spine[this.spine.Length - 1].transform.position + this.root.forward * 3f;
				}
				else if (this.head.transform != null)
				{
					this.IKPosition = this.head.transform.position + this.root.forward * 3f;
				}
				else if (this.eyes.Length != 0 && this.eyes[0].transform != null)
				{
					this.IKPosition = this.eyes[0].transform.position + this.root.forward * 3f;
				}
			}
			IKSolverLookAt.LookAtBone[] array = this.spine;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Initiate(this.root);
			}
			if (this.head != null)
			{
				this.head.Initiate(this.root);
			}
			array = this.eyes;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Initiate(this.root);
			}
			if (this.SpineForwards == null || this.SpineForwards.Length != this.spine.Length)
			{
				this.SpineForwards = new Vector3[this.spine.Length];
			}
			if (this.HeadForwards == null)
			{
				this.HeadForwards = new Vector3[1];
			}
			if (this.EyeForward == null)
			{
				this.EyeForward = new Vector3[1];
			}
		}

		// Token: 0x06006DA5 RID: 28069 RVA: 0x0043F1C4 File Offset: 0x0043D3C4
		public override void OnUpdate()
		{
			if (this.IKPositionWeight <= 0f)
			{
				return;
			}
			this.IKPositionWeight = Mathf.Clamp(this.IKPositionWeight, 0f, 1f);
			if (this.target != null)
			{
				this.IKPosition = this.target.position;
			}
			this.method_0();
			this.method_1();
			this.method_2();
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06006DA6 RID: 28070 RVA: 0x0043F22C File Offset: 0x0043D42C
		public bool Boolean_0
		{
			get
			{
				if (this.spine == null)
				{
					return false;
				}
				if (this.spine.Length == 0)
				{
					return true;
				}
				for (int i = 0; i < this.spine.Length; i++)
				{
					if (this.spine[i] == null || this.spine[i].transform == null)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06006DA7 RID: 28071 RVA: 0x001C123B File Offset: 0x001BF43B
		public bool Boolean_1
		{
			get
			{
				return this.spine.Length == 0;
			}
		}

		// Token: 0x06006DA8 RID: 28072 RVA: 0x0043F284 File Offset: 0x0043D484
		public void method_0()
		{
			if (this.bodyWeight <= 0f)
			{
				return;
			}
			if (this.Boolean_1)
			{
				return;
			}
			Vector3 normalized = (this.IKPosition - this.spine[this.spine.Length - 1].transform.position).normalized;
			this.method_3(ref this.SpineForwards, this.spine[0].forward, normalized, this.spine.Length, this.clampWeight);
			for (int i = 0; i < this.spine.Length; i++)
			{
				this.spine[i].LookAt(this.SpineForwards[i], this.bodyWeight * this.IKPositionWeight);
			}
		}

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06006DA9 RID: 28073 RVA: 0x001C1247 File Offset: 0x001BF447
		public bool Boolean_2
		{
			get
			{
				return this.head != null;
			}
		}

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06006DAA RID: 28074 RVA: 0x001C1254 File Offset: 0x001BF454
		public bool Boolean_3
		{
			get
			{
				return this.head.transform == null;
			}
		}

		// Token: 0x06006DAB RID: 28075 RVA: 0x0043F33C File Offset: 0x0043D53C
		public void method_1()
		{
			if (this.headWeight <= 0f)
			{
				return;
			}
			if (this.Boolean_3)
			{
				return;
			}
			Vector3 vector = (this.spine.Length == 0 || !(this.spine[this.spine.Length - 1].transform != null)) ? this.head.forward : this.spine[this.spine.Length - 1].forward;
			Vector3 normalized = Vector3.Lerp(vector, (this.IKPosition - this.head.transform.position).normalized, this.headWeight * this.IKPositionWeight).normalized;
			this.method_3(ref this.HeadForwards, vector, normalized, 1, this.clampWeightHead);
			this.head.LookAt(this.HeadForwards[0], this.headWeight * this.IKPositionWeight);
		}

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06006DAC RID: 28076 RVA: 0x0043F424 File Offset: 0x0043D624
		public bool Boolean_4
		{
			get
			{
				if (this.eyes == null)
				{
					return false;
				}
				if (this.eyes.Length == 0)
				{
					return true;
				}
				for (int i = 0; i < this.eyes.Length; i++)
				{
					if (this.eyes[i] == null || this.eyes[i].transform == null)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06006DAD RID: 28077 RVA: 0x001C1267 File Offset: 0x001BF467
		public bool Boolean_5
		{
			get
			{
				return this.eyes.Length == 0;
			}
		}

		// Token: 0x06006DAE RID: 28078 RVA: 0x0043F47C File Offset: 0x0043D67C
		public void method_2()
		{
			if (this.eyesWeight <= 0f)
			{
				return;
			}
			if (this.Boolean_5)
			{
				return;
			}
			for (int i = 0; i < this.eyes.Length; i++)
			{
				Vector3 baseForward = (this.head.transform != null) ? this.head.forward : this.eyes[i].forward;
				this.method_3(ref this.EyeForward, baseForward, (this.IKPosition - this.eyes[i].transform.position).normalized, 1, this.clampWeightEyes);
				this.eyes[i].LookAt(this.EyeForward[0], this.eyesWeight * this.IKPositionWeight);
			}
		}

		// Token: 0x06006DAF RID: 28079 RVA: 0x0043F548 File Offset: 0x0043D748
		public Vector3[] method_3(ref Vector3[] forwards, Vector3 baseForward, Vector3 targetForward, int bones, float clamp)
		{
			if (clamp < 1f && this.IKPositionWeight > 0f)
			{
				float num = Vector3.Angle(baseForward, targetForward);
				float num2 = 1f - num / 180f;
				float num3 = (clamp > 0f) ? Mathf.Clamp(1f - (clamp - num2) / (1f - num2), 0f, 1f) : 1f;
				float num4 = (clamp > 0f) ? Mathf.Clamp(num2 / clamp, 0f, 1f) : 1f;
				for (int i = 0; i < this.clampSmoothing; i++)
				{
					num4 = Mathf.Sin(num4 * 3.1415927f * 0.5f);
				}
				if (forwards.Length == 1)
				{
					forwards[0] = Vector3.Slerp(baseForward, targetForward, num4 * num3);
				}
				else
				{
					float num5 = 1f / (float)(forwards.Length - 1);
					for (int j = 0; j < forwards.Length; j++)
					{
						forwards[j] = Vector3.Slerp(baseForward, targetForward, this.spineWeightCurve.Evaluate(num5 * (float)j) * num4 * num3);
					}
				}
				return forwards;
			}
			for (int k = 0; k < forwards.Length; k++)
			{
				forwards[k] = baseForward;
			}
			return forwards;
		}

		// Token: 0x06006DB0 RID: 28080 RVA: 0x0043F68C File Offset: 0x0043D88C
		public void method_4(Transform[] array, ref IKSolverLookAt.LookAtBone[] bones)
		{
			if (array == null)
			{
				bones = new IKSolverLookAt.LookAtBone[0];
				return;
			}
			if (bones.Length != array.Length)
			{
				bones = new IKSolverLookAt.LookAtBone[array.Length];
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (bones[i] == null)
				{
					bones[i] = new IKSolverLookAt.LookAtBone(array[i]);
				}
			}
		}

		// Token: 0x04006003 RID: 24579
		public Transform target;

		// Token: 0x04006004 RID: 24580
		public IKSolverLookAt.LookAtBone[] spine = new IKSolverLookAt.LookAtBone[0];

		// Token: 0x04006005 RID: 24581
		public IKSolverLookAt.LookAtBone head = new IKSolverLookAt.LookAtBone();

		// Token: 0x04006006 RID: 24582
		public IKSolverLookAt.LookAtBone[] eyes = new IKSolverLookAt.LookAtBone[0];

		// Token: 0x04006007 RID: 24583
		[Range(0f, 1f)]
		public float bodyWeight = 0.5f;

		// Token: 0x04006008 RID: 24584
		[Range(0f, 1f)]
		public float headWeight = 0.5f;

		// Token: 0x04006009 RID: 24585
		[Range(0f, 1f)]
		public float eyesWeight = 1f;

		// Token: 0x0400600A RID: 24586
		[Range(0f, 1f)]
		public float clampWeight = 0.5f;

		// Token: 0x0400600B RID: 24587
		[Range(0f, 1f)]
		public float clampWeightHead = 0.5f;

		// Token: 0x0400600C RID: 24588
		[Range(0f, 1f)]
		public float clampWeightEyes = 0.5f;

		// Token: 0x0400600D RID: 24589
		[Range(0f, 2f)]
		public int clampSmoothing = 2;

		// Token: 0x0400600E RID: 24590
		public AnimationCurve spineWeightCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0.3f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x0400600F RID: 24591
		[NonSerialized]
		public Vector3[] SpineForwards = new Vector3[0];

		// Token: 0x04006010 RID: 24592
		[NonSerialized]
		public Vector3[] HeadForwards = new Vector3[1];

		// Token: 0x04006011 RID: 24593
		[NonSerialized]
		public Vector3[] EyeForward = new Vector3[1];

		// Token: 0x020027B3 RID: 10163
		[Serializable]
		public class LookAtBone : IKSolver.Bone
		{
			// Token: 0x06011D71 RID: 73073 RVA: 0x00239E64 File Offset: 0x00238064
			public LookAtBone()
			{
			}

			// Token: 0x06011D72 RID: 73074 RVA: 0x00239E6C File Offset: 0x0023806C
			public LookAtBone(Transform transform)
			{
				this.transform = transform;
			}

			// Token: 0x06011D73 RID: 73075 RVA: 0x00239E7B File Offset: 0x0023807B
			public void Initiate(Transform root)
			{
				if (this.transform == null)
				{
					return;
				}
				this.axis = Quaternion.Inverse(this.transform.rotation) * root.forward;
			}

			// Token: 0x06011D74 RID: 73076 RVA: 0x00675028 File Offset: 0x00673228
			public void LookAt(Vector3 direction, float weight)
			{
				Quaternion lhs = Quaternion.FromToRotation(this.forward, direction);
				Quaternion rotation = this.transform.rotation;
				this.transform.rotation = Quaternion.Lerp(rotation, lhs * rotation, weight);
			}

			// Token: 0x17002E9A RID: 11930
			// (get) Token: 0x06011D75 RID: 73077 RVA: 0x00239EAD File Offset: 0x002380AD
			public Vector3 forward
			{
				get
				{
					return this.transform.rotation * this.axis;
				}
			}
		}
	}
}
