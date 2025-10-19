using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000F05 RID: 3845
	public abstract class SmoothPathGenerator : PathGenerator
	{
		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x060077C2 RID: 30658 RVA: 0x001C84EA File Offset: 0x001C66EA
		public virtual int JointSmoothingLink
		{
			get
			{
				return this.JointSmoothing;
			}
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x060077C3 RID: 30659 RVA: 0x001C84F2 File Offset: 0x001C66F2
		public virtual float JointSizeLink
		{
			get
			{
				return this.JointSize;
			}
		}

		// Token: 0x060077C4 RID: 30660 RVA: 0x001C84FA File Offset: 0x001C66FA
		public override void Clear()
		{
			GClass1664.smethod_13(null, ref this.mesh_0);
		}

		// Token: 0x060077C5 RID: 30661 RVA: 0x001C8508 File Offset: 0x001C6708
		public void OnDestroy()
		{
			this.Clear();
		}

		// Token: 0x060077C6 RID: 30662 RVA: 0x001C8510 File Offset: 0x001C6710
		public bool EnsureMeshFilter()
		{
			if (this.meshFilter_0 == null)
			{
				this.meshFilter_0 = base.GetComponent<MeshFilter>();
			}
			return this.meshFilter_0 != null;
		}

		// Token: 0x060077C7 RID: 30663 RVA: 0x0045F8FC File Offset: 0x0045DAFC
		public void SetMesh(Mesh mesh)
		{
			mesh.hideFlags = HideFlags.DontSave;
			this.meshFilter_0.sharedMesh = mesh;
			GClass1664.smethod_13(mesh, ref this.mesh_0);
			MeshCollider component = base.GetComponent<MeshCollider>();
			if (component != null)
			{
				component.sharedMesh = mesh;
			}
		}

		// Token: 0x060077C8 RID: 30664 RVA: 0x0045F940 File Offset: 0x0045DB40
		public Quaternion LookRotation(Vector3 diff)
		{
			if (diff.sqrMagnitude < 1E-45f)
			{
				return Quaternion.identity;
			}
			Vector3 normalized = new Vector3(diff.y, -diff.x, 0f).normalized;
			return Quaternion.LookRotation(diff, normalized);
		}

		// Token: 0x060077C9 RID: 30665 RVA: 0x0045F988 File Offset: 0x0045DB88
		public void method_0(Vector3 from, Vector3 curr, Vector3 to)
		{
			if (this.JointSmoothingLink <= 0)
			{
				this.list_0.Add(curr);
				return;
			}
			for (int i = 0; i < this.JointSmoothingLink; i++)
			{
				float num = (float)(i + 1) / (float)(this.JointSmoothingLink + 1);
				float num2 = 1f - num;
				Vector3 item = num2 * num2 * from + 2f * num2 * num * curr + num * num * to;
				this.list_0.Add(item);
			}
		}

		// Token: 0x060077CA RID: 30666 RVA: 0x0045FA0C File Offset: 0x0045DC0C
		public void ModifyPath(Vector3[] path, bool closed, List<Vector3> res)
		{
			if (path.Length <= 1)
			{
				return;
			}
			this.list_0.Clear();
			for (int i = 0; i <= path.Length; i++)
			{
				if ((i == 0 && !closed) || this.SkipJoints.Contains(i))
				{
					if (i < path.Length)
					{
						this.list_0.Add(path[i]);
					}
				}
				else if (i < path.Length - 1 || closed)
				{
					int num = i - 1;
					if (num < 0)
					{
						num = path.Length - 1;
					}
					Vector3 b = path[num];
					Vector3 vector = path[i % path.Length];
					int num2 = i + 1;
					Vector3 a = path[num2 % path.Length];
					Vector3 a2 = vector - b;
					Vector3 a3 = a - vector;
					float magnitude = a2.magnitude;
					float magnitude2 = a3.magnitude;
					a2.Normalize();
					a3.Normalize();
					float d = Math.Min(this.JointSizeLink, magnitude * 0.5f);
					float d2 = Math.Min(this.JointSizeLink, magnitude2 * 0.5f);
					Vector3 item = vector - a2 * d;
					Vector3 item2 = vector + a3 * d2;
					Vector3 vector2 = vector - a2 * d * 0.7f;
					Vector3 vector3 = vector + a3 * d2 * 0.7f;
					if (i > 0)
					{
						this.list_0.Add(item);
						this.list_0.Add(vector2);
						this.method_0(vector2, vector, vector3);
						this.list_0.Add(vector3);
					}
					this.list_0.Add(item2);
				}
			}
			if (!closed)
			{
				this.list_0.Add(path[path.Length - 1]);
			}
			res.Clear();
			res.Add(this.list_0[0]);
			for (int j = 1; j < this.list_0.Count; j++)
			{
				Vector3 b2 = this.list_0[j - 1];
				Vector3 vector4 = this.list_0[j];
				if ((double)(vector4 - b2).sqrMagnitude >= 1E-06)
				{
					res.Add(vector4);
				}
			}
		}

		// Token: 0x060077CB RID: 30667 RVA: 0x001C8538 File Offset: 0x001C6738
		public void ModifyPath(Vector3[] path, bool closed)
		{
			this.ModifyPath(path, closed, this.TmpCenters);
		}

		// Token: 0x060077CC RID: 30668 RVA: 0x001C8548 File Offset: 0x001C6748
		public SmoothPathGenerator()
		{
		}

		// Token: 0x0400658C RID: 25996
		public int JointSmoothing = 2;

		// Token: 0x0400658D RID: 25997
		public float JointSize = 0.1f;

		// Token: 0x0400658E RID: 25998
		protected List<int> SkipJoints = new List<int>();

		// Token: 0x0400658F RID: 25999
		private readonly List<Vector3> list_0 = new List<Vector3>();

		// Token: 0x04006590 RID: 26000
		protected List<Vector3> TmpCenters = new List<Vector3>();

		// Token: 0x04006591 RID: 26001
		private MeshFilter meshFilter_0;

		// Token: 0x04006592 RID: 26002
		private Mesh mesh_0;
	}
}
