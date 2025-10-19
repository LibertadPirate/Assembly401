using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DF0 RID: 3568
	public class Amplifier : OffsetModifier
	{
		// Token: 0x06006EAD RID: 28333 RVA: 0x00444108 File Offset: 0x00442308
		public override void OnModifyOffset()
		{
			if (!this.ik.fixTransforms)
			{
				if (!GClass1465.logged)
				{
					GClass1465.Log("Amplifier needs the Fix Transforms option of the FBBIK to be set to true. Otherwise it might amplify to infinity, should the animator of the character stop because of culling.", base.transform, false);
				}
				return;
			}
			Amplifier.Body[] array = this.bodies;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Update(this.ik.solver, this.weight, base.deltaTime);
			}
		}

		// Token: 0x040060A4 RID: 24740
		[Tooltip("The amplified bodies.")]
		public Amplifier.Body[] bodies;

		// Token: 0x020027C7 RID: 10183
		[Serializable]
		public class Body
		{
			// Token: 0x06011DB3 RID: 73139 RVA: 0x00675BE8 File Offset: 0x00673DE8
			public void Update(IKSolverFullBodyBiped solver, float w, float deltaTime)
			{
				if (!(this.transform == null) && !(this.relativeTo == null))
				{
					Vector3 vector = this.relativeTo.InverseTransformDirection(this.transform.position - this.relativeTo.position);
					if (this.FirstUpdate)
					{
						this.LastRelativePos = vector;
						this.FirstUpdate = false;
					}
					Vector3 vector2 = (vector - this.LastRelativePos) / deltaTime;
					this.SmoothDelta = ((this.speed <= 0f) ? vector2 : Vector3.Lerp(this.SmoothDelta, vector2, deltaTime * this.speed));
					Vector3 v = this.relativeTo.TransformDirection(this.SmoothDelta);
					Vector3 a = GClass1464.ExtractVertical(v, solver.GetRoot().up, this.verticalWeight) + GClass1464.ExtractHorizontal(v, solver.GetRoot().up, this.horizontalWeight);
					for (int i = 0; i < this.effectorLinks.Length; i++)
					{
						solver.GetEffector(this.effectorLinks[i].effector).positionOffset += a * w * this.effectorLinks[i].weight;
					}
					this.LastRelativePos = vector;
					return;
				}
			}

			// Token: 0x06011DB4 RID: 73140 RVA: 0x0023A16A File Offset: 0x0023836A
			public static Vector3 smethod_0(Vector3 v1, Vector3 v2)
			{
				v1.x *= v2.x;
				v1.y *= v2.y;
				v1.z *= v2.z;
				return v1;
			}

			// Token: 0x0400E693 RID: 59027
			[Tooltip("The Transform that's motion we are reading.")]
			public Transform transform;

			// Token: 0x0400E694 RID: 59028
			[Tooltip("Amplify the 'transform's' position relative to this Transform.")]
			public Transform relativeTo;

			// Token: 0x0400E695 RID: 59029
			[Tooltip("Linking the body to effectors. One Body can be used to offset more than one effector.")]
			public Amplifier.Body.EffectorLink[] effectorLinks;

			// Token: 0x0400E696 RID: 59030
			[Tooltip("Amplification magnitude along the up axis of the character.")]
			public float verticalWeight = 1f;

			// Token: 0x0400E697 RID: 59031
			[Tooltip("Amplification magnitude along the horizontal axes of the character.")]
			public float horizontalWeight = 1f;

			// Token: 0x0400E698 RID: 59032
			[Tooltip("Speed of the amplifier. 0 means instant.")]
			public float speed = 3f;

			// Token: 0x0400E699 RID: 59033
			[NonSerialized]
			public Vector3 LastRelativePos;

			// Token: 0x0400E69A RID: 59034
			[NonSerialized]
			public Vector3 SmoothDelta;

			// Token: 0x0400E69B RID: 59035
			[NonSerialized]
			public bool FirstUpdate;

			// Token: 0x0200397A RID: 14714
			[Serializable]
			public class EffectorLink
			{
				// Token: 0x040127AC RID: 75692
				[Tooltip("Type of the FBBIK effector to use")]
				public FullBodyBipedEffector effector;

				// Token: 0x040127AD RID: 75693
				[Tooltip("Weight of using this effector")]
				public float weight;
			}
		}
	}
}
