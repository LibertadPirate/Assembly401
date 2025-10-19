using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008D7 RID: 2263
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class TracerSystem : MonoBehaviour
{
	// Token: 0x0600494B RID: 18763 RVA: 0x0039E754 File Offset: 0x0039C954
	public void Awake()
	{
		if (SystemInfo.graphicsShaderLevel < 20)
		{
			base.enabled = false;
			return;
		}
		this.int_0 = this.Count << 1;
		this.linkedList_0 = new LinkedList<TracerSystem.Class632>();
		this.class632_0 = new TracerSystem.Class632[this.Count];
		for (int i = 0; i < this.Count; i++)
		{
			this.class632_0[i] = new TracerSystem.Class632();
			this.class632_0[i].Pos4 = i << 3;
		}
		int num = this.int_0 << 2;
		this.vector3_0 = new Vector3[num];
		this.vector3_1 = new Vector3[num];
		this.vector4_0 = new Vector4[num];
		this.vector2_0 = new Vector2[num];
		this.vector2_1 = new Vector2[num];
		this.color32_0 = new Color32[num];
		this.int_2 = new int[this.int_0 * 6];
		int j = 0;
		int num2 = 0;
		while (j < this.int_0)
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
		while (k < this.int_0)
		{
			this.vector2_0[num4++] = new Vector2(0f, 0f);
			this.vector2_0[num4++] = new Vector2(0f, 1f);
			this.vector2_0[num4++] = new Vector2(1f, 1f);
			this.vector2_0[num4++] = new Vector2(1f, 0f);
			k++;
		}
		this.mesh_0 = new Mesh
		{
			vertices = this.vector3_0,
			normals = this.vector3_1,
			tangents = this.vector4_0,
			uv = this.vector2_0,
			uv2 = this.vector2_1,
			triangles = this.int_2,
			name = "TracerSystem _mesh"
		};
		this.mesh_0.MarkDynamic();
		this.mesh_0.bounds = new Bounds(Vector3.zero, Vector3.zero);
		base.GetComponent<MeshFilter>().mesh = this.mesh_0;
	}

	// Token: 0x0600494C RID: 18764 RVA: 0x0039E9D8 File Offset: 0x0039CBD8
	public void LateUpdate()
	{
		if (this.linkedList_0.Count == 0)
		{
			return;
		}
		foreach (TracerSystem.Class632 @class in this.linkedList_0)
		{
			@class.Update(this.vector3_0, this.vector2_1, this.color32_0);
		}
		this.linkedList_0.Clear();
		this.mesh_0.vertices = this.vector3_0;
		this.mesh_0.uv2 = this.vector2_1;
		this.mesh_0.colors32 = this.color32_0;
	}

	// Token: 0x0600494D RID: 18765 RVA: 0x0039EA88 File Offset: 0x0039CC88
	public void Add(Vector3 start, Vector3 end, Color32 color)
	{
		if (this.class632_0 == null)
		{
			return;
		}
		TracerSystem.Class632 @class = this.class632_0[this.int_1];
		int num = this.int_1 + 1;
		this.int_1 = num;
		if (num >= this.Count)
		{
			this.int_1 = 0;
		}
		this.linkedList_0.AddLast(@class);
		@class.Calc(start, end, this.Size, 1f, color);
		this.method_0(start);
		this.method_0(end);
	}

	// Token: 0x0600494E RID: 18766 RVA: 0x0039EAFC File Offset: 0x0039CCFC
	public void Add(Vector3 start, Vector3 end, Color32 color, float size, float time = 1f)
	{
		if (this.class632_0 == null)
		{
			return;
		}
		TracerSystem.Class632 @class = this.class632_0[this.int_1];
		int num = this.int_1 + 1;
		this.int_1 = num;
		if (num >= this.Count)
		{
			this.int_1 = 0;
		}
		this.linkedList_0.AddLast(@class);
		@class.Calc(start, end, size, time, color);
		this.method_0(start);
		this.method_0(end);
	}

	// Token: 0x0600494F RID: 18767 RVA: 0x0039EB68 File Offset: 0x0039CD68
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

	// Token: 0x04003EF8 RID: 16120
	public int Count = 128;

	// Token: 0x04003EF9 RID: 16121
	public float Size = 0.3f;

	// Token: 0x04003EFA RID: 16122
	private int int_0;

	// Token: 0x04003EFB RID: 16123
	private LinkedList<TracerSystem.Class632> linkedList_0;

	// Token: 0x04003EFC RID: 16124
	private TracerSystem.Class632[] class632_0;

	// Token: 0x04003EFD RID: 16125
	private int int_1;

	// Token: 0x04003EFE RID: 16126
	private Vector3[] vector3_0;

	// Token: 0x04003EFF RID: 16127
	private Vector3[] vector3_1;

	// Token: 0x04003F00 RID: 16128
	private Vector4[] vector4_0;

	// Token: 0x04003F01 RID: 16129
	private Vector2[] vector2_0;

	// Token: 0x04003F02 RID: 16130
	private Vector2[] vector2_1;

	// Token: 0x04003F03 RID: 16131
	private Color32[] color32_0;

	// Token: 0x04003F04 RID: 16132
	private int[] int_2;

	// Token: 0x04003F05 RID: 16133
	private Mesh mesh_0;

	// Token: 0x04003F06 RID: 16134
	private Vector3 vector3_2 = Vector3.zero;

	// Token: 0x04003F07 RID: 16135
	private Vector3 vector3_3 = Vector3.zero;

	// Token: 0x02002586 RID: 9606
	public class Class632
	{
		// Token: 0x06011709 RID: 71433 RVA: 0x00661B18 File Offset: 0x0065FD18
		public void Calc(Vector3 start, Vector3 end, float size, float time, Color32 color)
		{
			Vector3 vector = (start - end).normalized * size;
			Vector3 vector2 = new Vector3(-vector.z, 0f, vector.x);
			Vector3 b = new Vector3(vector.y * vector2.z, vector.z * vector2.x - vector.x * vector2.z, -vector.y * vector2.x) * 3f;
			this.Vertices[0] = start + vector2;
			this.Vertices[1] = start - vector2;
			this.Vertices[2] = end - vector2;
			this.Vertices[3] = end + vector2;
			this.Vertices[4] = start + b;
			this.Vertices[5] = start - b;
			this.Vertices[6] = end - b;
			this.Vertices[7] = end + b;
			this.Uv2Val.x = Time.time;
			this.Uv2Val.y = time;
			this.Color = color;
		}

		// Token: 0x0601170A RID: 71434 RVA: 0x00661C58 File Offset: 0x0065FE58
		public void Update(Vector3[] vertices, Vector2[] uv2, Color32[] colors)
		{
			for (int i = 0; i < 8; i++)
			{
				int num = this.Pos4 + i;
				vertices[num] = this.Vertices[i];
				uv2[num] = this.Uv2Val;
				colors[num] = this.Color;
			}
		}

		// Token: 0x0400DD1A RID: 56602
		public int Pos4;

		// Token: 0x0400DD1B RID: 56603
		public Vector3[] Vertices = new Vector3[8];

		// Token: 0x0400DD1C RID: 56604
		public Vector2 Uv2Val;

		// Token: 0x0400DD1D RID: 56605
		public Color32 Color;
	}
}
