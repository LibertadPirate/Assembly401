using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AmplifyMotion
{
	// Token: 0x020021C1 RID: 8641
	[Serializable]
	public abstract class MotionState
	{
		// Token: 0x17002C8E RID: 11406
		// (get) Token: 0x06010C25 RID: 68645 RVA: 0x0022E437 File Offset: 0x0022C637
		public AmplifyMotionCamera Owner
		{
			get
			{
				return this.M_owner;
			}
		}

		// Token: 0x17002C8F RID: 11407
		// (get) Token: 0x06010C26 RID: 68646 RVA: 0x0022E43F File Offset: 0x0022C63F
		public bool Initialized
		{
			get
			{
				return this.M_initialized;
			}
		}

		// Token: 0x17002C90 RID: 11408
		// (get) Token: 0x06010C27 RID: 68647 RVA: 0x0022E447 File Offset: 0x0022C647
		public bool Error
		{
			get
			{
				return this.M_error;
			}
		}

		// Token: 0x06010C28 RID: 68648 RVA: 0x0022E44F File Offset: 0x0022C64F
		public MotionState(AmplifyMotionCamera owner, AmplifyMotionObjectBase obj)
		{
			this.M_error = false;
			this.M_initialized = false;
			this.M_owner = owner;
			this.M_obj = obj;
			this.M_transform = obj.transform;
		}

		// Token: 0x06010C29 RID: 68649 RVA: 0x0022E47F File Offset: 0x0022C67F
		public virtual void vmethod_0()
		{
			this.M_initialized = true;
		}

		// Token: 0x06010C2A RID: 68650 RVA: 0x0022E488 File Offset: 0x0022C688
		public virtual void vmethod_1()
		{
		}

		// Token: 0x06010C2B RID: 68651 RVA: 0x0022E48A File Offset: 0x0022C68A
		public virtual void vmethod_2()
		{
		}

		// Token: 0x06010C2C RID: 68652
		public abstract void vmethod_3(CommandBuffer updateCB, bool starting);

		// Token: 0x06010C2D RID: 68653 RVA: 0x0022E48C File Offset: 0x0022C68C
		public virtual void vmethod_4(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
		{
		}

		// Token: 0x06010C2E RID: 68654 RVA: 0x0022E48E File Offset: 0x0022C68E
		public virtual void vmethod_5()
		{
		}

		// Token: 0x06010C2F RID: 68655 RVA: 0x0063B2F4 File Offset: 0x006394F4
		public MotionState.Struct1313[] method_0(Material[] mats)
		{
			MotionState.Struct1313[] array = new MotionState.Struct1313[mats.Length];
			for (int i = 0; i < mats.Length; i++)
			{
				array[i].material = mats[i];
				bool flag = mats[i].GetTag("RenderType", false) == "TransparentCutout" || mats[i].IsKeywordEnabled("_ALPHATEST_ON");
				array[i].propertyBlock = new MaterialPropertyBlock();
				array[i].coverage = (mats[i].HasProperty("_MainTex") && flag);
				array[i].cutoff = mats[i].HasProperty("_Cutoff");
				if (flag && !array[i].coverage && !MotionState.M_materialWarnings.Contains(array[i].material))
				{
					Debug.LogWarning(string.Concat(new string[]
					{
						"[AmplifyMotion] TransparentCutout material \"",
						array[i].material.name,
						"\" {",
						array[i].material.shader.name,
						"} not using _MainTex standard property."
					}));
					MotionState.M_materialWarnings.Add(array[i].material);
				}
			}
			return array;
		}

		// Token: 0x06010C30 RID: 68656 RVA: 0x0063B43C File Offset: 0x0063963C
		public static bool smethod_0(MotionState.Struct1314 a, MotionState.Struct1314 b)
		{
			return Vector4.SqrMagnitude(new Vector4(a.m00 - b.m00, a.m01 - b.m01, a.m02 - b.m02, a.m03 - b.m03)) > 0f || Vector4.SqrMagnitude(new Vector4(a.m10 - b.m10, a.m11 - b.m11, a.m12 - b.m12, a.m13 - b.m13)) > 0f || Vector4.SqrMagnitude(new Vector4(a.m20 - b.m20, a.m21 - b.m21, a.m22 - b.m22, a.m23 - b.m23)) > 0f;
		}

		// Token: 0x06010C31 RID: 68657 RVA: 0x0063B520 File Offset: 0x00639720
		public static void smethod_1(ref Vector3 result, ref MotionState.Struct1314 mat, Vector4 vec)
		{
			result.x = mat.m00 * vec.x + mat.m01 * vec.y + mat.m02 * vec.z + mat.m03;
			result.y = mat.m10 * vec.x + mat.m11 * vec.y + mat.m12 * vec.z + mat.m13;
			result.z = mat.m20 * vec.x + mat.m21 * vec.y + mat.m22 * vec.z + mat.m23;
		}

		// Token: 0x06010C32 RID: 68658 RVA: 0x0063B5D0 File Offset: 0x006397D0
		public static void smethod_2(ref Vector3 result, ref MotionState.Struct1314 mat, Vector4 vec)
		{
			result.x = mat.m00 * vec.x + mat.m01 * vec.y + mat.m02 * vec.z + mat.m03 * vec.w;
			result.y = mat.m10 * vec.x + mat.m11 * vec.y + mat.m12 * vec.z + mat.m13 * vec.w;
			result.z = mat.m20 * vec.x + mat.m21 * vec.y + mat.m22 * vec.z + mat.m23 * vec.w;
		}

		// Token: 0x06010C33 RID: 68659 RVA: 0x0063B694 File Offset: 0x00639894
		public static void smethod_3(ref Vector3 result, ref MotionState.Struct1314 mat, Vector4 vec)
		{
			result.x += mat.m00 * vec.x + mat.m01 * vec.y + mat.m02 * vec.z + mat.m03 * vec.w;
			result.y += mat.m10 * vec.x + mat.m11 * vec.y + mat.m12 * vec.z + mat.m13 * vec.w;
			result.z += mat.m20 * vec.x + mat.m21 * vec.y + mat.m22 * vec.z + mat.m23 * vec.w;
		}

		// Token: 0x0400CD81 RID: 52609
		public const int AsyncUpdateTimeout = 100;

		// Token: 0x0400CD82 RID: 52610
		[NonSerialized]
		public bool M_error;

		// Token: 0x0400CD83 RID: 52611
		[NonSerialized]
		public bool M_initialized;

		// Token: 0x0400CD84 RID: 52612
		[NonSerialized]
		public Transform M_transform;

		// Token: 0x0400CD85 RID: 52613
		[NonSerialized]
		public AmplifyMotionCamera M_owner;

		// Token: 0x0400CD86 RID: 52614
		[NonSerialized]
		public AmplifyMotionObjectBase M_obj;

		// Token: 0x0400CD87 RID: 52615
		[NonSerialized]
		public static HashSet<Material> M_materialWarnings = new HashSet<Material>();

		// Token: 0x02003906 RID: 14598
		public struct Struct1313
		{
			// Token: 0x0401264D RID: 75341
			public Material material;

			// Token: 0x0401264E RID: 75342
			public MaterialPropertyBlock propertyBlock;

			// Token: 0x0401264F RID: 75343
			public bool coverage;

			// Token: 0x04012650 RID: 75344
			public bool cutoff;
		}

		// Token: 0x02003907 RID: 14599
		public struct Struct1314
		{
			// Token: 0x060159CF RID: 88527 RVA: 0x0071EDA0 File Offset: 0x0071CFA0
			public Vector4 GetRow(int i)
			{
				if (i == 0)
				{
					return new Vector4(this.m00, this.m01, this.m02, this.m03);
				}
				if (i == 1)
				{
					return new Vector4(this.m10, this.m11, this.m12, this.m13);
				}
				if (i == 2)
				{
					return new Vector4(this.m20, this.m21, this.m22, this.m23);
				}
				return new Vector4(0f, 0f, 0f, 1f);
			}

			// Token: 0x060159D0 RID: 88528 RVA: 0x0071EE2C File Offset: 0x0071D02C
			public static implicit operator MotionState.Struct1314(Matrix4x4 from)
			{
				return new MotionState.Struct1314
				{
					m00 = from.m00,
					m01 = from.m01,
					m02 = from.m02,
					m03 = from.m03,
					m10 = from.m10,
					m11 = from.m11,
					m12 = from.m12,
					m13 = from.m13,
					m20 = from.m20,
					m21 = from.m21,
					m22 = from.m22,
					m23 = from.m23
				};
			}

			// Token: 0x060159D1 RID: 88529 RVA: 0x0071EEE0 File Offset: 0x0071D0E0
			public static implicit operator Matrix4x4(MotionState.Struct1314 from)
			{
				Matrix4x4 result = default(Matrix4x4);
				result.m00 = from.m00;
				result.m01 = from.m01;
				result.m02 = from.m02;
				result.m03 = from.m03;
				result.m10 = from.m10;
				result.m11 = from.m11;
				result.m12 = from.m12;
				result.m13 = from.m13;
				result.m20 = from.m20;
				result.m21 = from.m21;
				result.m22 = from.m22;
				result.m23 = from.m23;
				float m = 0f;
				float num = 0f;
				result.m32 = m;
				float m2 = num;
				num = 0f;
				result.m31 = m2;
				result.m30 = num;
				result.m33 = 1f;
				return result;
			}

			// Token: 0x060159D2 RID: 88530 RVA: 0x0071EFC8 File Offset: 0x0071D1C8
			public static MotionState.Struct1314 operator *(MotionState.Struct1314 a, MotionState.Struct1314 b)
			{
				return new MotionState.Struct1314
				{
					m00 = a.m00 * b.m00 + a.m01 * b.m10 + a.m02 * b.m20,
					m01 = a.m00 * b.m01 + a.m01 * b.m11 + a.m02 * b.m21,
					m02 = a.m00 * b.m02 + a.m01 * b.m12 + a.m02 * b.m22,
					m03 = a.m00 * b.m03 + a.m01 * b.m13 + a.m02 * b.m23 + a.m03,
					m10 = a.m10 * b.m00 + a.m11 * b.m10 + a.m12 * b.m20,
					m11 = a.m10 * b.m01 + a.m11 * b.m11 + a.m12 * b.m21,
					m12 = a.m10 * b.m02 + a.m11 * b.m12 + a.m12 * b.m22,
					m13 = a.m10 * b.m03 + a.m11 * b.m13 + a.m12 * b.m23 + a.m13,
					m20 = a.m20 * b.m00 + a.m21 * b.m10 + a.m22 * b.m20,
					m21 = a.m20 * b.m01 + a.m21 * b.m11 + a.m22 * b.m21,
					m22 = a.m20 * b.m02 + a.m21 * b.m12 + a.m22 * b.m22,
					m23 = a.m20 * b.m03 + a.m21 * b.m13 + a.m22 * b.m23 + a.m23
				};
			}

			// Token: 0x04012651 RID: 75345
			public float m00;

			// Token: 0x04012652 RID: 75346
			public float m01;

			// Token: 0x04012653 RID: 75347
			public float m02;

			// Token: 0x04012654 RID: 75348
			public float m03;

			// Token: 0x04012655 RID: 75349
			public float m10;

			// Token: 0x04012656 RID: 75350
			public float m11;

			// Token: 0x04012657 RID: 75351
			public float m12;

			// Token: 0x04012658 RID: 75352
			public float m13;

			// Token: 0x04012659 RID: 75353
			public float m20;

			// Token: 0x0401265A RID: 75354
			public float m21;

			// Token: 0x0401265B RID: 75355
			public float m22;

			// Token: 0x0401265C RID: 75356
			public float m23;
		}
	}
}
