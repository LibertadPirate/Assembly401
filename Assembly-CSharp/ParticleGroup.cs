using System;
using UnityEngine;

// Token: 0x0200096A RID: 2410
public class ParticleGroup : MonoBehaviour
{
	// Token: 0x06004EA4 RID: 20132 RVA: 0x001AC556 File Offset: 0x001AA756
	public void Awake()
	{
		this.method_0();
	}

	// Token: 0x06004EA5 RID: 20133 RVA: 0x001AC55E File Offset: 0x001AA75E
	public void OnDrawGizmos()
	{
		this.method_0();
	}

	// Token: 0x06004EA6 RID: 20134 RVA: 0x003BF36C File Offset: 0x003BD56C
	public void method_0()
	{
		if (this.meshRenderer_0 == null)
		{
			this.meshRenderer_0 = (base.GetComponent<MeshRenderer>() ?? base.gameObject.AddComponent<MeshRenderer>());
		}
		if (this.meshFilter_0 == null)
		{
			this.meshFilter_0 = (base.GetComponent<MeshFilter>() ?? base.gameObject.AddComponent<MeshFilter>());
		}
		if (this.vector3_0 == null || this.vector3_0.Length != base.transform.childCount)
		{
			this.vector3_0 = new Vector3[base.transform.childCount];
			this.vector3_1 = new Vector3[base.transform.childCount];
			this.float_0 = new float[base.transform.childCount];
		}
		int num = 0;
		bool flag = false;
		foreach (object obj in base.transform)
		{
			Transform transform = (Transform)obj;
			if (this.vector3_0[num] != transform.localPosition || this.vector3_1[num] != transform.localScale || this.float_0[num] != transform.eulerAngles.x)
			{
				this.vector3_0[num] = transform.localPosition;
				this.vector3_1[num] = transform.localScale;
				this.float_0[num] = transform.eulerAngles.x;
				flag = true;
			}
			num++;
		}
		if (flag)
		{
			this.meshFilter_0.mesh = this.method_1();
		}
	}

	// Token: 0x06004EA7 RID: 20135 RVA: 0x003BF518 File Offset: 0x003BD718
	public Mesh method_1()
	{
		int num = this.vector3_0.Length;
		int num2 = num << 2;
		Vector3[] array = new Vector3[num2];
		Vector2[] array2 = new Vector2[num2];
		Vector2[] array3 = new Vector2[num2];
		int[] array4 = new int[num * 6];
		int i = 0;
		int num3 = 0;
		while (i < num)
		{
			int num4 = i << 2;
			array4[num3++] = num4;
			array4[num3++] = num4 + 1;
			array4[num3++] = num4 + 2;
			array4[num3++] = num4 + 2;
			array4[num3++] = num4 + 3;
			array4[num3++] = num4;
			i++;
		}
		int j = 0;
		int num5 = 0;
		while (j < num)
		{
			int num6 = num5++;
			int num7 = num5++;
			int num8 = num5++;
			int num9 = num5++;
			array2[num6] = new Vector2(0f, 1f);
			array2[num7] = new Vector2(0f, 0f);
			array2[num8] = new Vector2(1f, 0f);
			array2[num9] = new Vector2(1f, 1f);
			Vector2 vector = this.vector3_1[j];
			float f = this.float_0[j];
			float num10 = Mathf.Cos(f);
			float num11 = Mathf.Sin(f);
			float num12 = vector.x * num10;
			float num13 = vector.y * -num11;
			float num14 = vector.x * num11;
			float num15 = vector.y * num10;
			array3[num6] = new Vector2(-num12 - num13, -num14 - num15);
			array3[num7] = new Vector2(-num12 + num13, -num14 + num15);
			array3[num8] = new Vector2(num12 + num13, num14 + num15);
			array3[num9] = new Vector2(num12 - num13, num14 - num15);
			array[num6] = (array[num7] = (array[num8] = (array[num9] = this.vector3_0[j])));
			j++;
		}
		return new Mesh
		{
			vertices = array,
			uv = array2,
			uv2 = array3,
			triangles = array4,
			name = "ParticleGroup GetMesh"
		};
	}

	// Token: 0x040045D8 RID: 17880
	private Vector3[] vector3_0;

	// Token: 0x040045D9 RID: 17881
	private Vector3[] vector3_1;

	// Token: 0x040045DA RID: 17882
	private float[] float_0;

	// Token: 0x040045DB RID: 17883
	private MeshRenderer meshRenderer_0;

	// Token: 0x040045DC RID: 17884
	private MeshFilter meshFilter_0;
}
