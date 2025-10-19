using System;
using System.Collections;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DF4 RID: 3572
	public abstract class OffsetModifier : MonoBehaviour
	{
		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06006EB9 RID: 28345 RVA: 0x001C1D55 File Offset: 0x001BFF55
		public float deltaTime
		{
			get
			{
				return Time.time - this.float_0;
			}
		}

		// Token: 0x06006EBA RID: 28346
		public abstract void OnModifyOffset();

		// Token: 0x06006EBB RID: 28347 RVA: 0x001C1D63 File Offset: 0x001BFF63
		public virtual void Start()
		{
			base.StartCoroutine(this.method_0());
		}

		// Token: 0x06006EBC RID: 28348 RVA: 0x001C1D72 File Offset: 0x001BFF72
		public IEnumerator method_0()
		{
			OffsetModifier.Class931 @class = new OffsetModifier.Class931(0);
			@class.offsetModifier_0 = this;
			return @class;
		}

		// Token: 0x06006EBD RID: 28349 RVA: 0x004444DC File Offset: 0x004426DC
		public void method_1()
		{
			if (!base.enabled)
			{
				return;
			}
			if (this.weight <= 0f)
			{
				return;
			}
			if (this.deltaTime <= 0f)
			{
				return;
			}
			if (this.ik == null)
			{
				return;
			}
			this.weight = Mathf.Clamp(this.weight, 0f, 1f);
			this.OnModifyOffset();
			this.float_0 = Time.time;
		}

		// Token: 0x06006EBE RID: 28350 RVA: 0x0044454C File Offset: 0x0044274C
		public void ApplyLimits(OffsetModifier.OffsetLimits[] limits)
		{
			foreach (OffsetModifier.OffsetLimits offsetLimits in limits)
			{
				offsetLimits.Apply(this.ik.solver.GetEffector(offsetLimits.effector), base.transform.rotation);
			}
		}

		// Token: 0x06006EBF RID: 28351 RVA: 0x001C1D81 File Offset: 0x001BFF81
		public virtual void OnDestroy()
		{
			if (this.ik != null)
			{
				IKSolverFullBodyBiped solver = this.ik.solver;
				solver.OnPreUpdate = (IKSolver.GDelegate47)Delegate.Remove(solver.OnPreUpdate, new IKSolver.GDelegate47(this.method_1));
			}
		}

		// Token: 0x06006EC0 RID: 28352 RVA: 0x001C1DBD File Offset: 0x001BFFBD
		public OffsetModifier()
		{
		}

		// Token: 0x040060B2 RID: 24754
		[Tooltip("The master weight")]
		public float weight = 1f;

		// Token: 0x040060B3 RID: 24755
		[Tooltip("Reference to the FBBIK component")]
		[SerializeField]
		protected FullBodyBipedIK ik;

		// Token: 0x040060B4 RID: 24756
		private float float_0;

		// Token: 0x020027CC RID: 10188
		[Serializable]
		public class OffsetLimits
		{
			// Token: 0x06011DCF RID: 73167 RVA: 0x006761C4 File Offset: 0x006743C4
			public void Apply(IKEffector e, Quaternion rootRotation)
			{
				Vector3 vector = Quaternion.Inverse(rootRotation) * e.positionOffset;
				if (this.spring <= 0f)
				{
					if (this.x)
					{
						vector.x = Mathf.Clamp(vector.x, this.minX, this.maxX);
					}
					if (this.y)
					{
						vector.y = Mathf.Clamp(vector.y, this.minY, this.maxY);
					}
					if (this.z)
					{
						vector.z = Mathf.Clamp(vector.z, this.minZ, this.maxZ);
					}
				}
				else
				{
					if (this.x)
					{
						vector.x = this.method_0(vector.x, this.minX, this.maxX);
					}
					if (this.y)
					{
						vector.y = this.method_0(vector.y, this.minY, this.maxY);
					}
					if (this.z)
					{
						vector.z = this.method_0(vector.z, this.minZ, this.maxZ);
					}
				}
				e.positionOffset = rootRotation * vector;
			}

			// Token: 0x06011DD0 RID: 73168 RVA: 0x0023A2CB File Offset: 0x002384CB
			public float method_0(float value, float min, float max)
			{
				if (value > min && value < max)
				{
					return value;
				}
				if (value < min)
				{
					return this.method_1(value, min, true);
				}
				return this.method_1(value, max, false);
			}

			// Token: 0x06011DD1 RID: 73169 RVA: 0x006762EC File Offset: 0x006744EC
			public float method_1(float value, float limit, bool negative)
			{
				float num = value - limit;
				float num2 = num * this.spring;
				if (negative)
				{
					return value + Mathf.Clamp(-num2, 0f, -num);
				}
				return value - Mathf.Clamp(num2, 0f, num);
			}

			// Token: 0x0400E6B9 RID: 59065
			[Tooltip("The effector type (this is just an enum)")]
			public FullBodyBipedEffector effector;

			// Token: 0x0400E6BA RID: 59066
			[Tooltip("Spring force, if zero then this is a hard limit, if not, offset can exceed the limit.")]
			public float spring;

			// Token: 0x0400E6BB RID: 59067
			[Tooltip("Which axes to limit the offset on?")]
			public bool x;

			// Token: 0x0400E6BC RID: 59068
			[Tooltip("Which axes to limit the offset on?")]
			public bool y;

			// Token: 0x0400E6BD RID: 59069
			[Tooltip("Which axes to limit the offset on?")]
			public bool z;

			// Token: 0x0400E6BE RID: 59070
			[Tooltip("The limits")]
			public float minX;

			// Token: 0x0400E6BF RID: 59071
			[Tooltip("The limits")]
			public float maxX;

			// Token: 0x0400E6C0 RID: 59072
			[Tooltip("The limits")]
			public float minY;

			// Token: 0x0400E6C1 RID: 59073
			[Tooltip("The limits")]
			public float maxY;

			// Token: 0x0400E6C2 RID: 59074
			[Tooltip("The limits")]
			public float minZ;

			// Token: 0x0400E6C3 RID: 59075
			[Tooltip("The limits")]
			public float maxZ;
		}
	}
}
