using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000F01 RID: 3841
	public class FillPathGenerator : SmoothPathGenerator
	{
		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x060077AB RID: 30635 RVA: 0x001C83FF File Offset: 0x001C65FF
		public override float JointSizeLink
		{
			get
			{
				if (this.MatchLine && this.bool_1)
				{
					return this.float_2;
				}
				return base.JointSizeLink;
			}
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x060077AC RID: 30636 RVA: 0x001C841E File Offset: 0x001C661E
		public override int JointSmoothingLink
		{
			get
			{
				if (this.MatchLine && this.bool_1)
				{
					return this.int_0;
				}
				return base.JointSmoothingLink;
			}
		}

		// Token: 0x060077AD RID: 30637 RVA: 0x001C843D File Offset: 0x001C663D
		public void SetLineSmoothing(bool hasParent, int jointSmoothing, float jointSize)
		{
			this.bool_1 = hasParent;
			this.int_0 = jointSmoothing;
			this.float_2 = jointSize;
		}

		// Token: 0x060077AE RID: 30638 RVA: 0x001C8454 File Offset: 0x001C6654
		public void SetStrechFill(bool strech)
		{
			this.bool_0 = strech;
		}

		// Token: 0x060077AF RID: 30639 RVA: 0x001C845D File Offset: 0x001C665D
		public void SetGraphBounds(float bottom, float top)
		{
			this.float_0 = bottom;
			this.float_1 = top;
		}

		// Token: 0x060077B0 RID: 30640 RVA: 0x0045EF9C File Offset: 0x0045D19C
		public int method_1(Vector3 position, float thickness, float u)
		{
			Vector3 b = new Vector3(0f, 0f, thickness);
			Vector3 a = new Vector3(position.x, this.float_0, position.z);
			int count = this.list_3.Count;
			float y = 1f;
			if (!this.bool_0)
			{
				y = Mathf.Abs((position.y - this.float_0) / (this.float_0 - this.float_1));
			}
			this.list_3.Add(position - b);
			this.list_3.Add(position + b);
			this.list_3.Add(a - b);
			this.list_3.Add(a + b);
			this.list_3.Add(this.list_3[count + 2]);
			this.list_3.Add(this.list_3[count + 3]);
			this.list_2.Add(new Vector2(u, y));
			this.list_2.Add(new Vector2(u, y));
			this.list_2.Add(new Vector2(u, 0f));
			this.list_2.Add(new Vector2(u, 0f));
			this.list_2.Add(new Vector2(u, 0f));
			this.list_2.Add(new Vector2(u, 0f));
			if (this.WithTop)
			{
				this.list_3.Add(this.list_3[count]);
				this.list_3.Add(this.list_3[count + 1]);
				this.list_2.Add(new Vector2(u, y));
				this.list_2.Add(new Vector2(u, y));
			}
			return count;
		}

		// Token: 0x060077B1 RID: 30641 RVA: 0x0045F164 File Offset: 0x0045D364
		public void method_2(List<int> tringles, int from, int to)
		{
			tringles.Add(from);
			tringles.Add(to);
			tringles.Add(from + 2);
			tringles.Add(to);
			tringles.Add(to + 2);
			tringles.Add(from + 2);
			tringles.Add(from + 3);
			tringles.Add(to + 1);
			tringles.Add(from + 1);
			tringles.Add(from + 3);
			tringles.Add(to + 3);
			tringles.Add(to + 1);
			tringles.Add(from + 4);
			tringles.Add(to + 4);
			tringles.Add(from + 5);
			tringles.Add(to + 4);
			tringles.Add(to + 5);
			tringles.Add(from + 5);
			if (this.WithTop)
			{
				tringles.Add(from + 7);
				tringles.Add(to + 6);
				tringles.Add(from + 6);
				tringles.Add(from + 7);
				tringles.Add(to + 7);
				tringles.Add(to + 6);
			}
		}

		// Token: 0x060077B2 RID: 30642 RVA: 0x0045F24C File Offset: 0x0045D44C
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
			int num2 = this.method_1(this.TmpCenters[0], thickness, num);
			this.list_1.Add(num2 + 2);
			this.list_1.Add(num2 + 1);
			this.list_1.Add(num2);
			this.list_1.Add(num2 + 1);
			this.list_1.Add(num2 + 2);
			this.list_1.Add(num2 + 3);
			int from = this.method_1(this.TmpCenters[0], thickness, num);
			for (int i = 1; i < this.TmpCenters.Count; i++)
			{
				Vector3 b = this.TmpCenters[i - 1];
				Vector3 vector = this.TmpCenters[i];
				float magnitude = (vector - b).magnitude;
				num += magnitude;
				int num3 = this.method_1(vector, thickness, num);
				this.method_2(this.list_1, from, num3);
				from = num3;
			}
			int num4 = this.method_1(this.TmpCenters[this.TmpCenters.Count - 1], thickness, num);
			this.list_1.Add(num4);
			this.list_1.Add(num4 + 1);
			this.list_1.Add(num4 + 2);
			this.list_1.Add(num4 + 3);
			this.list_1.Add(num4 + 2);
			this.list_1.Add(num4 + 1);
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

		// Token: 0x0400657B RID: 25979
		public bool WithTop = true;

		// Token: 0x0400657C RID: 25980
		public bool MatchLine = true;

		// Token: 0x0400657D RID: 25981
		private float float_0;

		// Token: 0x0400657E RID: 25982
		private float float_1 = 10f;

		// Token: 0x0400657F RID: 25983
		private bool bool_0;

		// Token: 0x04006580 RID: 25984
		private List<int> list_1 = new List<int>();

		// Token: 0x04006581 RID: 25985
		private List<Vector2> list_2 = new List<Vector2>();

		// Token: 0x04006582 RID: 25986
		private List<Vector3> list_3 = new List<Vector3>();

		// Token: 0x04006583 RID: 25987
		private bool bool_1;

		// Token: 0x04006584 RID: 25988
		private int int_0;

		// Token: 0x04006585 RID: 25989
		private float float_2;
	}
}
