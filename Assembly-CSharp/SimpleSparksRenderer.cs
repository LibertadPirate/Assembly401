using System;
using UnityEngine;

// Token: 0x020008D8 RID: 2264
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class SimpleSparksRenderer : MonoBehaviour
{
	// Token: 0x06004951 RID: 18769 RVA: 0x0039ED14 File Offset: 0x0039CF14
	public void OnValidate()
	{
		this.Segments = Math.Max(this.Segments, 2);
		this.Count = Math.Max(this.Count, 1);
		int num = this.Segments + 1 << 1;
		int val = 65535 / num;
		this.Count = Math.Min(this.Count, val);
	}

	// Token: 0x06004952 RID: 18770 RVA: 0x0039ED6C File Offset: 0x0039CF6C
	public void Awake()
	{
		int num = this.Segments + 1 << 1;
		int num2 = this.Count * num;
		int num3 = this.Count * this.Segments * 6;
		this.vector3_0 = new Vector3[num2];
		int[] triangles = new int[num3];
		Vector2[] array = new Vector2[num2];
		Vector2[] array2 = new Vector2[num2];
		Vector2[] array3 = new Vector2[num2];
		this.vector3_1 = new Vector3[num2];
		this.vector4_0 = new Vector4[num2];
		this.color32_0 = new Color32[num2];
		for (int i = 0; i < this.Count; i++)
		{
			this.Fill(i, array, array2, triangles);
		}
		float[] array4 = new float[num];
		for (int j = 0; j < this.Segments + 1; j++)
		{
			float num4 = (float)Mathf.Clamp(j - 1, 0, this.Segments - 2) / (float)(this.Segments - 2);
			array4[j << 1] = (array4[(j << 1) + 1] = num4);
		}
		int k = 0;
		int num5 = 0;
		while (k < this.Count)
		{
			float value = UnityEngine.Random.value;
			int l = 0;
			while (l < num)
			{
				array3[num5] = new Vector2(array4[l], value);
				l++;
				num5++;
			}
			k++;
		}
		if (this.mesh_0 != null)
		{
			UnityEngine.Object.Destroy(this.mesh_0);
		}
		this.bounds_0 = new Bounds(Vector3.zero, Vector3.zero);
		this.mesh_0 = new Mesh
		{
			vertices = this.vector3_0,
			triangles = triangles,
			uv = array,
			uv2 = array2,
			uv3 = array3,
			normals = this.vector3_1,
			tangents = this.vector4_0,
			colors32 = this.color32_0,
			name = "SimpleSparksRenderer _mesh"
		};
		base.GetComponent<MeshFilter>().mesh = this.mesh_0;
		this.renderer_0 = base.GetComponent<Renderer>();
		this.materialPropertyBlock_0 = new MaterialPropertyBlock();
	}

	// Token: 0x06004953 RID: 18771 RVA: 0x001A89FC File Offset: 0x001A6BFC
	public void OnDestroy()
	{
		if (this.mesh_0 != null)
		{
			UnityEngine.Object.Destroy(this.mesh_0);
		}
	}

	// Token: 0x06004954 RID: 18772 RVA: 0x0039EF64 File Offset: 0x0039D164
	public void Fill(int pos, Vector2[] uv0, Vector2[] uv1, int[] triangles)
	{
		int num = this.Segments + 1;
		int num2 = num << 1;
		int num3 = pos * num2;
		int num4 = num - 1;
		for (int i = 1; i < num4; i++)
		{
			int num5 = num3 + (i << 1);
			int num6 = num5 + 1;
			uv0[num5] = new Vector2(0.5f, 0f);
			uv0[num6] = new Vector2(0.5f, 1f);
			uv1[num5] = new Vector2(0f, -1f);
			uv1[num6] = new Vector2(0f, 1f);
		}
		int num7 = num3;
		int num8 = num3 + 1;
		uv0[num7] = new Vector2(0f, 0f);
		uv0[num8] = new Vector2(0f, 1f);
		uv1[num7] = new Vector2(-1f, -1f);
		uv1[num8] = new Vector2(-1f, 1f);
		int num9 = num3 + num2 - 2;
		int num10 = num9 + 1;
		uv0[num9] = new Vector2(1f, 0f);
		uv0[num10] = new Vector2(1f, 1f);
		uv1[num9] = new Vector2(1f, -1f);
		uv1[num10] = new Vector2(1f, 1f);
		int num11 = pos * this.Segments * 6;
		for (int j = 0; j < this.Segments; j++)
		{
			int num12 = num3 + (j << 1);
			int num13 = num12++;
			int num14 = num12++;
			int num15 = num12++;
			triangles[num11++] = num13;
			triangles[num11++] = num15;
			triangles[num11++] = num12;
			triangles[num11++] = num12;
			triangles[num11++] = num14;
			triangles[num11++] = num13;
		}
	}

	// Token: 0x06004955 RID: 18773 RVA: 0x0039F154 File Offset: 0x0039D354
	public void EmitSeg(Vector3 position, Vector3 velocity, float time, float gravity, float drag, float lifeTime, byte emission = 255, byte size = 255, byte turbulence = 255, byte frequency = 255)
	{
		int num = this.Segments + 1 << 1;
		int i = this.int_0 * num;
		int num2 = i + num;
		int num3 = 0;
		while (i < num2)
		{
			this.vector3_0[i] = position;
			this.vector3_1[i] = velocity;
			this.vector4_0[i] = new Vector4(time, lifeTime, gravity, drag);
			this.color32_0[i] = new Color32(emission, size, turbulence, frequency);
			num3++;
			i++;
		}
		this.int_0++;
		if (this.int_0 >= this.Count)
		{
			this.int_0 = 0;
		}
		float size2 = (velocity.x + velocity.y + velocity.z) * lifeTime + gravity * lifeTime * lifeTime;
		SimpleSparksRenderer.ExpandBoundsFast(ref this.bounds_0, position, size2);
		this.bool_0 = true;
	}

	// Token: 0x06004956 RID: 18774 RVA: 0x0039F230 File Offset: 0x0039D430
	public static void ExpandBoundsFast(ref Bounds bounds, Vector3 position, float size)
	{
		position.x = ((position.x > 0f) ? position.x : (-position.x));
		position.y = ((position.y > 0f) ? position.y : (-position.y));
		position.z = ((position.z > 0f) ? position.z : (-position.z));
		position.x += size;
		position.y += size;
		position.z += size;
		Vector3 extents = bounds.extents;
		extents.x = ((extents.x > position.x) ? extents.x : position.x);
		extents.y = ((extents.y > position.y) ? extents.y : position.y);
		extents.z = ((extents.z > position.z) ? extents.z : position.z);
		bounds.extents = extents;
	}

	// Token: 0x06004957 RID: 18775 RVA: 0x0039F344 File Offset: 0x0039D544
	public void LateUpdate()
	{
		if (!this.bool_0)
		{
			return;
		}
		this.mesh_0.vertices = this.vector3_0;
		this.mesh_0.normals = this.vector3_1;
		this.mesh_0.tangents = this.vector4_0;
		this.mesh_0.colors32 = this.color32_0;
		this.mesh_0.bounds = this.bounds_0;
		this.bool_0 = false;
	}

	// Token: 0x06004958 RID: 18776 RVA: 0x0039F3B8 File Offset: 0x0039D5B8
	public void Update()
	{
		this.materialPropertyBlock_0.SetFloat(SimpleSparksRenderer.int_1, Time.time);
		this.materialPropertyBlock_0.SetFloat(SimpleSparksRenderer.int_2, this.float_0);
		this.renderer_0.SetPropertyBlock(this.materialPropertyBlock_0);
		this.float_0 = Time.time;
	}

	// Token: 0x04003F08 RID: 16136
	public int Segments;

	// Token: 0x04003F09 RID: 16137
	public int Count = 250;

	// Token: 0x04003F0A RID: 16138
	private Vector3[] vector3_0;

	// Token: 0x04003F0B RID: 16139
	private Vector3[] vector3_1;

	// Token: 0x04003F0C RID: 16140
	private Vector4[] vector4_0;

	// Token: 0x04003F0D RID: 16141
	private Color32[] color32_0;

	// Token: 0x04003F0E RID: 16142
	private Mesh mesh_0;

	// Token: 0x04003F0F RID: 16143
	private Bounds bounds_0;

	// Token: 0x04003F10 RID: 16144
	private bool bool_0;

	// Token: 0x04003F11 RID: 16145
	private int int_0;

	// Token: 0x04003F12 RID: 16146
	private float float_0;

	// Token: 0x04003F13 RID: 16147
	private Renderer renderer_0;

	// Token: 0x04003F14 RID: 16148
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x04003F15 RID: 16149
	private static readonly int int_1 = Shader.PropertyToID("_MainTime");

	// Token: 0x04003F16 RID: 16150
	private static readonly int int_2 = Shader.PropertyToID("_LastMainTime");
}
