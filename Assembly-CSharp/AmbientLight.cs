using System;
using System.Collections.Generic;
using GPUInstancer;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

// Token: 0x020008A6 RID: 2214
[ExecuteInEditMode]
[GAttribute8(19000)]
public class AmbientLight : OnRenderObjectConnector
{
	// Token: 0x17000AC9 RID: 2761
	// (get) Token: 0x0600480D RID: 18445 RVA: 0x001A7C12 File Offset: 0x001A5E12
	public bool IsInitialized
	{
		get
		{
			return this.bool_0;
		}
	}

	// Token: 0x17000ACA RID: 2762
	// (get) Token: 0x0600480E RID: 18446 RVA: 0x00397648 File Offset: 0x00395848
	public RenderTexture RenderTexture_0
	{
		get
		{
			if (this.renderTexture_0 != null)
			{
				return this.renderTexture_0;
			}
			this.renderTexture_0 = new RenderTexture(this.QubemapResolution, this.QubemapResolution, 0, RenderTextureFormat.ARGBHalf)
			{
				name = "AmbientLight _cubeRT",
				dimension = TextureDimension.Cube,
				useMipMap = true,
				hideFlags = HideFlags.DontSave,
				autoGenerateMips = true
			};
			Shader.SetGlobalTexture(AmbientLight.int_13, this.renderTexture_0);
			return this.renderTexture_0;
		}
	}

	// Token: 0x17000ACB RID: 2763
	// (get) Token: 0x0600480F RID: 18447 RVA: 0x001A7C1A File Offset: 0x001A5E1A
	public bool Boolean_0
	{
		get
		{
			return CameraClass.Exist && CameraClass.Instance.GetSSREnabled();
		}
	}

	// Token: 0x06004810 RID: 18448 RVA: 0x001A7C2F File Offset: 0x001A5E2F
	public void SetReflectionIntensity(float value)
	{
		this.ReflectionIntensity = value;
		this.method_3();
	}

	// Token: 0x06004811 RID: 18449 RVA: 0x001A7C3E File Offset: 0x001A5E3E
	public static void AddAnalyticSource(AnalyticSource source)
	{
		AmbientLight.hashSet_0.Add(source);
		AmbientLight.sortedSet_0.Add(source);
	}

	// Token: 0x06004812 RID: 18450 RVA: 0x001A7C58 File Offset: 0x001A5E58
	public static void RemoveAnalyticSource(AnalyticSource source)
	{
		AmbientLight.hashSet_0.Remove(source);
		AmbientLight.sortedSet_0.Remove(source);
	}

	// Token: 0x06004813 RID: 18451 RVA: 0x001A7C72 File Offset: 0x001A5E72
	public static void AddDynamicAnalyticSource(DynamicAnalyticSource source)
	{
		AmbientLight.hashSet_1.Add(source);
		AmbientLight.sortedSet_1.Add(source);
	}

	// Token: 0x06004814 RID: 18452 RVA: 0x001A7C8C File Offset: 0x001A5E8C
	public static void RemoveDynamicAnalyticSource(DynamicAnalyticSource source)
	{
		AmbientLight.hashSet_1.Remove(source);
		AmbientLight.sortedSet_1.Remove(source);
	}

	// Token: 0x06004815 RID: 18453 RVA: 0x001A7CA6 File Offset: 0x001A5EA6
	public static void AddStencilShadow(StencilShadow shadow)
	{
		AmbientLight.hashSet_2.Add(shadow);
		AmbientLight.sortedSet_2.Add(shadow);
	}

	// Token: 0x06004816 RID: 18454 RVA: 0x001A7CC0 File Offset: 0x001A5EC0
	public static void RemoveStencilShadow(StencilShadow shadow)
	{
		AmbientLight.hashSet_2.Remove(shadow);
		AmbientLight.sortedSet_2.Remove(shadow);
	}

	// Token: 0x06004817 RID: 18455 RVA: 0x003976C4 File Offset: 0x003958C4
	public void Update()
	{
		foreach (DynamicAnalyticSource dynamicAnalyticSource in AmbientLight.hashSet_1)
		{
			dynamicAnalyticSource.UpdateDynamicValues();
		}
	}

	// Token: 0x06004818 RID: 18456 RVA: 0x001A7CDA File Offset: 0x001A5EDA
	public void LateUpdate()
	{
		if (!this.bool_0)
		{
			this.method_11();
		}
		this.method_1();
		this.method_2();
		this.method_3();
	}

	// Token: 0x06004819 RID: 18457 RVA: 0x00397714 File Offset: 0x00395914
	public override void ManualOnRenderObject(Camera currentCamera)
	{
		base.ManualOnRenderObject(currentCamera);
		if (!AmbientLight.mesh_0)
		{
			AmbientLight.mesh_0 = AmbientLight.GetQuadMesh();
			AmbientLight.mesh_1 = AmbientLight.smethod_2();
		}
		AmbientLight.Class619 @class;
		if (!this.dictionary_0.TryGetValue(currentCamera, out @class))
		{
			@class = new AmbientLight.Class619
			{
				CbStencil = GClass1001.FindOrCreate(currentCamera, CameraEvent.BeforeLighting, "Stencil Shadow"),
				CbAmbient = GClass1001.FindOrCreate(currentCamera, CameraEvent.AfterLighting, "Custom Ambient"),
				Texture = AmbientLight.smethod_0(currentCamera.pixelWidth, currentCamera.pixelHeight, currentCamera.name)
			};
			this.method_6(@class, currentCamera);
			this.dictionary_0.Add(currentCamera, @class);
			this.bool_0 = false;
		}
		if (@class.Texture.width != currentCamera.pixelWidth || @class.Texture.height != currentCamera.pixelHeight)
		{
			if (@class.Texture != null)
			{
				@class.Texture.Release();
				GClass972.SafeDestroy(@class.Texture);
			}
			@class.Texture = AmbientLight.smethod_0(currentCamera.pixelWidth, currentCamera.pixelHeight, currentCamera.name);
			this.method_6(@class, currentCamera);
		}
		if (@class.HDR != currentCamera.allowHDR)
		{
			@class.HDR = currentCamera.allowHDR;
			this.method_6(@class, currentCamera);
		}
	}

	// Token: 0x0600481A RID: 18458 RVA: 0x00397854 File Offset: 0x00395A54
	public void method_0()
	{
		foreach (KeyValuePair<Camera, AmbientLight.Class619> keyValuePair in this.dictionary_0)
		{
			Camera camera;
			AmbientLight.Class619 @class;
			keyValuePair.Deconstruct(out camera, out @class);
			Camera camera2 = camera;
			AmbientLight.Class619 class2 = @class;
			if (camera2 != null)
			{
				camera2.RemoveCommandBuffer(CameraEvent.BeforeLighting, class2.CbStencil);
				camera2.RemoveCommandBuffer(CameraEvent.AfterLighting, class2.CbAmbient);
			}
			class2.Dispose();
		}
		this.dictionary_0.Clear();
	}

	// Token: 0x0600481B RID: 18459 RVA: 0x001A7CFC File Offset: 0x001A5EFC
	public override void OnDestroy()
	{
		base.OnDestroy();
		this.method_0();
		this.bool_0 = false;
		this.list_0.Clear();
		AmbientLight.RuntimeOptimizeClear();
	}

	// Token: 0x0600481C RID: 18460 RVA: 0x003978E8 File Offset: 0x00395AE8
	public void method_1()
	{
		bool flag = false;
		foreach (KeyValuePair<Camera, AmbientLight.Class619> keyValuePair in this.dictionary_0)
		{
			Camera camera;
			AmbientLight.Class619 @class;
			keyValuePair.Deconstruct(out camera, out @class);
			Camera camera2 = camera;
			AmbientLight.Class619 class2 = @class;
			if (!camera2)
			{
				flag = true;
				class2.Dispose();
			}
			else
			{
				this.method_6(class2, camera2);
				this.method_4(class2, camera2);
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (KeyValuePair<Camera, AmbientLight.Class619> keyValuePair2 in this.dictionary_0)
		{
			this.dictionary_1.Add(keyValuePair2.Key, keyValuePair2.Value);
		}
		Dictionary<Camera, AmbientLight.Class619> dictionary = this.dictionary_1;
		Dictionary<Camera, AmbientLight.Class619> dictionary2 = this.dictionary_0;
		this.dictionary_0 = dictionary;
		this.dictionary_1 = dictionary2;
		this.dictionary_1.Clear();
	}

	// Token: 0x0600481D RID: 18461 RVA: 0x003979F0 File Offset: 0x00395BF0
	public void method_2()
	{
		if (this.float_0 < Time.realtimeSinceStartup || this.RenderDelay == 0f)
		{
			if (this.camera_0 == null)
			{
				this.camera_0 = base.GetComponent<Camera>();
				if (this.camera_0 == null)
				{
					this.camera_0 = base.gameObject.AddComponent<Camera>();
				}
				this.camera_0.clearFlags = CameraClearFlags.Color;
				this.camera_0.backgroundColor = new Color(0f, 0f, 0f, 1f);
				this.camera_0.renderingPath = RenderingPath.VertexLit;
				this.camera_0.nearClipPlane = 0.1f;
				this.camera_0.farClipPlane = 0.2f;
				this.camera_0.useOcclusionCulling = false;
				this.camera_0.allowHDR = true;
				this.camera_0.enabled = false;
				this.camera_0.targetTexture = this.RenderTexture_0;
				this.camera_0.cullingMask = this.CullingMask;
			}
			if (this.camera_0 && this.RenderTexture_0)
			{
				this.camera_0.targetTexture = this.RenderTexture_0;
			}
			if (this.int_3 < 0)
			{
				this.camera_0.RenderToCubemap(this.RenderTexture_0, 63);
			}
			else
			{
				if (this.int_3 == 6)
				{
					this.int_3 = 0;
				}
				this.camera_0.RenderToCubemap(this.RenderTexture_0, 1 << this.int_3);
			}
			Shader.SetGlobalTexture(AmbientLight.int_13, this.RenderTexture_0);
			this.float_0 = Time.realtimeSinceStartup + this.RenderDelay;
			this.int_3++;
		}
	}

	// Token: 0x0600481E RID: 18462 RVA: 0x00397BA4 File Offset: 0x00395DA4
	public void method_3()
	{
		float value = this.Boolean_0 ? 1f : (this._reflectionWettingFunc.Evaluate(RainController.Wetting) * this.ReflectionIntensity);
		this.materialPropertyBlock_0.SetFloat(AmbientLight.int_11, value);
	}

	// Token: 0x0600481F RID: 18463 RVA: 0x00397BEC File Offset: 0x00395DEC
	public void method_4(AmbientLight.Class619 camSettings, Camera currentCamera)
	{
		CommandBuffer cbStencil = camSettings.CbStencil;
		cbStencil.Clear();
		if (!this.method_12(currentCamera.cullingMask))
		{
			return;
		}
		this.method_5(cbStencil, camSettings.Texture, "_StencilShadow");
		Vector3 position = currentCamera.transform.position;
		Plane[] frustrumPlanes = GClass823.CalculateFrustumPlanesNonAlloc(currentCamera);
		this.method_7(cbStencil, position, frustrumPlanes);
		this.method_9(cbStencil, position, frustrumPlanes);
	}

	// Token: 0x06004820 RID: 18464 RVA: 0x00397C4C File Offset: 0x00395E4C
	public void method_5(CommandBuffer commandBuffer, RenderTexture renderTexture, string shaderTextureName)
	{
		commandBuffer.Blit(BuiltinRenderTextureType.GBuffer0, renderTexture, this.material_0);
		commandBuffer.SetRenderTarget(renderTexture);
		commandBuffer.SetGlobalTexture(shaderTextureName, renderTexture);
		commandBuffer.ClearRenderTarget(false, true, new Color(0f, 0f, 0f, 0f));
		commandBuffer.SetGlobalTexture(shaderTextureName, renderTexture);
	}

	// Token: 0x06004821 RID: 18465 RVA: 0x00397CBC File Offset: 0x00395EBC
	public void method_6(AmbientLight.Class619 camSettings, Camera currentCamera)
	{
		if (this.material_3 == null)
		{
			Debug.Log("_screenAmbientMaterial");
		}
		CommandBuffer cbAmbient = camSettings.CbAmbient;
		cbAmbient.Clear();
		if (GPUInstancerManager.activeManagerList == null || GPUInstancerManager.activeManagerList.Count == 0)
		{
			Texture2D blackTexture = Texture2D.blackTexture;
			cbAmbient.SetGlobalTexture("_CameraMotionVectorsDepth", blackTexture);
		}
		if (!this.method_12(currentCamera.cullingMask))
		{
			return;
		}
		if (currentCamera.allowHDR)
		{
			cbAmbient.SetGlobalFloat(AmbientLight.int_6, 1f);
			cbAmbient.SetGlobalFloat(AmbientLight.int_7, 1f);
		}
		else
		{
			cbAmbient.SetGlobalFloat(AmbientLight.int_6, 2f);
			cbAmbient.SetGlobalFloat(AmbientLight.int_7, 0f);
		}
		cbAmbient.SetRenderTarget(BuiltinRenderTextureType.CurrentActive, BuiltinRenderTextureType.CurrentActive);
		cbAmbient.DrawMesh(AmbientLight.mesh_0, Matrix4x4.identity, this.material_3, 0, 0, this.materialPropertyBlock_0);
	}

	// Token: 0x06004822 RID: 18466 RVA: 0x00397DA4 File Offset: 0x00395FA4
	public void method_7(CommandBuffer cmdBuf, Vector3 camPos, Plane[] frustrumPlanes)
	{
		cmdBuf.BeginSample(AmbientLight.string_0);
		IEnumerable<StencilShadow> enumerable2;
		if (!AmbientLight.UseSortedSources)
		{
			IEnumerable<StencilShadow> enumerable = AmbientLight.hashSet_2;
			enumerable2 = enumerable;
		}
		else
		{
			IEnumerable<StencilShadow> enumerable = AmbientLight.sortedSet_2;
			enumerable2 = enumerable;
		}
		foreach (StencilShadow stencilShadow in enumerable2)
		{
			if (stencilShadow && stencilShadow.gameObject && stencilShadow.isActiveAndEnabled)
			{
				if (!stencilShadow.Renderer)
				{
					stencilShadow.Awake();
				}
				Bounds bounds = stencilShadow.Bounds;
				if (GeometryUtility.TestPlanesAABB(frustrumPlanes, bounds))
				{
					this.method_8(cmdBuf, stencilShadow, camPos, false);
				}
			}
			else
			{
				this.list_0.Add(stencilShadow);
			}
		}
		if (this.list_0.Count > 0)
		{
			for (int i = 0; i < this.list_0.Count; i++)
			{
				StencilShadow stencilShadow2 = this.list_0[i] as StencilShadow;
				if (stencilShadow2 != null)
				{
					AmbientLight.hashSet_2.Remove(stencilShadow2);
					AmbientLight.sortedSet_2.Remove(stencilShadow2);
				}
			}
			this.list_0.Clear();
		}
		cmdBuf.EndSample(AmbientLight.string_0);
	}

	// Token: 0x06004823 RID: 18467 RVA: 0x00397ED8 File Offset: 0x003960D8
	public bool method_8(CommandBuffer cmdBuf, StencilShadow ss, Vector3 camPos, bool disableColorPass = false)
	{
		Bounds bounds = ss.Bounds;
		float b;
		if (!ss.Culling.PassCulling((bounds.center - camPos).sqrMagnitude, out b))
		{
			return false;
		}
		cmdBuf.BeginSample(AmbientLight.string_0 + "_unit");
		cmdBuf.DrawMesh(AmbientLight.mesh_0, AmbientLight.matrix4x4_0, this.material_1);
		cmdBuf.DrawRenderer(ss.Renderer, this.material_2, 0, 0);
		cmdBuf.DrawRenderer(ss.Renderer, this.material_2, 0, 1);
		if (!disableColorPass)
		{
			cmdBuf.SetGlobalColor("_StencilAmbientColor", ss.Ambient * b);
			cmdBuf.SetGlobalFloat("_StencilFogAttenuation", ss.FogAttenuation);
			cmdBuf.DrawMesh(AmbientLight.mesh_0, AmbientLight.matrix4x4_0, this.material_2, 0, 2);
		}
		cmdBuf.DrawRenderer(ss.Renderer, this.material_2, 0, 3);
		cmdBuf.DrawRenderer(ss.Renderer, this.material_2, 0, 4);
		cmdBuf.EndSample(AmbientLight.string_0 + "_unit");
		return true;
	}

	// Token: 0x06004824 RID: 18468 RVA: 0x001A7D21 File Offset: 0x001A5F21
	public void method_9(CommandBuffer cmdBuf, Vector3 camPos, Plane[] frustrumPlanes)
	{
		this.RuntimeDrawStaticSourcesOptimized(cmdBuf, camPos, frustrumPlanes);
	}

	// Token: 0x06004825 RID: 18469 RVA: 0x00397FE8 File Offset: 0x003961E8
	public void method_10(AnalyticSource source, CommandBuffer cmdBuf, Vector3 camPos, Plane[] frustrumPlanes)
	{
		if (AnalyticSource.EnableAutoculling && !source.IsAutocullVisible)
		{
			return;
		}
		if (!GeometryUtility.TestPlanesAABB(frustrumPlanes, source.Bounds))
		{
			return;
		}
		float value;
		if (!source.Culling.PassCulling((source.Bounds.center - camPos).sqrMagnitude, out value))
		{
			return;
		}
		cmdBuf.BeginSample(AmbientLight.string_1 + "_unit");
		if (source.Bounds.Contains(camPos))
		{
			cmdBuf.SetGlobalFloat(AmbientLight.int_4, 1f);
			cmdBuf.SetGlobalFloat(AmbientLight.int_5, 5f);
		}
		else
		{
			cmdBuf.SetGlobalFloat(AmbientLight.int_4, 2f);
			cmdBuf.SetGlobalFloat(AmbientLight.int_5, 2f);
		}
		if (source.LinkedStencilShadow != null)
		{
			this.method_8(cmdBuf, source.LinkedStencilShadow, camPos, true);
		}
		int shaderPass = source.ShaderPath + ((source.LinkedStencilShadow != null) ? 3 : 0);
		source.MaterialPropertyBlock.SetFloat(AmbientLight.int_8, value);
		cmdBuf.DrawMesh(AmbientLight.mesh_1, source.LocalToWorldMatrix, this.material_4, 0, shaderPass, source.MaterialPropertyBlock);
		cmdBuf.EndSample(AmbientLight.string_1 + "_unit");
	}

	// Token: 0x06004826 RID: 18470 RVA: 0x001A7D2C File Offset: 0x001A5F2C
	public static RenderTexture smethod_0(int width, int height, string name = "")
	{
		return new RenderTexture(width, height, 24, RenderTextureFormat.ARGBHalf)
		{
			name = "AmbientLight CreateIndoorTexture " + name,
			filterMode = FilterMode.Point
		};
	}

	// Token: 0x06004827 RID: 18471 RVA: 0x00398120 File Offset: 0x00396320
	public void method_11()
	{
		this.float_0 = 0f;
		this.material_0 = new Material(this.DepthWriteShader);
		this.material_1 = new Material(this.ClearStencilShader);
		this.material_2 = new Material(this.WriteStencilShader);
		this.material_3 = new Material(this.ScreenAmbientShader);
		this.material_4 = new Material(this.AnalyticSourceShader);
		this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		AmbientLight.int_0 = new int[]
		{
			Shader.PropertyToID("_SHAr"),
			Shader.PropertyToID("_SHAg"),
			Shader.PropertyToID("_SHAb")
		};
		AmbientLight.int_1 = new int[]
		{
			Shader.PropertyToID("_SHBr"),
			Shader.PropertyToID("_SHBg"),
			Shader.PropertyToID("_SHBb")
		};
		AmbientLight.int_2 = Shader.PropertyToID("_SHC");
		this.materialPropertyBlock_0.SetFloat(AmbientLight.int_9, 1f / this.AmbientBlur);
		this.method_3();
		Shader.SetGlobalFloat(AmbientLight.int_12, 2f - this.ReflectionBottomShade);
		foreach (KeyValuePair<Camera, AmbientLight.Class619> keyValuePair in this.dictionary_0)
		{
			if (keyValuePair.Key)
			{
				this.method_6(keyValuePair.Value, keyValuePair.Key);
			}
		}
		this.material_1.SetFloat("_StencilValue", 64f);
		this.bool_0 = true;
	}

	// Token: 0x06004828 RID: 18472 RVA: 0x001A7D50 File Offset: 0x001A5F50
	public void OnValidate()
	{
		this.method_11();
	}

	// Token: 0x06004829 RID: 18473 RVA: 0x001A7D58 File Offset: 0x001A5F58
	public override void Start()
	{
		base.Start();
		this.method_11();
	}

	// Token: 0x0600482A RID: 18474 RVA: 0x001A7D66 File Offset: 0x001A5F66
	public void OnEnable()
	{
		this.method_11();
	}

	// Token: 0x0600482B RID: 18475 RVA: 0x001A7D6E File Offset: 0x001A5F6E
	public void OnDisable()
	{
		this.method_0();
		this.bool_0 = false;
		UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
	}

	// Token: 0x0600482C RID: 18476 RVA: 0x003982C4 File Offset: 0x003964C4
	public void SetSH(SphericalHarmonicsL2 sh)
	{
		if (!this.bool_0)
		{
			this.method_11();
		}
		Shader.SetGlobalVector(AmbientLight.int_2, new Vector4(sh[0, 8], sh[1, 8], sh[2, 8], 1f));
		for (int i = 0; i < 3; i++)
		{
			Shader.SetGlobalVector(AmbientLight.int_0[i], new Vector4(sh[i, 3], sh[i, 1], sh[i, 2], sh[i, 0] - sh[i, 6]));
			Shader.SetGlobalVector(AmbientLight.int_1[i], new Vector4(sh[i, 4], sh[i, 5], sh[i, 6] * 3f, sh[i, 7]));
		}
		Color colorTop = this.GetColorTop(sh);
		Shader.SetGlobalVector(AmbientLight.int_10, new Vector3(colorTop.r, colorTop.g, colorTop.b));
	}

	// Token: 0x0600482D RID: 18477 RVA: 0x003983C8 File Offset: 0x003965C8
	public Color GetColorTop(SphericalHarmonicsL2 sh)
	{
		Color color = default(Color);
		for (int i = 0; i < 3; i++)
		{
			color[i] = sh[i, 1] + (sh[i, 0] - sh[i, 6]);
		}
		color += new Color(-sh[0, 8], -sh[1, 8], -sh[2, 8]);
		if (QualitySettings.activeColorSpace != ColorSpace.Gamma)
		{
			color = new Color(Mathf.LinearToGammaSpace(color.r), Mathf.LinearToGammaSpace(color.g), Mathf.LinearToGammaSpace(color.b));
		}
		return color;
	}

	// Token: 0x0600482E RID: 18478 RVA: 0x00398468 File Offset: 0x00396668
	public Color GetColor(SphericalHarmonicsL2 sh, Vector3 normal)
	{
		Vector4 vector = new Vector4(normal.x, normal.y, normal.z, 1f);
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < 3; i++)
		{
			zero[i] = Vector4.Dot(new Vector4(sh[i, 3], sh[i, 1], sh[i, 2], sh[i, 0] - sh[i, 6]), vector);
		}
		Vector4 b = new Vector4(vector.x * vector.y, vector.y * vector.z, vector.z * vector.z, vector.z * vector.x);
		Vector3 zero2 = Vector3.zero;
		for (int j = 0; j < 3; j++)
		{
			zero2[j] = Vector4.Dot(new Vector4(sh[j, 4], sh[j, 5], sh[j, 6] * 3f, sh[j, 7]), b);
		}
		float d = vector.x * vector.x - vector.y * vector.y;
		Vector3 b2 = new Vector3(sh[0, 8], sh[1, 8], sh[2, 8]) * d;
		Vector3 vector2 = zero + zero2 + b2;
		return new Color(vector2.x, vector2.y, vector2.z);
	}

	// Token: 0x0600482F RID: 18479 RVA: 0x003985F4 File Offset: 0x003967F4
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
		mesh.name = "AmbientLight GetQuadMesh";
		mesh.RecalculateBounds();
		mesh.name = "QuadMeshForAmbientLight";
		return mesh;
	}

	// Token: 0x06004830 RID: 18480 RVA: 0x00398714 File Offset: 0x00396914
	public static Mesh smethod_1()
	{
		Vector3[] vertices = new Vector3[]
		{
			new Vector3(-1f, -1f, -0.1f),
			new Vector3(-1f, 1f, -0.1f),
			new Vector3(1f, 1f, -0.1f),
			new Vector3(1f, -1f, -0.1f)
		};
		int[] triangles = new int[]
		{
			0,
			2,
			1,
			0,
			3,
			2
		};
		Vector2[] uv = new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(3f, 0f),
			new Vector2(2f, 0f),
			new Vector2(1f, 0f)
		};
		Mesh mesh = new Mesh();
		mesh.name = "AmbientLight CreateQuad";
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		Bounds bounds = new Bounds(Vector3.zero, Vector3.one * 2.1474836E+09f);
		mesh.bounds = bounds;
		return mesh;
	}

	// Token: 0x06004831 RID: 18481 RVA: 0x0039884C File Offset: 0x00396A4C
	public static Mesh smethod_2()
	{
		float num = 1f;
		Vector3[] vertices = new Vector3[]
		{
			new Vector3(num, num, -1f),
			new Vector3(-1f, num, -1f),
			new Vector3(-1f, num, num),
			new Vector3(num, num, num),
			new Vector3(num, -1f, -1f),
			new Vector3(-1f, -1f, -1f),
			new Vector3(-1f, -1f, num),
			new Vector3(num, -1f, num)
		};
		int[] array = new int[]
		{
			0,
			1,
			2,
			0,
			2,
			3,
			0,
			4,
			5,
			0,
			5,
			1,
			1,
			5,
			6,
			1,
			6,
			2,
			2,
			6,
			7,
			2,
			7,
			3,
			3,
			7,
			4,
			3,
			4,
			0,
			4,
			7,
			6,
			4,
			6,
			5
		};
		int[] array2 = new int[0];
		for (int i = 0; i < 0; i++)
		{
			for (int j = 0; j < array.Length; j++)
			{
				int num2 = i * array.Length + j;
				array2[num2] = array[j];
			}
		}
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.triangles = array;
		mesh.name = "AmbientLight GetCubeMesh";
		mesh.RecalculateBounds();
		mesh.name = "CubeMeshForAmbientLight";
		return mesh;
	}

	// Token: 0x06004832 RID: 18482 RVA: 0x0039898C File Offset: 0x00396B8C
	public bool method_12(int cullingMask)
	{
		int layer = base.gameObject.layer;
		return cullingMask == (cullingMask | 1 << layer);
	}

	// Token: 0x06004833 RID: 18483 RVA: 0x003989B4 File Offset: 0x00396BB4
	public static void RuntimeForceAnalyticSourceVisibility(bool flag)
	{
		foreach (AnalyticSource analyticSource in AmbientLight.list_1)
		{
			analyticSource.IsAutocullVisible = flag;
		}
	}

	// Token: 0x06004834 RID: 18484 RVA: 0x00398A08 File Offset: 0x00396C08
	public static void RuntimeOptimizePrepare()
	{
		AmbientLight.list_1 = new List<AnalyticSource>();
		if (AmbientLight.UseSortedSources)
		{
			using (SortedSet<AnalyticSource>.Enumerator enumerator = AmbientLight.sortedSet_0.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AnalyticSource item = enumerator.Current;
					AmbientLight.list_1.Add(item);
				}
				return;
			}
		}
		foreach (AnalyticSource item2 in AmbientLight.hashSet_0)
		{
			AmbientLight.list_1.Add(item2);
		}
	}

	// Token: 0x06004835 RID: 18485 RVA: 0x001A7D88 File Offset: 0x001A5F88
	public static void RuntimeOptimizeClear()
	{
		if (AmbientLight.list_1 != null)
		{
			AmbientLight.list_1.Clear();
			AmbientLight.list_1 = null;
		}
	}

	// Token: 0x06004836 RID: 18486 RVA: 0x00398AB8 File Offset: 0x00396CB8
	public void RuntimeDrawStaticSourcesOptimized(CommandBuffer cmdBuf, Vector3 camPos, Plane[] frustrumPlanes)
	{
		foreach (AnalyticSource source in AmbientLight.list_1)
		{
			this.method_13(source, cmdBuf, camPos, frustrumPlanes);
		}
	}

	// Token: 0x06004837 RID: 18487 RVA: 0x00398B10 File Offset: 0x00396D10
	public void method_13(AnalyticSource source, CommandBuffer cmdBuf, Vector3 camPos, Plane[] frustrumPlanes)
	{
		if (AnalyticSource.EnableAutoculling && !source.IsAutocullVisible)
		{
			return;
		}
		if (!GeometryUtility.TestPlanesAABB(frustrumPlanes, source.Bounds))
		{
			return;
		}
		float value;
		if (!source.Culling.PassCulling((source.Bounds.center - camPos).sqrMagnitude, out value))
		{
			return;
		}
		if (source.Bounds.Contains(camPos))
		{
			cmdBuf.SetGlobalFloat(AmbientLight.int_4, 1f);
			cmdBuf.SetGlobalFloat(AmbientLight.int_5, 5f);
		}
		else
		{
			cmdBuf.SetGlobalFloat(AmbientLight.int_4, 2f);
			cmdBuf.SetGlobalFloat(AmbientLight.int_5, 2f);
		}
		if (source.LinkedStencilShadow != null)
		{
			this.method_8(cmdBuf, source.LinkedStencilShadow, camPos, true);
		}
		int shaderPass = source.ShaderPath + ((source.LinkedStencilShadow != null) ? 3 : 0);
		source.MaterialPropertyBlock.SetFloat(AmbientLight.int_8, value);
		cmdBuf.DrawMesh(AmbientLight.mesh_1, source.LocalToWorldMatrix, this.material_4, 0, shaderPass, source.MaterialPropertyBlock);
	}

	// Token: 0x04003D57 RID: 15703
	private Dictionary<Camera, AmbientLight.Class619> dictionary_0 = new Dictionary<Camera, AmbientLight.Class619>();

	// Token: 0x04003D58 RID: 15704
	private Dictionary<Camera, AmbientLight.Class619> dictionary_1 = new Dictionary<Camera, AmbientLight.Class619>();

	// Token: 0x04003D59 RID: 15705
	private static readonly HashSet<AnalyticSource> hashSet_0 = new HashSet<AnalyticSource>();

	// Token: 0x04003D5A RID: 15706
	private static readonly SortedSet<AnalyticSource> sortedSet_0 = new SortedSet<AnalyticSource>(new GClass973());

	// Token: 0x04003D5B RID: 15707
	private static readonly HashSet<DynamicAnalyticSource> hashSet_1 = new HashSet<DynamicAnalyticSource>();

	// Token: 0x04003D5C RID: 15708
	private static readonly SortedSet<DynamicAnalyticSource> sortedSet_1 = new SortedSet<DynamicAnalyticSource>(new GClass973());

	// Token: 0x04003D5D RID: 15709
	private static readonly HashSet<StencilShadow> hashSet_2 = new HashSet<StencilShadow>();

	// Token: 0x04003D5E RID: 15710
	private static readonly SortedSet<StencilShadow> sortedSet_2 = new SortedSet<StencilShadow>(new GClass974());

	// Token: 0x04003D5F RID: 15711
	public static bool UseSortedSources = true;

	// Token: 0x04003D60 RID: 15712
	[GAttribute11("Use method SetSH to set spherical harmonics")]
	public Shader DepthWriteShader;

	// Token: 0x04003D61 RID: 15713
	public Shader ClearStencilShader;

	// Token: 0x04003D62 RID: 15714
	public Shader WriteStencilShader;

	// Token: 0x04003D63 RID: 15715
	public Shader ScreenAmbientShader;

	// Token: 0x04003D64 RID: 15716
	[FormerlySerializedAs("AnalSourceShader")]
	public Shader AnalyticSourceShader;

	// Token: 0x04003D65 RID: 15717
	[Space]
	public float AmbientBlur;

	// Token: 0x04003D66 RID: 15718
	[Header("Reflections")]
	public float ReflectionIntensity;

	// Token: 0x04003D67 RID: 15719
	public float ReflectionIntensitySSR = 1f;

	// Token: 0x04003D68 RID: 15720
	public float RenderDelay = 0.05f;

	// Token: 0x04003D69 RID: 15721
	public int QubemapResolution = 128;

	// Token: 0x04003D6A RID: 15722
	public LayerMask CullingMask;

	// Token: 0x04003D6B RID: 15723
	[Range(0f, 1f)]
	public float ReflectionBottomShade;

	// Token: 0x04003D6C RID: 15724
	public AnimationCurve _reflectionWettingFunc = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	// Token: 0x04003D6D RID: 15725
	private Material material_0;

	// Token: 0x04003D6E RID: 15726
	private Material material_1;

	// Token: 0x04003D6F RID: 15727
	private Material material_2;

	// Token: 0x04003D70 RID: 15728
	private Material material_3;

	// Token: 0x04003D71 RID: 15729
	private Material material_4;

	// Token: 0x04003D72 RID: 15730
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x04003D73 RID: 15731
	private static Mesh mesh_0;

	// Token: 0x04003D74 RID: 15732
	private static Mesh mesh_1;

	// Token: 0x04003D75 RID: 15733
	private static readonly Matrix4x4 matrix4x4_0 = Matrix4x4.identity;

	// Token: 0x04003D76 RID: 15734
	private static int[] int_0;

	// Token: 0x04003D77 RID: 15735
	private static int[] int_1;

	// Token: 0x04003D78 RID: 15736
	private static int int_2;

	// Token: 0x04003D79 RID: 15737
	private bool bool_0;

	// Token: 0x04003D7A RID: 15738
	private readonly List<UnityEngine.Object> list_0 = new List<UnityEngine.Object>();

	// Token: 0x04003D7B RID: 15739
	private RenderTexture renderTexture_0;

	// Token: 0x04003D7C RID: 15740
	private int int_3 = -1;

	// Token: 0x04003D7D RID: 15741
	private Camera camera_0;

	// Token: 0x04003D7E RID: 15742
	private float float_0;

	// Token: 0x04003D7F RID: 15743
	private static readonly int int_4 = Shader.PropertyToID("_Cull");

	// Token: 0x04003D80 RID: 15744
	private static readonly int int_5 = Shader.PropertyToID("_ZTest");

	// Token: 0x04003D81 RID: 15745
	private static readonly int int_6 = Shader.PropertyToID("_SrcBlend");

	// Token: 0x04003D82 RID: 15746
	private static readonly int int_7 = Shader.PropertyToID("_DstBlend");

	// Token: 0x04003D83 RID: 15747
	private static readonly int int_8 = Shader.PropertyToID("_CullingFade");

	// Token: 0x04003D84 RID: 15748
	private static readonly int int_9 = Shader.PropertyToID("_AmbientBlur");

	// Token: 0x04003D85 RID: 15749
	private static readonly int int_10 = Shader.PropertyToID("_EFT_Ambient");

	// Token: 0x04003D86 RID: 15750
	private static readonly int int_11 = Shader.PropertyToID("_ReflectionIntensity");

	// Token: 0x04003D87 RID: 15751
	private static readonly int int_12 = Shader.PropertyToID("_ReflectionBottomShade");

	// Token: 0x04003D88 RID: 15752
	private static readonly int int_13 = Shader.PropertyToID("_MyGlobalReflectionProbe");

	// Token: 0x04003D89 RID: 15753
	private static readonly string string_0 = "StencilShadows";

	// Token: 0x04003D8A RID: 15754
	private static readonly string string_1 = "AnalyticSources";

	// Token: 0x04003D8B RID: 15755
	private static readonly string string_2 = "DynamicAnalyticSources";

	// Token: 0x04003D8C RID: 15756
	private static List<AnalyticSource> list_1 = new List<AnalyticSource>();

	// Token: 0x0200256E RID: 9582
	public class Class619 : IDisposable
	{
		// Token: 0x060116B9 RID: 71353 RVA: 0x0066015C File Offset: 0x0065E35C
		public ~Class619()
		{
			this.method_0(false);
		}

		// Token: 0x060116BA RID: 71354 RVA: 0x00235003 File Offset: 0x00233203
		public void Dispose()
		{
			this.method_0(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060116BB RID: 71355 RVA: 0x0066018C File Offset: 0x0065E38C
		public void method_0(bool disposing)
		{
			CommandBuffer cbStencil = this.CbStencil;
			if (cbStencil != null)
			{
				cbStencil.Dispose();
			}
			this.CbStencil = null;
			CommandBuffer cbAmbient = this.CbAmbient;
			if (cbAmbient != null)
			{
				cbAmbient.Dispose();
			}
			this.CbAmbient = null;
			if (this.Texture)
			{
				this.Texture.Release();
				GClass972.SafeDestroy(this.Texture);
			}
			this.Texture = null;
		}

		// Token: 0x0400DCC5 RID: 56517
		public CommandBuffer CbStencil;

		// Token: 0x0400DCC6 RID: 56518
		public CommandBuffer CbAmbient;

		// Token: 0x0400DCC7 RID: 56519
		public RenderTexture Texture;

		// Token: 0x0400DCC8 RID: 56520
		public bool HDR;
	}

	// Token: 0x0200256F RID: 9583
	[Serializable]
	public class CullingSettings
	{
		// Token: 0x060116BD RID: 71357 RVA: 0x006601F4 File Offset: 0x0065E3F4
		public void Update()
		{
			this.MaxSqrtDistance = this.Distance * this.Distance;
			this.MinSqrtDistance = (this.Distance - this.FadeLength) * (this.Distance - this.FadeLength);
			this.InvSqrtDistRange = 1f / (this.MinSqrtDistance - this.MaxSqrtDistance);
		}

		// Token: 0x060116BE RID: 71358 RVA: 0x0023501A File Offset: 0x0023321A
		public bool PassCulling(float sqrtDistance, out float fadeValue)
		{
			if (sqrtDistance > this.MaxSqrtDistance)
			{
				fadeValue = 0f;
				return false;
			}
			if (sqrtDistance < this.MinSqrtDistance)
			{
				fadeValue = 1f;
				return true;
			}
			fadeValue = (sqrtDistance - this.MaxSqrtDistance) * this.InvSqrtDistRange;
			return true;
		}

		// Token: 0x0400DCC9 RID: 56521
		public float Distance = 100f;

		// Token: 0x0400DCCA RID: 56522
		public float FadeLength = 5f;

		// Token: 0x0400DCCB RID: 56523
		[NonSerialized]
		public float MaxSqrtDistance;

		// Token: 0x0400DCCC RID: 56524
		[NonSerialized]
		public float MinSqrtDistance;

		// Token: 0x0400DCCD RID: 56525
		[NonSerialized]
		public float InvSqrtDistRange;
	}
}
