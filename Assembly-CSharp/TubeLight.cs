using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200085E RID: 2142
[ExecuteInEditMode]
public class TubeLight : BaseLight
{
	// Token: 0x17000A85 RID: 2693
	// (get) Token: 0x06004523 RID: 17699 RVA: 0x001A5A8C File Offset: 0x001A3C8C
	public bool Boolean_0
	{
		get
		{
			return this.m_RenderSource && this.m_Radius >= 0.001f;
		}
	}

	// Token: 0x06004524 RID: 17700 RVA: 0x001A5AA8 File Offset: 0x001A3CA8
	public void Start()
	{
		if (!this.method_0())
		{
			return;
		}
		this.method_2(true);
		this.method_3();
		this.method_11();
	}

	// Token: 0x06004525 RID: 17701 RVA: 0x00380F9C File Offset: 0x0037F19C
	public bool method_0()
	{
		if (this.bool_0)
		{
			return true;
		}
		if (!(this.m_ProxyShader == null) && !(this.m_Sphere == null) && !(this.m_Capsule == null))
		{
			this.material_0 = new Material(this.m_ProxyShader);
			this.material_0.hideFlags = HideFlags.HideAndDontSave;
			this.mesh_0 = UnityEngine.Object.Instantiate<Mesh>(this.m_Capsule);
			this.mesh_0.hideFlags = HideFlags.HideAndDontSave;
			base.gameObject.GetComponent<MeshFilter>().sharedMesh = this.mesh_0;
			this.renderer_0 = base.gameObject.GetComponent<MeshRenderer>();
			this.renderer_0.enabled = true;
			this.material_1 = this.renderer_0.sharedMaterials;
			this.transform_0 = base.transform;
			this.method_12(this.ShadowCube, this.vector4_2);
			this.method_12(this.InvertedShadowCube, this.vector4_3);
			this.bool_0 = true;
			return true;
		}
		return false;
	}

	// Token: 0x06004526 RID: 17702 RVA: 0x003810A0 File Offset: 0x0037F2A0
	public override void OnEnable()
	{
		base.OnEnable();
		if (this.materialPropertyBlock_0 == null)
		{
			this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		}
		if (!this.method_0())
		{
			return;
		}
		this.method_2(true);
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_5));
		if (this.renderer_0 == null)
		{
			this.renderer_0 = base.GetComponent<MeshRenderer>();
		}
		this.renderer_0.enabled = true;
		this.material_1 = this.renderer_0.sharedMaterials;
		this.method_11();
	}

	// Token: 0x06004527 RID: 17703 RVA: 0x00381134 File Offset: 0x0037F334
	public override void OnDisable()
	{
		base.OnDisable();
		this.method_1();
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_5));
		if (this.renderer_0 == null)
		{
			this.renderer_0 = base.GetComponent<MeshRenderer>();
		}
		this.renderer_0.enabled = false;
	}

	// Token: 0x06004528 RID: 17704 RVA: 0x001A5AC6 File Offset: 0x001A3CC6
	public override void OnDestroy()
	{
		base.OnDestroy();
		if (this.material_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.material_0);
		}
		if (this.mesh_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.mesh_0);
		}
		this.method_1();
	}

	// Token: 0x06004529 RID: 17705 RVA: 0x00381194 File Offset: 0x0037F394
	public void method_1()
	{
		foreach (KeyValuePair<Camera, CommandBuffer> keyValuePair in this.dictionary_0)
		{
			if (keyValuePair.Key != null && keyValuePair.Value != null)
			{
				keyValuePair.Key.RemoveCommandBuffer(TubeLight.cameraEvent_0, keyValuePair.Value);
			}
		}
		this.dictionary_0.Clear();
	}

	// Token: 0x0600452A RID: 17706 RVA: 0x003811FC File Offset: 0x0037F3FC
	public void method_2(bool forceUpdate = false)
	{
		bool flag = Math.Abs(this.m_Length - this.float_0) > 0.01f;
		bool flag2 = Math.Abs(this.m_Radius - this.float_3) > 0.01f;
		bool flag3 = Math.Abs(this.m_Range - this.float_2) > 0.01f;
		bool flag4 = this.Boolean_0 != this.bool_1;
		if (!flag2 && !flag3 && !flag && !flag4 && !forceUpdate)
		{
			return;
		}
		this.m_Range = Mathf.Max(this.m_Range, 0f);
		this.m_Radius = Mathf.Max(this.m_Radius, 0.001f);
		this.m_Length = Mathf.Max(this.m_Length, 0f);
		this.m_Intensity = Mathf.Max(this.m_Intensity, 0f);
		Vector3 vector = this.Boolean_0 ? (Vector3.one * this.m_Radius * 2f) : Vector3.one;
		if (this.transform_0.localScale != vector || flag)
		{
			this.float_0 = this.m_Length;
			Vector3[] vertices = this.m_Capsule.vertices;
			for (int i = 0; i < vertices.Length; i++)
			{
				if (this.Boolean_0)
				{
					Vector3[] array = vertices;
					int num = i;
					array[num].y = array[num].y + Mathf.Sign(vertices[i].y) * (-0.5f + 0.25f * this.m_Length / this.m_Radius);
				}
				else
				{
					vertices[i] = Vector3.one * 0.0001f;
				}
			}
			this.mesh_0.vertices = vertices;
		}
		this.transform_0.localScale = vector;
		float num2 = this.m_Range + this.m_Radius;
		num2 += 0.5f * this.m_Length;
		num2 *= 1.02f;
		num2 /= this.m_Radius;
		this.mesh_0.bounds = new Bounds(Vector3.zero, Vector3.one * num2);
		this.float_3 = this.m_Radius;
		this.float_2 = this.m_Range;
		this.bool_1 = this.Boolean_0;
	}

	// Token: 0x0600452B RID: 17707 RVA: 0x00381430 File Offset: 0x0037F630
	public void method_3()
	{
		this.materialPropertyBlock_0.SetVector(TubeLight.int_12, this.m_SourceColor * Mathf.Sqrt(this.m_Intensity) * 2f);
		this.renderer_0.SetPropertyBlock(this.materialPropertyBlock_0);
	}

	// Token: 0x0600452C RID: 17708 RVA: 0x00381484 File Offset: 0x0037F684
	public override void ManualUpdate(float dt)
	{
		if (this.m_Intensity <= 0f)
		{
			if (this.dictionary_0.Count <= 0)
			{
				return;
			}
			this.method_1();
			this.renderer_0.enabled = false;
			return;
		}
		else
		{
			if (!this.method_0())
			{
				return;
			}
			this.method_2(false);
			this.renderer_0.enabled = true;
			this.method_11();
			return;
		}
	}

	// Token: 0x0600452D RID: 17709 RVA: 0x003814E4 File Offset: 0x0037F6E4
	public Color method_4()
	{
		if (QualitySettings.activeColorSpace == ColorSpace.Gamma)
		{
			return this.m_Color * this.m_Intensity;
		}
		return new Color(Mathf.GammaToLinearSpace(this.m_Color.r * this.m_Intensity), Mathf.GammaToLinearSpace(this.m_Color.g * this.m_Intensity), Mathf.GammaToLinearSpace(this.m_Color.b * this.m_Intensity), 1f);
	}

	// Token: 0x0600452E RID: 17710 RVA: 0x0038155C File Offset: 0x0037F75C
	public void method_5(Camera cam)
	{
		if (this.m_Intensity <= 0f)
		{
			return;
		}
		if (this.method_13(cam))
		{
			return;
		}
		if (!this.method_0())
		{
			return;
		}
		if (!cam.CompareTag("MainCamera") && !cam.CompareTag("OpticCamera"))
		{
			return;
		}
		this.method_6(cam);
	}

	// Token: 0x0600452F RID: 17711 RVA: 0x003815B0 File Offset: 0x0037F7B0
	public void method_6(Camera cam)
	{
		CommandBuffer commandBuffer;
		if (!this.dictionary_0.ContainsKey(cam))
		{
			commandBuffer = new CommandBuffer();
			commandBuffer.name = base.gameObject.name;
			this.dictionary_0[cam] = commandBuffer;
			cam.AddCommandBuffer(TubeLight.cameraEvent_0, commandBuffer);
			cam.depthTextureMode |= DepthTextureMode.Depth;
		}
		else
		{
			commandBuffer = this.dictionary_0[cam];
			commandBuffer.Clear();
		}
		this.method_7();
		this.method_9(commandBuffer, cam);
		this.method_10(commandBuffer);
		if (this.bool_4)
		{
			commandBuffer.DrawRenderer(this.ShadowRendererToDraw, this.ShadowRendererMaterial);
		}
		int num = 1;
		if (this.bool_4)
		{
			num++;
			if (this.IsShadowRendererInverted)
			{
				num++;
			}
		}
		commandBuffer.DrawMesh(this.m_Sphere, this.matrix4x4_0, this.material_0, 0, 0);
		commandBuffer.DrawMesh(this.m_Sphere, this.matrix4x4_0, this.material_0, 0, num);
	}

	// Token: 0x06004530 RID: 17712 RVA: 0x003816A0 File Offset: 0x0037F8A0
	public void method_7()
	{
		if (this.bool_5)
		{
			return;
		}
		Transform transform = base.transform;
		Vector3 up = transform.up;
		Vector3 vector = transform.position - 0.5f * up * this.m_Length;
		this.vector4_1 = new Vector4(up.x, up.y, up.z, 0f);
		float num = this.m_Range + this.m_Radius;
		num += 0.5f * (this.m_Length - this.m_Radius);
		this.vector4_0 = new Vector4(vector.x, vector.y, vector.z, 1f / (num * num));
		Matrix4x4 rhs = Matrix4x4.Scale(Vector3.one * num * 2.05f);
		this.matrix4x4_0 = transform.localToWorldMatrix * rhs;
		this.bool_2 = (this.ShadowCube != null && this.ShadowCube.gameObject.activeInHierarchy);
		this.bool_3 = (this.InvertedShadowCube != null && this.InvertedShadowCube.gameObject.activeInHierarchy);
		this.bool_4 = (this.ShadowRendererToDraw != null && this.ShadowRendererMaterial != null);
		this.method_8();
		this.bool_5 = true;
	}

	// Token: 0x06004531 RID: 17713 RVA: 0x00381800 File Offset: 0x0037FA00
	public void method_8()
	{
		this.int_1 = Shader.PropertyToID("_LightPos");
		this.int_2 = Shader.PropertyToID("_LightAxis");
		this.int_3 = Shader.PropertyToID("_LightAsQuad");
		this.int_4 = Shader.PropertyToID("_LightRadius");
		this.int_5 = Shader.PropertyToID("_LightLength");
		this.int_6 = Shader.PropertyToID("_LightColor");
		this.int_7 = Shader.PropertyToID("_SpecularScale");
		this.int_8 = Shader.PropertyToID("_ShadowPlaneFeather");
		this.int_9 = Shader.PropertyToID("_ShadowPlanes");
		this.int_10 = Shader.PropertyToID("_InvertedShadowPlaneFeather");
		this.int_11 = Shader.PropertyToID("_InvertedShadowPlanes");
	}

	// Token: 0x06004532 RID: 17714 RVA: 0x003818C0 File Offset: 0x0037FAC0
	public void method_9(CommandBuffer buf, Camera cam)
	{
		if (this.m_Ambient)
		{
			buf.EnableShaderKeyword("AMBIENT");
		}
		else
		{
			buf.DisableShaderKeyword("AMBIENT");
		}
		if (this.m_Specular && !this.m_Negative && !this.m_Ambient)
		{
			buf.EnableShaderKeyword("SPECULAR");
		}
		else
		{
			buf.DisableShaderKeyword("SPECULAR");
		}
		if (this.m_Negative)
		{
			buf.EnableShaderKeyword("NEGATIVE");
		}
		else
		{
			buf.DisableShaderKeyword("NEGATIVE");
		}
		buf.DisableShaderKeyword("SCENEVIEWCAMERA");
		if (cam.CompareTag("OpticCamera"))
		{
			buf.EnableShaderKeyword("OPTICCAMERA");
		}
		else
		{
			buf.DisableShaderKeyword("OPTICCAMERA");
		}
		buf.SetGlobalVector(this.int_1, this.vector4_0);
		buf.SetGlobalVector(this.int_2, this.vector4_1);
		buf.SetGlobalFloat(this.int_3, 0f);
		buf.SetGlobalFloat(this.int_4, this.m_Radius);
		buf.SetGlobalFloat(this.int_5, this.m_Length);
		buf.SetGlobalVector(this.int_6, this.method_4());
		buf.SetGlobalFloat(this.int_7, this.m_SpecularScale);
	}

	// Token: 0x06004533 RID: 17715 RVA: 0x003819F0 File Offset: 0x0037FBF0
	public void method_10(CommandBuffer buf)
	{
		if (this.bool_2)
		{
			buf.EnableShaderKeyword("SHADOWCUBEPLANES");
			buf.SetGlobalFloat(this.int_8, this.ShadowFeather);
			buf.SetGlobalVectorArray(this.int_9, this.vector4_2);
		}
		else
		{
			buf.DisableShaderKeyword("SHADOWCUBEPLANES");
		}
		if (this.bool_3)
		{
			buf.EnableShaderKeyword("INVERTEDSHADOWCUBEPLANES");
			buf.SetGlobalFloat(this.int_10, this.InvertedShadowFeather);
			buf.SetGlobalVectorArray(this.int_11, this.vector4_3);
			return;
		}
		buf.DisableShaderKeyword("INVERTEDSHADOWCUBEPLANES");
	}

	// Token: 0x06004534 RID: 17716 RVA: 0x00381A84 File Offset: 0x0037FC84
	public void method_11()
	{
		if (this.Boolean_0)
		{
			this.method_3();
			if (this.material_1.Length != 0)
			{
				return;
			}
			this.renderer_0.sharedMaterial = this.SourceMaterial;
			this.material_1 = this.renderer_0.sharedMaterials;
			return;
		}
		else
		{
			if (this.material_1.Length == 0)
			{
				return;
			}
			this.renderer_0.sharedMaterials = new Material[0];
			this.material_1 = this.renderer_0.sharedMaterials;
			return;
		}
	}

	// Token: 0x06004535 RID: 17717 RVA: 0x00381AF8 File Offset: 0x0037FCF8
	public void method_12(MeshRenderer cube, Vector4[] planes)
	{
		if (cube == null)
		{
			return;
		}
		Transform transform = cube.transform;
		Vector3 position = transform.position;
		Vector3 vector = -transform.forward;
		float w = Vector3.Dot(position + -transform.forward * transform.lossyScale.z / 2f, vector);
		planes[0] = new Vector4(vector.x, vector.y, vector.z, w);
		vector = transform.forward;
		w = Vector3.Dot(position + transform.forward * transform.lossyScale.z / 2f, vector);
		planes[1] = new Vector4(vector.x, vector.y, vector.z, w);
		vector = -Vector3.Cross(transform.forward, transform.up);
		w = Vector3.Dot(position + vector * transform.lossyScale.x / 2f, vector);
		planes[2] = new Vector4(vector.x, vector.y, vector.z, w);
		vector = Vector3.Cross(transform.forward, transform.up);
		w = Vector3.Dot(position + vector * transform.lossyScale.x / 2f, vector);
		planes[3] = new Vector4(vector.x, vector.y, vector.z, w);
		vector = -transform.up;
		w = Vector3.Dot(position + vector * transform.lossyScale.y / 2f, vector);
		planes[4] = new Vector4(vector.x, vector.y, vector.z, w);
		vector = transform.up;
		w = Vector3.Dot(position + vector * transform.lossyScale.y / 2f, vector);
		planes[5] = new Vector4(vector.x, vector.y, vector.z, w);
	}

	// Token: 0x06004536 RID: 17718 RVA: 0x00381D24 File Offset: 0x0037FF24
	public void OnDrawGizmosSelected()
	{
		if (this.transform_0 == null)
		{
			return;
		}
		Gizmos.color = Color.white;
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(this.transform_0.position, this.transform_0.rotation, Vector3.one);
		Gizmos.matrix = matrix;
		Gizmos.DrawWireSphere(Vector3.zero, this.m_Radius + this.m_Range + 0.5f * this.m_Length);
		Vector3 vector = 0.5f * Vector3.up * this.m_Length;
		Gizmos.DrawWireSphere(vector, this.m_Radius);
		if (this.m_Length == 0f)
		{
			return;
		}
		Vector3 vector2 = -0.5f * Vector3.up * this.m_Length;
		Gizmos.DrawWireSphere(vector2, this.m_Radius);
		Vector3 b = Vector3.forward * this.m_Radius;
		Gizmos.DrawLine(vector + b, vector2 + b);
		Gizmos.DrawLine(vector - b, vector2 - b);
		b = Vector3.right * this.m_Radius;
		Gizmos.DrawLine(vector + b, vector2 + b);
		Gizmos.DrawLine(vector - b, vector2 - b);
	}

	// Token: 0x06004537 RID: 17719 RVA: 0x001A5B06 File Offset: 0x001A3D06
	public void OnDrawGizmos()
	{
	}

	// Token: 0x06004538 RID: 17720 RVA: 0x00381E68 File Offset: 0x00380068
	public bool method_13(Camera cam)
	{
		RenderTexture targetTexture = cam.targetTexture;
		return targetTexture != null && targetTexture.format == RenderTextureFormat.Shadowmap;
	}

	// Token: 0x040038EC RID: 14572
	public Color m_Color = Color.white;

	// Token: 0x040038ED RID: 14573
	[Range(0f, 2f)]
	public float m_SpecularScale = 1f;

	// Token: 0x040038EE RID: 14574
	[Range(0f, 500f)]
	public float m_Range = 10f;

	// Token: 0x040038EF RID: 14575
	[Range(0.001f, 30f)]
	public float m_Radius = 0.3f;

	// Token: 0x040038F0 RID: 14576
	[Range(0f, 100f)]
	public float m_Length;

	// Token: 0x040038F1 RID: 14577
	public MeshRenderer ShadowCube;

	// Token: 0x040038F2 RID: 14578
	public MeshRenderer InvertedShadowCube;

	// Token: 0x040038F3 RID: 14579
	public MeshRenderer ShadowRendererToDraw;

	// Token: 0x040038F4 RID: 14580
	public Material ShadowRendererMaterial;

	// Token: 0x040038F5 RID: 14581
	public bool IsShadowRendererInverted;

	// Token: 0x040038F6 RID: 14582
	[Range(0f, 10f)]
	public float ShadowFeather;

	// Token: 0x040038F7 RID: 14583
	[Range(0f, 10f)]
	public float InvertedShadowFeather;

	// Token: 0x040038F8 RID: 14584
	[HideInInspector]
	public Mesh m_Sphere;

	// Token: 0x040038F9 RID: 14585
	[HideInInspector]
	public Mesh m_Capsule;

	// Token: 0x040038FA RID: 14586
	[HideInInspector]
	public Shader m_ProxyShader;

	// Token: 0x040038FB RID: 14587
	private Material material_0;

	// Token: 0x040038FC RID: 14588
	[Space]
	public bool m_Ambient;

	// Token: 0x040038FD RID: 14589
	public bool m_Negative;

	// Token: 0x040038FE RID: 14590
	public bool m_Specular = true;

	// Token: 0x040038FF RID: 14591
	[Space]
	public bool m_RenderSource;

	// Token: 0x04003900 RID: 14592
	public Color m_SourceColor = Color.white;

	// Token: 0x04003901 RID: 14593
	public Material SourceMaterial;

	// Token: 0x04003902 RID: 14594
	private Renderer renderer_0;

	// Token: 0x04003903 RID: 14595
	private Transform transform_0;

	// Token: 0x04003904 RID: 14596
	private Mesh mesh_0;

	// Token: 0x04003905 RID: 14597
	private Material[] material_1;

	// Token: 0x04003906 RID: 14598
	private float float_0 = -1f;

	// Token: 0x04003907 RID: 14599
	private bool bool_0;

	// Token: 0x04003908 RID: 14600
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x04003909 RID: 14601
	private const float float_1 = 0.001f;

	// Token: 0x0400390A RID: 14602
	private float float_2 = -1f;

	// Token: 0x0400390B RID: 14603
	private float float_3 = -1f;

	// Token: 0x0400390C RID: 14604
	private bool bool_1;

	// Token: 0x0400390D RID: 14605
	private Matrix4x4 matrix4x4_0;

	// Token: 0x0400390E RID: 14606
	private Vector4 vector4_0;

	// Token: 0x0400390F RID: 14607
	private Vector4 vector4_1;

	// Token: 0x04003910 RID: 14608
	private bool bool_2;

	// Token: 0x04003911 RID: 14609
	private bool bool_3;

	// Token: 0x04003912 RID: 14610
	private bool bool_4;

	// Token: 0x04003913 RID: 14611
	private int int_0;

	// Token: 0x04003914 RID: 14612
	private bool bool_5;

	// Token: 0x04003915 RID: 14613
	private int int_1;

	// Token: 0x04003916 RID: 14614
	private int int_2;

	// Token: 0x04003917 RID: 14615
	private int int_3;

	// Token: 0x04003918 RID: 14616
	private int int_4;

	// Token: 0x04003919 RID: 14617
	private int int_5;

	// Token: 0x0400391A RID: 14618
	private int int_6;

	// Token: 0x0400391B RID: 14619
	private int int_7;

	// Token: 0x0400391C RID: 14620
	private int int_8;

	// Token: 0x0400391D RID: 14621
	private int int_9;

	// Token: 0x0400391E RID: 14622
	private int int_10;

	// Token: 0x0400391F RID: 14623
	private int int_11;

	// Token: 0x04003920 RID: 14624
	private Dictionary<Camera, CommandBuffer> dictionary_0 = new Dictionary<Camera, CommandBuffer>();

	// Token: 0x04003921 RID: 14625
	private static CameraEvent cameraEvent_0 = CameraEvent.AfterImageEffectsOpaque;

	// Token: 0x04003922 RID: 14626
	private Vector4[] vector4_2 = new Vector4[6];

	// Token: 0x04003923 RID: 14627
	private Vector4[] vector4_3 = new Vector4[6];

	// Token: 0x04003924 RID: 14628
	private static readonly int int_12 = Shader.PropertyToID("_EmissionColor");
}
