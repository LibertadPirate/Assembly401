using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DF3 RID: 3571
	public class Inertia : OffsetModifier
	{
		// Token: 0x06006EB6 RID: 28342 RVA: 0x00444460 File Offset: 0x00442660
		public void ResetBodies()
		{
			Inertia.Body[] array = this.bodies;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Reset();
			}
		}

		// Token: 0x06006EB7 RID: 28343 RVA: 0x0044448C File Offset: 0x0044268C
		public override void OnModifyOffset()
		{
			Inertia.Body[] array = this.bodies;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Update(this.ik.solver, this.weight, base.deltaTime);
			}
			base.ApplyLimits(this.limits);
		}

		// Token: 0x040060B0 RID: 24752
		[Tooltip("The array of Bodies")]
		public Inertia.Body[] bodies;

		// Token: 0x040060B1 RID: 24753
		[Tooltip("The array of OffsetLimits")]
		public OffsetModifier.OffsetLimits[] limits;

		// Token: 0x020027CB RID: 10187
		[Serializable]
		public class Body
		{
			// Token: 0x06011DCC RID: 73164 RVA: 0x0023A268 File Offset: 0x00238468
			public void Reset()
			{
				if (this.transform == null)
				{
					return;
				}
				this.LazyPoint = this.transform.position;
				this.LastPosition = this.transform.position;
				this.Direction = Vector3.zero;
			}

			// Token: 0x06011DCD RID: 73165 RVA: 0x00676068 File Offset: 0x00674268
			public void Update(IKSolverFullBodyBiped solver, float weight, float deltaTime)
			{
				if (this.transform == null)
				{
					return;
				}
				if (this.FirstUpdate)
				{
					this.Reset();
					this.FirstUpdate = false;
				}
				this.Direction = Vector3.Lerp(this.Direction, (this.transform.position - this.LazyPoint) / deltaTime * 0.01f, deltaTime * this.acceleration);
				this.LazyPoint += this.Direction * deltaTime * this.speed;
				this.Delta = this.transform.position - this.LastPosition;
				this.LazyPoint += this.Delta * this.matchVelocity;
				this.LazyPoint.y = this.LazyPoint.y + this.gravity * deltaTime;
				foreach (Inertia.Body.EffectorLink effectorLink in this.effectorLinks)
				{
					solver.GetEffector(effectorLink.effector).positionOffset += (this.LazyPoint - this.transform.position) * effectorLink.weight * weight;
				}
				this.LastPosition = this.transform.position;
			}

			// Token: 0x0400E6AE RID: 59054
			[Tooltip("The Transform to follow, can be any bone of the character")]
			public Transform transform;

			// Token: 0x0400E6AF RID: 59055
			[Tooltip("Linking the body to effectors. One Body can be used to offset more than one effector")]
			public Inertia.Body.EffectorLink[] effectorLinks;

			// Token: 0x0400E6B0 RID: 59056
			[Tooltip("The speed to follow the Transform")]
			public float speed = 10f;

			// Token: 0x0400E6B1 RID: 59057
			[Tooltip("The acceleration, smaller values means lazyer following")]
			public float acceleration = 3f;

			// Token: 0x0400E6B2 RID: 59058
			[Tooltip("Matching target velocity")]
			[Range(0f, 1f)]
			public float matchVelocity;

			// Token: 0x0400E6B3 RID: 59059
			[Tooltip("gravity applied to the Body")]
			public float gravity;

			// Token: 0x0400E6B4 RID: 59060
			[NonSerialized]
			public Vector3 Delta;

			// Token: 0x0400E6B5 RID: 59061
			[NonSerialized]
			public Vector3 LazyPoint;

			// Token: 0x0400E6B6 RID: 59062
			[NonSerialized]
			public Vector3 Direction;

			// Token: 0x0400E6B7 RID: 59063
			[NonSerialized]
			public Vector3 LastPosition;

			// Token: 0x0400E6B8 RID: 59064
			[NonSerialized]
			public bool FirstUpdate = true;

			// Token: 0x0200397D RID: 14717
			[Serializable]
			public class EffectorLink
			{
				// Token: 0x040127B6 RID: 75702
				[Tooltip("Type of the FBBIK effector to use")]
				public FullBodyBipedEffector effector;

				// Token: 0x040127B7 RID: 75703
				[Tooltip("Weight of using this effector")]
				public float weight;
			}
		}
	}
}
