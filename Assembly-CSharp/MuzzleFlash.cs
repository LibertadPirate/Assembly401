using System;
using UnityEngine;

// Token: 0x020008D0 RID: 2256
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class MuzzleFlash : MonoBehaviour
{
	// Token: 0x06004928 RID: 18728 RVA: 0x0039DB04 File Offset: 0x0039BD04
	public void Awake()
	{
		int num = this.Count << 2;
		this.vector3_0 = new Vector3[num];
		this.vector2_1 = new Vector2[num];
		this.vector2_2 = new Vector2[num];
		this.int_0 = new int[this.Count * 6];
		int i = 0;
		int num2 = 0;
		while (i < this.Count)
		{
			int num3 = i << 2;
			this.int_0[num2++] = num3;
			this.int_0[num2++] = num3 + 1;
			this.int_0[num2++] = num3 + 2;
			this.int_0[num2++] = num3 + 2;
			this.int_0[num2++] = num3 + 3;
			this.int_0[num2++] = num3;
			i++;
		}
		int j = 0;
		int num4 = 0;
		while (j < this.Count)
		{
			this.vector2_1[num4++] = new Vector2(0f, 0f);
			this.vector2_1[num4++] = new Vector2(0f, 1f);
			this.vector2_1[num4++] = new Vector2(1f, 1f);
			this.vector2_1[num4++] = new Vector2(1f, 0f);
			j++;
		}
		this.int_1 = this.TileSheetRows * this.TileSheetColumns;
		this.bool_0 = (this.int_1 == 1);
		if (!this.bool_0)
		{
			this.gclass2609_0 = new GClass2608.GClass2609(this.int_1);
			this.vector2_0 = new Vector2[this.int_1][];
			float num5 = 1f / (float)this.TileSheetRows;
			float num6 = 1f / (float)this.TileSheetColumns;
			int k = 0;
			int num7 = 0;
			int num8 = 0;
			while (k < this.int_1)
			{
				float x = num5 * (float)num7;
				float x2 = num5 * (float)(num7 + 1);
				float y = num6 * (float)num8;
				float y2 = num6 * (float)(num8 + 1);
				this.vector2_0[k] = new Vector2[4];
				this.vector2_0[k][0] = new Vector2(x, y);
				this.vector2_0[k][1] = new Vector2(x, y2);
				this.vector2_0[k][2] = new Vector2(x2, y2);
				this.vector2_0[k][3] = new Vector2(x2, y);
				num7++;
				if (num7 >= this.TileSheetRows)
				{
					num8++;
					num7 = 0;
				}
				k++;
			}
		}
		this.mesh_0 = new Mesh
		{
			vertices = this.vector3_0,
			uv = this.vector2_1,
			uv2 = this.vector2_2,
			triangles = this.int_0,
			name = "MuzzleFlash _mesh"
		};
		this.mesh_0.bounds = new Bounds(Vector3.zero, new Vector3(2f, 2f, 2f));
		base.GetComponent<MeshFilter>().mesh = this.mesh_0;
	}

	// Token: 0x06004929 RID: 18729 RVA: 0x0039DE1C File Offset: 0x0039C01C
	public void AddFlash(float radius, float durationTime, float addTime, bool randomRotation)
	{
		Vector3 vector;
		Vector3 vector2;
		if (randomRotation)
		{
			vector = UnityEngine.Random.insideUnitCircle * radius;
			vector2 = new Vector2(vector.y, -vector.x);
		}
		else
		{
			vector = new Vector2(radius, radius);
			vector2 = new Vector2(radius, -radius);
		}
		int num = this.int_2 << 2;
		int num2 = num++;
		int num3 = num++;
		int num4 = num++;
		this.int_2 = (this.int_2 + 1) % this.Count;
		this.vector3_0[num2] = -vector;
		this.vector3_0[num3] = -vector2;
		this.vector3_0[num4] = vector;
		this.vector3_0[num] = vector2;
		if (this.bool_0)
		{
			this.vector2_1[num2] = new Vector2(0f, 0f);
			this.vector2_1[num3] = new Vector2(0f, 1f);
			this.vector2_1[num4] = new Vector2(1f, 1f);
			this.vector2_1[num] = new Vector2(1f, 0f);
		}
		else
		{
			Vector2[] array = this.vector2_0[this.gclass2609_0.Get()];
			this.vector2_1[num2] = array[0];
			this.vector2_1[num3] = array[1];
			this.vector2_1[num4] = array[2];
			this.vector2_1[num] = array[3];
		}
		this.vector2_2[num2] = (this.vector2_2[num3] = (this.vector2_2[num4] = (this.vector2_2[num] = new Vector2(Time.time + durationTime + addTime, durationTime))));
		base.enabled = true;
	}

	// Token: 0x0600492A RID: 18730 RVA: 0x001A87F7 File Offset: 0x001A69F7
	public void LateUpdate()
	{
		this.mesh_0.vertices = this.vector3_0;
		this.mesh_0.uv = this.vector2_1;
		this.mesh_0.uv2 = this.vector2_2;
		base.enabled = false;
	}

	// Token: 0x04003EBC RID: 16060
	public int Count = 2048;

	// Token: 0x04003EBD RID: 16061
	public int TileSheetRows = 1;

	// Token: 0x04003EBE RID: 16062
	public int TileSheetColumns = 1;

	// Token: 0x04003EBF RID: 16063
	private Vector2[][] vector2_0;

	// Token: 0x04003EC0 RID: 16064
	private Vector3[] vector3_0;

	// Token: 0x04003EC1 RID: 16065
	private Vector2[] vector2_1;

	// Token: 0x04003EC2 RID: 16066
	private Vector2[] vector2_2;

	// Token: 0x04003EC3 RID: 16067
	private int[] int_0;

	// Token: 0x04003EC4 RID: 16068
	private Mesh mesh_0;

	// Token: 0x04003EC5 RID: 16069
	private int int_1;

	// Token: 0x04003EC6 RID: 16070
	private bool bool_0;

	// Token: 0x04003EC7 RID: 16071
	private int int_2;

	// Token: 0x04003EC8 RID: 16072
	private GClass2608.GClass2609 gclass2609_0;
}
