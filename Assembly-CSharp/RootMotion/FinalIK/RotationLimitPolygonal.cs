using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DED RID: 3565
	[HelpURL("http://www.root-motion.com/finalikdox/html/page12.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Polygonal")]
	public class RotationLimitPolygonal : RotationLimit
	{
		// Token: 0x06006E92 RID: 28306 RVA: 0x001C1B5E File Offset: 0x001BFD5E
		[ContextMenu("User Manual")]
		public void method_0()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page12.html");
		}

		// Token: 0x06006E93 RID: 28307 RVA: 0x001C1B6A File Offset: 0x001BFD6A
		[ContextMenu("Scrpt Reference")]
		public void method_1()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_polygonal.html");
		}

		// Token: 0x06006E94 RID: 28308 RVA: 0x001C1B76 File Offset: 0x001BFD76
		[ContextMenu("Support Group")]
		public void method_2()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006E95 RID: 28309 RVA: 0x001C1B82 File Offset: 0x001BFD82
		[ContextMenu("Asset Store Thread")]
		public void method_3()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006E96 RID: 28310 RVA: 0x001C1B8E File Offset: 0x001BFD8E
		public void SetLimitPoints(RotationLimitPolygonal.LimitPoint[] points)
		{
			if (points.Length < 3)
			{
				base.LogWarning("The polygon must have at least 3 Limit Points.");
				return;
			}
			this.points = points;
			this.BuildReachCones();
		}

		// Token: 0x06006E97 RID: 28311 RVA: 0x001C1BAF File Offset: 0x001BFDAF
		public override Quaternion LimitRotation(Quaternion rotation)
		{
			if (this.reachCones.Length == 0)
			{
				this.Start();
			}
			return RotationLimit.LimitTwist(this.method_8(rotation), this.axis, base.secondaryAxis, this.twistLimit);
		}

		// Token: 0x06006E98 RID: 28312 RVA: 0x00443934 File Offset: 0x00441B34
		public void Start()
		{
			if (this.points.Length < 3)
			{
				this.ResetToDefault();
			}
			for (int i = 0; i < this.reachCones.Length; i++)
			{
				if (!this.reachCones[i].isValid)
				{
					if (this.smoothIterations <= 0)
					{
						int num;
						if (i < this.reachCones.Length - 1)
						{
							num = i + 1;
						}
						else
						{
							num = 0;
						}
						base.LogWarning(string.Concat(new string[]
						{
							"Reach Cone {point ",
							i.ToString(),
							", point ",
							num.ToString(),
							", Origin} has negative volume. Make sure Axis vector is in the reachable area and the polygon is convex."
						}));
					}
					else
					{
						base.LogWarning("One of the Reach Cones in the polygon has negative volume. Make sure Axis vector is in the reachable area and the polygon is convex.");
					}
				}
			}
			this.axis = this.axis.normalized;
		}

		// Token: 0x06006E99 RID: 28313 RVA: 0x004439F4 File Offset: 0x00441BF4
		public void ResetToDefault()
		{
			this.points = new RotationLimitPolygonal.LimitPoint[4];
			for (int i = 0; i < this.points.Length; i++)
			{
				this.points[i] = new RotationLimitPolygonal.LimitPoint();
			}
			Quaternion quaternion = Quaternion.AngleAxis(45f, Vector3.right);
			Quaternion quaternion2 = Quaternion.AngleAxis(45f, Vector3.up);
			this.points[0].point = quaternion * quaternion2 * this.axis;
			this.points[1].point = Quaternion.Inverse(quaternion) * quaternion2 * this.axis;
			this.points[2].point = Quaternion.Inverse(quaternion) * Quaternion.Inverse(quaternion2) * this.axis;
			this.points[3].point = quaternion * Quaternion.Inverse(quaternion2) * this.axis;
			this.BuildReachCones();
		}

		// Token: 0x06006E9A RID: 28314 RVA: 0x00443AE4 File Offset: 0x00441CE4
		public void BuildReachCones()
		{
			this.smoothIterations = Mathf.Clamp(this.smoothIterations, 0, 3);
			this.P = new Vector3[this.points.Length];
			for (int i = 0; i < this.points.Length; i++)
			{
				this.P[i] = this.points[i].point.normalized;
			}
			for (int j = 0; j < this.smoothIterations; j++)
			{
				this.P = this.method_4();
			}
			this.reachCones = new RotationLimitPolygonal.ReachCone[this.P.Length];
			for (int k = 0; k < this.reachCones.Length - 1; k++)
			{
				this.reachCones[k] = new RotationLimitPolygonal.ReachCone(Vector3.zero, this.axis.normalized, this.P[k], this.P[k + 1]);
			}
			this.reachCones[this.P.Length - 1] = new RotationLimitPolygonal.ReachCone(Vector3.zero, this.axis.normalized, this.P[this.P.Length - 1], this.P[0]);
			for (int l = 0; l < this.reachCones.Length; l++)
			{
				this.reachCones[l].Calculate();
			}
		}

		// Token: 0x06006E9B RID: 28315 RVA: 0x00443C2C File Offset: 0x00441E2C
		public Vector3[] method_4()
		{
			Vector3[] array = new Vector3[this.P.Length * 2];
			float num = this.method_5(this.P.Length);
			for (int i = 0; i < array.Length; i += 2)
			{
				array[i] = this.method_6(this.P[i / 2], 1f);
			}
			for (int j = 1; j < array.Length; j += 2)
			{
				Vector3 b = Vector3.zero;
				Vector3 vector = Vector3.zero;
				Vector3 b2 = Vector3.zero;
				if (j > 1 && j < array.Length - 2)
				{
					b = array[j - 2];
					b2 = array[j + 1];
				}
				else if (j == 1)
				{
					b = array[array.Length - 2];
					b2 = array[j + 1];
				}
				else if (j == array.Length - 1)
				{
					b = array[j - 2];
					b2 = array[0];
				}
				if (j < array.Length - 1)
				{
					vector = array[j + 1];
				}
				else
				{
					vector = array[0];
				}
				int num2 = array.Length / this.points.Length;
				array[j] = 0.5f * (array[j - 1] + vector) + num * this.points[j / num2].tangentWeight * (vector - b) + num * this.points[j / num2].tangentWeight * (array[j - 1] - b2);
			}
			for (int k = 0; k < array.Length; k++)
			{
				array[k] = this.method_7(array[k], 1f);
			}
			return array;
		}

		// Token: 0x06006E9C RID: 28316 RVA: 0x001C1BDE File Offset: 0x001BFDDE
		public float method_5(int k)
		{
			if (k <= 3)
			{
				return 0.1667f;
			}
			if (k == 4)
			{
				return 0.1036f;
			}
			if (k == 5)
			{
				return 0.085f;
			}
			if (k == 6)
			{
				return 0.0773f;
			}
			if (k == 7)
			{
				return 0.07f;
			}
			return 0.0625f;
		}

		// Token: 0x06006E9D RID: 28317 RVA: 0x00443DDC File Offset: 0x00441FDC
		public Vector3 method_6(Vector3 p, float r)
		{
			float num = Vector3.Dot(this.axis, p);
			float num2 = 2f * r * r / (r * r + num);
			return num2 * p + (1f - num2) * -this.axis;
		}

		// Token: 0x06006E9E RID: 28318 RVA: 0x00443E2C File Offset: 0x0044202C
		public Vector3 method_7(Vector3 q, float r)
		{
			float num = Vector3.Dot(q - this.axis, q - this.axis);
			float num2 = 4f * r * r / (4f * r * r + num);
			return num2 * q + (1f - num2) * -this.axis;
		}

		// Token: 0x06006E9F RID: 28319 RVA: 0x00443E90 File Offset: 0x00442090
		public Quaternion method_8(Quaternion rotation)
		{
			if (rotation == Quaternion.identity)
			{
				return rotation;
			}
			Vector3 vector = rotation * this.axis;
			int num = this.method_9(vector);
			if (num == -1)
			{
				if (!GClass1465.logged)
				{
					base.LogWarning("RotationLimitPolygonal reach cones are invalid.");
				}
				return rotation;
			}
			if (Vector3.Dot(this.reachCones[num].B, vector) > 0f)
			{
				return rotation;
			}
			Vector3 rhs = Vector3.Cross(this.axis, vector);
			vector = Vector3.Cross(-this.reachCones[num].B, rhs);
			return Quaternion.FromToRotation(rotation * this.axis, vector) * rotation;
		}

		// Token: 0x06006EA0 RID: 28320 RVA: 0x00443F34 File Offset: 0x00442134
		public int method_9(Vector3 L)
		{
			float num = Vector3.Dot(this.reachCones[0].S, L);
			for (int i = 0; i < this.reachCones.Length; i++)
			{
				float num2 = num;
				if (i < this.reachCones.Length - 1)
				{
					num = Vector3.Dot(this.reachCones[i + 1].S, L);
				}
				else
				{
					num = Vector3.Dot(this.reachCones[0].S, L);
				}
				if (num2 >= 0f && num < 0f)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0400609B RID: 24731
		[Range(0f, 180f)]
		public float twistLimit = 180f;

		// Token: 0x0400609C RID: 24732
		[Range(0f, 3f)]
		public int smoothIterations;

		// Token: 0x0400609D RID: 24733
		[SerializeField]
		[HideInInspector]
		public RotationLimitPolygonal.LimitPoint[] points;

		// Token: 0x0400609E RID: 24734
		[SerializeField]
		[HideInInspector]
		public Vector3[] P;

		// Token: 0x0400609F RID: 24735
		[SerializeField]
		[HideInInspector]
		public RotationLimitPolygonal.ReachCone[] reachCones = new RotationLimitPolygonal.ReachCone[0];

		// Token: 0x020027C4 RID: 10180
		[Serializable]
		public class ReachCone
		{
			// Token: 0x17002E9F RID: 11935
			// (get) Token: 0x06011DA8 RID: 73128 RVA: 0x0023A0D7 File Offset: 0x002382D7
			public Vector3 o
			{
				get
				{
					return this.tetrahedron[0];
				}
			}

			// Token: 0x17002EA0 RID: 11936
			// (get) Token: 0x06011DA9 RID: 73129 RVA: 0x0023A0E5 File Offset: 0x002382E5
			public Vector3 a
			{
				get
				{
					return this.tetrahedron[1];
				}
			}

			// Token: 0x17002EA1 RID: 11937
			// (get) Token: 0x06011DAA RID: 73130 RVA: 0x0023A0F3 File Offset: 0x002382F3
			public Vector3 b
			{
				get
				{
					return this.tetrahedron[2];
				}
			}

			// Token: 0x17002EA2 RID: 11938
			// (get) Token: 0x06011DAB RID: 73131 RVA: 0x0023A101 File Offset: 0x00238301
			public Vector3 c
			{
				get
				{
					return this.tetrahedron[3];
				}
			}

			// Token: 0x06011DAC RID: 73132 RVA: 0x00675A04 File Offset: 0x00673C04
			public ReachCone(Vector3 _o, Vector3 _a, Vector3 _b, Vector3 _c)
			{
				this.tetrahedron = new Vector3[4];
				this.tetrahedron[0] = _o;
				this.tetrahedron[1] = _a;
				this.tetrahedron[2] = _b;
				this.tetrahedron[3] = _c;
				this.volume = 0f;
				this.S = Vector3.zero;
				this.B = Vector3.zero;
			}

			// Token: 0x17002EA3 RID: 11939
			// (get) Token: 0x06011DAD RID: 73133 RVA: 0x0023A10F File Offset: 0x0023830F
			public bool isValid
			{
				get
				{
					return this.volume > 0f;
				}
			}

			// Token: 0x06011DAE RID: 73134 RVA: 0x00675A7C File Offset: 0x00673C7C
			public void Calculate()
			{
				Vector3 lhs = Vector3.Cross(this.a, this.b);
				this.volume = Vector3.Dot(lhs, this.c) / 6f;
				this.S = Vector3.Cross(this.a, this.b).normalized;
				this.B = Vector3.Cross(this.b, this.c).normalized;
			}

			// Token: 0x0400E687 RID: 59015
			public Vector3[] tetrahedron;

			// Token: 0x0400E688 RID: 59016
			public float volume;

			// Token: 0x0400E689 RID: 59017
			public Vector3 S;

			// Token: 0x0400E68A RID: 59018
			public Vector3 B;
		}

		// Token: 0x020027C5 RID: 10181
		[Serializable]
		public class LimitPoint
		{
			// Token: 0x06011DAF RID: 73135 RVA: 0x0023A11E File Offset: 0x0023831E
			public LimitPoint()
			{
				this.point = Vector3.forward;
				this.tangentWeight = 1f;
			}

			// Token: 0x0400E68B RID: 59019
			public Vector3 point;

			// Token: 0x0400E68C RID: 59020
			public float tangentWeight;
		}
	}
}
