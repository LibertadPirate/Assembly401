using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000854 RID: 2132
[ExecuteInEditMode]
public class AreaLight : BaseLight
{
	// Token: 0x060044D0 RID: 17616 RVA: 0x001A570B File Offset: 0x001A390B
	public void Awake()
	{
		if (!this.method_0())
		{
			return;
		}
		this.method_5();
		this.method_1(true);
		this.method_4();
	}

	// Token: 0x060044D1 RID: 17617 RVA: 0x0037EB48 File Offset: 0x0037CD48
	public bool method_0()
	{
		if (this.bool_0)
		{
			return true;
		}
		if (!(this.m_Quad == null) && this.method_8())
		{
			this.meshRenderer_0 = base.GetComponent<MeshRenderer>();
			this.meshRenderer_0.enabled = true;
			this.mesh_0 = UnityEngine.Object.Instantiate<Mesh>(this.m_Quad);
			this.mesh_0.hideFlags = HideFlags.HideAndDontSave;
			base.gameObject.GetComponent<MeshFilter>().sharedMesh = this.mesh_0;
			this.material_0 = this.meshRenderer_0.sharedMaterials;
			Transform transform = base.transform;
			if (transform.localScale != Vector3.one)
			{
				transform.localScale = Vector3.one;
			}
			this.method_3();
			this.method_17(this.ShadowCube, this.vector4_0);
			this.method_17(this.InvertedShadowCube, this.vector4_1);
			this.bool_0 = true;
			return true;
		}
		return false;
	}

	// Token: 0x060044D2 RID: 17618 RVA: 0x0037EC30 File Offset: 0x0037CE30
	public override void OnEnable()
	{
		base.OnEnable();
		if (!this.method_0())
		{
			return;
		}
		this.method_1(true);
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_2));
		if (this.meshRenderer_0 == null)
		{
			this.meshRenderer_0 = base.GetComponent<MeshRenderer>();
		}
		this.meshRenderer_0.enabled = true;
		this.material_0 = this.meshRenderer_0.sharedMaterials;
		this.method_4();
	}

	// Token: 0x060044D3 RID: 17619 RVA: 0x0037ECB0 File Offset: 0x0037CEB0
	public override void OnDisable()
	{
		base.OnDisable();
		this.method_10();
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_2));
		if (this.meshRenderer_0 == null)
		{
			this.meshRenderer_0 = base.GetComponent<MeshRenderer>();
		}
		this.meshRenderer_0.enabled = false;
	}

	// Token: 0x060044D4 RID: 17620 RVA: 0x001A5729 File Offset: 0x001A3929
	public override void OnDestroy()
	{
		base.OnDestroy();
		if (this.material_1 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.material_1);
		}
		if (this.mesh_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.mesh_0);
		}
		this.method_10();
	}

	// Token: 0x060044D5 RID: 17621 RVA: 0x0037ED10 File Offset: 0x0037CF10
	public void method_1(bool forceUpdate = false)
	{
		if (this.vector3_0.Equals(this.vector3_1) && Math.Abs(this.m_Angle - this.float_0) < 0.01f && !forceUpdate)
		{
			return;
		}
		this.vector3_0.x = Mathf.Max(this.vector3_0.x, 0.001f);
		this.vector3_0.y = Mathf.Max(this.vector3_0.y, 0.001f);
		this.vector3_0.z = Mathf.Max(this.vector3_0.z, 0f);
		Vector2 vector = (!this.m_RenderSource || !base.enabled) ? (Vector2.one * 0.0001f) : new Vector2(this.vector3_0.x, this.vector3_0.y);
		if (vector != this.vector2_0)
		{
			float num = vector.x * 0.5f;
			float num2 = vector.y * 0.5f;
			float newZ = -0.001f;
			AreaLight.vector3_2[0].Set(-num, num2, newZ);
			AreaLight.vector3_2[1].Set(num, -num2, newZ);
			AreaLight.vector3_2[2].Set(num, num2, newZ);
			AreaLight.vector3_2[3].Set(-num, -num2, newZ);
			this.mesh_0.vertices = AreaLight.vector3_2;
			this.vector2_0 = vector;
		}
		this.mesh_0.bounds = this.GetFrustumBounds();
		this.vector3_1 = this.vector3_0;
		this.float_0 = this.m_Angle;
	}

	// Token: 0x060044D6 RID: 17622 RVA: 0x0037EEB0 File Offset: 0x0037D0B0
	public override void ManualUpdate(float dt)
	{
		if (this.m_Intensity <= 0f)
		{
			if (!this.bool_5)
			{
				return;
			}
			this.method_10();
			this.meshRenderer_0.enabled = false;
			return;
		}
		else
		{
			if (!base.gameObject.activeInHierarchy || !base.enabled)
			{
				this.method_10();
				return;
			}
			if (!this.method_0())
			{
				return;
			}
			this.method_1(false);
			this.meshRenderer_0.enabled = true;
			this.method_4();
			return;
		}
	}

	// Token: 0x060044D7 RID: 17623 RVA: 0x001A5769 File Offset: 0x001A3969
	public void method_2(Camera cam)
	{
		if (this.m_Intensity <= 0f)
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
		this.SetUpCommandBuffer(cam);
	}

	// Token: 0x060044D8 RID: 17624 RVA: 0x0037EF24 File Offset: 0x0037D124
	public void method_3()
	{
		this.vector3_0 = new Vector3(this.length * this.size, this.size, this.depth);
		this.m_ClipBoxSize.x = ((this.m_ClipBoxSize.x < this.vector3_0.x) ? this.vector3_0.x : this.m_ClipBoxSize.x);
		this.m_ClipBoxSize.y = ((this.m_ClipBoxSize.y < this.vector3_0.y) ? this.vector3_0.y : this.m_ClipBoxSize.y);
		this.m_ClipBoxSize.z = ((this.m_ClipBoxSize.z < this.vector3_0.z) ? this.vector3_0.z : this.m_ClipBoxSize.z);
	}

	// Token: 0x060044D9 RID: 17625 RVA: 0x0037F008 File Offset: 0x0037D208
	public void method_4()
	{
		if (this.m_RenderSource)
		{
			this.method_5();
			if (this.material_0.Length != 0)
			{
				return;
			}
			this.meshRenderer_0.sharedMaterial = this.SourceMaterial;
			this.material_0 = this.meshRenderer_0.sharedMaterials;
			return;
		}
		else
		{
			if (this.material_0.Length == 0)
			{
				return;
			}
			this.meshRenderer_0.sharedMaterials = new Material[0];
			this.material_0 = this.meshRenderer_0.sharedMaterials;
			return;
		}
	}

	// Token: 0x060044DA RID: 17626 RVA: 0x0037F07C File Offset: 0x0037D27C
	public void method_5()
	{
		Color a = new Color(Mathf.GammaToLinearSpace(this.m_SourceColor.r), Mathf.GammaToLinearSpace(this.m_SourceColor.g), Mathf.GammaToLinearSpace(this.m_SourceColor.b), 1f);
		if (this.materialPropertyBlock_0 == null)
		{
			this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		}
		this.materialPropertyBlock_0.SetVector(AreaLight.int_0, a * this.m_Intensity);
		this.meshRenderer_0.SetPropertyBlock(this.materialPropertyBlock_0);
	}

	// Token: 0x060044DB RID: 17627 RVA: 0x001A57A7 File Offset: 0x001A39A7
	public float GetNearToCenter()
	{
		if (this.m_Angle == 0f)
		{
			return 0f;
		}
		return this.vector3_0.y * 0.5f / Mathf.Tan(this.m_Angle * 0.5f * 0.017453292f);
	}

	// Token: 0x060044DC RID: 17628 RVA: 0x0037F10C File Offset: 0x0037D30C
	public Matrix4x4 method_6(float zOffset)
	{
		Matrix4x4 identity = Matrix4x4.identity;
		identity.SetColumn(3, new Vector4(0f, 0f, zOffset, 1f));
		return identity;
	}

	// Token: 0x060044DD RID: 17629 RVA: 0x0037F140 File Offset: 0x0037D340
	public Matrix4x4 GetProjectionMatrix(bool linearZ = false)
	{
		Matrix4x4 lhs;
		if (this.m_Angle == 0f)
		{
			lhs = Matrix4x4.Ortho(-0.5f * this.vector3_0.x, 0.5f * this.vector3_0.x, -0.5f * this.vector3_0.y, 0.5f * this.vector3_0.y, 0f, -this.vector3_0.z);
		}
		else
		{
			float nearToCenter = this.GetNearToCenter();
			if (linearZ)
			{
				lhs = this.method_7(this.m_Angle, this.vector3_0.x / this.vector3_0.y, nearToCenter, nearToCenter + this.vector3_0.z);
			}
			else
			{
				lhs = Matrix4x4.Perspective(this.m_Angle, this.vector3_0.x / this.vector3_0.y, nearToCenter, nearToCenter + this.vector3_0.z);
				lhs *= Matrix4x4.Scale(new Vector3(1f, 1f, -1f));
			}
			lhs *= this.method_6(nearToCenter);
		}
		return lhs * base.transform.worldToLocalMatrix;
	}

	// Token: 0x060044DE RID: 17630 RVA: 0x0037F268 File Offset: 0x0037D468
	public Vector4 MultiplyPoint(Matrix4x4 m, Vector3 v)
	{
		Vector4 result;
		result.x = m.m00 * v.x + m.m01 * v.y + m.m02 * v.z + m.m03;
		result.y = m.m10 * v.x + m.m11 * v.y + m.m12 * v.z + m.m13;
		result.z = m.m20 * v.x + m.m21 * v.y + m.m22 * v.z + m.m23;
		result.w = m.m30 * v.x + m.m31 * v.y + m.m32 * v.z + m.m33;
		return result;
	}

	// Token: 0x060044DF RID: 17631 RVA: 0x0037F354 File Offset: 0x0037D554
	public Matrix4x4 method_7(float fov, float aspect, float near, float far)
	{
		float f = 0.017453292f * fov * 0.5f;
		float num = Mathf.Cos(f) / Mathf.Sin(f);
		float num2 = 1f / (far - near);
		Matrix4x4 result;
		result.m00 = num / aspect;
		result.m01 = 0f;
		result.m02 = 0f;
		result.m03 = 0f;
		result.m10 = 0f;
		result.m11 = num;
		result.m12 = 0f;
		result.m13 = 0f;
		result.m20 = 0f;
		result.m21 = 0f;
		result.m22 = 2f * num2;
		result.m23 = -(far + near) * num2;
		result.m30 = 0f;
		result.m31 = 0f;
		result.m32 = 1f;
		result.m33 = 0f;
		return result;
	}

	// Token: 0x060044E0 RID: 17632 RVA: 0x0037F448 File Offset: 0x0037D648
	public Vector4 GetPosition()
	{
		Transform transform = base.transform;
		if (this.m_Angle == 0f)
		{
			Vector3 vector = -transform.forward;
			return new Vector4(vector.x, vector.y, vector.z, 0f);
		}
		Vector3 vector2 = transform.position - this.GetNearToCenter() * transform.forward;
		return new Vector4(vector2.x, vector2.y, vector2.z, 1f);
	}

	// Token: 0x060044E1 RID: 17633 RVA: 0x0037F4CC File Offset: 0x0037D6CC
	public Bounds GetFrustumBounds()
	{
		if (!this.m_Spot && !this.m_Shadows)
		{
			return new Bounds(new Vector3(0f, 0f, 0.5f * this.m_ClipBoxSize.z), this.m_ClipBoxSize);
		}
		if (this.m_Angle == 0f)
		{
			return new Bounds(Vector3.zero, this.vector3_0);
		}
		float num = Mathf.Tan(this.m_Angle * 0.5f * 0.017453292f);
		float num2 = this.vector3_0.y * 0.5f / num;
		float z = this.vector3_0.z;
		float num3 = (num2 + this.vector3_0.z) * num * 2f;
		float x = this.vector3_0.x * num3 / this.vector3_0.y;
		return new Bounds(Vector3.forward * this.vector3_0.z * 0.5f, new Vector3(x, num3, z));
	}

	// Token: 0x060044E2 RID: 17634 RVA: 0x0037F5C8 File Offset: 0x0037D7C8
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.white;
		if (this.m_Angle == 0f)
		{
			Gizmos.matrix = base.transform.localToWorldMatrix;
			if (this.m_Spot || this.m_Shadows)
			{
				Gizmos.DrawWireCube(new Vector3(0f, 0f, 0.5f * this.vector3_0.z), this.vector3_0);
				return;
			}
			Gizmos.DrawWireCube(new Vector3(0f, 0f, 0f), new Vector3(this.vector3_0.x, this.vector3_0.y, 0f));
		}
		float nearToCenter = this.GetNearToCenter();
		Gizmos.matrix = base.transform.localToWorldMatrix * this.method_6(-nearToCenter);
		if (!this.m_Spot && !this.m_Shadows)
		{
			Gizmos.DrawFrustum(new Vector3(0f, 0f, nearToCenter), this.m_Angle, nearToCenter, nearToCenter, this.vector3_0.x / this.vector3_0.y);
		}
		else
		{
			Gizmos.DrawFrustum(new Vector3(0f, 0f, nearToCenter), this.m_Angle, nearToCenter + this.vector3_0.z, nearToCenter, this.vector3_0.x / this.vector3_0.y);
		}
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.yellow;
		Bounds frustumBounds = this.GetFrustumBounds();
		Gizmos.DrawWireCube(frustumBounds.center, frustumBounds.size);
	}

	// Token: 0x060044E3 RID: 17635 RVA: 0x001A57E5 File Offset: 0x001A39E5
	public bool method_8()
	{
		if (!(this.m_ProxyShader == null) && !(this.m_Cube == null))
		{
			this.material_1 = new Material(this.m_ProxyShader);
			this.material_1.hideFlags = HideFlags.HideAndDontSave;
			return true;
		}
		return false;
	}

	// Token: 0x060044E4 RID: 17636 RVA: 0x0037F754 File Offset: 0x0037D954
	public void method_9()
	{
		this.material_1.SetTexture(this.int_12, AreaLight.texture2D_1);
		this.material_1.SetTexture(this.int_13, AreaLight.texture2D_0);
		this.material_1.SetTexture(this.int_14, AreaLight.texture2D_2);
	}

	// Token: 0x060044E5 RID: 17637 RVA: 0x0037F7A4 File Offset: 0x0037D9A4
	public void method_10()
	{
		foreach (KeyValuePair<Camera, CommandBuffer> keyValuePair in this.dictionary_0)
		{
			if (keyValuePair.Key != null && keyValuePair.Value != null)
			{
				keyValuePair.Key.RemoveCommandBuffer(AreaLight.cameraEvent_0, keyValuePair.Value);
			}
		}
		this.dictionary_0.Clear();
		this.bool_5 = false;
	}

	// Token: 0x060044E6 RID: 17638 RVA: 0x0037F814 File Offset: 0x0037DA14
	public CommandBuffer method_11(Camera cam)
	{
		if (cam == null)
		{
			return null;
		}
		CommandBuffer commandBuffer;
		if (!this.dictionary_0.ContainsKey(cam))
		{
			commandBuffer = new CommandBuffer();
			commandBuffer.name = base.gameObject.name;
			this.dictionary_0[cam] = commandBuffer;
			cam.AddCommandBuffer(AreaLight.cameraEvent_0, commandBuffer);
			cam.depthTextureMode |= DepthTextureMode.Depth;
			this.bool_5 = true;
		}
		else
		{
			commandBuffer = this.dictionary_0[cam];
			commandBuffer.Clear();
		}
		return commandBuffer;
	}

	// Token: 0x060044E7 RID: 17639 RVA: 0x0037F898 File Offset: 0x0037DA98
	public void SetUpCommandBuffer(Camera cam)
	{
		if (this.method_29())
		{
			return;
		}
		CommandBuffer commandBuffer = this.method_11(cam);
		this.method_12();
		this.method_14(commandBuffer, cam);
		if (this.m_Shadows)
		{
			this.method_25(commandBuffer);
		}
		this.method_15(commandBuffer);
		if (this.bool_3)
		{
			commandBuffer.DrawRenderer(this.ShadowRendererToDraw, this.ShadowRendererMaterial);
		}
		else
		{
			commandBuffer.DrawMesh(this.m_Cube, this.matrix4x4_1, this.material_1, 0, 0);
		}
		int num = this.int_1;
		if (this.bool_3)
		{
			num += 2;
			if (this.IsShadowRendererInverted)
			{
				num += 2;
			}
		}
		commandBuffer.DrawMesh(this.m_Cube, this.matrix4x4_1, this.material_1, 0, num);
	}

	// Token: 0x060044E8 RID: 17640 RVA: 0x0037F94C File Offset: 0x0037DB4C
	public void method_12()
	{
		if (this.bool_4)
		{
			return;
		}
		float z = 0.01f;
		Transform transform = base.transform;
		this.vector3_3 = transform.position;
		this.vector3_4 = transform.forward;
		this.float_1 = 2f * Mathf.Atan(0.5f * this.m_Angle) / 3.1415927f;
		this.matrix4x4_0 = default(Matrix4x4);
		for (int i = 0; i < 4; i++)
		{
			this.matrix4x4_0.SetRow(i, transform.TransformPoint(new Vector3(this.vector3_0.x * AreaLight.float_2[i, 0], this.vector3_0.y * AreaLight.float_2[i, 1], z) * 0.5f));
		}
		Bounds frustumBounds = this.GetFrustumBounds();
		Matrix4x4 rhs = Matrix4x4.TRS(new Vector3(0f, 0f, frustumBounds.size.z * 0.5f), Quaternion.identity, frustumBounds.size);
		this.matrix4x4_1 = transform.localToWorldMatrix * rhs;
		Matrix4x4 lhs = Matrix4x4.Ortho(-0.5f * frustumBounds.size.x, 0.5f * frustumBounds.size.x, -0.5f * frustumBounds.size.y, 0.5f * frustumBounds.size.y, 0f, -frustumBounds.size.z);
		this.matrix4x4_2 = lhs * base.transform.worldToLocalMatrix;
		this.matrix4x4_3 = this.GetProjectionMatrix(false);
		if (AreaLight.texture2D_1 == null)
		{
			AreaLight.texture2D_1 = GClass955.LoadLUT(GClass955.LUTType.TransformInv_DisneyDiffuse);
		}
		if (AreaLight.texture2D_0 == null)
		{
			AreaLight.texture2D_0 = GClass955.LoadLUT(GClass955.LUTType.TransformInv_GGX);
		}
		if (AreaLight.texture2D_2 == null)
		{
			AreaLight.texture2D_2 = GClass955.LoadLUT(GClass955.LUTType.AmpDiffAmpSpecFresnel);
		}
		this.bool_1 = (this.ShadowCube != null && this.ShadowCube.gameObject.activeInHierarchy);
		this.bool_2 = (this.InvertedShadowCube != null && this.InvertedShadowCube.gameObject.activeInHierarchy);
		this.bool_3 = (this.ShadowRendererToDraw != null && this.ShadowRendererMaterial != null);
		this.int_1 = ((this.m_Negative || this.m_Ambient || !this.m_Shadows) ? 2 : 1);
		this.method_13();
		this.bool_4 = true;
	}

	// Token: 0x060044E9 RID: 17641 RVA: 0x0037FBDC File Offset: 0x0037DDDC
	public void method_13()
	{
		this.int_2 = Shader.PropertyToID("_LightPos");
		this.int_3 = Shader.PropertyToID("_LightDir");
		this.int_4 = Shader.PropertyToID("_LightColor");
		this.int_5 = Shader.PropertyToID("_SpecularScale");
		this.int_6 = Shader.PropertyToID("_Hardness");
		this.int_7 = Shader.PropertyToID("_AtanFov");
		this.int_12 = Shader.PropertyToID("_TransformInv_Diffuse");
		this.int_13 = Shader.PropertyToID("_TransformInv_Specular");
		this.int_14 = Shader.PropertyToID("_AmpDiffAmpSpecFresnel");
		this.int_8 = Shader.PropertyToID("_LightAsQuad");
		this.int_9 = Shader.PropertyToID("_LightVerts");
		this.int_10 = Shader.PropertyToID("_ShadowProjectionMatrix");
		this.int_11 = Shader.PropertyToID("_ClipCube");
		this.int_15 = Shader.PropertyToID("_ShadowPlaneFeather");
		this.int_16 = Shader.PropertyToID("_ShadowPlanes");
		this.int_17 = Shader.PropertyToID("_InvertedShadowPlaneFeather");
		this.int_18 = Shader.PropertyToID("_InvertedShadowPlanes");
	}

	// Token: 0x060044EA RID: 17642 RVA: 0x0037FCFC File Offset: 0x0037DEFC
	public void method_14(CommandBuffer buf, Camera cam)
	{
		if (this.m_Negative)
		{
			buf.EnableShaderKeyword("NEGATIVE");
		}
		else
		{
			buf.DisableShaderKeyword("NEGATIVE");
		}
		if (this.m_Ambient)
		{
			buf.EnableShaderKeyword("AMBIENT");
		}
		else
		{
			buf.DisableShaderKeyword("AMBIENT");
		}
		if (this.m_Spot)
		{
			buf.EnableShaderKeyword("SPOTLIGHT");
		}
		else
		{
			buf.DisableShaderKeyword("SPOTLIGHT");
		}
		if (this.m_Specular && !this.m_Negative && !this.m_Ambient)
		{
			buf.EnableShaderKeyword("SPECULAR");
		}
		else
		{
			buf.DisableShaderKeyword("SPECULAR");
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
		buf.SetGlobalVector(this.int_2, this.vector3_3);
		buf.SetGlobalVector(this.int_3, this.vector3_4);
		buf.SetGlobalVector(this.int_4, this.method_20());
		buf.SetGlobalFloat(this.int_5, this.m_SpecularScale);
		buf.SetGlobalFloat(this.int_6, this.m_Hardness);
		buf.SetGlobalFloat(this.int_7, this.float_1);
		this.method_9();
		buf.SetGlobalFloat(this.int_8, 0f);
		buf.SetGlobalMatrix(this.int_9, this.matrix4x4_0);
		buf.SetGlobalMatrix(this.int_10, this.matrix4x4_3);
		buf.SetGlobalMatrix(this.int_11, this.matrix4x4_2);
	}

	// Token: 0x060044EB RID: 17643 RVA: 0x0037FE94 File Offset: 0x0037E094
	public void method_15(CommandBuffer buf)
	{
		if (this.IsShadowCubeAnimated)
		{
			this.method_16(this.ShadowCube, this.vector4_0, ref this.bounds_0);
		}
		if (this.bool_1)
		{
			buf.EnableShaderKeyword("SHADOWCUBEPLANES");
			buf.SetGlobalFloat(this.int_15, this.ShadowFeather);
			buf.SetGlobalVectorArray(this.int_16, this.vector4_0);
		}
		else
		{
			buf.DisableShaderKeyword("SHADOWCUBEPLANES");
		}
		if (this.bool_2)
		{
			buf.EnableShaderKeyword("INVERTEDSHADOWCUBEPLANES");
			buf.SetGlobalFloat(this.int_17, this.InvertedShadowFeather);
			buf.SetGlobalVectorArray(this.int_18, this.vector4_1);
			return;
		}
		buf.DisableShaderKeyword("INVERTEDSHADOWCUBEPLANES");
	}

	// Token: 0x060044EC RID: 17644 RVA: 0x001A5824 File Offset: 0x001A3A24
	public void method_16(MeshRenderer cube, Vector4[] planes, ref Bounds bounds)
	{
		if (cube == null)
		{
			return;
		}
		if (cube.bounds == bounds)
		{
			return;
		}
		this.method_17(cube, planes);
		bounds = cube.bounds;
	}

	// Token: 0x060044ED RID: 17645 RVA: 0x0037FF48 File Offset: 0x0037E148
	public void method_17(MeshRenderer cube, Vector4[] planes)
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

	// Token: 0x060044EE RID: 17646 RVA: 0x001A5858 File Offset: 0x001A3A58
	public void method_18(string keyword, bool on)
	{
		if (on)
		{
			this.material_1.EnableKeyword(keyword);
			return;
		}
		this.material_1.DisableKeyword(keyword);
	}

	// Token: 0x060044EF RID: 17647 RVA: 0x001A5876 File Offset: 0x001A3A76
	public void method_19(ref RenderTexture rt)
	{
		if (rt == null)
		{
			return;
		}
		RenderTexture.ReleaseTemporary(rt);
		rt = null;
	}

	// Token: 0x060044F0 RID: 17648 RVA: 0x00380174 File Offset: 0x0037E374
	public Color method_20()
	{
		if (QualitySettings.activeColorSpace == ColorSpace.Gamma)
		{
			return this.m_Color * this.m_Intensity;
		}
		return new Color(Mathf.GammaToLinearSpace(this.m_Color.r * this.m_Intensity), Mathf.GammaToLinearSpace(this.m_Color.g * this.m_Intensity), Mathf.GammaToLinearSpace(this.m_Color.b * this.m_Intensity), 1f);
	}

	// Token: 0x060044F1 RID: 17649 RVA: 0x003801EC File Offset: 0x0037E3EC
	public void method_21(int res)
	{
		if (this.renderTexture_0 != null && this.int_19 == Time.renderedFrameCount)
		{
			return;
		}
		if (this.camera_0 == null)
		{
			if (this.m_ShadowmapShader == null)
			{
				Debug.LogError("AreaLight's shadowmap shader not assigned.", this);
				return;
			}
			GameObject gameObject = new GameObject("Shadowmap Camera");
			gameObject.AddComponent(typeof(Camera));
			this.camera_0 = gameObject.GetComponent<Camera>();
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			this.camera_0.enabled = false;
			this.camera_0.clearFlags = CameraClearFlags.Color;
			this.camera_0.renderingPath = RenderingPath.Forward;
			this.camera_0.backgroundColor = Color.white;
			this.transform_0 = gameObject.transform;
			this.transform_0.parent = base.transform;
			this.transform_0.localRotation = Quaternion.identity;
		}
		if (this.m_Angle == 0f)
		{
			this.camera_0.orthographic = true;
			this.transform_0.localPosition = Vector3.zero;
			this.camera_0.nearClipPlane = 0.05f;
			this.camera_0.farClipPlane = this.vector3_0.z;
			this.camera_0.orthographicSize = 0.5f * this.vector3_0.y;
			this.camera_0.aspect = this.vector3_0.x / this.vector3_0.y;
		}
		else
		{
			this.camera_0.orthographic = false;
			float nearToCenter = this.GetNearToCenter();
			this.transform_0.localPosition = -nearToCenter * Vector3.forward;
			this.camera_0.nearClipPlane = nearToCenter;
			this.camera_0.farClipPlane = nearToCenter + this.vector3_0.z;
			this.camera_0.fieldOfView = this.m_Angle;
			this.camera_0.aspect = this.vector3_0.x / this.vector3_0.y;
		}
		this.method_19(ref this.renderTexture_0);
		this.renderTexture_0 = RenderTexture.GetTemporary(res, res, 24, RenderTextureFormat.Shadowmap);
		this.renderTexture_0.name = "AreaLight Shadowmap";
		this.renderTexture_0.filterMode = FilterMode.Bilinear;
		this.renderTexture_0.wrapMode = TextureWrapMode.Clamp;
		this.camera_0.targetTexture = this.renderTexture_0;
		this.camera_0.cullingMask = 0;
		this.camera_0.Render();
		this.camera_0.cullingMask = this.m_ShadowCullingMask;
		bool invertCulling = GL.invertCulling;
		GL.invertCulling = false;
		this.camera_0.RenderWithShader(this.m_ShadowmapShader, "RenderType");
		GL.invertCulling = invertCulling;
		this.int_19 = Time.renderedFrameCount;
	}

	// Token: 0x060044F2 RID: 17650 RVA: 0x001A588D File Offset: 0x001A3A8D
	public RenderTexture GetBlurredShadowmap()
	{
		this.method_22();
		return this.renderTexture_1;
	}

	// Token: 0x060044F3 RID: 17651 RVA: 0x0038049C File Offset: 0x0037E69C
	public void method_22()
	{
		if (this.renderTexture_1 != null && this.int_20 == Time.renderedFrameCount)
		{
			return;
		}
		this.method_28();
		int num = (int)this.m_ShadowmapRes;
		int num2 = (int)this.fogLight_0.m_ShadowmapRes;
		if (base.isActiveAndEnabled && this.m_Shadows)
		{
			num2 = Mathf.Min(num2, num / 2);
		}
		else
		{
			num = 2 * num;
		}
		this.method_21(num);
		RenderTexture active = RenderTexture.active;
		this.method_19(ref this.renderTexture_1);
		this.method_26(ref this.material_2, this.m_BlurShadowmapShader);
		int num3 = (int)Mathf.Log((float)(num / num2), 2f);
		if (this.renderTexture_2 == null || this.renderTexture_2.Length != num3)
		{
			this.renderTexture_2 = new RenderTexture[num3];
		}
		RenderTextureFormat format = RenderTextureFormat.RGHalf;
		int i = 0;
		int num4 = num / 2;
		while (i < num3)
		{
			this.renderTexture_2[i] = RenderTexture.GetTemporary(num4, num4, 0, format, RenderTextureReadWrite.Linear);
			this.renderTexture_2[i].name = "AreaLight Shadow Downsample";
			this.renderTexture_2[i].filterMode = FilterMode.Bilinear;
			this.renderTexture_2[i].wrapMode = TextureWrapMode.Clamp;
			this.material_2.SetVector(AreaLight.int_21, new Vector4(0.5f / (float)num4, 0.5f / (float)num4, 0f, 0f));
			if (i == 0)
			{
				this.material_2.SetTexture(AreaLight.int_22, this.renderTexture_0);
				this.method_27();
				this.material_2.SetTexture(AreaLight.int_23, this.texture2D_3);
				this.material_2.SetVector(AreaLight.int_24, this.method_30());
				this.material_2.SetFloat(AreaLight.int_25, this.fogLight_0.m_ESMExponent);
				this.method_23(this.renderTexture_0, this.renderTexture_2[i], 0);
			}
			else
			{
				this.material_2.SetTexture(AreaLight.int_26, this.renderTexture_2[i - 1]);
				this.method_23(this.renderTexture_2[i - 1], this.renderTexture_2[i], 1);
			}
			num4 /= 2;
			i++;
		}
		for (int j = 0; j < num3 - 1; j++)
		{
			RenderTexture.ReleaseTemporary(this.renderTexture_2[j]);
		}
		this.renderTexture_1 = this.renderTexture_2[num3 - 1];
		if (this.fogLight_0.m_BlurIterations > 0)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(num2, num2, 0, format, RenderTextureReadWrite.Linear);
			temporary.name = "AreaLight Shadow Blur";
			temporary.filterMode = FilterMode.Bilinear;
			temporary.wrapMode = TextureWrapMode.Clamp;
			this.material_2.SetVector(AreaLight.int_27, new Vector4(1f / (float)num2, 1f / (float)num2, 0f, 0f));
			float num5 = this.fogLight_0.m_BlurSize;
			for (int k = 0; k < this.fogLight_0.m_BlurIterations; k++)
			{
				this.material_2.SetFloat(AreaLight.int_28, num5);
				this.method_23(this.renderTexture_1, temporary, 2);
				this.method_23(temporary, this.renderTexture_1, 3);
				num5 *= 1.2f;
			}
			RenderTexture.ReleaseTemporary(temporary);
		}
		RenderTexture.active = active;
		this.int_20 = Time.renderedFrameCount;
	}

	// Token: 0x060044F4 RID: 17652 RVA: 0x001A589B File Offset: 0x001A3A9B
	public void method_23(RenderTexture src, RenderTexture dst, int pass)
	{
		RenderTexture.active = dst;
		this.material_2.SetTexture(AreaLight.int_26, src);
		this.material_2.SetPass(pass);
		this.method_24();
	}

	// Token: 0x060044F5 RID: 17653 RVA: 0x003807BC File Offset: 0x0037E9BC
	public void method_24()
	{
		GL.Begin(7);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(-1f, 1f, 0f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(-1f, -1f, 0f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(1f, -1f, 0f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(1f, 1f, 0f);
		GL.End();
	}

	// Token: 0x060044F6 RID: 17654 RVA: 0x00380860 File Offset: 0x0037EA60
	public void method_25(CommandBuffer buf)
	{
		this.method_21((int)this.m_ShadowmapRes);
		buf.SetGlobalTexture("_Shadowmap", this.renderTexture_0);
		this.method_27();
		this.material_1.SetTexture(AreaLight.int_23, this.texture2D_3);
		float num = (float)this.m_ShadowmapRes;
		float num2 = num / 2048f;
		buf.SetGlobalFloat("_ShadowReceiverWidth", num2 * this.m_ReceiverSearchDistance / num);
		buf.SetGlobalFloat("_ShadowReceiverDistanceScale", this.m_ReceiverDistanceScale * 0.5f / 10f);
		Vector2 v = new Vector2(this.m_LightNearSize, this.m_LightFarSize) * num2 / num;
		buf.SetGlobalVector("_ShadowLightWidth", v);
		buf.SetGlobalFloat("_ShadowBias", this.m_ShadowBias);
	}

	// Token: 0x060044F7 RID: 17655 RVA: 0x001A58C7 File Offset: 0x001A3AC7
	public void method_26(ref Material material, Shader shader)
	{
		if (material)
		{
			return;
		}
		if (!shader)
		{
			Debug.LogError("Missing shader");
			return;
		}
		material = new Material(shader);
		material.hideFlags = HideFlags.HideAndDontSave;
	}

	// Token: 0x060044F8 RID: 17656 RVA: 0x00380930 File Offset: 0x0037EB30
	public void method_27()
	{
		if (this.texture2D_3 != null)
		{
			return;
		}
		this.texture2D_3 = new Texture2D(1, 1, TextureFormat.Alpha8, false, true);
		this.texture2D_3.filterMode = FilterMode.Point;
		this.texture2D_3.SetPixel(0, 0, new Color(0f, 0f, 0f, 0f));
		this.texture2D_3.Apply(false, true);
	}

	// Token: 0x060044F9 RID: 17657 RVA: 0x001A58F7 File Offset: 0x001A3AF7
	public void method_28()
	{
		if (this.fogLight_0 != null)
		{
			return;
		}
		this.fogLight_0 = base.GetComponent<FogLight>();
	}

	// Token: 0x060044FA RID: 17658 RVA: 0x0038099C File Offset: 0x0037EB9C
	public bool method_29()
	{
		if (Camera.current == null)
		{
			return false;
		}
		RenderTexture targetTexture = Camera.current.targetTexture;
		return targetTexture != null && targetTexture.format == RenderTextureFormat.Shadowmap;
	}

	// Token: 0x060044FB RID: 17659 RVA: 0x003809D8 File Offset: 0x0037EBD8
	public Vector4 method_30()
	{
		float nearToCenter = this.GetNearToCenter();
		float num = nearToCenter + this.vector3_0.z;
		return new Vector4(nearToCenter / (nearToCenter - num), (nearToCenter + num) / (nearToCenter - num), 0f, 0f);
	}

	// Token: 0x0400386A RID: 14442
	[GAttribute13(0.001f)]
	public float size = 1f;

	// Token: 0x0400386B RID: 14443
	[GAttribute13(1f)]
	public float length = 1f;

	// Token: 0x0400386C RID: 14444
	[GAttribute13(0f)]
	public float depth = 2f;

	// Token: 0x0400386D RID: 14445
	private Vector3 vector3_0 = new Vector3(1f, 1f, 2f);

	// Token: 0x0400386E RID: 14446
	public Vector3 m_ClipBoxSize = new Vector3(2f, 2f, 4f);

	// Token: 0x0400386F RID: 14447
	[Range(0f, 179f)]
	public float m_Angle;

	// Token: 0x04003870 RID: 14448
	[Range(0f, 0.99f)]
	public float m_Hardness;

	// Token: 0x04003871 RID: 14449
	[Range(0f, 2f)]
	public float m_SpecularScale = 1f;

	// Token: 0x04003872 RID: 14450
	public Color m_Color = Color.white;

	// Token: 0x04003873 RID: 14451
	[Space]
	public bool m_Ambient;

	// Token: 0x04003874 RID: 14452
	public bool m_Negative;

	// Token: 0x04003875 RID: 14453
	public bool m_Specular = true;

	// Token: 0x04003876 RID: 14454
	[GAttribute27]
	public bool m_RenderSource = true;

	// Token: 0x04003877 RID: 14455
	[GAttribute27]
	public Color m_SourceColor = Color.white;

	// Token: 0x04003878 RID: 14456
	[GAttribute27]
	public Material SourceMaterial;

	// Token: 0x04003879 RID: 14457
	[GAttribute27]
	public bool IsShadowCubeAnimated;

	// Token: 0x0400387A RID: 14458
	[GAttribute27]
	public MeshRenderer ShadowCube;

	// Token: 0x0400387B RID: 14459
	[GAttribute27]
	public MeshRenderer InvertedShadowCube;

	// Token: 0x0400387C RID: 14460
	[GAttribute27]
	public MeshRenderer ShadowRendererToDraw;

	// Token: 0x0400387D RID: 14461
	[GAttribute27]
	public Material ShadowRendererMaterial;

	// Token: 0x0400387E RID: 14462
	[GAttribute27]
	public bool IsShadowRendererInverted;

	// Token: 0x0400387F RID: 14463
	[GAttribute27]
	[Range(0f, 10f)]
	public float ShadowFeather;

	// Token: 0x04003880 RID: 14464
	[GAttribute27]
	[Range(0f, 10f)]
	public float InvertedShadowFeather;

	// Token: 0x04003881 RID: 14465
	[GAttribute27]
	public bool m_Spot;

	// Token: 0x04003882 RID: 14466
	[GAttribute27]
	public bool m_Shadows;

	// Token: 0x04003883 RID: 14467
	[GAttribute27]
	public LayerMask m_ShadowCullingMask = -1;

	// Token: 0x04003884 RID: 14468
	[GAttribute27]
	public AreaLight.TextureSize m_ShadowmapRes = AreaLight.TextureSize.x2048;

	// Token: 0x04003885 RID: 14469
	[GAttribute27]
	[GAttribute13(0f)]
	public float m_ReceiverSearchDistance = 24f;

	// Token: 0x04003886 RID: 14470
	[GAttribute27]
	[GAttribute13(0f)]
	public float m_ReceiverDistanceScale = 5f;

	// Token: 0x04003887 RID: 14471
	[GAttribute27]
	[GAttribute13(0f)]
	public float m_LightNearSize = 4f;

	// Token: 0x04003888 RID: 14472
	[GAttribute27]
	[GAttribute13(0f)]
	public float m_LightFarSize = 22f;

	// Token: 0x04003889 RID: 14473
	[GAttribute27]
	[Range(0f, 0.1f)]
	public float m_ShadowBias = 0.001f;

	// Token: 0x0400388A RID: 14474
	private MeshRenderer meshRenderer_0;

	// Token: 0x0400388B RID: 14475
	private Mesh mesh_0;

	// Token: 0x0400388C RID: 14476
	private Material[] material_0;

	// Token: 0x0400388D RID: 14477
	[HideInInspector]
	public Mesh m_Quad;

	// Token: 0x0400388E RID: 14478
	private Vector2 vector2_0 = Vector2.zero;

	// Token: 0x0400388F RID: 14479
	private Vector3 vector3_1 = Vector3.zero;

	// Token: 0x04003890 RID: 14480
	private float float_0 = -1f;

	// Token: 0x04003891 RID: 14481
	private bool bool_0;

	// Token: 0x04003892 RID: 14482
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x04003893 RID: 14483
	private static Vector3[] vector3_2 = new Vector3[4];

	// Token: 0x04003894 RID: 14484
	private static readonly int int_0 = Shader.PropertyToID("_EmissionColor");

	// Token: 0x04003895 RID: 14485
	[HideInInspector]
	public Mesh m_Cube;

	// Token: 0x04003896 RID: 14486
	[HideInInspector]
	public Shader m_ProxyShader;

	// Token: 0x04003897 RID: 14487
	private Material material_1;

	// Token: 0x04003898 RID: 14488
	private static Texture2D texture2D_0;

	// Token: 0x04003899 RID: 14489
	private static Texture2D texture2D_1;

	// Token: 0x0400389A RID: 14490
	private static Texture2D texture2D_2;

	// Token: 0x0400389B RID: 14491
	private Vector3 vector3_3;

	// Token: 0x0400389C RID: 14492
	private Vector3 vector3_4;

	// Token: 0x0400389D RID: 14493
	private float float_1;

	// Token: 0x0400389E RID: 14494
	private Matrix4x4 matrix4x4_0;

	// Token: 0x0400389F RID: 14495
	private Matrix4x4 matrix4x4_1;

	// Token: 0x040038A0 RID: 14496
	private Matrix4x4 matrix4x4_2;

	// Token: 0x040038A1 RID: 14497
	private Matrix4x4 matrix4x4_3;

	// Token: 0x040038A2 RID: 14498
	private bool bool_1;

	// Token: 0x040038A3 RID: 14499
	private bool bool_2;

	// Token: 0x040038A4 RID: 14500
	private bool bool_3;

	// Token: 0x040038A5 RID: 14501
	private int int_1;

	// Token: 0x040038A6 RID: 14502
	private bool bool_4;

	// Token: 0x040038A7 RID: 14503
	private Dictionary<Camera, CommandBuffer> dictionary_0 = new Dictionary<Camera, CommandBuffer>();

	// Token: 0x040038A8 RID: 14504
	private bool bool_5;

	// Token: 0x040038A9 RID: 14505
	private Vector4[] vector4_0 = new Vector4[6];

	// Token: 0x040038AA RID: 14506
	private Vector4[] vector4_1 = new Vector4[6];

	// Token: 0x040038AB RID: 14507
	private Bounds bounds_0;

	// Token: 0x040038AC RID: 14508
	private Bounds bounds_1;

	// Token: 0x040038AD RID: 14509
	private static CameraEvent cameraEvent_0 = CameraEvent.AfterImageEffectsOpaque;

	// Token: 0x040038AE RID: 14510
	private int int_2;

	// Token: 0x040038AF RID: 14511
	private int int_3;

	// Token: 0x040038B0 RID: 14512
	private int int_4;

	// Token: 0x040038B1 RID: 14513
	private int int_5;

	// Token: 0x040038B2 RID: 14514
	private int int_6;

	// Token: 0x040038B3 RID: 14515
	private int int_7;

	// Token: 0x040038B4 RID: 14516
	private int int_8;

	// Token: 0x040038B5 RID: 14517
	private int int_9;

	// Token: 0x040038B6 RID: 14518
	private int int_10;

	// Token: 0x040038B7 RID: 14519
	private int int_11;

	// Token: 0x040038B8 RID: 14520
	private int int_12;

	// Token: 0x040038B9 RID: 14521
	private int int_13;

	// Token: 0x040038BA RID: 14522
	private int int_14;

	// Token: 0x040038BB RID: 14523
	private int int_15;

	// Token: 0x040038BC RID: 14524
	private int int_16;

	// Token: 0x040038BD RID: 14525
	private int int_17;

	// Token: 0x040038BE RID: 14526
	private int int_18;

	// Token: 0x040038BF RID: 14527
	private static readonly float[,] float_2 = new float[,]
	{
		{
			1f,
			1f
		},
		{
			1f,
			-1f
		},
		{
			-1f,
			-1f
		},
		{
			-1f,
			1f
		}
	};

	// Token: 0x040038C0 RID: 14528
	private Camera camera_0;

	// Token: 0x040038C1 RID: 14529
	private Transform transform_0;

	// Token: 0x040038C2 RID: 14530
	[HideInInspector]
	public Shader m_ShadowmapShader;

	// Token: 0x040038C3 RID: 14531
	[HideInInspector]
	public Shader m_BlurShadowmapShader;

	// Token: 0x040038C4 RID: 14532
	private Material material_2;

	// Token: 0x040038C5 RID: 14533
	private RenderTexture renderTexture_0;

	// Token: 0x040038C6 RID: 14534
	private RenderTexture renderTexture_1;

	// Token: 0x040038C7 RID: 14535
	private Texture2D texture2D_3;

	// Token: 0x040038C8 RID: 14536
	private int int_19 = -1;

	// Token: 0x040038C9 RID: 14537
	private int int_20 = -1;

	// Token: 0x040038CA RID: 14538
	private FogLight fogLight_0;

	// Token: 0x040038CB RID: 14539
	private RenderTexture[] renderTexture_2;

	// Token: 0x040038CC RID: 14540
	private static readonly int int_21 = Shader.PropertyToID("_TexelSize");

	// Token: 0x040038CD RID: 14541
	private static readonly int int_22 = Shader.PropertyToID("_Shadowmap");

	// Token: 0x040038CE RID: 14542
	private static readonly int int_23 = Shader.PropertyToID("_ShadowmapDummy");

	// Token: 0x040038CF RID: 14543
	private static readonly int int_24 = Shader.PropertyToID("_ZParams");

	// Token: 0x040038D0 RID: 14544
	private static readonly int int_25 = Shader.PropertyToID("_ESMExponent");

	// Token: 0x040038D1 RID: 14545
	private static readonly int int_26 = Shader.PropertyToID("_MainTex");

	// Token: 0x040038D2 RID: 14546
	private static readonly int int_27 = Shader.PropertyToID("_MainTex_TexelSize");

	// Token: 0x040038D3 RID: 14547
	private static readonly int int_28 = Shader.PropertyToID("_BlurSize");

	// Token: 0x02002532 RID: 9522
	public enum TextureSize
	{
		// Token: 0x0400DB6A RID: 56170
		x512 = 512,
		// Token: 0x0400DB6B RID: 56171
		x1024 = 1024,
		// Token: 0x0400DB6C RID: 56172
		x2048 = 2048,
		// Token: 0x0400DB6D RID: 56173
		x4096 = 4096
	}
}
