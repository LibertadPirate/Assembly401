using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200091F RID: 2335
public class RainFallDrops : MonoBehaviour
{
	// Token: 0x17000B22 RID: 2850
	// (get) Token: 0x06004BB6 RID: 19382 RVA: 0x001AA2D1 File Offset: 0x001A84D1
	// (set) Token: 0x06004BB7 RID: 19383 RVA: 0x001AA2D9 File Offset: 0x001A84D9
	public float Intensity
	{
		get
		{
			return this._intensity;
		}
		set
		{
			this._intensity = Mathf.Clamp01(value);
		}
	}

	// Token: 0x06004BB8 RID: 19384 RVA: 0x003AE3CC File Offset: 0x003AC5CC
	public void Init()
	{
		if (this.material_0 == null)
		{
			this.material_0 = this._close.CopyToPreventMaterialChangeInEditor();
		}
		if (this.meshRenderer_0 == null)
		{
			this.meshRenderer_0 = this.method_1(this.Count, this.material_0);
		}
		GClass989.OnScreenChange += this.method_0;
		this.method_0();
	}

	// Token: 0x06004BB9 RID: 19385 RVA: 0x001AA2E7 File Offset: 0x001A84E7
	public void method_0()
	{
		this.material_0.SetFloat(RainFallDrops.int_1, this.DropsAlphaClose);
	}

	// Token: 0x06004BBA RID: 19386 RVA: 0x001AA2FF File Offset: 0x001A84FF
	public void Update()
	{
		if (this.meshRenderer_0 == null)
		{
			return;
		}
		this.meshRenderer_0.enabled = (this.Intensity > this._intensityThreshold);
		this.method_2();
	}

	// Token: 0x06004BBB RID: 19387 RVA: 0x001AA32F File Offset: 0x001A852F
	public void OnDestroy()
	{
		if (this.gameObject_0 != null)
		{
			UnityEngine.Object.Destroy(this.gameObject_0);
		}
	}

	// Token: 0x06004BBC RID: 19388 RVA: 0x003AE438 File Offset: 0x003AC638
	public MeshRenderer method_1(int particlesCount, Material material)
	{
		this.gameObject_0 = new GameObject("RainFall(" + particlesCount.ToString() + ")");
		this.gameObject_0.transform.parent = base.transform;
		this.gameObject_0.AddComponent<MeshFilter>().mesh = RainFallDrops.smethod_0(particlesCount);
		MeshRenderer meshRenderer = this.gameObject_0.AddComponent<MeshRenderer>();
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.material = material;
		return meshRenderer;
	}

	// Token: 0x06004BBD RID: 19389 RVA: 0x003AE4AC File Offset: 0x003AC6AC
	public void method_2()
	{
		this.material_0.SetVector(RainFallDrops.int_2, RainController.FallingVectorV3);
		this.material_0.SetFloat(RainFallDrops.int_3, this.Intensity);
		this.material_0.SetFloat(RainFallDrops.int_4, this.SideSpeed * Mathf.LerpUnclamped(this.MinMaxSideSpeed.x, this.MinMaxSideSpeed.y, this.Intensity));
		this.material_0.SetFloat(RainFallDrops.int_5, Mathf.LerpUnclamped(this.MinMaxDensity.x, this.MinMaxDensity.y, this.Intensity));
		float x = (float)Screen.height / (float)Screen.width;
		Vector2 vector = Vector2.LerpUnclamped(this.MinSize, this.MaxSize, this.Intensity);
		vector = Vector2.Scale(vector, new Vector2(x, 1f));
		this.material_0.SetVector(RainFallDrops.int_6, vector);
		this.material_0.SetFloat(RainFallDrops.int_7, this.MinAmbient + this.MinAmbientAddition * this.MinAmbientAdditionCoef);
	}

	// Token: 0x06004BBE RID: 19390 RVA: 0x003AE5C4 File Offset: 0x003AC7C4
	public static Mesh smethod_0(int count)
	{
		int num = count << 2;
		Vector3[] array = new Vector3[num];
		Vector4[] array2 = new Vector4[num];
		Vector3[] array3 = new Vector3[num];
		Vector2[] array4 = new Vector2[num];
		Vector2[] array5 = new Vector2[num];
		int[] array6 = new int[count * 6];
		int i = 0;
		int num2 = 0;
		while (i < count)
		{
			int num3 = i << 2;
			array6[num2++] = num3;
			array6[num2++] = num3 + 1;
			array6[num2++] = num3 + 2;
			array6[num2++] = num3 + 2;
			array6[num2++] = num3 + 3;
			array6[num2++] = num3;
			i++;
		}
		int j = 0;
		int num4 = 0;
		while (j < count)
		{
			int num5 = num4++;
			int num6 = num4++;
			int num7 = num4++;
			int num8 = num4++;
			array4[num5] = new Vector2(0f, 1f);
			array4[num6] = new Vector2(0f, 0f);
			array4[num7] = new Vector2(1f, 0f);
			array4[num8] = new Vector2(1f, 1f);
			float num9 = UnityEngine.Random.Range(0.1f, 0.6f);
			float num10 = UnityEngine.Random.Range(num9, 1f);
			array5[num5] = new Vector2(-num9, num10);
			array5[num6] = new Vector2(-num9, -num10);
			array5[num7] = new Vector2(num9, -num10);
			array5[num8] = new Vector2(num9, num10);
			array[num5] = (array[num6] = (array[num7] = (array[num8] = new Vector3(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value))));
			array2[num5] = (array2[num6] = (array2[num7] = (array2[num8] = new Vector4((UnityEngine.Random.value - 0.5f) * 100f, (UnityEngine.Random.value - 0.5f) * 100f, (UnityEngine.Random.value - 0.5f) * 100f, (UnityEngine.Random.value - 0.5f) * 100f))));
			array3[num5] = (array3[num6] = (array3[num7] = (array3[num8] = Vector3.zero)));
			j++;
		}
		return new Mesh
		{
			vertices = array,
			normals = array3,
			tangents = array2,
			uv = array4,
			uv2 = array5,
			triangles = array6,
			bounds = new Bounds(Vector3.zero, Vector3.one * float.MaxValue),
			name = "RainFallDrops GetMesh"
		};
	}

	// Token: 0x0400427D RID: 17021
	[SerializeField]
	[Range(0f, 1f)]
	private float _intensity = 1f;

	// Token: 0x0400427E RID: 17022
	[SerializeField]
	[Range(0f, 1f)]
	private float _intensityThreshold = 0.001f;

	// Token: 0x0400427F RID: 17023
	[Range(128f, 16383f)]
	public int Count = 8191;

	// Token: 0x04004280 RID: 17024
	public Vector2 MinSize = new Vector2(0.04f, 0.15f);

	// Token: 0x04004281 RID: 17025
	public Vector2 MaxSize = new Vector2(0.04f, 0.15f);

	// Token: 0x04004282 RID: 17026
	[GAttribute6(0f, 1f, -1f)]
	public Vector2 MinMaxSideSpeed = new Vector2(0f, 1f);

	// Token: 0x04004283 RID: 17027
	[GAttribute6(0f, 2f, -1f)]
	public Vector2 MinMaxDensity = new Vector2(0f, 1f);

	// Token: 0x04004284 RID: 17028
	[SerializeField]
	private Material _close;

	// Token: 0x04004285 RID: 17029
	[SerializeField]
	[Range(0f, 1f)]
	public float DropsAlphaClose = 0.116f;

	// Token: 0x04004286 RID: 17030
	[SerializeField]
	[Range(0f, 1f)]
	public float MinAmbient = 0.2f;

	// Token: 0x04004287 RID: 17031
	[SerializeField]
	[Range(0f, 1f)]
	public float MinAmbientAddition = 0.4f;

	// Token: 0x04004288 RID: 17032
	[SerializeField]
	[Range(0f, 1f)]
	public float MinAmbientAdditionCoef;

	// Token: 0x04004289 RID: 17033
	public float SideSpeed;

	// Token: 0x0400428A RID: 17034
	private const int int_0 = 16383;

	// Token: 0x0400428B RID: 17035
	private MeshRenderer meshRenderer_0;

	// Token: 0x0400428C RID: 17036
	private GameObject gameObject_0;

	// Token: 0x0400428D RID: 17037
	private Material material_0;

	// Token: 0x0400428E RID: 17038
	private static readonly int int_1 = Shader.PropertyToID("_AlphaMult");

	// Token: 0x0400428F RID: 17039
	private static readonly int int_2 = Shader.PropertyToID("_FallingVector");

	// Token: 0x04004290 RID: 17040
	private static readonly int int_3 = Shader.PropertyToID("_Intensity");

	// Token: 0x04004291 RID: 17041
	private static readonly int int_4 = Shader.PropertyToID("_SideSpeed");

	// Token: 0x04004292 RID: 17042
	private static readonly int int_5 = Shader.PropertyToID("_RainDensity");

	// Token: 0x04004293 RID: 17043
	private static readonly int int_6 = Shader.PropertyToID("_Size");

	// Token: 0x04004294 RID: 17044
	private static readonly int int_7 = Shader.PropertyToID("_MinAmbient");
}
