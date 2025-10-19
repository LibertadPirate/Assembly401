using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000EFF RID: 3839
	[RequireComponent(typeof(MeshRenderer))]
	[RequireComponent(typeof(MeshFilter))]
	public class BoxPathGenerator : SmoothPathGenerator
	{
		// Token: 0x060077A2 RID: 30626 RVA: 0x0045E494 File Offset: 0x0045C694
		public int method_1(float thickness, Quaternion rotation, Vector3 center, float u)
		{
			Vector3 a = new Vector3(thickness, 0f, 0f);
			Vector3 b = new Vector3(0f, thickness * this.HeightRatio, 0f);
			int count = this.list_3.Count;
			this.list_3.Add(center + rotation * (a + b));
			this.list_3.Add(center + rotation * (-a + b));
			this.list_3.Add(center + rotation * (-a - b));
			this.list_3.Add(center + rotation * (a - b));
			this.list_3.Add(this.list_3[count]);
			this.list_3.Add(this.list_3[count + 1]);
			this.list_3.Add(this.list_3[count + 2]);
			this.list_3.Add(this.list_3[count + 3]);
			this.list_2.Add(new Vector2(u, 0f));
			this.list_2.Add(new Vector2(u, 1f));
			this.list_2.Add(new Vector2(u, 0f));
			this.list_2.Add(new Vector2(u, 1f));
			this.list_2.Add(new Vector2(u, 0f));
			this.list_2.Add(new Vector2(u, 1f));
			this.list_2.Add(new Vector2(u, 0f));
			this.list_2.Add(new Vector2(u, 1f));
			return count;
		}

		// Token: 0x060077A3 RID: 30627 RVA: 0x0045E678 File Offset: 0x0045C878
		public void method_2(List<int> tringles, int from, int to)
		{
			tringles.Add(from + 1);
			tringles.Add(to);
			tringles.Add(from);
			tringles.Add(to + 1);
			tringles.Add(to);
			tringles.Add(from + 1);
			tringles.Add(from + 2);
			tringles.Add(to + 5);
			tringles.Add(from + 5);
			tringles.Add(to + 2);
			tringles.Add(to + 5);
			tringles.Add(from + 2);
			tringles.Add(from + 3);
			tringles.Add(to + 6);
			tringles.Add(from + 6);
			tringles.Add(to + 3);
			tringles.Add(to + 6);
			tringles.Add(from + 3);
			tringles.Add(from + 4);
			tringles.Add(to + 7);
			tringles.Add(from + 7);
			tringles.Add(to + 4);
			tringles.Add(to + 7);
			tringles.Add(from + 4);
		}

		// Token: 0x060077A4 RID: 30628 RVA: 0x0045E758 File Offset: 0x0045C958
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
			if (!closed)
			{
				int num2 = this.method_1(thickness, base.LookRotation(this.TmpCenters[1] - this.TmpCenters[0]), this.TmpCenters[0], num);
				this.list_1.Add(num2 + 3);
				this.list_1.Add(num2 + 1);
				this.list_1.Add(num2);
				this.list_1.Add(num2 + 3);
				this.list_1.Add(num2 + 2);
				this.list_1.Add(num2 + 1);
			}
			int from = this.method_1(thickness, base.LookRotation(this.TmpCenters[1] - this.TmpCenters[0]), this.TmpCenters[0], num);
			Quaternion quaternion = Quaternion.identity;
			Vector3 vector = Vector3.zero;
			for (int i = 1; i < this.TmpCenters.Count; i++)
			{
				Vector3 b = this.TmpCenters[i - 1];
				vector = this.TmpCenters[i];
				Vector3 diff = vector - b;
				float magnitude = diff.magnitude;
				if (magnitude > 0.0001f)
				{
					num += magnitude;
					quaternion = base.LookRotation(diff);
					if (i + 1 < this.TmpCenters.Count)
					{
						Vector3 a = this.TmpCenters[i + 1];
						Quaternion b2 = base.LookRotation(a - vector);
						quaternion = Quaternion.Lerp(quaternion, b2, 0.5f);
					}
					int num3 = this.method_1(thickness, quaternion, vector, num);
					this.method_2(this.list_1, from, num3);
					from = num3;
				}
			}
			if (!closed)
			{
				int num4 = this.method_1(thickness, quaternion, vector, num);
				this.list_1.Add(num4);
				this.list_1.Add(num4 + 1);
				this.list_1.Add(num4 + 3);
				this.list_1.Add(num4 + 1);
				this.list_1.Add(num4 + 2);
				this.list_1.Add(num4 + 3);
			}
			for (int j = 0; j < this.list_2.Count; j++)
			{
				Vector2 value = this.list_2[j];
				value.x /= num;
				this.list_2[j] = value;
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

		// Token: 0x04006570 RID: 25968
		[Range(0f, 10f)]
		public float HeightRatio = 1f;

		// Token: 0x04006571 RID: 25969
		private List<int> list_1 = new List<int>();

		// Token: 0x04006572 RID: 25970
		private List<Vector2> list_2 = new List<Vector2>();

		// Token: 0x04006573 RID: 25971
		private List<Vector3> list_3 = new List<Vector3>();
	}
}
