using System;
using UnityEngine;

namespace EFT.SynchronizableObjects
{
	// Token: 0x020015B7 RID: 5559
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	[DisallowMultipleComponent]
	public class TripwireProceduralMesh : MonoBehaviour
	{
		// Token: 0x0600AF9A RID: 44954 RVA: 0x001ECCB5 File Offset: 0x001EAEB5
		public void SetPosition(Vector3 fromPositionPivot, Vector3 toPositionPivot)
		{
			this.vector3_0 = fromPositionPivot;
			this.vector3_1 = toPositionPivot;
			base.transform.position = this.vector3_0;
		}

		// Token: 0x0600AF9B RID: 44955 RVA: 0x0050FF94 File Offset: 0x0050E194
		public void Initialize(bool isVisualPlacer)
		{
			if (this.mesh_0 != null)
			{
				return;
			}
			this.mesh_0 = new Mesh();
			base.GetComponent<MeshFilter>().mesh = this.mesh_0;
			if (!isVisualPlacer)
			{
				return;
			}
			this.meshRenderer_0 = base.GetComponent<MeshRenderer>();
			this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		}

		// Token: 0x0600AF9C RID: 44956 RVA: 0x001ECCD6 File Offset: 0x001EAED6
		public void SetColor(Color color)
		{
			this.materialPropertyBlock_0.SetColor(TripwireProceduralMesh.int_0, color);
			this.materialPropertyBlock_0.SetColor(TripwireProceduralMesh.int_1, color);
			this.meshRenderer_0.SetPropertyBlock(this.materialPropertyBlock_0);
		}

		// Token: 0x0600AF9D RID: 44957 RVA: 0x0050FFE8 File Offset: 0x0050E1E8
		public void UpdateMeshIfNeeded(bool forceRotate = false)
		{
			float num = 0.01f * this.Width * this.SegmentLength;
			this.vector3_2 = (this.vector3_1 - this.vector3_0).normalized;
			this.vector3_1 += this.vector3_2 * (num * 0.5f);
			this.float_3 = Vector3.Distance(this.vector3_0, this.vector3_1);
			if (Mathf.Approximately(this.float_3, this.float_2))
			{
				return;
			}
			this.float_2 = this.float_3;
			this.int_3 = Mathf.CeilToInt(this.float_3 / num);
			this.method_0(forceRotate);
		}

		// Token: 0x0600AF9E RID: 44958 RVA: 0x0051009C File Offset: 0x0050E29C
		public void method_0(bool forceRotate)
		{
			int num = (this.int_3 + 1) * 3;
			int num2 = this.int_3 * 8;
			if (this.vector3_3 == null || this.vector3_3.Length != num)
			{
				this.vector3_3 = new Vector3[num];
				this.int_2 = new int[num2 * 3];
			}
			this.method_1();
			this.method_2();
			if (forceRotate)
			{
				for (int i = 0; i < this.vector3_3.Length; i++)
				{
					this.vector3_3[i] = Quaternion.Euler(Vector3.back) * this.vector3_3[i];
				}
			}
			this.mesh_0.Clear();
			this.mesh_0.vertices = this.vector3_3;
			this.mesh_0.triangles = this.int_2;
			this.mesh_0.RecalculateNormals();
		}

		// Token: 0x0600AF9F RID: 44959 RVA: 0x0051016C File Offset: 0x0050E36C
		public void method_1()
		{
			float d = this.float_3 / (float)this.int_3;
			Vector3 vector = Vector3.Cross(this.vector3_2, Vector3.up).normalized * (0.0025f * this.Width);
			Vector3 b = Vector3.Cross(vector, this.vector3_2).normalized * (0.0025f * this.Width);
			Vector3 a = base.transform.position - this.vector3_0;
			for (int i = 0; i <= this.int_3; i++)
			{
				Vector3 vector2 = a + this.vector3_2 * d;
				int num = i * 3;
				this.vector3_3[num] = a + vector;
				this.vector3_3[num + 1] = a - vector * 0.5f + b;
				this.vector3_3[num + 2] = a - vector * 0.5f - b;
				a = vector2;
			}
		}

		// Token: 0x0600AFA0 RID: 44960 RVA: 0x00510284 File Offset: 0x0050E484
		public void method_2()
		{
			for (int i = 0; i < this.int_3; i++)
			{
				int num = i * 3;
				int num2 = (i + 1) * 3;
				int num3 = i * 24;
				if (i == 0)
				{
					this.int_2[num3] = num;
					this.int_2[num3 + 1] = num + 1;
					this.int_2[num3 + 2] = num + 2;
				}
				if (i == this.int_3 - 1)
				{
					this.int_2[num3 + 3] = num2;
					this.int_2[num3 + 4] = num2 + 2;
					this.int_2[num3 + 5] = num2 + 1;
				}
				this.int_2[num3 + 6] = num;
				this.int_2[num3 + 7] = num + 2;
				this.int_2[num3 + 8] = num2;
				this.int_2[num3 + 9] = num2;
				this.int_2[num3 + 10] = num + 2;
				this.int_2[num3 + 11] = num2 + 2;
				this.int_2[num3 + 12] = num + 2;
				this.int_2[num3 + 13] = num + 1;
				this.int_2[num3 + 14] = num2 + 1;
				this.int_2[num3 + 15] = num2 + 1;
				this.int_2[num3 + 16] = num2 + 2;
				this.int_2[num3 + 17] = num + 2;
				this.int_2[num3 + 18] = num + 1;
				this.int_2[num3 + 19] = num;
				this.int_2[num3 + 20] = num2 + 1;
				this.int_2[num3 + 21] = num;
				this.int_2[num3 + 22] = num2;
				this.int_2[num3 + 23] = num2 + 1;
			}
		}

		// Token: 0x04008E36 RID: 36406
		private static readonly int int_0 = Shader.PropertyToID("_Color");

		// Token: 0x04008E37 RID: 36407
		private static readonly int int_1 = Shader.PropertyToID("_ReflectColor");

		// Token: 0x04008E38 RID: 36408
		private const float float_0 = 0.0025f;

		// Token: 0x04008E39 RID: 36409
		private const float float_1 = 0.01f;

		// Token: 0x04008E3A RID: 36410
		private Mesh mesh_0;

		// Token: 0x04008E3B RID: 36411
		private MeshRenderer meshRenderer_0;

		// Token: 0x04008E3C RID: 36412
		private MaterialPropertyBlock materialPropertyBlock_0;

		// Token: 0x04008E3D RID: 36413
		private Vector3 vector3_0;

		// Token: 0x04008E3E RID: 36414
		private Vector3 vector3_1;

		// Token: 0x04008E3F RID: 36415
		private Vector3 vector3_2;

		// Token: 0x04008E40 RID: 36416
		private Vector3[] vector3_3;

		// Token: 0x04008E41 RID: 36417
		private int[] int_2;

		// Token: 0x04008E42 RID: 36418
		private int int_3;

		// Token: 0x04008E43 RID: 36419
		private float float_2;

		// Token: 0x04008E44 RID: 36420
		private float float_3;

		// Token: 0x04008E45 RID: 36421
		[Range(0.1f, 5f)]
		public float Width = 1f;

		// Token: 0x04008E46 RID: 36422
		[Range(1f, 5f)]
		public float SegmentLength = 1f;
	}
}
