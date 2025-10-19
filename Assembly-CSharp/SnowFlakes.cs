using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000942 RID: 2370
public class SnowFlakes : MonoBehaviour
{
	// Token: 0x17000B42 RID: 2882
	// (get) Token: 0x06004CB5 RID: 19637 RVA: 0x001AB0E5 File Offset: 0x001A92E5
	// (set) Token: 0x06004CB6 RID: 19638 RVA: 0x001AB0ED File Offset: 0x001A92ED
	public float StormFactor { get; set; }

	// Token: 0x06004CB7 RID: 19639 RVA: 0x003B2884 File Offset: 0x003B0A84
	public void Start()
	{
		this.material_0 = this.Close.CopyToPreventMaterialChangeInEditor();
		this.material_1 = this.Far.CopyToPreventMaterialChangeInEditor();
		this.light_0 = GClass4.Instance.LightObject;
		this.meshRenderer_0 = new MeshRenderer[]
		{
			this.method_5(16383, this.material_0, "close"),
			this.method_5(16383, this.material_1, "far")
		};
		this.material_2 = this.Close.CopyToPreventMaterialChangeInEditor();
		this.material_3 = this.Far.CopyToPreventMaterialChangeInEditor();
		bool flag = SystemInfo.systemMemorySize < 2000;
		this.meshRenderer_1 = new MeshRenderer[]
		{
			this.method_5(flag ? 8191 : 16383, this.material_2, "close in storm"),
			this.method_5(flag ? 4095 : 16383, this.material_3, "far in storm")
		};
		this.Update();
	}

	// Token: 0x06004CB8 RID: 19640 RVA: 0x003B2988 File Offset: 0x003B0B88
	public void Update()
	{
		if (this.meshRenderer_0 == null)
		{
			return;
		}
		this.method_2();
		bool flag = this.Intensity > 0.001f;
		for (int i = 0; i < this.meshRenderer_0.Length; i++)
		{
			MeshRenderer meshRenderer = this.meshRenderer_0[i];
			if (meshRenderer.enabled != flag)
			{
				meshRenderer.enabled = flag;
			}
		}
		flag = (flag && this.StormFactor > 0.001f);
		for (int j = 0; j < this.meshRenderer_1.Length; j++)
		{
			MeshRenderer meshRenderer2 = this.meshRenderer_1[j];
			if (meshRenderer2.enabled != flag)
			{
				meshRenderer2.enabled = flag;
			}
		}
	}

	// Token: 0x06004CB9 RID: 19641 RVA: 0x003B2A24 File Offset: 0x003B0C24
	public void method_0()
	{
		Vector2 vector = Vector2.LerpUnclamped(this.FlakesSizeMin, this.FlakesSizeMax, this.Intensity);
		this.material_0.SetVector(SnowFlakes.int_5, vector);
		Vector2 v = vector * this.FlakesFarSizeFactor;
		this.material_1.SetVector(SnowFlakes.int_5, v);
		this.material_2.SetVector(SnowFlakes.int_5, vector);
		this.material_3.SetVector(SnowFlakes.int_5, v);
	}

	// Token: 0x06004CBA RID: 19642 RVA: 0x001AB0F6 File Offset: 0x001A92F6
	public ComputeBuffer method_1<T>(List<T> data, int tailReserveCount)
	{
		if (data.Count == 0)
		{
			Debug.LogError("Zero data!");
			return null;
		}
		ComputeBuffer computeBuffer = new ComputeBuffer(data.Count + tailReserveCount, Marshal.SizeOf<T>());
		computeBuffer.SetData(data.ToArray(), 0, 0, data.Count);
		return computeBuffer;
	}

	// Token: 0x06004CBB RID: 19643 RVA: 0x003B2AB0 File Offset: 0x003B0CB0
	public void method_2()
	{
		this.method_0();
		float num = Mathf.LerpUnclamped(this.MinMaxSideSpeed.x, this.MinMaxSideSpeed.y, this.Intensity);
		num += this.StormFactor * this.StormSideSpeed;
		int num2 = 0;
		this.method_3(ref this.list_0);
		if (this._lightsPropertiesComputeBuffer == null)
		{
			this._lightsPropertiesComputeBuffer = this.method_1<SnowFlakes.Struct161>(this.list_0, 0);
		}
		else
		{
			this._lightsPropertiesComputeBuffer.SetData<SnowFlakes.Struct161>(this.list_0);
		}
		this.method_4(this.material_0, num, (float)num2);
		this.method_4(this.material_1, num, (float)num2);
		this.method_4(this.material_2, num, (float)num2);
		this.method_4(this.material_3, num, (float)num2);
	}

	// Token: 0x06004CBC RID: 19644 RVA: 0x003B2B70 File Offset: 0x003B0D70
	public void method_3(ref List<SnowFlakes.Struct161> props)
	{
		if (this.light_0 == null)
		{
			if (props.Count > 0)
			{
				return;
			}
			SnowFlakes.Struct161 item = new SnowFlakes.Struct161
			{
				pos = Vector3.zero,
				dir = Vector3.down,
				color = this.DefaultColor,
				worldToLight = Matrix4x4.identity
			};
			props.Add(item);
			return;
		}
		else
		{
			SnowFlakes.Struct161 @struct = default(SnowFlakes.Struct161);
			@struct.pos = this.light_0.transform.position;
			@struct.pos.w = 1f;
			@struct.dir = this.light_0.transform.forward;
			Vector3 a = new Vector3(this.light_0.color.r, this.light_0.color.g, this.light_0.color.b);
			@struct.color = a * this.light_0.intensity;
			@struct.worldToLight = this.light_0.transform.worldToLocalMatrix;
			if (props.Count > 0)
			{
				props[0] = @struct;
				return;
			}
			props.Add(@struct);
			return;
		}
	}

	// Token: 0x06004CBD RID: 19645 RVA: 0x001AB132 File Offset: 0x001A9332
	public void method_4(Material material, float sideSpeed, float rainDensity)
	{
		material.SetFloat(SnowFlakes.int_6, sideSpeed);
		material.SetBuffer("LightsParameters", this._lightsPropertiesComputeBuffer);
	}

	// Token: 0x06004CBE RID: 19646 RVA: 0x003B2CB8 File Offset: 0x003B0EB8
	public MeshRenderer method_5(int particlesCount, Material material, string caption)
	{
		GameObject gameObject = new GameObject(string.Format("SnowFlakes {0} ({1})", caption, particlesCount));
		gameObject.transform.parent = base.transform;
		gameObject.AddComponent<MeshFilter>().mesh = Class688.smethod_0(particlesCount);
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.material = material;
		meshRenderer.enabled = false;
		return meshRenderer;
	}

	// Token: 0x040043F4 RID: 17396
	private const int int_0 = 2000;

	// Token: 0x040043F5 RID: 17397
	private const float float_0 = 0.001f;

	// Token: 0x040043F6 RID: 17398
	private const int int_1 = 16383;

	// Token: 0x040043F7 RID: 17399
	private const int int_2 = 8191;

	// Token: 0x040043F8 RID: 17400
	private const int int_3 = 4095;

	// Token: 0x040043F9 RID: 17401
	private static readonly int int_4 = Shader.PropertyToID("_FallingVector");

	// Token: 0x040043FA RID: 17402
	private static readonly int int_5 = Shader.PropertyToID("_FlakesSize");

	// Token: 0x040043FB RID: 17403
	private static readonly int int_6 = Shader.PropertyToID("_SideSpeed");

	// Token: 0x040043FC RID: 17404
	[SerializeField]
	private Color DefaultColor = new Color(0.1f, 0.1f, 0.1f);

	// Token: 0x040043FD RID: 17405
	[SerializeField]
	public Vector2 FlakesSizeMin = new Vector2(0.021f, 0.0251f);

	// Token: 0x040043FE RID: 17406
	[SerializeField]
	public Vector2 FlakesSizeMax = new Vector2(0.041f, 0.0451f);

	// Token: 0x040043FF RID: 17407
	[Range(0f, 1f)]
	public float FlakesFarSizeFactor = 1f;

	// Token: 0x04004400 RID: 17408
	[Range(0f, 1f)]
	public float StormSideSpeed = 0.03f;

	// Token: 0x04004401 RID: 17409
	[GAttribute6(0f, 1f, -1f)]
	public Vector2 MinMaxSideSpeed = new Vector2(0f, 1f);

	// Token: 0x04004402 RID: 17410
	[Range(0f, 1f)]
	public float DropsAlphaClose = 0.116f;

	// Token: 0x04004403 RID: 17411
	[Range(0f, 1f)]
	public float MinAmbient = 0.2f;

	// Token: 0x04004404 RID: 17412
	[Range(0f, 1f)]
	public float MinAmbientAddition = 0.4f;

	// Token: 0x04004405 RID: 17413
	[Range(0f, 1f)]
	public float MinAmbientAdditionCoef;

	// Token: 0x04004406 RID: 17414
	public Material Close;

	// Token: 0x04004407 RID: 17415
	public Material Far;

	// Token: 0x04004408 RID: 17416
	private Material material_0;

	// Token: 0x04004409 RID: 17417
	private Material material_1;

	// Token: 0x0400440A RID: 17418
	private Material material_2;

	// Token: 0x0400440B RID: 17419
	private Material material_3;

	// Token: 0x0400440C RID: 17420
	private MeshRenderer[] meshRenderer_0;

	// Token: 0x0400440D RID: 17421
	private MeshRenderer[] meshRenderer_1;

	// Token: 0x0400440E RID: 17422
	private Light light_0;

	// Token: 0x0400440F RID: 17423
	public ComputeBuffer _lightsPropertiesComputeBuffer;

	// Token: 0x04004410 RID: 17424
	public float Intensity;

	// Token: 0x04004411 RID: 17425
	[CompilerGenerated]
	private float float_1;

	// Token: 0x04004412 RID: 17426
	private List<SnowFlakes.Struct161> list_0 = new List<SnowFlakes.Struct161>();

	// Token: 0x020025CB RID: 9675
	public struct Struct161
	{
		// Token: 0x0400DE06 RID: 56838
		public Vector4 pos;

		// Token: 0x0400DE07 RID: 56839
		public Vector3 dir;

		// Token: 0x0400DE08 RID: 56840
		public Vector3 color;

		// Token: 0x0400DE09 RID: 56841
		public Matrix4x4 worldToLight;
	}
}
