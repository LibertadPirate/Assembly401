using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DF6 RID: 3574
	public class Recoil : OffsetModifier
	{
		// Token: 0x06006EC4 RID: 28356 RVA: 0x001C1DE4 File Offset: 0x001BFFE4
		public void SetHandRotations(Quaternion leftHandRotation, Quaternion rightHandRotation)
		{
			if (this.handedness == Recoil.Handedness.Left)
			{
				this.quaternion_3 = leftHandRotation;
			}
			else
			{
				this.quaternion_3 = rightHandRotation;
			}
			this.bool_1 = true;
		}

		// Token: 0x06006EC5 RID: 28357 RVA: 0x00444600 File Offset: 0x00442800
		public void Fire(float magnitude)
		{
			float num = magnitude * UnityEngine.Random.value * this.magnitudeRandom;
			this.float_1 = magnitude + num;
			this.quaternion_2 = Quaternion.Euler(this.rotationRandom * UnityEngine.Random.value);
			Recoil.RecoilOffset[] array = this.offsets;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Start();
			}
			if (Time.time < this.float_2)
			{
				this.float_4 = 0f;
			}
			else
			{
				this.float_4 = 1f;
			}
			Keyframe[] keys = this.recoilWeight.keys;
			this.float_3 = keys[keys.Length - 1].time;
			this.float_2 = Time.time + this.float_3;
		}

		// Token: 0x06006EC6 RID: 28358 RVA: 0x004446B8 File Offset: 0x004428B8
		public override void OnModifyOffset()
		{
			if (Time.time >= this.float_2)
			{
				this.rotationOffset = Quaternion.identity;
				return;
			}
			if (!this.bool_0 && this.ik != null)
			{
				this.bool_0 = true;
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Combine(solver.OnPostUpdate, new IKSolver.GDelegate47(this.method_2));
			}
			this.blendTime = Mathf.Max(this.blendTime, 0f);
			if (this.blendTime > 0f)
			{
				this.float_4 = Mathf.Min(this.float_4 + Time.deltaTime * (1f / this.blendTime), 1f);
			}
			else
			{
				this.float_4 = 1f;
			}
			float b = this.recoilWeight.Evaluate(this.float_3 - (this.float_2 - Time.time)) * this.float_1;
			this.float_5 = Mathf.Lerp(this.float_5, b, this.float_4);
			Quaternion quaternion = (this.aimIK != null) ? Quaternion.LookRotation(this.aimIK.solver.IKPosition - this.aimIK.solver.transform.position, this.ik.references.root.up) : this.ik.references.root.rotation;
			quaternion = this.quaternion_2 * quaternion;
			Recoil.RecoilOffset[] array = this.offsets;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Apply(this.ik.solver, quaternion, this.float_5, this.float_3, this.float_2 - Time.time);
			}
			if (!this.bool_1)
			{
				this.quaternion_3 = this.Transform_0.rotation;
			}
			this.bool_1 = false;
			this.rotationOffset = Quaternion.Lerp(Quaternion.identity, Quaternion.Euler(this.quaternion_2 * this.quaternion_3 * this.handRotationOffset), this.float_5);
			this.quaternion_0 = this.rotationOffset * this.quaternion_3;
			if (this.twoHanded)
			{
				Vector3 point = Quaternion.Inverse(this.Transform_0.rotation) * (this.Transform_1.position - this.Transform_0.position);
				this.quaternion_1 = Quaternion.Inverse(this.Transform_0.rotation) * this.Transform_1.rotation;
				Vector3 a = this.Transform_0.position + this.IKEffector_0.positionOffset + this.quaternion_0 * point;
				this.IKEffector_1.positionOffset += a - (this.Transform_1.position + this.IKEffector_1.positionOffset);
			}
		}

		// Token: 0x06006EC7 RID: 28359 RVA: 0x004449B0 File Offset: 0x00442BB0
		public void method_2()
		{
			if (Time.time >= this.float_2)
			{
				return;
			}
			this.Transform_0.rotation = this.quaternion_0;
			if (this.twoHanded)
			{
				this.Transform_1.rotation = this.Transform_0.rotation * this.quaternion_1;
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06006EC8 RID: 28360 RVA: 0x001C1E06 File Offset: 0x001C0006
		public IKEffector IKEffector_0
		{
			get
			{
				if (this.handedness == Recoil.Handedness.Right)
				{
					return this.ik.solver.rightHandEffector;
				}
				return this.ik.solver.leftHandEffector;
			}
		}

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06006EC9 RID: 28361 RVA: 0x001C1E31 File Offset: 0x001C0031
		public IKEffector IKEffector_1
		{
			get
			{
				if (this.handedness == Recoil.Handedness.Right)
				{
					return this.ik.solver.leftHandEffector;
				}
				return this.ik.solver.rightHandEffector;
			}
		}

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06006ECA RID: 28362 RVA: 0x001C1E5C File Offset: 0x001C005C
		public Transform Transform_0
		{
			get
			{
				return this.IKEffector_0.bone;
			}
		}

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06006ECB RID: 28363 RVA: 0x001C1E69 File Offset: 0x001C0069
		public Transform Transform_1
		{
			get
			{
				return this.IKEffector_1.bone;
			}
		}

		// Token: 0x06006ECC RID: 28364 RVA: 0x00444A08 File Offset: 0x00442C08
		public override void OnDestroy()
		{
			base.OnDestroy();
			if (this.ik != null && this.bool_0)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Remove(solver.OnPostUpdate, new IKSolver.GDelegate47(this.method_2));
			}
		}

		// Token: 0x040060B6 RID: 24758
		[Tooltip("Reference to the AimIK component. Optional, only used to getting the aiming direction.")]
		public AimIK aimIK;

		// Token: 0x040060B7 RID: 24759
		[Tooltip("Which hand is holding the weapon?")]
		public Recoil.Handedness handedness;

		// Token: 0x040060B8 RID: 24760
		[Tooltip("Check for 2-handed weapons.")]
		public bool twoHanded = true;

		// Token: 0x040060B9 RID: 24761
		[Tooltip("Weight curve for the recoil offsets. Recoil procedure is as long as this curve.")]
		public AnimationCurve recoilWeight;

		// Token: 0x040060BA RID: 24762
		[Tooltip("How much is the magnitude randomized each time Recoil is called?")]
		public float magnitudeRandom = 0.1f;

		// Token: 0x040060BB RID: 24763
		[Tooltip("How much is the rotation randomized each time Recoil is called?")]
		public Vector3 rotationRandom;

		// Token: 0x040060BC RID: 24764
		[Tooltip("Rotating the primary hand bone for the recoil (in local space).")]
		public Vector3 handRotationOffset;

		// Token: 0x040060BD RID: 24765
		[Tooltip("Time of blending in another recoil when doing automatic fire.")]
		public float blendTime;

		// Token: 0x040060BE RID: 24766
		[Space(10f)]
		[Tooltip("FBBIK effector position offsets for the recoil (in aiming direction space).")]
		public Recoil.RecoilOffset[] offsets;

		// Token: 0x040060BF RID: 24767
		[HideInInspector]
		public Quaternion rotationOffset = Quaternion.identity;

		// Token: 0x040060C0 RID: 24768
		private float float_1 = 1f;

		// Token: 0x040060C1 RID: 24769
		private float float_2 = -1f;

		// Token: 0x040060C2 RID: 24770
		private Quaternion quaternion_0;

		// Token: 0x040060C3 RID: 24771
		private Quaternion quaternion_1;

		// Token: 0x040060C4 RID: 24772
		private Quaternion quaternion_2;

		// Token: 0x040060C5 RID: 24773
		private float float_3 = 1f;

		// Token: 0x040060C6 RID: 24774
		private bool bool_0;

		// Token: 0x040060C7 RID: 24775
		private float float_4;

		// Token: 0x040060C8 RID: 24776
		private float float_5;

		// Token: 0x040060C9 RID: 24777
		private Quaternion quaternion_3 = Quaternion.identity;

		// Token: 0x040060CA RID: 24778
		private bool bool_1;

		// Token: 0x020027CF RID: 10191
		[Serializable]
		public class RecoilOffset
		{
			// Token: 0x06011DDB RID: 73179 RVA: 0x0023A326 File Offset: 0x00238526
			public void Start()
			{
				if (this.additivity <= 0f)
				{
					return;
				}
				this.AdditiveOffset = Vector3.ClampMagnitude(this.LastOffset * this.additivity, this.maxAdditiveOffsetMag);
			}

			// Token: 0x06011DDC RID: 73180 RVA: 0x006764C4 File Offset: 0x006746C4
			public void Apply(IKSolverFullBodyBiped solver, Quaternion rotation, float masterWeight, float length, float timeLeft)
			{
				this.AdditiveOffset = Vector3.Lerp(Vector3.zero, this.AdditiveOffset, timeLeft / length);
				this.LastOffset = rotation * (this.offset * masterWeight) + rotation * this.AdditiveOffset;
				foreach (Recoil.RecoilOffset.EffectorLink effectorLink in this.effectorLinks)
				{
					solver.GetEffector(effectorLink.effector).positionOffset += this.LastOffset * effectorLink.weight;
				}
			}

			// Token: 0x0400E6CB RID: 59083
			[Tooltip("Offset vector for the associated effector when doing recoil.")]
			public Vector3 offset;

			// Token: 0x0400E6CC RID: 59084
			[Tooltip("When firing before the last recoil has faded, how much of the current recoil offset will be maintained?")]
			[Range(0f, 1f)]
			public float additivity = 1f;

			// Token: 0x0400E6CD RID: 59085
			[Tooltip("Max additive recoil for automatic fire.")]
			public float maxAdditiveOffsetMag = 0.2f;

			// Token: 0x0400E6CE RID: 59086
			[Tooltip("Linking this recoil offset to FBBIK effectors.")]
			public Recoil.RecoilOffset.EffectorLink[] effectorLinks;

			// Token: 0x0400E6CF RID: 59087
			[NonSerialized]
			public Vector3 AdditiveOffset;

			// Token: 0x0400E6D0 RID: 59088
			[NonSerialized]
			public Vector3 LastOffset;

			// Token: 0x0200397E RID: 14718
			[Serializable]
			public class EffectorLink
			{
				// Token: 0x040127B8 RID: 75704
				[Tooltip("Type of the FBBIK effector to use")]
				public FullBodyBipedEffector effector;

				// Token: 0x040127B9 RID: 75705
				[Tooltip("Weight of using this effector")]
				public float weight;
			}
		}

		// Token: 0x020027D0 RID: 10192
		[Serializable]
		public enum Handedness
		{
			// Token: 0x0400E6D2 RID: 59090
			Right,
			// Token: 0x0400E6D3 RID: 59091
			Left
		}
	}
}
