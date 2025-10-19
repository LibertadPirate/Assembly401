using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000863 RID: 2147
[GAttribute8(19100)]
public class AmbientHighlight : OnRenderObjectConnector
{
	// Token: 0x06004571 RID: 17777 RVA: 0x001A5D31 File Offset: 0x001A3F31
	public override void Start()
	{
		base.Start();
		this.materialPropertyBlock_0 = new MaterialPropertyBlock();
	}

	// Token: 0x06004572 RID: 17778 RVA: 0x00383974 File Offset: 0x00381B74
	public override void ManualOnRenderObject(Camera currentCamera)
	{
		base.ManualOnRenderObject(currentCamera);
		if (this._highlightSettings == null || this._highlightSettings.Length == 0)
		{
			return;
		}
		if (currentCamera != CameraClass.Instance.Camera)
		{
			return;
		}
		CommandBuffer ambientBuffer;
		this.gclass1001_0.OnRenderObject(out ambientBuffer);
		this.method_0(ambientBuffer, currentCamera);
	}

	// Token: 0x06004573 RID: 17779 RVA: 0x003839C4 File Offset: 0x00381BC4
	public void method_0(CommandBuffer ambientBuffer, Camera currentCamera)
	{
		if (!GClass4.IsAvailable)
		{
			return;
		}
		if (!AmbientHighlight.mesh_0)
		{
			AmbientHighlight.mesh_0 = AmbientHighlight.GetQuadMesh();
		}
		if (this.materialPropertyBlock_0 == null)
		{
			this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		}
		ambientBuffer.Clear();
		BlendMode blendMode = currentCamera.allowHDR ? BlendMode.One : BlendMode.DstColor;
		BlendMode blendMode2 = currentCamera.allowHDR ? BlendMode.One : BlendMode.Zero;
		ambientBuffer.SetGlobalFloat(AmbientHighlight.int_0, (float)blendMode);
		ambientBuffer.SetGlobalFloat(AmbientHighlight.int_1, (float)blendMode2);
		ambientBuffer.SetRenderTarget(BuiltinRenderTextureType.CurrentActive, BuiltinRenderTextureType.CurrentActive);
		float time = -GClass4.Instance.LightObject.transform.forward.y;
		foreach (AmbientHighlight.HighlightSettings highlightSettings2 in this._highlightSettings)
		{
			float t = highlightSettings2.HighlightIntensityCurve.Evaluate(time);
			float value = Mathf.Lerp(highlightSettings2.HighlightMinMultiplier, highlightSettings2.HighlightMaxMultiplier, t);
			this.materialPropertyBlock_0.SetFloat(AmbientHighlight.int_7, 1f / this.AmbientBlur);
			this.materialPropertyBlock_0.SetFloat(AmbientHighlight.int_6, value);
			this.AmbientMaterial.SetInt(AmbientHighlight.int_5, (int)highlightSettings2.StencilTypeToUse);
			ambientBuffer.DrawMesh(AmbientHighlight.mesh_0, AmbientHighlight.matrix4x4_0, this.AmbientMaterial, 0, 0, this.materialPropertyBlock_0);
		}
	}

	// Token: 0x06004574 RID: 17780 RVA: 0x001A5D44 File Offset: 0x001A3F44
	public new void OnDestroy()
	{
		this.gclass1001_0.DestroyBuffers();
	}

	// Token: 0x06004575 RID: 17781 RVA: 0x00383B18 File Offset: 0x00381D18
	public void SetSH(SphericalHarmonicsL2 sh)
	{
		if (this.materialPropertyBlock_0 == null)
		{
			this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		}
		foreach (AmbientHighlight.AmbientDirectionalLight ambientDirectionalLight in this._additionalLights)
		{
			if (!(ambientDirectionalLight.LightTransform == null))
			{
				sh.AddDirectionalLight(-ambientDirectionalLight.LightTransform.forward, ambientDirectionalLight.Color, ambientDirectionalLight.Intensity);
			}
		}
		this.materialPropertyBlock_0.SetVector(AmbientHighlight.int_4, new Vector4(sh[0, 8], sh[1, 8], sh[2, 8], 1f));
		for (int j = 0; j < 3; j++)
		{
			this.materialPropertyBlock_0.SetVector(AmbientHighlight.int_2[j], new Vector4(sh[j, 3], sh[j, 1], sh[j, 2], sh[j, 0] - sh[j, 6]));
			this.materialPropertyBlock_0.SetVector(AmbientHighlight.int_3[j], new Vector4(sh[j, 4], sh[j, 5], sh[j, 6] * 3f, sh[j, 7]));
		}
	}

	// Token: 0x06004576 RID: 17782 RVA: 0x00383C54 File Offset: 0x00381E54
	public static Mesh GetQuadMesh()
	{
		float z = 0.1f;
		Vector3[] vertices = new Vector3[]
		{
			new Vector3(-1f, -1f, z),
			new Vector3(1f, -1f, z),
			new Vector3(-1f, 1f, z),
			new Vector3(1f, 1f, z)
		};
		Vector2[] uv = new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		int[] triangles = new int[]
		{
			0,
			1,
			3,
			3,
			2,
			0
		};
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		mesh.name = "AmbientHighlight GetQuadMesh";
		mesh.RecalculateBounds();
		mesh.name = "QuadMeshForAmbientLight";
		return mesh;
	}

	// Token: 0x0400397A RID: 14714
	[SerializeField]
	private float AmbientBlur = 1f;

	// Token: 0x0400397B RID: 14715
	[SerializeField]
	private Material AmbientMaterial;

	// Token: 0x0400397C RID: 14716
	[SerializeField]
	private AmbientHighlight.HighlightSettings[] _highlightSettings = new AmbientHighlight.HighlightSettings[0];

	// Token: 0x0400397D RID: 14717
	[SerializeField]
	private AmbientHighlight.AmbientDirectionalLight[] _additionalLights;

	// Token: 0x0400397E RID: 14718
	private GClass1001 gclass1001_0 = new GClass1001("Ambient Highlight", CameraEvent.AfterLighting);

	// Token: 0x0400397F RID: 14719
	private static Mesh mesh_0;

	// Token: 0x04003980 RID: 14720
	private static readonly Matrix4x4 matrix4x4_0 = Matrix4x4.identity;

	// Token: 0x04003981 RID: 14721
	private static readonly int int_0 = Shader.PropertyToID("_SrcBlend");

	// Token: 0x04003982 RID: 14722
	private static readonly int int_1 = Shader.PropertyToID("_DstBlend");

	// Token: 0x04003983 RID: 14723
	private static readonly int[] int_2 = new int[]
	{
		Shader.PropertyToID("_SHAr"),
		Shader.PropertyToID("_SHAg"),
		Shader.PropertyToID("_SHAb")
	};

	// Token: 0x04003984 RID: 14724
	private static readonly int[] int_3 = new int[]
	{
		Shader.PropertyToID("_SHBr"),
		Shader.PropertyToID("_SHBg"),
		Shader.PropertyToID("_SHBb")
	};

	// Token: 0x04003985 RID: 14725
	private static readonly int int_4 = Shader.PropertyToID("_SHC");

	// Token: 0x04003986 RID: 14726
	private static readonly int int_5 = Shader.PropertyToID("_StencilType");

	// Token: 0x04003987 RID: 14727
	private static readonly int int_6 = Shader.PropertyToID("_HighlightMultiplier");

	// Token: 0x04003988 RID: 14728
	private static readonly int int_7 = Shader.PropertyToID("_AmbientBlur");

	// Token: 0x04003989 RID: 14729
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x0200253C RID: 9532
	[Serializable]
	public struct AmbientDirectionalLight
	{
		// Token: 0x0400DB9C RID: 56220
		public Transform LightTransform;

		// Token: 0x0400DB9D RID: 56221
		public Color Color;

		// Token: 0x0400DB9E RID: 56222
		public float Intensity;
	}

	// Token: 0x0200253D RID: 9533
	public enum StencilType
	{
		// Token: 0x0400DBA0 RID: 56224
		Static,
		// Token: 0x0400DBA1 RID: 56225
		Characters,
		// Token: 0x0400DBA2 RID: 56226
		Hands
	}

	// Token: 0x0200253E RID: 9534
	[Serializable]
	public class HighlightSettings
	{
		// Token: 0x0400DBA3 RID: 56227
		public float HighlightMinMultiplier = 0.2f;

		// Token: 0x0400DBA4 RID: 56228
		public float HighlightMaxMultiplier = 1.7f;

		// Token: 0x0400DBA5 RID: 56229
		public AnimationCurve HighlightIntensityCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(-1f, 0f),
			new Keyframe(0f, 0f),
			new Keyframe(0.3f, 1f)
		});

		// Token: 0x0400DBA6 RID: 56230
		public AmbientHighlight.StencilType StencilTypeToUse = AmbientHighlight.StencilType.Hands;
	}
}
