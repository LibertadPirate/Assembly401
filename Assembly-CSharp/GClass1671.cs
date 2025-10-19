using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000F04 RID: 3844
public class GClass1671
{
	// Token: 0x060077BB RID: 30651 RVA: 0x0045F578 File Offset: 0x0045D778
	public Quaternion method_0(Vector3 diff)
	{
		Vector3 normalized = new Vector3(diff.y, -diff.x, 0f).normalized;
		return Quaternion.LookRotation(diff, normalized);
	}

	// Token: 0x060077BC RID: 30652 RVA: 0x0045F5AC File Offset: 0x0045D7AC
	public void method_1(Vector3 from, Vector3 curr, Vector3 to)
	{
		if (this.JointSmoothing <= 0)
		{
			this.List_0.Add(curr);
			return;
		}
		for (int i = 0; i < this.JointSmoothing; i++)
		{
			float num = (float)(i + 1) / (float)(this.JointSmoothing + 1);
			float num2 = 1f - num;
			Vector3 item = num2 * num2 * from + 2f * num2 * num * curr + num * num * to;
			this.List_0.Add(item);
		}
	}

	// Token: 0x060077BD RID: 30653 RVA: 0x0045F630 File Offset: 0x0045D830
	public void method_2(Vector3 translation, float scale)
	{
		foreach (Vector3 a in this.List_1)
		{
			this.List_2.Add(a * scale + translation);
		}
	}

	// Token: 0x060077BE RID: 30654 RVA: 0x001C84AD File Offset: 0x001C66AD
	public void ApplyToMesh(GClass1670 mesh)
	{
	}

	// Token: 0x060077BF RID: 30655 RVA: 0x0045F698 File Offset: 0x0045D898
	public void MultiplyPath(Vector3[] paths)
	{
		this.List_2.Clear();
		foreach (Vector3 translation in paths)
		{
			this.method_2(translation, 1f);
		}
	}

	// Token: 0x060077C0 RID: 30656 RVA: 0x0045F6D4 File Offset: 0x0045D8D4
	public void ModifyPath(Vector3[] path, bool closed)
	{
		if (path.Length <= 1)
		{
			return;
		}
		this.List_0.Clear();
		for (int i = 0; i <= path.Length; i++)
		{
			if (i == 0 && !closed)
			{
				this.List_0.Add(path[0]);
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
				float d = Math.Min(this.JointSize, magnitude * 0.5f);
				float d2 = Math.Min(this.JointSize, magnitude2 * 0.5f);
				Vector3 item = vector - a2 * d;
				Vector3 item2 = vector + a3 * d2;
				Vector3 vector2 = vector - a2 * d * 0.7f;
				Vector3 vector3 = vector + a3 * d2 * 0.7f;
				if (i > 0)
				{
					this.List_0.Add(item);
					this.List_0.Add(vector2);
					this.method_1(vector2, vector, vector3);
					this.List_0.Add(vector3);
				}
				this.List_0.Add(item2);
			}
		}
		if (!closed)
		{
			this.List_0.Add(path[path.Length - 1]);
		}
		this.List_1.Clear();
		this.List_1.Add(this.List_0[0]);
		for (int j = 1; j < this.List_0.Count; j++)
		{
			Vector3 b2 = this.List_0[j - 1];
			Vector3 vector4 = this.List_0[j];
			if ((double)(vector4 - b2).sqrMagnitude >= 1E-06)
			{
				this.List_1.Add(vector4);
			}
		}
	}

	// Token: 0x04006587 RID: 25991
	public int JointSmoothing = 2;

	// Token: 0x04006588 RID: 25992
	public float JointSize = 0.1f;

	// Token: 0x04006589 RID: 25993
	[NonSerialized]
	public List<Vector3> List_0 = new List<Vector3>();

	// Token: 0x0400658A RID: 25994
	[NonSerialized]
	public List<Vector3> List_1 = new List<Vector3>();

	// Token: 0x0400658B RID: 25995
	[NonSerialized]
	public List<Vector3> List_2 = new List<Vector3>();
}
