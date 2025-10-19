using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008CD RID: 2253
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class DecalSystem : MonoBehaviour
{
	// Token: 0x06004902 RID: 18690 RVA: 0x0039C878 File Offset: 0x0039AA78
	public void Awake()
	{
		this.bool_0 = (this.SizeRandomRange >= float.Epsilon);
		this.linkedList_0 = new LinkedList<DecalSystem.Class624>();
		this.class624_0 = new DecalSystem.Class624[this.Count];
		for (int i = 0; i < this.Count; i++)
		{
			this.class624_0[i] = new DecalSystem.Class624();
			this.class624_0[i].Pos4 = i << 2;
		}
		int num = this.Count << 2;
		this.vector3_0 = new Vector3[num];
		this.vector3_1 = new Vector3[num];
		this.vector4_0 = new Vector4[num];
		this.vector2_1 = new Vector2[num];
		this.vector2_2 = new Vector2[num];
		this.int_2 = new int[this.Count * 6];
		int j = 0;
		int num2 = 0;
		while (j < this.Count)
		{
			int num3 = j << 2;
			this.int_2[num2++] = num3;
			this.int_2[num2++] = num3 + 1;
			this.int_2[num2++] = num3 + 2;
			this.int_2[num2++] = num3 + 2;
			this.int_2[num2++] = num3 + 3;
			this.int_2[num2++] = num3;
			j++;
		}
		int k = 0;
		int num4 = 0;
		while (k < this.Count)
		{
			this.vector2_1[num4++] = new Vector2(0f, 0f);
			this.vector2_1[num4++] = new Vector2(0f, 1f);
			this.vector2_1[num4++] = new Vector2(1f, 1f);
			this.vector2_1[num4++] = new Vector2(1f, 0f);
			k++;
		}
		this.int_0 = this.TileSheetRows * this.TileSheetColumns;
		this.bool_1 = (this.int_0 > 1);
		if (this.bool_1)
		{
			this.vector2_0 = new Vector2[this.int_0][];
			float num5 = 1f / (float)this.TileSheetRows;
			float num6 = 1f / (float)this.TileSheetColumns;
			int l = 0;
			int num7 = 0;
			int num8 = 0;
			while (l < this.int_0)
			{
				float x = num5 * (float)num7;
				float x2 = num5 * (float)(num7 + 1);
				float y = num6 * (float)num8;
				float y2 = num6 * (float)(num8 + 1);
				this.vector2_0[l] = new Vector2[4];
				this.vector2_0[l][0] = new Vector2(x, y);
				this.vector2_0[l][1] = new Vector2(x, y2);
				this.vector2_0[l][2] = new Vector2(x2, y2);
				this.vector2_0[l][3] = new Vector2(x2, y);
				num7++;
				if (num7 >= this.TileSheetRows)
				{
					num8++;
					num7 = 0;
				}
				l++;
			}
		}
		this.mesh_0 = new Mesh
		{
			vertices = this.vector3_0,
			normals = this.vector3_1,
			tangents = this.vector4_0,
			uv = this.vector2_1,
			uv2 = this.vector2_2,
			triangles = this.int_2,
			name = "DecalSystem _mesh"
		};
		this.mesh_0.MarkDynamic();
		this.mesh_0.bounds = new Bounds(Vector3.zero, Vector3.zero);
		base.GetComponent<MeshFilter>().mesh = this.mesh_0;
	}

	// Token: 0x06004903 RID: 18691 RVA: 0x0039CC10 File Offset: 0x0039AE10
	public void LateUpdate()
	{
		if (this.linkedList_0.Count == 0)
		{
			return;
		}
		if (this.bool_1)
		{
			using (LinkedList<DecalSystem.Class624>.Enumerator enumerator = this.linkedList_0.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DecalSystem.Class624 @class = enumerator.Current;
					@class.Update(this.vector3_0, this.vector3_1, this.vector4_0, this.vector2_1);
				}
				goto IL_A8;
			}
		}
		foreach (DecalSystem.Class624 class2 in this.linkedList_0)
		{
			class2.Update(this.vector3_0, this.vector3_1, this.vector4_0);
		}
		IL_A8:
		this.linkedList_0.Clear();
		this.mesh_0.vertices = this.vector3_0;
		this.mesh_0.normals = this.vector3_1;
		if (this.bool_1)
		{
			this.mesh_0.uv = this.vector2_1;
		}
		this.mesh_0.tangents = this.vector4_0;
	}

	// Token: 0x06004904 RID: 18692 RVA: 0x0039CD38 File Offset: 0x0039AF38
	public void Clear()
	{
		this.vector3_0 = new Vector3[this.Count << 2];
		this.mesh_0.vertices = this.vector3_0;
		this.mesh_0.bounds = new Bounds(Vector3.zero, Vector3.zero);
		this.vector3_2 = Vector3.zero;
		this.vector3_3 = Vector3.zero;
		this.linkedList_0.Clear();
	}

	// Token: 0x06004905 RID: 18693 RVA: 0x0039CDA4 File Offset: 0x0039AFA4
	public void Add(Vector3 position, Vector3 normal)
	{
		float radius = this.bool_0 ? (this.SizeMin + GClass2608.Float() * this.SizeRandomRange) : this.SizeMin;
		DecalSystem.Class624 @class = this.class624_0[this.int_1];
		int num = this.int_1 + 1;
		this.int_1 = num;
		if (num >= this.Count)
		{
			this.int_1 = 0;
		}
		position = base.transform.InverseTransformPoint(position);
		normal = base.transform.InverseTransformDirection(normal);
		this.linkedList_0.AddLast(@class);
		@class.Calc(position, normal, radius);
		if (this.bool_1)
		{
			@class.Uv = this.vector2_0[GClass2608.Int(this.int_0)];
		}
		this.method_0(position);
	}

	// Token: 0x06004906 RID: 18694 RVA: 0x0039CE60 File Offset: 0x0039B060
	public void Add(Vector3 position, Vector3 normal, int tile)
	{
		float radius = this.bool_0 ? (this.SizeMin + GClass2608.Float() * this.SizeRandomRange) : this.SizeMin;
		DecalSystem.Class624 @class = this.class624_0[this.int_1];
		int num = this.int_1 + 1;
		this.int_1 = num;
		if (num >= this.Count)
		{
			this.int_1 = 0;
		}
		position = base.transform.InverseTransformPoint(position);
		normal = base.transform.InverseTransformDirection(normal);
		this.linkedList_0.AddLast(@class);
		@class.Calc(position, normal, radius);
		@class.Uv = this.vector2_0[tile];
		this.method_0(position);
	}

	// Token: 0x06004907 RID: 18695 RVA: 0x0039CF0C File Offset: 0x0039B10C
	public void method_0(Vector3 position)
	{
		if (position.x > this.vector3_2.x && position.y > this.vector3_2.y && position.z > this.vector3_2.z && position.x < this.vector3_3.x && position.y < this.vector3_3.y && position.z < this.vector3_3.z)
		{
			return;
		}
		if (position.x < this.vector3_2.x)
		{
			this.vector3_2.x = position.x - 50f;
		}
		if (position.y < this.vector3_2.y)
		{
			this.vector3_2.y = position.y - 50f;
		}
		if (position.z < this.vector3_2.z)
		{
			this.vector3_2.z = position.z - 50f;
		}
		if (position.x > this.vector3_3.x)
		{
			this.vector3_3.x = position.x + 50f;
		}
		if (position.y > this.vector3_3.y)
		{
			this.vector3_3.y = position.y + 50f;
		}
		if (position.z > this.vector3_3.z)
		{
			this.vector3_3.z = position.z + 50f;
		}
		this.mesh_0.bounds = new Bounds
		{
			min = this.vector3_2,
			max = this.vector3_3
		};
	}

	// Token: 0x04003E8A RID: 16010
	public int Count = 2048;

	// Token: 0x04003E8B RID: 16011
	public float SizeMin = 1f;

	// Token: 0x04003E8C RID: 16012
	public float SizeRandomRange;

	// Token: 0x04003E8D RID: 16013
	private bool bool_0;

	// Token: 0x04003E8E RID: 16014
	public int TileSheetRows = 1;

	// Token: 0x04003E8F RID: 16015
	public int TileSheetColumns = 1;

	// Token: 0x04003E90 RID: 16016
	private Vector2[][] vector2_0;

	// Token: 0x04003E91 RID: 16017
	private int int_0 = 1;

	// Token: 0x04003E92 RID: 16018
	private bool bool_1;

	// Token: 0x04003E93 RID: 16019
	private LinkedList<DecalSystem.Class624> linkedList_0;

	// Token: 0x04003E94 RID: 16020
	private int int_1;

	// Token: 0x04003E95 RID: 16021
	private DecalSystem.Class624[] class624_0;

	// Token: 0x04003E96 RID: 16022
	private Vector3[] vector3_0;

	// Token: 0x04003E97 RID: 16023
	private Vector3[] vector3_1;

	// Token: 0x04003E98 RID: 16024
	private Vector4[] vector4_0;

	// Token: 0x04003E99 RID: 16025
	private Vector2[] vector2_1;

	// Token: 0x04003E9A RID: 16026
	private Vector2[] vector2_2;

	// Token: 0x04003E9B RID: 16027
	private int[] int_2;

	// Token: 0x04003E9C RID: 16028
	private Mesh mesh_0;

	// Token: 0x04003E9D RID: 16029
	private Vector3 vector3_2 = Vector3.zero;

	// Token: 0x04003E9E RID: 16030
	private Vector3 vector3_3 = Vector3.zero;

	// Token: 0x0200257B RID: 9595
	public class Class624
	{
		// Token: 0x060116DA RID: 71386 RVA: 0x00660EE4 File Offset: 0x0065F0E4
		public void FastCalcWithoutRotation(Vector3 position, Vector3 normal, float radius)
		{
			Vector3 vector;
			float num;
			Vector3 vector2;
			if (normal.x < 0.95f && normal.x > -0.95f)
			{
				vector = new Vector3(0f, normal.z, -normal.y);
				Debug.DrawRay(position, normal, Color.green, 5f);
				Debug.DrawRay(position, vector, Color.red, 5f);
				num = radius / Mathf.Sqrt(vector.y * vector.y + vector.z * vector.z);
				vector2 = new Vector3(normal.y * -normal.y - normal.z * normal.z, -normal.x * -normal.y, normal.x * normal.z);
			}
			else
			{
				vector = new Vector3(-normal.z, 0f, normal.x);
				num = radius / Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
				vector2 = new Vector3(normal.y * vector.z, normal.z * vector.x - normal.x * vector.z, -normal.y * vector.x);
			}
			vector *= num;
			vector2 *= num;
			this.Vertices[0] = position - vector;
			this.Vertices[1] = position - vector2;
			this.Vertices[2] = position + vector;
			this.Vertices[3] = position + vector2;
			num = 0.7071f / radius;
			this.Tangent = new Vector4((this.Vertices[3].x - this.Vertices[0].x) * num, (this.Vertices[3].y - this.Vertices[0].y) * num, (this.Vertices[3].z - this.Vertices[0].z) * num, -1f);
			this.Normal = normal;
		}

		// Token: 0x060116DB RID: 71387 RVA: 0x00661114 File Offset: 0x0065F314
		public void Calc(Vector3 position, Vector3 normal, float radius)
		{
			Vector3 vector = Vector3.Cross(normal, GClass2608.VectorNormalized());
			vector *= radius / vector.magnitude;
			Vector3 b = Vector3.Cross(normal, vector);
			this.Vertices[0] = position - vector;
			this.Vertices[1] = position - b;
			this.Vertices[2] = position + vector;
			this.Vertices[3] = position + b;
			float num = 0.7071f / radius;
			this.Tangent = new Vector4((this.Vertices[3].x - this.Vertices[0].x) * num, (this.Vertices[3].y - this.Vertices[0].y) * num, (this.Vertices[3].z - this.Vertices[0].z) * num, -1f);
			this.Normal = normal;
		}

		// Token: 0x060116DC RID: 71388 RVA: 0x00661220 File Offset: 0x0065F420
		public void Update(Vector3[] vertices, Vector3[] normals, Vector4[] tangents)
		{
			for (int i = 0; i < 4; i++)
			{
				int num = this.Pos4 + i;
				vertices[num] = this.Vertices[i];
				normals[num] = this.Normal;
				tangents[num] = this.Tangent;
			}
		}

		// Token: 0x060116DD RID: 71389 RVA: 0x00661270 File Offset: 0x0065F470
		public void Update(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv)
		{
			for (int i = 0; i < 4; i++)
			{
				int num = this.Pos4 + i;
				vertices[num] = this.Vertices[i];
				normals[num] = this.Normal;
				tangents[num] = this.Tangent;
				uv[num] = this.Uv[i];
			}
		}

		// Token: 0x0400DCEF RID: 56559
		public int Pos4;

		// Token: 0x0400DCF0 RID: 56560
		public Vector3[] Vertices = new Vector3[4];

		// Token: 0x0400DCF1 RID: 56561
		public Vector3 Normal;

		// Token: 0x0400DCF2 RID: 56562
		public Vector4 Tangent;

		// Token: 0x0400DCF3 RID: 56563
		public Vector2[] Uv;
	}
}
