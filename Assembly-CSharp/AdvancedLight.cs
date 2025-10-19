using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008B1 RID: 2225
[ExecuteInEditMode]
public class AdvancedLight : MonoBehaviour, GInterface51
{
	// Token: 0x06004878 RID: 18552 RVA: 0x0039A180 File Offset: 0x00398380
	public void method_0()
	{
		if (this.Shader == null)
		{
			throw new NullReferenceException(base.name + "(AdvancedLight).Shader is null");
		}
		if (this.Mesh == null)
		{
			throw new NullReferenceException(base.name + "(AdvancedLight).Mesh is null");
		}
		if (this.material_0 == null)
		{
			this.material_0 = new Material(this.Shader);
		}
		this.material_0.SetColor(AdvancedLight.int_6, this.Color);
		this.Radius = Mathf.Max(this.Radius, 0f);
		this.material_0.SetFloat(AdvancedLight.int_7, 1f / (this.Radius * this.Radius));
		AdvancedLight.UpdateKeywords(this.material_0, this.ShadingType);
		AdvancedLight.UpdateKeywords(this.material_0, this.LightType);
		this.material_0.SetFloat(AdvancedLight.int_8, (float)(this.FullScreen ? 1 : 0));
		this.transform_0 = base.transform;
		this.transform_1 = ((this.LightPosition != null) ? this.LightPosition : this.transform_0);
		this.int_0 = Shader.PropertyToID("_LightPosition");
		this.int_1 = Shader.PropertyToID("_LightDirection");
		this.int_2 = Shader.PropertyToID("_SrcBlend");
		this.int_3 = Shader.PropertyToID("_DstBlend");
		this.int_4 = Shader.PropertyToID("_Color");
		this.int_5 = Shader.PropertyToID("_InvSqRadius");
		this.method_1();
	}

	// Token: 0x06004879 RID: 18553 RVA: 0x0039A320 File Offset: 0x00398520
	public void Update()
	{
		this.material_0.SetColor(this.int_4, this.Color);
		if (this.float_0 != this.Radius)
		{
			this.float_0 = this.Radius;
			this.Radius = Mathf.Max(this.Radius, 0f);
			this.material_0.SetFloat(this.int_5, 1f / (this.Radius * this.Radius));
		}
		this.method_1();
	}

	// Token: 0x0600487A RID: 18554 RVA: 0x0039A3A0 File Offset: 0x003985A0
	public void method_1()
	{
		if (this.CubeControlHelper != null && !this.FullScreen)
		{
			this.CubeScale = this.CubeControlHelper.localScale;
			this.CubeShift = this.CubeControlHelper.localPosition;
			this.CubeControlHelper.localRotation = Quaternion.identity;
		}
		else
		{
			this.CubeScale = AdvancedLight.vector3_0;
			this.CubeShift = AdvancedLight.vector3_1;
		}
		this.material_0.SetVector(AdvancedLight.int_9, this.CubeScale);
		this.material_0.SetVector(AdvancedLight.int_10, this.CubeShift);
	}

	// Token: 0x0600487B RID: 18555 RVA: 0x0039A444 File Offset: 0x00398644
	public static void UpdateKeywords(Material material, Enum enumValue)
	{
		string[] names = Enum.GetNames(enumValue.GetType());
		string b = enumValue.ToString();
		foreach (string text in names)
		{
			if (text == b)
			{
				material.EnableKeyword(text.ToUpper());
			}
			else
			{
				material.DisableKeyword(text.ToUpper());
			}
		}
	}

	// Token: 0x0600487C RID: 18556 RVA: 0x001A8077 File Offset: 0x001A6277
	public void OnValidate()
	{
		this.method_0();
	}

	// Token: 0x0600487D RID: 18557 RVA: 0x001A807F File Offset: 0x001A627F
	public void Start()
	{
		this.method_0();
		LightManager.Add(this);
	}

	// Token: 0x0600487E RID: 18558 RVA: 0x001A808D File Offset: 0x001A628D
	public void OnEnable()
	{
		this.method_0();
		LightManager.Add(this);
	}

	// Token: 0x0600487F RID: 18559 RVA: 0x001A809B File Offset: 0x001A629B
	public void OnDisable()
	{
		LightManager.Remove(this);
	}

	// Token: 0x06004880 RID: 18560 RVA: 0x001A80A3 File Offset: 0x001A62A3
	public void OnDestroy()
	{
		this.OnDisable();
	}

	// Token: 0x06004881 RID: 18561 RVA: 0x001A80AB File Offset: 0x001A62AB
	public void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, GClass842.True ? "AreaLight Gizmo" : "PointLight Gizmo", true);
	}

	// Token: 0x06004882 RID: 18562 RVA: 0x0039A49C File Offset: 0x0039869C
	public void OnDrawGizmosSelected()
	{
		if (!this.ShowDebugShapes)
		{
			return;
		}
		Gizmos.DrawWireMesh(this.Mesh, this.SubMesh, this.transform_0.position, this.transform_0.rotation, this.transform_0.lossyScale);
		Gizmos.DrawWireSphere(this.transform_1.position, this.Radius);
		Gizmos.color = new Color(0f, 1f, 0f, 0.1f);
		Gizmos.DrawMesh(this.Mesh, this.SubMesh, this.transform_0.position, this.transform_0.rotation, this.transform_0.lossyScale);
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(this.CubeShift, this.CubeScale);
	}

	// Token: 0x06004883 RID: 18563 RVA: 0x0039A578 File Offset: 0x00398778
	public void Draw(CommandBuffer buffer, Plane[] frustrumPlanes, Camera cam)
	{
		Bounds bounds = this.Mesh.bounds;
		bounds.extents = Vector3.Scale(bounds.extents, base.transform.localScale);
		bounds.center += base.transform.position;
		if (!GeometryUtility.TestPlanesAABB(frustrumPlanes, bounds) && !this.FullScreen)
		{
			return;
		}
		BlendMode blendMode = cam.allowHDR ? BlendMode.One : BlendMode.DstColor;
		BlendMode blendMode2 = cam.allowHDR ? BlendMode.One : BlendMode.Zero;
		buffer.SetGlobalFloat(this.int_2, (float)blendMode);
		buffer.SetGlobalFloat(this.int_3, (float)blendMode2);
		this.material_0.SetVector(this.int_0, this.transform_1.position);
		this.material_0.SetVector(this.int_1, this.transform_1.forward);
		buffer.DrawMesh(this.Mesh, base.transform.localToWorldMatrix, this.material_0, this.SubMesh, 0);
	}

	// Token: 0x04003DED RID: 15853
	public Shader Shader;

	// Token: 0x04003DEE RID: 15854
	public AdvancedLight.LightTypeEnum LightType;

	// Token: 0x04003DEF RID: 15855
	public Mesh Mesh;

	// Token: 0x04003DF0 RID: 15856
	public int SubMesh;

	// Token: 0x04003DF1 RID: 15857
	public Transform LightPosition;

	// Token: 0x04003DF2 RID: 15858
	[ColorUsage(false, true)]
	public Color Color;

	// Token: 0x04003DF3 RID: 15859
	public float Radius;

	// Token: 0x04003DF4 RID: 15860
	public AdvancedLight.ShadingTypeEnum ShadingType;

	// Token: 0x04003DF5 RID: 15861
	public bool ShowDebugShapes;

	// Token: 0x04003DF6 RID: 15862
	public Transform CubeControlHelper;

	// Token: 0x04003DF7 RID: 15863
	public bool FullScreen;

	// Token: 0x04003DF8 RID: 15864
	[HideInInspector]
	public Vector3 CubeScale = AdvancedLight.vector3_0;

	// Token: 0x04003DF9 RID: 15865
	[HideInInspector]
	public Vector3 CubeShift = AdvancedLight.vector3_1;

	// Token: 0x04003DFA RID: 15866
	private Material material_0;

	// Token: 0x04003DFB RID: 15867
	private Transform transform_0;

	// Token: 0x04003DFC RID: 15868
	private Transform transform_1;

	// Token: 0x04003DFD RID: 15869
	private int int_0;

	// Token: 0x04003DFE RID: 15870
	private int int_1;

	// Token: 0x04003DFF RID: 15871
	private int int_2;

	// Token: 0x04003E00 RID: 15872
	private int int_3;

	// Token: 0x04003E01 RID: 15873
	private int int_4;

	// Token: 0x04003E02 RID: 15874
	private int int_5;

	// Token: 0x04003E03 RID: 15875
	private float float_0;

	// Token: 0x04003E04 RID: 15876
	private static readonly Vector3 vector3_0 = Vector3.one;

	// Token: 0x04003E05 RID: 15877
	private static readonly Vector3 vector3_1 = Vector3.zero;

	// Token: 0x04003E06 RID: 15878
	private static readonly int int_6 = Shader.PropertyToID("_Color");

	// Token: 0x04003E07 RID: 15879
	private static readonly int int_7 = Shader.PropertyToID("_InvSqRadius");

	// Token: 0x04003E08 RID: 15880
	private static readonly int int_8 = Shader.PropertyToID("_FullScreen");

	// Token: 0x04003E09 RID: 15881
	private static readonly int int_9 = Shader.PropertyToID("_CubeHelperScale");

	// Token: 0x04003E0A RID: 15882
	private static readonly int int_10 = Shader.PropertyToID("_CubeHelperShift");

	// Token: 0x02002571 RID: 9585
	public enum LightTypeEnum
	{
		// Token: 0x0400DCD3 RID: 56531
		Point,
		// Token: 0x0400DCD4 RID: 56532
		Directional
	}

	// Token: 0x02002572 RID: 9586
	public enum ShadingTypeEnum
	{
		// Token: 0x0400DCD6 RID: 56534
		Diffuse,
		// Token: 0x0400DCD7 RID: 56535
		Specular,
		// Token: 0x0400DCD8 RID: 56536
		DiffuseAndSpecular
	}
}
