using System;
using Comfort.Common;
using UnityEngine;

// Token: 0x020000BD RID: 189
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Time of Day/Camera Scattering")]
public class TOD_Scattering : TOD_ImageEffect
{
	// Token: 0x1700017D RID: 381
	// (get) Token: 0x06000487 RID: 1159 RVA: 0x0017879C File Offset: 0x0017699C
	// (set) Token: 0x06000488 RID: 1160 RVA: 0x001787A4 File Offset: 0x001769A4
	public bool MBOIT
	{
		get
		{
			return this._mboit;
		}
		set
		{
			this.method_2(value);
		}
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x001787AD File Offset: 0x001769AD
	public void Start()
	{
		if (!this.bool_2)
		{
			this.method_0();
		}
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x00278A78 File Offset: 0x00276C78
	public void method_0()
	{
		if (!this.ScatteringShader)
		{
			this.ScatteringShader = GClass872.Find("Hidden/Time of Day/Scattering");
		}
		this.material_0 = base.CreateMaterial(this.ScatteringShader);
		this.mesh_0 = new Mesh();
		Vector3[] vertices = new Vector3[]
		{
			new Vector3(-1f, -1f, 0f),
			new Vector3(1f, -1f, 0f),
			new Vector3(1f, 1f, 0f),
			new Vector3(-1f, 1f, 0f)
		};
		this.mesh_0.vertices = vertices;
		Vector2[] uv = new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f)
		};
		this.mesh_0.uv = uv;
		int[] triangles = new int[]
		{
			0,
			1,
			2,
			2,
			3,
			0
		};
		this.mesh_0.triangles = triangles;
		this.mboit_Scattering_0 = base.GetComponent<MBOIT_Scattering>();
		this.bool_2 = true;
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x001787BD File Offset: 0x001769BD
	public void method_1(ref Material mat)
	{
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(mat);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(mat);
		}
		mat = null;
	}

	// Token: 0x0600048C RID: 1164 RVA: 0x001787D9 File Offset: 0x001769D9
	public void OnDestroy()
	{
		this.bool_2 = false;
		if (this.material_0 != null)
		{
			this.method_1(ref this.material_0);
		}
	}

	// Token: 0x0600048D RID: 1165 RVA: 0x001787FC File Offset: 0x001769FC
	[ImageEffectOpaque]
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.OnRenderImageNormalMode(source, destination);
	}

	// Token: 0x0600048E RID: 1166 RVA: 0x00278BE8 File Offset: 0x00276DE8
	public void OnRenderImageNormalMode(RenderTexture source, RenderTexture destination)
	{
		if (!base.CheckSupport(true, true))
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.Sky.Components.Scattering = this;
		float nearClipPlane = this.cam.nearClipPlane;
		float farClipPlane = this.cam.farClipPlane;
		float fieldOfView = this.cam.fieldOfView;
		float aspect = this.cam.aspect;
		Vector3 position = this.cam.transform.position;
		Vector3 forward = this.cam.transform.forward;
		Vector3 right = this.cam.transform.right;
		Vector3 up = this.cam.transform.up;
		Matrix4x4 identity = Matrix4x4.identity;
		float num = fieldOfView * 0.5f;
		Vector3 b = right * nearClipPlane * Mathf.Tan(num * 0.017453292f) * aspect;
		Vector3 b2 = up * nearClipPlane * Mathf.Tan(num * 0.017453292f);
		Vector3 vector = forward * nearClipPlane - b + b2;
		float d = vector.magnitude * farClipPlane / nearClipPlane;
		vector.Normalize();
		vector *= d;
		Vector3 vector2 = forward * nearClipPlane + b + b2;
		vector2.Normalize();
		vector2 *= d;
		Vector3 vector3 = forward * nearClipPlane + b - b2;
		vector3.Normalize();
		vector3 *= d;
		Vector3 vector4 = forward * nearClipPlane - b - b2;
		vector4.Normalize();
		vector4 *= d;
		identity.SetRow(0, vector);
		identity.SetRow(1, vector2);
		identity.SetRow(2, vector3);
		identity.SetRow(3, vector4);
		if (this.FromLevelSettings)
		{
			LevelSettings instance = Singleton<LevelSettings>.Instance;
			if (instance != null)
			{
				this.HeightFalloff = instance.HeightFalloff;
				this.ZeroLevel = instance.ZeroLevel;
			}
		}
		this.material_0.SetMatrix(TOD_Scattering.int_1, identity);
		this.material_0.SetTexture(TOD_Scattering.int_2, this.DitheringTexture);
		Shader.SetGlobalVector(TOD_Scattering.int_3, new Vector4(this.HeightFalloff, position.y - this.ZeroLevel, this.GlobalDensity, 0f));
		this.material_0.SetFloat(TOD_Scattering.int_4, this.SunrizeGlow);
		if (this.Lighten)
		{
			this.material_0.EnableKeyword("LIGHTEN");
		}
		else
		{
			this.material_0.DisableKeyword("LIGHTEN");
		}
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
		base.CustomBlit(source, temporary, this.material_0, 1);
		base.CustomBlit(source, destination, this.material_0, 0);
		Shader.SetGlobalTexture(TOD_Scattering.int_5, temporary);
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x0600048F RID: 1167 RVA: 0x00278EDC File Offset: 0x002770DC
	public void method_2(bool enable)
	{
		if (!this.bool_2)
		{
			this.method_0();
		}
		this._mboit = enable;
		if (this.mboit_Scattering_0 != null && WindowsManager.InstanceIsActive())
		{
			base.enabled = !enable;
			this.mboit_Scattering_0.enabled = enable;
		}
	}

	// Token: 0x0400041B RID: 1051
	public bool Lighten;

	// Token: 0x0400041C RID: 1052
	public bool FromLevelSettings = true;

	// Token: 0x0400041D RID: 1053
	public Shader ScatteringShader;

	// Token: 0x0400041E RID: 1054
	public Texture2D DitheringTexture;

	// Token: 0x0400041F RID: 1055
	[Range(0.001f, 0.2f)]
	public float GlobalDensity = 0.001f;

	// Token: 0x04000420 RID: 1056
	[Range(0f, 1f)]
	public float HeightFalloff = 0.001f;

	// Token: 0x04000421 RID: 1057
	[Range(0.95f, 1f)]
	public float SunrizeGlow = 0.95f;

	// Token: 0x04000422 RID: 1058
	[SerializeField]
	private bool _mboit;

	// Token: 0x04000423 RID: 1059
	public float ZeroLevel;

	// Token: 0x04000424 RID: 1060
	private Material material_0;

	// Token: 0x04000425 RID: 1061
	private static readonly int int_1 = Shader.PropertyToID("_FrustumCornersWS");

	// Token: 0x04000426 RID: 1062
	private static readonly int int_2 = Shader.PropertyToID("_DitheringTexture");

	// Token: 0x04000427 RID: 1063
	private static readonly int int_3 = Shader.PropertyToID("_Density");

	// Token: 0x04000428 RID: 1064
	private static readonly int int_4 = Shader.PropertyToID("_SunrizeGlow");

	// Token: 0x04000429 RID: 1065
	private static readonly int int_5 = Shader.PropertyToID("_ScatteringTex");

	// Token: 0x0400042A RID: 1066
	private Mesh mesh_0;

	// Token: 0x0400042B RID: 1067
	private MBOIT_Scattering mboit_Scattering_0;

	// Token: 0x0400042C RID: 1068
	private bool bool_2;
}
