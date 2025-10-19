using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000F00 RID: 3840
	[RequireComponent(typeof(MeshRenderer))]
	[RequireComponent(typeof(MeshFilter))]
	public class CylinderPathGenerator : SmoothPathGenerator
	{
		// Token: 0x060077A6 RID: 30630 RVA: 0x0045EA74 File Offset: 0x0045CC74
		public void method_1()
		{
			if (this.vector3_0 == null || this.vector3_0.Length != this.CircleVertices)
			{
				this.vector3_0 = new Vector3[this.CircleVertices];
				for (int i = 0; i < this.CircleVertices; i++)
				{
					float f = (float)i / (float)this.CircleVertices * 3.1415927f * 2f;
					this.vector3_0[i] = new Vector3(Mathf.Cos(f), Mathf.Sin(f), 0f);
				}
				this.vector3_1 = new Vector3[this.CircleVertices];
			}
		}

		// Token: 0x060077A7 RID: 30631 RVA: 0x0045EB08 File Offset: 0x0045CD08
		public int method_2(float thickness, Quaternion angle, Vector3 center, float u)
		{
			this.method_1();
			this.vector3_0.CopyTo(this.vector3_1, 0);
			for (int i = 0; i < this.vector3_1.Length; i++)
			{
				this.vector3_1[i] *= thickness;
				Vector3[] array = this.vector3_1;
				int num = i;
				array[num].y = array[num].y * this.HeightRatio;
				this.vector3_1[i] = angle * this.vector3_1[i];
				this.vector3_1[i] += center;
				float y = (float)i / (float)(this.vector3_1.Length - 1);
				this.list_2.Add(new Vector2(u, y));
			}
			int count = this.list_3.Count;
			this.list_3.AddRange(this.vector3_1);
			return count;
		}

		// Token: 0x060077A8 RID: 30632 RVA: 0x0045EBF8 File Offset: 0x0045CDF8
		public void method_3(List<int> tringles, int from, int to)
		{
			if (this.CircleVertices <= 1)
			{
				return;
			}
			for (int i = 0; i < this.CircleVertices; i++)
			{
				int num = i - 1;
				if (num < 0)
				{
					num = this.CircleVertices - 1;
				}
				int item = from + num;
				int item2 = to + num;
				int item3 = from + i;
				int item4 = to + i;
				tringles.Add(item);
				tringles.Add(item3);
				tringles.Add(item4);
				tringles.Add(item4);
				tringles.Add(item2);
				tringles.Add(item);
			}
		}

		// Token: 0x060077A9 RID: 30633 RVA: 0x0045EC70 File Offset: 0x0045CE70
		public override void Generator(Vector3[] path, float thickness, bool closed)
		{
			if (!base.EnsureMeshFilter())
			{
				return;
			}
			this.Clear();
			if (path.Length <= 1)
			{
				return;
			}
			this.list_1.Clear();
			this.list_2.Clear();
			this.list_3.Clear();
			base.ModifyPath(path, closed);
			if (this.TmpCenters.Count <= 1)
			{
				return;
			}
			float num = 0f;
			int from = this.method_2(thickness, base.LookRotation(this.TmpCenters[1] - this.TmpCenters[0]), this.TmpCenters[0], num);
			if (!closed)
			{
				int num2 = this.method_2(thickness, base.LookRotation(this.TmpCenters[1] - this.TmpCenters[0]), this.TmpCenters[0], num);
				this.list_3.Add(this.TmpCenters[0]);
				this.list_2.Add(new Vector2(0f, 0.5f));
				for (int i = 0; i < this.CircleVertices; i++)
				{
					int num3 = (i + 1) % this.CircleVertices;
					this.list_1.Add(num2 + this.CircleVertices);
					this.list_1.Add(num2 + num3);
					this.list_1.Add(num2 + i);
				}
			}
			Vector3 vector = Vector3.zero;
			Quaternion angle = Quaternion.identity;
			for (int j = 1; j < this.TmpCenters.Count; j++)
			{
				Vector3 b = this.TmpCenters[j - 1];
				vector = this.TmpCenters[j];
				Vector3 diff = vector - b;
				float magnitude = diff.magnitude;
				num += magnitude;
				angle = base.LookRotation(diff);
				int num4 = this.method_2(thickness, angle, vector, 0f);
				this.method_3(this.list_1, from, num4);
				from = num4;
			}
			if (!closed)
			{
				int num5 = this.method_2(thickness, angle, vector, 1f);
				this.list_3.Add(vector);
				this.list_2.Add(new Vector2(1f, 0.5f));
				for (int k = 0; k < this.CircleVertices; k++)
				{
					int num6 = (k + 1) % this.CircleVertices;
					this.list_1.Add(num5 + num6);
					this.list_1.Add(num5 + this.CircleVertices);
					this.list_1.Add(num5 + k);
				}
			}
			for (int l = 0; l < this.list_2.Count; l++)
			{
				Vector2 value = this.list_2[l];
				value.x /= num;
				this.list_2[l] = value;
			}
			Mesh mesh = new Mesh();
			mesh.vertices = this.list_3.ToArray();
			mesh.uv = this.list_2.ToArray();
			mesh.triangles = this.list_1.ToArray();
			mesh.RecalculateNormals();
			base.SetMesh(mesh);
			this.list_1.Clear();
			this.list_2.Clear();
			this.list_3.Clear();
		}

		// Token: 0x04006574 RID: 25972
		public int CircleVertices = 10;

		// Token: 0x04006575 RID: 25973
		[Range(0.01f, 10f)]
		public float HeightRatio = 1f;

		// Token: 0x04006576 RID: 25974
		private Vector3[] vector3_0;

		// Token: 0x04006577 RID: 25975
		private Vector3[] vector3_1;

		// Token: 0x04006578 RID: 25976
		private List<int> list_1 = new List<int>();

		// Token: 0x04006579 RID: 25977
		private List<Vector2> list_2 = new List<Vector2>();

		// Token: 0x0400657A RID: 25978
		private List<Vector3> list_3 = new List<Vector3>();
	}
}
