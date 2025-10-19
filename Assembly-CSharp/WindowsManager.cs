using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT.BlitDebug;
using EFT.Interactive;
using GPUInstancer;
using Koenigz.PerfectCulling.EFT;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using WindowsManagerUtilities;

// Token: 0x02000965 RID: 2405
[ExecuteAlways]
public class WindowsManager : MonoBehaviour
{
	// Token: 0x17000B8B RID: 2955
	// (get) Token: 0x06004E4B RID: 20043 RVA: 0x001AC34C File Offset: 0x001AA54C
	public static WindowsManager Instance
	{
		get
		{
			return WindowsManager.windowsManager_0;
		}
	}

	// Token: 0x06004E4C RID: 20044 RVA: 0x001AC353 File Offset: 0x001AA553
	public static bool InstanceIsActive()
	{
		return !(WindowsManager.windowsManager_0 == null) && WindowsManager.windowsManager_0.IsActive;
	}

	// Token: 0x17000B8C RID: 2956
	// (get) Token: 0x06004E4D RID: 20045 RVA: 0x001AC36E File Offset: 0x001AA56E
	public GClass1000 ParticlesManager
	{
		get
		{
			return this.gclass1000_0;
		}
	}

	// Token: 0x06004E4E RID: 20046 RVA: 0x003B8A7C File Offset: 0x003B6C7C
	public void Awake()
	{
		WindowsManager.windowsManager_0 = this;
		this.dictionary_5 = WindowsManager.BreakerIdInstanceIdPair.DictFromList(this._breakerIdInstanceIdList);
		this.dictionary_7 = WindowsManager.BreakerTextureOffsetsPair.DictFromList(this._breakersTexturesOffsetsList);
		this.dictionary_6 = WindowsManager.InteractableIdInstancesIdsPair.DictFromList(this._interactableIdInstanceIdList);
		this.method_12(ref this._lightsProperties);
		if (!Application.isPlaying)
		{
			this.bool_1 = false;
		}
	}

	// Token: 0x06004E4F RID: 20047 RVA: 0x003B8ADC File Offset: 0x003B6CDC
	public void Start()
	{
		this.light_0 = GClass4.Instance.LightObject;
		if (Application.isPlaying)
		{
			this.CollectAndDisableMeshRenderers(true);
			this.PopulateRenderersForOITMomentsLists();
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_4));
		}
	}

	// Token: 0x06004E50 RID: 20048 RVA: 0x001AC376 File Offset: 0x001AA576
	public void ProcessAll()
	{
	}

	// Token: 0x06004E51 RID: 20049 RVA: 0x001AC378 File Offset: 0x001AA578
	public void EnableMeshRenderers()
	{
		this.method_1(true);
	}

	// Token: 0x06004E52 RID: 20050 RVA: 0x001AC381 File Offset: 0x001AA581
	public void DisableMeshRenderers()
	{
		this.method_1(false);
	}

	// Token: 0x06004E53 RID: 20051 RVA: 0x003B8B30 File Offset: 0x003B6D30
	public void CheckInteractablesIDs()
	{
		HashSet<string> hashSet = new HashSet<string>();
		Trunk[] array = UnityEngine.Object.FindObjectsOfType<Trunk>();
		Door[] array2 = UnityEngine.Object.FindObjectsOfType<Door>();
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i].mboitRenderersCount();
			for (int j = 0; j < num; j++)
			{
				string text = array[i].mboitRendererId(j);
				if (hashSet.Contains(text))
				{
					Debug.LogError("DUPLICATE!!!: " + text);
				}
				else
				{
					hashSet.Add(text);
				}
			}
		}
		for (int k = 0; k < array2.Length; k++)
		{
			int num2 = array2[k].mboitRenderersCount();
			for (int l = 0; l < num2; l++)
			{
				string text2 = array2[k].mboitRendererId(l);
				if (hashSet.Contains(text2))
				{
					Debug.LogError("DUPLICATE!!!: " + text2);
				}
				else
				{
					hashSet.Add(text2);
				}
			}
		}
		Debug.LogError("Check is finished");
	}

	// Token: 0x06004E54 RID: 20052 RVA: 0x001AC38A File Offset: 0x001AA58A
	public void RunAwakeForSelected()
	{
	}

	// Token: 0x06004E55 RID: 20053 RVA: 0x001AC38C File Offset: 0x001AA58C
	public void OnDestroy()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_4));
		this.method_9();
		this.method_10(true);
	}

	// Token: 0x06004E56 RID: 20054 RVA: 0x001AC3BB File Offset: 0x001AA5BB
	public void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_4));
	}

	// Token: 0x06004E57 RID: 20055 RVA: 0x003B8C18 File Offset: 0x003B6E18
	public void method_0()
	{
		CrossSceneCullingGroupPreProcess[] array = UnityEngine.Object.FindObjectsOfType<CrossSceneCullingGroupPreProcess>();
		for (int i = 0; i < array.Length; i++)
		{
			foreach (GuidReference guidReference in array[i].CullingGroups)
			{
				if (!(guidReference.gameObject == null))
				{
					PerfectCullingCrossSceneContentMeshes component = guidReference.GetComponent<PerfectCullingCrossSceneContentMeshes>();
					if (!(component == null))
					{
						component.FillWindows();
					}
				}
			}
		}
	}

	// Token: 0x06004E58 RID: 20056 RVA: 0x001AC3DD File Offset: 0x001AA5DD
	public void CollectAndDisableMeshRenderers(bool collect)
	{
		if (collect)
		{
			this.method_0();
		}
		this.method_1(false);
	}

	// Token: 0x06004E59 RID: 20057 RVA: 0x003B8C80 File Offset: 0x003B6E80
	public void method_1(bool enable)
	{
		CrossSceneCullingGroupPreProcess[] array = UnityEngine.Object.FindObjectsOfType<CrossSceneCullingGroupPreProcess>();
		for (int i = 0; i < array.Length; i++)
		{
			foreach (GuidReference guidReference in array[i].CullingGroups)
			{
				if (!(guidReference.gameObject == null))
				{
					PerfectCullingCrossSceneContentMeshes component = guidReference.GetComponent<PerfectCullingCrossSceneContentMeshes>();
					if (!(component == null) && component.Windows != null)
					{
						foreach (Renderer renderer in component.Windows)
						{
							if (renderer != null)
							{
								renderer.enabled = enable;
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06004E5A RID: 20058 RVA: 0x001AC3EF File Offset: 0x001AA5EF
	public void CollectAndEnableMeshRenderers(bool collect)
	{
		if (collect)
		{
			this.method_0();
		}
		this.method_1(true);
	}

	// Token: 0x06004E5B RID: 20059 RVA: 0x001AC401 File Offset: 0x001AA601
	public void method_2()
	{
		this.ClearRenderData(false);
	}

	// Token: 0x06004E5C RID: 20060 RVA: 0x001AC40A File Offset: 0x001AA60A
	public void ClearRenderData(bool releaseTextures)
	{
		this.method_9();
		this.method_10(releaseTextures);
	}

	// Token: 0x06004E5D RID: 20061 RVA: 0x001AC419 File Offset: 0x001AA619
	public void Discard()
	{
		WindowsManager.windowsManager_0 = null;
		this.method_1(true);
		this.method_8();
		this.method_9();
		this.method_10(true);
	}

	// Token: 0x06004E5E RID: 20062 RVA: 0x003B8D24 File Offset: 0x003B6F24
	public GClass1000 method_3()
	{
		GClass1000 gclass = new GClass1000(1000, 150, this.ParticlesIndirectArgsCleaner, this.ParticlesTexturesCopyShader, this.ParticlesRenderDataCopyShader);
		if (this.renderer_0 != null)
		{
			for (int i = 0; i < this.renderer_0.Length; i++)
			{
				ParticleSystem component = this.renderer_0[i].GetComponent<ParticleSystem>();
				gclass.AddParticleSystem(component, false);
			}
		}
		return gclass;
	}

	// Token: 0x06004E5F RID: 20063 RVA: 0x003B8D88 File Offset: 0x003B6F88
	public void method_4(Camera camera)
	{
		if (!this.IsActive)
		{
			return;
		}
		if (this.bool_1)
		{
			if (this.gclass1000_0 == null)
			{
				if (!this.bool_2)
				{
					this.PopulateRenderersForOITMomentsLists();
					this.bool_2 = true;
				}
				this.gclass1000_0 = this.method_3();
			}
			if (WindowsManager.bool_0)
			{
				foreach (ParticleSystem particleSystem in this.hashSet_1)
				{
					if (particleSystem == null || !WindowsManager.hashSet_0.Contains(particleSystem))
					{
						this.gclass1000_0.RemoveParticleSystem(particleSystem);
					}
				}
				foreach (ParticleSystem particleSystem2 in WindowsManager.hashSet_0)
				{
					if (particleSystem2 != null && !this.hashSet_1.Contains(particleSystem2))
					{
						this.gclass1000_0.AddParticleSystem(particleSystem2, false);
					}
				}
				this.hashSet_1 = new HashSet<ParticleSystem>(WindowsManager.hashSet_0);
				WindowsManager.bool_0 = false;
			}
		}
		CameraClass instance = CameraClass.Instance;
		bool flag = false;
		if (instance != null)
		{
			flag = ((instance.Camera != null && instance.Camera.GetInstanceID() == camera.GetInstanceID()) | (instance.OpticCameraManager != null && instance.OpticCameraManager.Camera != null && instance.OpticCameraManager.Camera.GetInstanceID() == camera.GetInstanceID()));
		}
		if (!flag)
		{
			return;
		}
		if (this.WindowsMaterial == null)
		{
			return;
		}
		if (this._instancesGeometry._allTransforms.Count == 0)
		{
			return;
		}
		if (!this.dictionary_0.ContainsKey(camera.GetInstanceID()))
		{
			Class706 @class = new Class706();
			@class.CmdBufAfterTransparent = new CommandBuffer();
			@class.CmdBufAfterTransparent.name = "Windows_" + camera.name + "+00";
			@class.CmdBufBeforeTransparent = new CommandBuffer();
			@class.CmdBufBeforeTransparent.name = "WindowsPre_" + camera.name;
			@class.CmdBufCulling = new CommandBuffer();
			@class.CmdBufCulling.name = "WindowsCull_" + camera.name;
			@class._ssaa = camera.GetComponent<SSAA>();
			@class.ProjViewMatrix.Add(camera.projectionMatrix * camera.worldToCameraMatrix);
			@class.HiZGenerator = camera.gameObject.GetComponent<GPUInstancerHiZOcclusionGenerator>();
			@class.MBOITScattering = camera.gameObject.GetComponent<MBOIT_Scattering>();
			@class.DistantShadowComponent = camera.gameObject.GetComponentInChildren<DistantShadow>();
			if (@class.HiZGenerator == null)
			{
				if (GClass1262.gpuiSettings == null)
				{
					GClass1262.gpuiSettings = GPUInstancerSettings.GetDefaultGPUInstancerSettings();
				}
				GClass1262.gpuiSettings.SetDefultBindings();
				@class.HiZGenerator = camera.gameObject.AddComponent<GPUInstancerHiZOcclusionGenerator>();
				@class.HiZGenerator.Initialize(camera);
			}
			camera.AddCommandBuffer(CameraEvent.BeforeGBuffer, @class.CmdBufCulling);
			camera.AddCommandBuffer(CameraEvent.BeforeForwardAlpha, @class.CmdBufBeforeTransparent);
			camera.AddCommandBuffer(CameraEvent.AfterForwardAlpha, @class.CmdBufAfterTransparent);
			camera.SortCommandBuffers(CameraEvent.AfterForwardAlpha);
			this.dictionary_1.Add(camera.GetInstanceID(), camera);
			this.method_30(ref @class, camera);
			this.dictionary_0.Add(camera.GetInstanceID(), @class);
			return;
		}
		int instanceID = camera.GetInstanceID();
		Class706 class2 = this.dictionary_0[instanceID];
		bool flag2 = class2.ResolutionMismatched(camera);
		bool flag3 = !(class2._ssaa == null) && class2._ssaa.GetRTIdentifier() != class2._finalOutputTarget;
		bool flag4 = class2.MBOITScatter();
		bool flag5 = class2.DistantShadowComponent != null && class2.DistantShadowComponent.LowResDepth != class2._distantShadowLowResDepth;
		if (flag2 || flag3 || (flag4 && (flag5 || class2.MBOITScattering.isActiveAndEnabled != class2._todScatteringEnabled || class2.MBOITScattering.IsDataUpdated)) || class2.IsMBOITScatterToggled())
		{
			class2.ReleaseRenderTextures();
		}
		this.method_5(ref class2, camera);
		this.method_30(ref class2, camera);
		this.method_6(ref class2, camera);
		this.method_19();
	}

	// Token: 0x06004E60 RID: 20064 RVA: 0x003B91D4 File Offset: 0x003B73D4
	public void method_5(ref Class706 crd, Camera cam)
	{
		int num = Math.Max(WindowsManager.int_0, 0);
		int num2 = (this.renderer_0 != null) ? this.renderer_0.Length : 0;
		if (crd._particlesRenderers == null || crd._particlesRenderers.Length < num2 + num)
		{
			crd._particlesRenderers = new Renderer[num2 + num + 1];
		}
		if (!WindowsManager.EnableParticlesCulling)
		{
			int num3 = 0;
			for (int i = 0; i < num2; i++)
			{
				Renderer renderer = this.renderer_0[i];
				crd._particlesRenderers[i] = renderer;
				num3++;
			}
			for (int j = 0; j < WindowsManager.int_0; j++)
			{
				ParticleSystemRenderer particleSystemRenderer = WindowsManager.particleSystemRenderer_0[j];
				crd._particlesRenderers[num3] = particleSystemRenderer;
				num3++;
			}
			crd._particlesRenderers[num3] = null;
			return;
		}
		Plane[] array = GeometryUtility.CalculateFrustumPlanes(cam);
		int num4 = 0;
		if (!WindowsManager.UseUnityMathCullingForParticles)
		{
			for (int k = 0; k < num2; k++)
			{
				Renderer renderer2 = this.renderer_0[k];
				if (renderer2 != null)
				{
					ParticleSystem.MainModule main = renderer2.gameObject.GetComponent<ParticleSystem>().main;
					if (GeometryUtility.TestPlanesAABB(array, renderer2.bounds))
					{
						crd._particlesRenderers[num4] = renderer2;
						num4++;
					}
				}
			}
			for (int l = 0; l < WindowsManager.int_0; l++)
			{
				ParticleSystemRenderer particleSystemRenderer2 = WindowsManager.particleSystemRenderer_0[l];
				if (particleSystemRenderer2 != null)
				{
					ParticleSystem.MainModule main2 = particleSystemRenderer2.gameObject.GetComponent<ParticleSystem>().main;
					if (GeometryUtility.TestPlanesAABB(array, particleSystemRenderer2.bounds))
					{
						crd._particlesRenderers[num4] = particleSystemRenderer2;
						num4++;
					}
				}
			}
		}
		else
		{
			for (int m = 0; m < 6; m++)
			{
				WindowsManager.float4_0[m] = new float4(array[m].normal, array[m].distance);
			}
			int n = 0;
			IL_2D5:
			while (n < num2)
			{
				Renderer renderer3 = this.renderer_0[n];
				float3 start = renderer3.bounds.min;
				float3 end = renderer3.bounds.max;
				bool flag = true;
				int num5 = 0;
				while (num5 < 6)
				{
					float3 t = crd.PNFactorsBuffer[num5 * 2];
					float3 t2 = crd.PNFactorsBuffer[num5 * 2 + 1];
					float3 xyz = math.lerp(start, end, t);
					if ((double)math.dot(new float4(math.lerp(start, end, t2), 1f), WindowsManager.float4_0[num5]) >= 0.0)
					{
						if ((double)math.dot(new float4(xyz, 1f), WindowsManager.float4_0[num5]) >= 0.0)
						{
							num5++;
							continue;
						}
						flag = true;
					}
					else
					{
						flag = false;
					}
					IL_2BC:
					if (flag)
					{
						crd._particlesRenderers[num4] = renderer3;
						num4++;
					}
					n++;
					goto IL_2D5;
				}
				goto IL_2BC;
			}
			int num6 = 0;
			IL_3F1:
			while (num6 < WindowsManager.int_0)
			{
				ParticleSystemRenderer particleSystemRenderer3 = WindowsManager.particleSystemRenderer_0[num6];
				float3 start2 = particleSystemRenderer3.bounds.min;
				float3 end2 = particleSystemRenderer3.bounds.max;
				bool flag2 = true;
				int num7 = 0;
				while (num7 < 6)
				{
					float3 t3 = crd.PNFactorsBuffer[num7 * 2];
					float3 t4 = crd.PNFactorsBuffer[num7 * 2 + 1];
					float3 xyz2 = math.lerp(start2, end2, t3);
					if ((double)math.dot(new float4(math.lerp(start2, end2, t4), 1f), WindowsManager.float4_0[num7]) >= 0.0)
					{
						if ((double)math.dot(new float4(xyz2, 1f), WindowsManager.float4_0[num7]) >= 0.0)
						{
							num7++;
							continue;
						}
						flag2 = true;
					}
					else
					{
						flag2 = false;
					}
					IL_3D8:
					if (flag2)
					{
						crd._particlesRenderers[num4] = particleSystemRenderer3;
						num4++;
					}
					num6++;
					goto IL_3F1;
				}
				goto IL_3D8;
			}
		}
		crd._particlesRenderers[num4] = null;
	}

	// Token: 0x06004E61 RID: 20065 RVA: 0x003B95E8 File Offset: 0x003B77E8
	public void method_6(ref Class706 crd, Camera camera)
	{
		this.method_18();
		if (crd.FrustumPlanes != null)
		{
			float farClipPlane = camera.farClipPlane;
			float nearClipPlane = camera.nearClipPlane;
			if (this.plane_0 == null)
			{
				this.plane_0 = GeometryUtility.CalculateFrustumPlanes(camera);
				this.plane_1 = GeometryUtility.CalculateFrustumPlanes(camera);
			}
			else
			{
				GeometryUtility.CalculateFrustumPlanes(camera, this.plane_0);
				Array.Copy(this.plane_0, this.plane_1, 6);
			}
			this.plane_0[5] = Plane.Translate(this.plane_0[4], this.plane_0[4].normal * (-this.BackgroundSplitDistance + nearClipPlane));
			Plane[] array = this.plane_0;
			int num = 5;
			array[num].distance = array[num].distance * -1f;
			Plane[] array2 = this.plane_0;
			int num2 = 5;
			array2[num2].normal = array2[num2].normal * -1f;
			for (int i = 0; i < 6; i++)
			{
				this.vector4_0[i] = new Vector4(this.plane_0[i].normal.x, this.plane_0[i].normal.y, this.plane_0[i].normal.z, this.plane_0[i].distance);
			}
			this.plane_1[4] = Plane.Translate(this.plane_1[4], this.plane_1[4].normal * (-this.BackgroundSplitDistance + nearClipPlane));
			for (int j = 0; j < 6; j++)
			{
				this.vector4_0[j + 6] = new Vector4(this.plane_1[j].normal.x, this.plane_1[j].normal.y, this.plane_1[j].normal.z, this.plane_1[j].distance);
			}
			crd.FrustumPlanes.SetData(this.vector4_0);
		}
		if (crd.FrustumPNFactors != null)
		{
			WindowsManager.smethod_4(camera, ref crd.PNFactorsBuffer);
			crd.FrustumPNFactors.SetData(crd.PNFactorsBuffer);
		}
		crd.ProjViewMatrix[0] = camera.projectionMatrix * camera.worldToCameraMatrix;
		if (crd.CameraProjViewMatrixBuffer != null)
		{
			crd.CameraProjViewMatrixBuffer.SetData<Matrix4x4>(crd.ProjViewMatrix);
		}
		if (crd.CameraParameters != null)
		{
			this.method_7(ref WindowsManager.float_0, camera);
			crd.CameraParameters.SetData(WindowsManager.float_0);
		}
		this.method_13(ref this._lightsProperties);
		this.class707_0._lightsProperties.SetData<LightProperties>(this._lightsProperties);
	}

	// Token: 0x06004E62 RID: 20066 RVA: 0x003B98AC File Offset: 0x003B7AAC
	public void method_7(ref float[] cameraParameters, Camera cam)
	{
		WindowsManager.float_0[0] = cam.nearClipPlane;
		WindowsManager.float_0[1] = cam.farClipPlane;
		WindowsManager.float_0[2] = cam.farClipPlane - cam.nearClipPlane;
		WindowsManager.float_0[3] = this.BackgroundSplitDistance;
		float farClipPlane = cam.farClipPlane;
		float fieldOfView = cam.fieldOfView;
		float aspect = cam.aspect;
		float num = fieldOfView * 0.5f;
		Vector3 a = new Vector3(0f, 0f, -1f) * farClipPlane;
		Vector3 vector = new Vector3(1f, 0f, 0f);
		vector = vector * Mathf.Tan(num * 0.017453292f) * aspect * farClipPlane;
		Vector3 vector2 = new Vector3(0f, 1f, 0f);
		vector2 = vector2 * Mathf.Tan(num * 0.017453292f) * farClipPlane;
		Vector3 vector3 = a - vector + vector2;
		Vector3 vector4 = a + vector + vector2;
		Vector3 vector5 = a + vector - vector2;
		Vector3 vector6 = a - vector - vector2;
		cameraParameters[4] = vector3.x;
		cameraParameters[5] = vector3.y;
		cameraParameters[6] = vector3.z;
		cameraParameters[7] = 1f;
		cameraParameters[8] = vector4.x;
		cameraParameters[9] = vector4.y;
		cameraParameters[10] = vector4.z;
		cameraParameters[11] = 1f;
		cameraParameters[12] = vector5.x;
		cameraParameters[13] = vector5.y;
		cameraParameters[14] = vector5.z;
		cameraParameters[15] = 1f;
		cameraParameters[16] = vector6.x;
		cameraParameters[17] = vector6.y;
		cameraParameters[18] = vector6.z;
		cameraParameters[19] = 1f;
	}

	// Token: 0x06004E63 RID: 20067 RVA: 0x003B9A84 File Offset: 0x003B7C84
	public void method_8()
	{
		this.dictionary_4.Clear();
		this.queue_0.Clear();
		this.class708_0 = null;
		this.class708_1 = null;
		this._instancesGeometry.Clear();
		this._geometryData.Clear();
		this.dictionary_3.Clear();
		this._sceneData._meshesOffsetsList.Clear();
		this._sceneData._meshesVerticesCount.Clear();
		this._sceneData._instanceIdToStartVertexId.Clear();
		this._sceneData._verticesInstances.Clear();
		this._sceneData._verticesLocalOffsets.Clear();
		this.list_0.Clear();
		this.list_1.Clear();
		this._lightsProperties.Clear();
		this._materialsParameters.Clear();
		this.dictionary_5.Clear();
		this._breakerIdInstanceIdList.Clear();
		this.dictionary_7.Clear();
		this._breakersTexturesOffsetsList.Clear();
	}

	// Token: 0x06004E64 RID: 20068 RVA: 0x003B9B80 File Offset: 0x003B7D80
	public void method_9()
	{
		foreach (KeyValuePair<int, Class706> keyValuePair in this.dictionary_0)
		{
			Camera camera = this.dictionary_1[keyValuePair.Key];
			if (camera)
			{
				camera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, keyValuePair.Value.CmdBufAfterTransparent);
				camera.RemoveCommandBuffer(CameraEvent.BeforeGBuffer, keyValuePair.Value.CmdBufCulling);
				camera.RemoveCommandBuffer(CameraEvent.BeforeForwardAlpha, keyValuePair.Value.CmdBufBeforeTransparent);
			}
			keyValuePair.Value.Release();
		}
		this.dictionary_0.Clear();
		this.dictionary_1.Clear();
	}

	// Token: 0x06004E65 RID: 20069 RVA: 0x003B9C48 File Offset: 0x003B7E48
	public void method_10(bool releaseTextures = true)
	{
		this.class707_0.Release();
		this.class708_0 = null;
		this.class708_1 = null;
		if (releaseTextures)
		{
			if (this._texture2DArray != null)
			{
				this._texture2DArray = null;
			}
			if (this._cubemapArray != null)
			{
				this._cubemapArray = null;
			}
		}
	}

	// Token: 0x06004E66 RID: 20070 RVA: 0x003B9C9C File Offset: 0x003B7E9C
	public static bool IsManagedByWindowsManager(Renderer renderer)
	{
		if (!WindowsManager.EnableIsManageFunction)
		{
			return false;
		}
		MeshRenderer meshRenderer = renderer as MeshRenderer;
		return !(meshRenderer == null) && WindowsManager.smethod_0(meshRenderer);
	}

	// Token: 0x06004E67 RID: 20071 RVA: 0x003B9CCC File Offset: 0x003B7ECC
	public static bool smethod_0(MeshRenderer renderer)
	{
		Material[] sharedMaterials = renderer.sharedMaterials;
		return sharedMaterials.Length == 1 && WindowsManager.smethod_1(sharedMaterials[0]) && !(renderer.GetComponent<MeshFilter>().sharedMesh == null);
	}

	// Token: 0x06004E68 RID: 20072 RVA: 0x003B9D0C File Offset: 0x003B7F0C
	public List<MeshRenderer> method_11(MeshRenderer[] meshRenderers)
	{
		List<MeshRenderer> list = new List<MeshRenderer>();
		int num = 0;
		bool isPlaying = Application.isPlaying;
		foreach (MeshRenderer meshRenderer in meshRenderers)
		{
			num++;
			if (WindowsManager.smethod_0(meshRenderer))
			{
				list.Add(meshRenderer);
			}
		}
		return list;
	}

	// Token: 0x06004E69 RID: 20073 RVA: 0x003B9D54 File Offset: 0x003B7F54
	public void method_12(ref List<LightProperties> props)
	{
		props.Clear();
		props.Add(default(LightProperties));
		this.method_13(ref props);
	}

	// Token: 0x06004E6A RID: 20074 RVA: 0x003B9D80 File Offset: 0x003B7F80
	public void method_13(ref List<LightProperties> props)
	{
		if (this.light_0 == null)
		{
			return;
		}
		LightProperties value = props[0];
		value.pos = this.light_0.transform.position;
		value.pos.w = 1f;
		value.dir = this.light_0.transform.forward;
		this.vector3_0.x = this.light_0.color.r;
		this.vector3_0.y = this.light_0.color.g;
		this.vector3_0.z = this.light_0.color.b;
		value.color = this.light_0.intensity * this.vector3_0;
		value.worldToLight = this.light_0.transform.worldToLocalMatrix;
		props[0] = value;
	}

	// Token: 0x06004E6B RID: 20075 RVA: 0x003B9E78 File Offset: 0x003B8078
	public bool method_14(Class708 last, Class708 desiredSize)
	{
		int num = last.InstanceOffset + 1 + desiredSize.InstanceOffset;
		return num <= this.class707_0._texturesOffsetsBuffer.count && num <= this.class707_0._allTransformsBuffer.count && num * 2 <= this.class707_0._allBoundsBuffer.count && num <= this.class707_0._materialsProperties.count && num <= this.class707_0._instancesEnable.count && last.VerticesOffset + last.VerticesCount + desiredSize.VerticesOffset <= this.class707_0._allVerticesBuffer.count && last.VerticesInstancesOffset + last.VerticesInstancesCount + desiredSize.VerticesInstancesOffset <= this.class707_0._verticesInstances.count && last.TrianglesOffset + last.TrianglesCount + desiredSize.TrianglesOffset <= this.class707_0._allTrianglesBuffer.count && last.VerticesLocalOffsetsOffset + last.VerticesLocalOffsetsCount + desiredSize.VerticesLocalOffsetsOffset <= this.class707_0._verticesLocalOffsets.count && last.InstanceMeshIndexOffset + 1 + desiredSize.InstanceMeshIndexOffset <= this.class707_0._instancesMeshesIndices.count && last.MeshOffsetOffset + 1 + desiredSize.MeshOffsetOffset <= this.class707_0._meshesOffsets.count && last.InstanceIdToStartVertexIdOffset + 1 + desiredSize.InstanceIdToStartVertexIdOffset <= this.class707_0._instanceIdToStartVertexId.count && last.MeshesVerticesCountOffset + 1 + desiredSize.MeshesVerticesCountOffset <= this.class707_0._meshesVerticesCounts.count;
	}

	// Token: 0x06004E6C RID: 20076 RVA: 0x003BA030 File Offset: 0x003B8230
	public bool method_15(Class708 bufferHead, Class708 first, Class708 desiredSize)
	{
		return bufferHead.InstanceOffset + desiredSize.InstanceOffset <= first.InstanceOffset && bufferHead.VerticesOffset + desiredSize.VerticesOffset <= first.VerticesOffset && bufferHead.VerticesInstancesOffset + desiredSize.VerticesInstancesOffset <= first.VerticesInstancesOffset && bufferHead.TrianglesOffset + desiredSize.TrianglesOffset <= first.TrianglesOffset && bufferHead.VerticesLocalOffsetsOffset + desiredSize.VerticesLocalOffsetsOffset <= first.VerticesLocalOffsetsOffset && bufferHead.InstanceMeshIndexOffset + desiredSize.InstanceMeshIndexOffset <= first.InstanceMeshIndexOffset && bufferHead.MeshOffsetOffset + desiredSize.MeshOffsetOffset <= first.MeshOffsetOffset && bufferHead.InstanceIdToStartVertexIdOffset + desiredSize.InstanceIdToStartVertexIdOffset <= first.InstanceIdToStartVertexIdOffset && bufferHead.MeshesVerticesCountOffset + desiredSize.MeshesVerticesCountOffset <= first.MeshesVerticesCountOffset;
	}

	// Token: 0x06004E6D RID: 20077 RVA: 0x003BA110 File Offset: 0x003B8310
	public bool method_16(Class708 left, Class708 right, Class708 desiredSize)
	{
		return left.InstanceOffset + 1 + desiredSize.InstanceOffset <= right.InstanceOffset && left.VerticesOffset + left.VerticesCount + desiredSize.VerticesOffset <= right.VerticesOffset && left.VerticesInstancesOffset + left.VerticesInstancesCount + desiredSize.VerticesInstancesOffset <= right.VerticesInstancesOffset && left.TrianglesOffset + left.TrianglesCount + desiredSize.TrianglesOffset <= right.TrianglesOffset && left.VerticesLocalOffsetsOffset + left.VerticesLocalOffsetsCount + desiredSize.VerticesLocalOffsetsOffset <= right.VerticesLocalOffsetsOffset && left.InstanceMeshIndexOffset + 1 + desiredSize.InstanceMeshIndexOffset <= right.InstanceMeshIndexOffset && left.MeshOffsetOffset + 1 + desiredSize.MeshOffsetOffset <= right.MeshOffsetOffset && left.InstanceIdToStartVertexIdOffset + 1 + desiredSize.InstanceIdToStartVertexIdOffset <= right.InstanceIdToStartVertexIdOffset && left.MeshesVerticesCountOffset + 1 + desiredSize.MeshesVerticesCountOffset <= right.MeshesVerticesCountOffset;
	}

	// Token: 0x06004E6E RID: 20078 RVA: 0x003BA214 File Offset: 0x003B8414
	public Class708 method_17(string pieceId, int pieceIdHash, Class708 desiredSizes)
	{
		if (this.class708_0 == null)
		{
			this.class708_1 = new Class708
			{
				PieceId = pieceId,
				PieceIdHash = pieceIdHash,
				InstanceOffset = this._instancesGeometry.TexturesOffsetsCount,
				VerticesOffset = this._geometryData._allVertices.Count,
				VerticesInstancesOffset = this._sceneData._verticesInstances.Count,
				TrianglesOffset = this._geometryData._allTriangles.Count,
				VerticesLocalOffsetsOffset = this._sceneData._verticesLocalOffsets.Count,
				InstanceMeshIndexOffset = this._instancesGeometry._meshIndex.Count,
				MeshOffsetOffset = this._sceneData._meshesOffsetsList.Count,
				InstanceIdToStartVertexIdOffset = this._sceneData._instanceIdToStartVertexId.Count,
				MeshesVerticesCountOffset = this._sceneData._meshesVerticesCount.Count
			};
			this.class708_0 = this.class708_1;
			this.class708_2 = new Class708(this.class708_0);
			return this.class708_0;
		}
		if (this.class708_0.InstanceOffset > this.class708_1.InstanceOffset)
		{
			if (this.method_14(this.class708_0, desiredSizes))
			{
				Class708 result = new Class708
				{
					PieceId = pieceId,
					PieceIdHash = pieceIdHash,
					InstanceOffset = this.class708_0.InstanceOffset + 1,
					VerticesOffset = this.class708_0.VerticesOffset + this.class708_0.VerticesCount,
					VerticesInstancesOffset = this.class708_0.VerticesInstancesOffset + this.class708_0.VerticesInstancesCount,
					TrianglesOffset = this.class708_0.TrianglesOffset + this.class708_0.TrianglesCount,
					VerticesLocalOffsetsOffset = this.class708_0.VerticesLocalOffsetsOffset + this.class708_0.VerticesLocalOffsetsCount,
					InstanceMeshIndexOffset = this.class708_0.InstanceMeshIndexOffset + 1,
					MeshOffsetOffset = this.class708_0.MeshOffsetOffset + 1,
					InstanceIdToStartVertexIdOffset = this.class708_0.InstanceIdToStartVertexIdOffset + 1,
					MeshesVerticesCountOffset = this.class708_0.MeshesVerticesCountOffset + 1
				};
				this.class708_0 = result;
				return result;
			}
			if (this.method_15(this.class708_2, this.class708_1, desiredSizes))
			{
				Class708 result2 = new Class708(this.class708_2, pieceId, pieceIdHash);
				this.class708_0 = result2;
				return result2;
			}
			while (this.class708_1 != null && !this.method_15(this.class708_2, this.class708_1, desiredSizes))
			{
				Class708 @class = this.queue_0.Dequeue();
				this.dictionary_4.Remove(@class.PieceIdHash);
				if (this.queue_0.Count == 0)
				{
					this.class708_1 = null;
					this.class708_0 = null;
				}
				else
				{
					this.class708_1 = this.queue_0.Peek();
				}
			}
			Class708 class2 = new Class708(this.class708_2, pieceId, pieceIdHash);
			if (this.class708_1 == null)
			{
				if (!this.method_14(this.class708_2, desiredSizes))
				{
					return null;
				}
				this.class708_1 = class2;
			}
			this.class708_0 = class2;
			this.class708_2 = new Class708(this.class708_0);
			return this.class708_0;
		}
		else
		{
			if (this.method_16(this.class708_0, this.class708_1, desiredSizes))
			{
				Class708 result3 = new Class708
				{
					PieceId = pieceId,
					PieceIdHash = pieceIdHash,
					InstanceOffset = this.class708_0.InstanceOffset + 1,
					VerticesOffset = this.class708_0.VerticesOffset + this.class708_0.VerticesCount,
					VerticesInstancesOffset = this.class708_0.VerticesInstancesOffset + this.class708_0.VerticesInstancesCount,
					TrianglesOffset = this.class708_0.TrianglesOffset + this.class708_0.TrianglesCount,
					VerticesLocalOffsetsOffset = this.class708_0.VerticesLocalOffsetsOffset + this.class708_0.VerticesLocalOffsetsCount,
					InstanceMeshIndexOffset = this.class708_0.InstanceMeshIndexOffset + 1,
					MeshOffsetOffset = this.class708_0.MeshOffsetOffset + 1,
					InstanceIdToStartVertexIdOffset = this.class708_0.InstanceIdToStartVertexIdOffset + 1,
					MeshesVerticesCountOffset = this.class708_0.MeshesVerticesCountOffset + 1
				};
				this.class708_0 = result3;
				return result3;
			}
			while (!this.method_16(this.class708_0, this.class708_1, desiredSizes) && this.class708_0.InstanceOffset < this.class708_1.InstanceOffset)
			{
				Class708 class3 = this.queue_0.Dequeue();
				this.dictionary_4.Remove(class3.PieceIdHash);
				if (this.queue_0.Count == 0)
				{
					this.class708_1 = null;
					this.class708_0 = null;
				}
				else
				{
					this.class708_1 = this.queue_0.Peek();
				}
			}
			if (this.class708_0.InstanceOffset > this.class708_1.InstanceOffset)
			{
				return this.method_17(pieceId, pieceIdHash, desiredSizes);
			}
			Class708 result4 = new Class708
			{
				PieceId = pieceId,
				PieceIdHash = pieceIdHash,
				InstanceOffset = this.class708_0.InstanceOffset + 1,
				VerticesOffset = this.class708_0.VerticesOffset + this.class708_0.VerticesCount,
				VerticesInstancesOffset = this.class708_0.VerticesInstancesOffset + this.class708_0.VerticesInstancesCount,
				TrianglesOffset = this.class708_0.TrianglesOffset + this.class708_0.TrianglesCount,
				VerticesLocalOffsetsOffset = this.class708_0.VerticesLocalOffsetsOffset + this.class708_0.VerticesLocalOffsetsCount,
				InstanceMeshIndexOffset = this.class708_0.InstanceMeshIndexOffset + 1,
				MeshOffsetOffset = this.class708_0.MeshOffsetOffset + 1,
				InstanceIdToStartVertexIdOffset = this.class708_0.InstanceIdToStartVertexIdOffset + 1,
				MeshesVerticesCountOffset = this.class708_0.MeshesVerticesCountOffset + 1
			};
			this.class708_0 = result4;
			return result4;
		}
	}

	// Token: 0x06004E6F RID: 20079 RVA: 0x003BA7C4 File Offset: 0x003B89C4
	public static bool smethod_1(Material material)
	{
		return !(material == null) && (material != null && material.shader != null) && material.shader.name != null && !(material.shader.name != "Global Fog/Transparent Reflective Specular");
	}

	// Token: 0x06004E70 RID: 20080 RVA: 0x003BA824 File Offset: 0x003B8A24
	public bool AddPiece(string breakerId, string pieceId, MeshRenderer renderer, Mesh mesh, Material material)
	{
		if (!this.IsActive)
		{
			return false;
		}
		if (!WindowsManager.smethod_1(material))
		{
			return false;
		}
		int hashCode = pieceId.GetHashCode();
		if (this.class707_0._allBoundsBuffer == null)
		{
			this.dictionary_8.Add(hashCode, new WindowsManager.Struct176
			{
				breakerId = breakerId,
				pieceId = pieceId,
				renderer = renderer,
				mesh = mesh,
				material = material
			});
			return true;
		}
		if (this.dictionary_4.ContainsKey(hashCode))
		{
			Debug.LogError(string.Concat(new string[]
			{
				"Already have idHash ",
				hashCode.ToString(),
				" with id ",
				this.dictionary_4[hashCode].PieceIdHash.ToString(),
				" while trying to add piece with id ",
				pieceId
			}));
			return true;
		}
		this.class708_3.Reset();
		if (this.list_4.Count == 1)
		{
			MaterialParameters value = this.list_4[0];
			value.Init(material, "_MainTex");
			this.list_4[0] = value;
		}
		else
		{
			this.list_4.Add(new MaterialParameters(material, "_MainTex"));
		}
		this.class708_3.InstanceOffset = 1;
		this.class708_3.MeshOffsetOffset = 1;
		int[] triangles = mesh.triangles;
		if (this.list_6.Count == 1)
		{
			this.list_6[0] = triangles.Length;
		}
		else
		{
			this.list_6.Add(triangles.Length);
		}
		this.class708_3.MeshesVerticesCountOffset = 1;
		Vector3[] vertices = mesh.vertices;
		Vector2[] uv = mesh.uv;
		Vector3[] normals = mesh.normals;
		this.list_7.Clear();
		this.list_8.Clear();
		for (int i = 0; i < vertices.Length; i++)
		{
			this.windowVertex_0.vertex = vertices[i];
			this.windowVertex_0.normal = normals[i];
			this.windowVertex_0.uv = uv[i];
			this.list_7.Add(this.windowVertex_0);
		}
		this.list_8.AddRange(triangles);
		this.class708_3.VerticesOffset = vertices.Length;
		this.class708_3.TrianglesOffset = triangles.Length;
		this.class708_3.InstanceIdToStartVertexIdOffset = 1;
		this.class708_3.VerticesInstancesOffset = triangles.Length;
		this.class708_3.VerticesLocalOffsetsOffset = triangles.Length;
		this.list_12.Clear();
		this.list_13.Clear();
		this.list_14.Clear();
		renderer.enabled = false;
		int hashCode2 = breakerId.GetHashCode();
		TexturesOffsets item = this.dictionary_7.ContainsKey(hashCode2) ? this.dictionary_7[hashCode2] : new TexturesOffsets
		{
			MainTexOffset = 0,
			SpecTexOffset = 0,
			ReflectionCubeOffset = 0
		};
		this.list_15.Clear();
		this.list_15.Add(item);
		this.list_16.Clear();
		this.list_16.Add(1);
		Class708 @class = this.method_17(pieceId, hashCode, this.class708_3);
		if (@class == null)
		{
			Debug.LogError("Couldn't allocate enough space for piece!");
			return false;
		}
		this.class707_0._materialsProperties.SetData<MaterialParameters>(this.list_4, 0, @class.InstanceOffset, 1);
		if (this.list_5.Count == 0)
		{
			this.list_5.Add(new MeshOffsets
			{
				VerticesOffset = @class.VerticesOffset,
				IndicesOffset = @class.TrianglesOffset,
				MeshIndex = @class.InstanceMeshIndexOffset
			});
		}
		else
		{
			MeshOffsets value2 = this.list_5[0];
			value2.VerticesOffset = @class.VerticesOffset;
			value2.IndicesOffset = @class.TrianglesOffset;
			value2.MeshIndex = @class.InstanceMeshIndexOffset;
			this.list_5[0] = value2;
		}
		this.class707_0._meshesOffsets.SetData<MeshOffsets>(this.list_5, 0, @class.MeshOffsetOffset, 1);
		this.class707_0._meshesVerticesCounts.SetData<int>(this.list_6, 0, @class.MeshesVerticesCountOffset, 1);
		this.class707_0._allVerticesBuffer.SetData<WindowVertex>(this.list_7, 0, @class.VerticesOffset, vertices.Length);
		@class.VerticesCount = vertices.Length;
		this.class707_0._allTrianglesBuffer.SetData<int>(this.list_8, 0, @class.TrianglesOffset, triangles.Length);
		@class.TrianglesCount = triangles.Length;
		if (this.list_9.Count == 0)
		{
			this.list_9.Add(@class.VerticesInstancesOffset);
		}
		else
		{
			this.list_9[0] = @class.VerticesInstancesOffset;
		}
		this.class707_0._instanceIdToStartVertexId.SetData<int>(this.list_9, 0, @class.InstanceIdToStartVertexIdOffset, 1);
		this.list_10.Clear();
		this.list_11.Clear();
		int instanceOffset = @class.InstanceOffset;
		for (int j = 0; j < triangles.Length; j++)
		{
			this.list_10.Add(instanceOffset);
			this.list_11.Add(j);
		}
		this.class707_0._verticesInstances.SetData<int>(this.list_10, 0, @class.VerticesInstancesOffset, triangles.Length);
		@class.VerticesInstancesCount = triangles.Length;
		this.class707_0._verticesLocalOffsets.SetData<int>(this.list_11, 0, @class.VerticesLocalOffsetsOffset, triangles.Length);
		@class.VerticesLocalOffsetsCount = triangles.Length;
		this.list_12.Add(renderer.localToWorldMatrix);
		this.class707_0._allTransformsBuffer.SetData<Matrix4x4>(this.list_12, 0, @class.InstanceOffset, 1);
		this.list_14.Add(@class.MeshOffsetOffset);
		this.class707_0._instancesMeshesIndices.SetData<int>(this.list_14, 0, @class.InstanceMeshIndexOffset, 1);
		this.list_13.Add(renderer.bounds.min);
		this.list_13.Add(renderer.bounds.max);
		this.class707_0._allBoundsBuffer.SetData<Vector3>(this.list_13, 0, @class.InstanceOffset * 2, 2);
		this.class707_0._texturesOffsetsBuffer.SetData<TexturesOffsets>(this.list_15, 0, @class.InstanceOffset, 1);
		this.class707_0._instancesEnable.SetData<int>(this.list_16, 0, @class.InstanceOffset, 1);
		this.class708_0.VerticesCount = @class.VerticesCount;
		this.class708_0.VerticesInstancesCount = @class.VerticesInstancesCount;
		this.class708_0.TrianglesCount = @class.TrianglesCount;
		this.class708_0.VerticesLocalOffsetsCount = @class.VerticesLocalOffsetsCount;
		this.dictionary_4.Add(hashCode, this.class708_0);
		this.queue_0.Enqueue(this.class708_0);
		return true;
	}

	// Token: 0x06004E71 RID: 20081 RVA: 0x003BAEE8 File Offset: 0x003B90E8
	public void method_18()
	{
		if (this.dictionary_8.Count > 0)
		{
			foreach (KeyValuePair<int, WindowsManager.Struct176> keyValuePair in this.dictionary_8)
			{
				WindowsManager.Struct176 value = keyValuePair.Value;
				this.AddPiece(value.breakerId, value.pieceId, value.renderer, value.mesh, value.material);
			}
			this.dictionary_8.Clear();
		}
		if (this.list_3.Count > 0)
		{
			foreach (string breakerId in this.list_3)
			{
				this.BreakWindow(breakerId);
			}
			this.list_3.Clear();
		}
	}

	// Token: 0x06004E72 RID: 20082 RVA: 0x003BAFDC File Offset: 0x003B91DC
	public void UpdatePieceTransform(string pieceId, Transform transform)
	{
		int hashCode = pieceId.GetHashCode();
		if (this.dictionary_4.ContainsKey(hashCode))
		{
			Class708 @class = this.dictionary_4[hashCode];
			this.list_12.Clear();
			this.list_12.Add(transform.localToWorldMatrix);
			this.class707_0._allTransformsBuffer.SetData<Matrix4x4>(this.list_12, 0, @class.InstanceOffset, 1);
		}
	}

	// Token: 0x06004E73 RID: 20083 RVA: 0x003BB048 File Offset: 0x003B9248
	public void method_19()
	{
		if (this.dictionary_9.Count == 0)
		{
			return;
		}
		int num = 100;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, Matrix4x4> keyValuePair in this.dictionary_9)
		{
			list.Add(keyValuePair.Key);
			List<int> offsets;
			if (this.dictionary_6.TryGetValue(keyValuePair.Key, out offsets))
			{
				this.method_20(offsets, keyValuePair.Value);
			}
			num--;
			if (num < 1)
			{
				break;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			this.dictionary_9.Remove(list[i]);
		}
		list.Clear();
	}

	// Token: 0x06004E74 RID: 20084 RVA: 0x003BB118 File Offset: 0x003B9318
	public void UpdateInteractableTransform(string id, Transform transform)
	{
		List<int> offsets;
		if (this.dictionary_6.TryGetValue(id, out offsets))
		{
			if (this.class707_0._allTransformsBuffer == null)
			{
				this.dictionary_9[id] = transform.localToWorldMatrix;
				return;
			}
			this.method_20(offsets, transform.localToWorldMatrix);
		}
	}

	// Token: 0x06004E75 RID: 20085 RVA: 0x003BB164 File Offset: 0x003B9364
	public void method_20(List<int> offsets, Matrix4x4 transform)
	{
		for (int i = 0; i < offsets.Count; i++)
		{
			int computeBufferStartIndex = offsets[i];
			this.list_12.Clear();
			this.list_12.Add(transform);
			this.class707_0._allTransformsBuffer.SetData<Matrix4x4>(this.list_12, 0, computeBufferStartIndex, 1);
		}
	}

	// Token: 0x06004E76 RID: 20086 RVA: 0x003BB1BC File Offset: 0x003B93BC
	public void method_21()
	{
		if (this.queue_0.Count == 0)
		{
			return;
		}
		do
		{
			Class708 @class = this.queue_0.Dequeue();
			this.dictionary_4.Remove(@class.PieceIdHash);
		}
		while (this.queue_0.Count > 0 && !this.queue_0.Peek().Enabled);
		if (this.queue_0.Count == 0)
		{
			this.class708_1 = null;
			this.class708_0 = null;
			return;
		}
		this.class708_1 = this.queue_0.Peek();
	}

	// Token: 0x06004E77 RID: 20087 RVA: 0x003BB244 File Offset: 0x003B9444
	public void RemovePiece(string pieceId)
	{
		if (!this.IsActive)
		{
			return;
		}
		int hashCode = pieceId.GetHashCode();
		if (this.dictionary_8.Count > 0 && this.dictionary_8.ContainsKey(hashCode))
		{
			this.dictionary_8.Remove(hashCode);
			return;
		}
		if (this.dictionary_4.ContainsKey(hashCode))
		{
			Class708 @class = this.dictionary_4[hashCode];
			@class.Enabled = false;
			this.list_16.Clear();
			this.list_16.Add(0);
			this.class707_0._instancesEnable.SetData<int>(this.list_16, 0, @class.InstanceOffset, 1);
			if (@class == this.class708_1)
			{
				this.method_21();
			}
		}
	}

	// Token: 0x06004E78 RID: 20088 RVA: 0x003BB2F4 File Offset: 0x003B94F4
	public ComputeBuffer method_22<T>(List<T> data, int tailReserveCount, string name = "", ComputeBufferType bufferType = ComputeBufferType.Default)
	{
		if (data.Count == 0)
		{
			Debug.LogError("Zero data!");
			return null;
		}
		int stride = Marshal.SizeOf<T>();
		ComputeBuffer computeBuffer = new ComputeBuffer(data.Count + tailReserveCount, stride, bufferType);
		if (name.Length > 0)
		{
			computeBuffer.name = name;
		}
		computeBuffer.SetData(data.ToArray(), 0, 0, data.Count);
		return computeBuffer;
	}

	// Token: 0x06004E79 RID: 20089 RVA: 0x001AC43B File Offset: 0x001AA63B
	public ComputeBuffer method_23<T>(T[] data, int tailReserveCount, string name = "", ComputeBufferType bufferType = ComputeBufferType.Default)
	{
		if (data.Length == 0)
		{
			Debug.LogError("Zero data!");
			return null;
		}
		ComputeBuffer computeBuffer = new ComputeBuffer(data.Length + tailReserveCount, Marshal.SizeOf<T>(), bufferType);
		computeBuffer.SetData(data, 0, 0, data.Length);
		computeBuffer.name = name;
		return computeBuffer;
	}

	// Token: 0x06004E7A RID: 20090 RVA: 0x003BB354 File Offset: 0x003B9554
	public static Texture2DArray smethod_2(List<Texture2D> textures, string name, int firstMipLevel)
	{
		Texture2D texture2D = (textures.Count > 1) ? textures[1] : textures[0];
		int num = texture2D.width >> firstMipLevel;
		int num2 = texture2D.height >> firstMipLevel;
		Texture2DArray texture2DArray = new Texture2DArray(num, num2, textures.Count, TextureFormat.DXT5, true, false)
		{
			name = name,
			filterMode = FilterMode.Bilinear,
			wrapMode = TextureWrapMode.Repeat,
			anisoLevel = 1
		};
		int mipmapCount = texture2DArray.mipmapCount;
		RenderTexture[] array = new RenderTexture[texture2D.mipmapCount];
		for (int i = 0; i < texture2D.mipmapCount; i++)
		{
			int width = Math.Max(1, num >> i);
			int height = Math.Max(1, num2 >> i);
			array[i] = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
			array[i].antiAliasing = 1;
			array[i].Create();
		}
		RenderTexture active = RenderTexture.active;
		for (int j = 1; j < textures.Count; j++)
		{
			Texture2D texture2D2 = textures[j];
			if (texture2D2 == null)
			{
				Debug.LogError(string.Format("Texture[{0}] is null", j));
				UnityEngine.Object.DestroyImmediate(texture2DArray);
				texture2DArray = null;
				IL_1CA:
				RenderTexture.active = active;
				RenderTexture[] array2 = array;
				for (int k = 0; k < array2.Length; k++)
				{
					array2[k].Release();
				}
				return texture2DArray;
			}
			for (int l = firstMipLevel; l < mipmapCount; l++)
			{
				Graphics.Blit(texture2D2, array[l - firstMipLevel]);
				Graphics.SetRenderTarget(array[l - firstMipLevel], 0);
				RenderTexture.active = array[l - firstMipLevel];
				int width2 = array[l - firstMipLevel].width;
				int height2 = array[l - firstMipLevel].height;
				Texture2D texture2D3 = new Texture2D(width2, height2, TextureFormat.ARGB32, false);
				texture2D3.ReadPixels(new Rect(0f, 0f, (float)width2, (float)height2), 0, 0);
				texture2D3.Apply();
				texture2D3.Compress(false);
				Graphics.CopyTexture(texture2D3, 0, 0, texture2DArray, j, l - firstMipLevel);
				RenderTexture.active = null;
			}
		}
		goto IL_1CA;
	}

	// Token: 0x06004E7B RID: 20091 RVA: 0x003BB554 File Offset: 0x003B9754
	public static CubemapArray smethod_3(List<Cubemap> textures, string name, int firstMipLevel, Material copyMaterial)
	{
		if (copyMaterial == null)
		{
			return null;
		}
		Cubemap cubemap = textures[1];
		int num = cubemap.width >> firstMipLevel;
		int num2 = cubemap.height >> firstMipLevel;
		CubemapArray cubemapArray = new CubemapArray(num, textures.Count, TextureFormat.DXT5, true, false)
		{
			name = name,
			filterMode = FilterMode.Bilinear,
			wrapMode = TextureWrapMode.Repeat,
			anisoLevel = 1
		};
		int mipmapCount = cubemapArray.mipmapCount;
		RenderTexture[] array = new RenderTexture[cubemap.mipmapCount];
		for (int i = 0; i < mipmapCount; i++)
		{
			array[i] = new RenderTexture(num >> i, num2 >> i, 0, RenderTextureFormat.ARGB32);
			array[i].antiAliasing = 1;
			array[i].Create();
		}
		RenderTexture active = RenderTexture.active;
		for (int j = 1; j < textures.Count; j++)
		{
			Cubemap cubemap2 = textures[j];
			if (cubemap2 == null)
			{
				Debug.LogError(string.Format("Texture[{0}] is null", j));
				UnityEngine.Object.Destroy(cubemapArray);
				cubemapArray = null;
				IL_1DB:
				RenderTexture.active = active;
				RenderTexture[] array2 = array;
				for (int k = 0; k < array2.Length; k++)
				{
					array2[k].Release();
				}
				return cubemapArray;
			}
			for (int l = firstMipLevel; l < mipmapCount; l++)
			{
				for (int m = 0; m < 6; m++)
				{
					copyMaterial.SetInt("_Face", m);
					DebugGraphics.Blit(cubemap2, array[l - firstMipLevel], copyMaterial, 0);
					Graphics.SetRenderTarget(array[l - firstMipLevel], 0);
					RenderTexture.active = array[l - firstMipLevel];
					Texture2D texture2D = new Texture2D(array[l - firstMipLevel].width, array[l - firstMipLevel].height, TextureFormat.ARGB32, false);
					texture2D.ReadPixels(new Rect(0f, 0f, (float)array[l - firstMipLevel].width, (float)array[l - firstMipLevel].height), 0, 0);
					texture2D.Apply();
					texture2D.Compress(false);
					Graphics.CopyTexture(texture2D, 0, 0, cubemapArray, j * 6 + m, l - firstMipLevel);
					RenderTexture.active = null;
				}
			}
		}
		goto IL_1DB;
	}

	// Token: 0x06004E7C RID: 20092 RVA: 0x003BB768 File Offset: 0x003B9968
	public static void smethod_4(Camera camera, ref Vector3[] result)
	{
		Plane[] array = GeometryUtility.CalculateFrustumPlanes(camera);
		for (int i = 0; i < 6; i++)
		{
			int num = 0;
			float num2 = Vector3.Dot(WindowsManager.vector3_5[0], array[i].normal);
			float num3 = Mathf.Abs(num2);
			for (int j = 1; j < 4; j++)
			{
				float num4 = Vector3.Dot(WindowsManager.vector3_5[j], array[i].normal);
				float num5 = Mathf.Abs(num4);
				if (num5 > num3)
				{
					num2 = num4;
					num3 = num5;
					num = j;
				}
			}
			XYCellSizeStruct xycellSizeStruct = WindowsManager.gstruct29_0[num];
			if (num2 < 0f)
			{
				xycellSizeStruct = new XYCellSizeStruct(xycellSizeStruct.Y, xycellSizeStruct.X);
			}
			result[i * 2] = WindowsManager.vector3_6[xycellSizeStruct.X];
			result[i * 2 + 1] = WindowsManager.vector3_6[xycellSizeStruct.Y];
		}
	}

	// Token: 0x06004E7D RID: 20093 RVA: 0x001AC471 File Offset: 0x001AA671
	public void method_24(RenderTexture renderTexture)
	{
		renderTexture.Release();
		UnityEngine.Object.DestroyImmediate(renderTexture);
	}

	// Token: 0x06004E7E RID: 20094 RVA: 0x003BB860 File Offset: 0x003B9A60
	public RenderTexture method_25(RenderTexture initialRenderTexture, int width, int height, string name, GraphicsFormat format, bool UAV = false, int depth = 0)
	{
		if (initialRenderTexture != null)
		{
			this.method_24(initialRenderTexture);
		}
		RenderTexture renderTexture = new RenderTexture(width, height, depth, format);
		renderTexture.name = name;
		if (renderTexture.IsCreated())
		{
			renderTexture.Release();
		}
		renderTexture.enableRandomWrite = UAV;
		renderTexture.Create();
		return renderTexture;
	}

	// Token: 0x06004E7F RID: 20095 RVA: 0x003BB8B0 File Offset: 0x003B9AB0
	public RenderTexture method_26(RenderTexture initialRenderTexture, int width, int height, string name, RenderTextureFormat format, bool UAV = false, int depth = 0)
	{
		if (initialRenderTexture != null)
		{
			this.method_24(initialRenderTexture);
		}
		RenderTexture renderTexture = new RenderTexture(width, height, depth, format);
		renderTexture.name = name;
		if (renderTexture.IsCreated())
		{
			renderTexture.Release();
		}
		renderTexture.enableRandomWrite = UAV;
		renderTexture.Create();
		return renderTexture;
	}

	// Token: 0x06004E80 RID: 20096 RVA: 0x003BB900 File Offset: 0x003B9B00
	public void method_27(CommandBuffer cmdBuf, RenderTexture quarterOIT)
	{
		cmdBuf.BeginSample("BlitMBOITFog");
		cmdBuf.SetGlobalTexture("QuarterOIT", quarterOIT);
		cmdBuf.DrawMesh(RuntimeUtilities.fullscreenTriangle, Matrix4x4.identity, this.QuarterMomentsUpscaler, 0, 5);
		cmdBuf.EndSample("BlitMBOITFog");
	}

	// Token: 0x06004E81 RID: 20097 RVA: 0x003BB94C File Offset: 0x003B9B4C
	public void method_28(ref Class706 crd, Camera camera, int w, int h, GraphicsFormat momentsFormat, GraphicsFormat momentsRcpFormat)
	{
		Vector4 value = new Vector4((float)w, (float)h, 1f / (float)w, 1f / (float)h);
		crd.CmdBufAfterTransparent.SetGlobalVector("MBOITResolution", value);
		if (crd.MomentsRT == null)
		{
			crd.MomentsRT = this.method_25(null, w, h, "MomentsRT", momentsFormat, true, 0);
			crd.MomentsRTBackground = this.method_25(null, w, h, "MomentsRTBackground", momentsFormat, true, 0);
			crd.FogAlphaRT = this.method_25(null, w, h, "FogAlpha", GraphicsFormat.R16_SFloat, true, 0);
			crd.FogAlphaRTBackground = this.method_25(null, w, h, "FogAlphaBackground", GraphicsFormat.R16_SFloat, true, 0);
			crd._oitRTIs0[0] = new RenderTargetIdentifier(crd.MomentsRT);
			crd._rtisToClear[0] = crd._oitRTIs0[0];
			crd._rtisToClear[1] = new RenderTargetIdentifier(crd.FogAlphaRT);
			crd._oitRTIsBackground[0] = new RenderTargetIdentifier(crd.MomentsRTBackground);
			crd._rtisToClearBackground[0] = crd._oitRTIsBackground[0];
			crd._rtisToClearBackground[1] = new RenderTargetIdentifier(crd.FogAlphaRTBackground);
		}
		if (crd.MomentsRT_Quarter == null)
		{
			crd.MomentsRT_Quarter = this.method_25(null, w / 4, h / 4, "MomentsRT_Q", momentsFormat, true, 0);
			crd._oitQuarterRTIs[0] = new RenderTargetIdentifier(crd.MomentsRT_Quarter);
			crd._rtisQuarterToClear[0] = crd._oitQuarterRTIs[0];
		}
		if (crd.MomentsRT1 == null)
		{
			crd.MomentsRT1 = this.method_25(null, w, h, "MomentsRT1", momentsRcpFormat, true, 0);
			crd.MomentsRT1Background = this.method_25(null, w, h, "MomentsRT1Background", momentsRcpFormat, true, 0);
			crd._oitRTIs0[1] = new RenderTargetIdentifier(crd.MomentsRT1);
			crd._rtisToClear[2] = crd._oitRTIs0[1];
			crd._oitRTIsBackground[1] = new RenderTargetIdentifier(crd.MomentsRT1Background);
			crd._rtisToClearBackground[2] = crd._oitRTIsBackground[1];
		}
		if (crd.MomentsRT1_Quarter == null)
		{
			crd.MomentsRT1_Quarter = this.method_25(null, w / 2, h / 2, "MomentsRT1_Q", momentsFormat, true, 0);
			crd._oitQuarterRTIs[1] = new RenderTargetIdentifier(crd.MomentsRT1_Quarter);
			crd._rtisQuarterToClear[1] = crd._oitQuarterRTIs[1];
		}
		if (crd.TransmittanceSumRcp == null)
		{
			crd.TransmittanceSumRcp = this.method_25(null, w, h, "TransmittanceSumRcp", momentsRcpFormat, true, 0);
			crd.TransmittanceSumRcpBackground = this.method_25(null, w, h, "TransmittanceSumRcpBackground", momentsRcpFormat, true, 0);
			crd._oitSumRcp = new RenderTargetIdentifier(crd.TransmittanceSumRcp);
			crd._oitSumRcpBackground = new RenderTargetIdentifier(crd.TransmittanceSumRcpBackground);
			crd._rtisToClear[3] = crd._oitSumRcp;
			crd._rtisToClearBackground[3] = crd._oitSumRcpBackground;
		}
		if (crd.TransmittanceSumRcpQuarter == null)
		{
			crd.TransmittanceSumRcpQuarter = this.method_25(null, w / 4, h / 4, "TransmittanceSumRcpQ", momentsRcpFormat, true, 0);
			crd._oitSumRcpQuarter = new RenderTargetIdentifier(crd.TransmittanceSumRcpQuarter);
			crd._rtisQuarterToClear[2] = crd._oitSumRcpQuarter;
		}
		if (crd.OpaqueRT == null)
		{
			crd.OpaqueRT = this.method_25(null, w, h, "MBOITOpaque", momentsFormat, true, 0);
			crd._opaqueRTI = new RenderTargetIdentifier(crd.OpaqueRT);
			crd.RenderTexturesWidth = w;
			crd.RenderTexturesHeight = h;
			crd.TransparentsRT = this.method_25(null, w, h, "MBOITTransparents", momentsFormat, true, 0);
			crd._transparentsRTI = new RenderTargetIdentifier(crd.TransparentsRT);
		}
		if (crd.ForegroundRT == null)
		{
			crd.ForegroundRT = this.method_25(null, w, h, "ForegroundResult", momentsFormat, true, 0);
			crd._foregroundMBOITResult = new RenderTargetIdentifier(crd.ForegroundRT);
		}
		if (crd.TransparentOutput_Quarter == null)
		{
			crd.TransparentOutput_Quarter = this.method_26(null, w / 4, h / 4, "MBOITOutputQuarter", RuntimeUtilities.defaultHDRRenderTextureFormat, true, 0);
			crd._transparentOutputQuarterRTI = new RenderTargetIdentifier(crd.TransparentOutput_Quarter);
		}
		if (crd.TransparentOutput_QuarterBlurBuf == null)
		{
			crd.TransparentOutput_QuarterBlurBuf = this.method_26(null, w / 4, h / 4, "MBOITOutputQuarterBlurBuf", RuntimeUtilities.defaultHDRRenderTextureFormat, true, 0);
			crd._transparentOutputQuarterBlurBufRTI = new RenderTargetIdentifier(crd.TransparentOutput_QuarterBlurBuf);
		}
		if (crd.TransparentOutput_HiRes == null)
		{
			crd.TransparentOutput_HiRes = this.method_26(null, w, h, "MBOITOutputBlurBuf", RuntimeUtilities.defaultHDRRenderTextureFormat, true, 0);
		}
		if (crd.TransparentOutput_HiResBlurBuf == null)
		{
			crd.TransparentOutput_HiResBlurBuf = this.method_26(null, w, h, "MBOITOutputBlurBuf2", RuntimeUtilities.defaultHDRRenderTextureFormat, true, 0);
		}
		if (crd.StubDepth == null)
		{
			crd.StubDepth = this.method_26(null, w, h, "MomentsDepth", RenderTextureFormat.Depth, false, 0);
			crd._stubDepthRTI = new RenderTargetIdentifier(crd.StubDepth);
		}
		if (crd.StubDepth_Quarter == null)
		{
			crd.StubDepth_Quarter = this.method_26(null, w / 4, h / 4, "MomentsDepthQ", RenderTextureFormat.Depth, false, 0);
			crd._stubDepthQuarterRTI = new RenderTargetIdentifier(crd.StubDepth_Quarter);
		}
		if (crd.ScatterBlurBuffer0 == null)
		{
			crd.ScatterBlurBuffer0 = this.method_26(null, w, h, "ScatterBlurBuffer0", RenderTextureFormat.RInt, true, 0);
			crd.ScatterBlurBuffer1 = this.method_26(null, w, h, "ScatterBlurBuffer1", RenderTextureFormat.RInt, true, 0);
		}
		crd._finalOutputTarget = ((crd._ssaa != null) ? crd._ssaa.GetRTIdentifier() : new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget));
	}

	// Token: 0x06004E82 RID: 20098 RVA: 0x003BBF6C File Offset: 0x003BA16C
	public void method_29(Class706 crd, Camera camera)
	{
		Transform transform = camera.transform;
		float nearClipPlane = camera.nearClipPlane;
		float farClipPlane = camera.farClipPlane;
		float fieldOfView = camera.fieldOfView;
		float aspect = camera.aspect;
		Matrix4x4 identity = Matrix4x4.identity;
		float num = fieldOfView * 0.5f;
		Vector3 b = transform.right * nearClipPlane * Mathf.Tan(num * 0.017453292f) * aspect;
		Vector3 b2 = transform.up * nearClipPlane * Mathf.Tan(num * 0.017453292f);
		Vector3 vector = transform.forward * nearClipPlane - b + b2;
		float d = vector.magnitude * farClipPlane / nearClipPlane;
		vector.Normalize();
		vector *= d;
		Vector3 vector2 = transform.forward * nearClipPlane + b + b2;
		vector2.Normalize();
		vector2 *= d;
		Vector3 vector3 = transform.forward * nearClipPlane + b - b2;
		vector3.Normalize();
		vector3 *= d;
		Vector3 vector4 = transform.forward * nearClipPlane - b - b2;
		vector4.Normalize();
		vector4 *= d;
		identity.SetRow(0, vector);
		identity.SetRow(1, vector2);
		identity.SetRow(2, vector3);
		identity.SetRow(3, vector4);
		crd.CmdBufCulling.SetGlobalMatrix(WindowsManager.int_52, identity);
	}

	// Token: 0x06004E83 RID: 20099 RVA: 0x003BC108 File Offset: 0x003BA308
	public void method_30(ref Class706 crd, Camera camera)
	{
		crd.CmdBufCulling.Clear();
		crd.CmdBufBeforeTransparent.Clear();
		crd.CmdBufAfterTransparent.Clear();
		this.method_29(crd, camera);
		crd._mboitScattering = (crd.MBOITScattering != null && crd.MBOITScattering.isActiveAndEnabled);
		crd._isScatterThermalVisionIsEnabled = (crd.MBOITScattering != null && crd.MBOITScattering.ThermalVisionIsEnabled);
		crd._todScatteringEnabled = (crd.MBOITScattering != null && crd.MBOITScattering.isActiveAndEnabled);
		if (this.class707_0._verticesInstances == null)
		{
			this.class707_0._verticesInstances = this.method_22<int>(this._sceneData._verticesInstances, WindowsManager.PiecesVerticesRingSize, "", ComputeBufferType.Default);
		}
		if (this.class707_0._verticesLocalOffsets == null)
		{
			this.class707_0._verticesLocalOffsets = this.method_22<int>(this._sceneData._verticesLocalOffsets, WindowsManager.PiecesVerticesRingSize, "", ComputeBufferType.Default);
		}
		if (this.class707_0._instancesMeshesIndices == null)
		{
			this.class707_0._instancesMeshesIndices = this.method_22<int>(this._instancesGeometry._meshIndex, WindowsManager.PiecesInstancesRingSize, "", ComputeBufferType.Default);
		}
		if (this.class707_0._allVerticesBuffer == null)
		{
			this.class707_0._allVerticesBuffer = this.method_22<WindowVertex>(this._geometryData._allVertices, WindowsManager.PiecesVerticesRingSize, "", ComputeBufferType.Default);
		}
		if (this.class707_0._verticesIDsForeground == null)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < this._sceneData._verticesInstances.Count + WindowsManager.PiecesVerticesRingSize * 3; i++)
			{
				list.Add(i);
			}
			this.class707_0._verticesIDsForeground = this.method_22<int>(list, 0, "WindowsIDsForeground", ComputeBufferType.Default);
			this.class707_0._verticesIDsBackground = this.method_22<int>(list, 0, "WindowsIDsBackground", ComputeBufferType.Default);
		}
		if (this.class707_0._allTransformsBuffer == null)
		{
			this.class707_0._allTransformsBuffer = this.method_22<Matrix4x4>(this._instancesGeometry._allTransforms, WindowsManager.PiecesInstancesRingSize, "", ComputeBufferType.Default);
		}
		if (this.class707_0._allTrianglesBuffer == null)
		{
			this.class707_0._allTrianglesBuffer = this.method_22<int>(this._geometryData._allTriangles, WindowsManager.PiecesIndicesRingSize, "", ComputeBufferType.Default);
		}
		if (this.class707_0._allBoundsBuffer == null)
		{
			this.class707_0._allBoundsBuffer = this.method_22<Vector3>(this._instancesGeometry._allBounds, WindowsManager.PiecesInstancesRingSize * 2, "", ComputeBufferType.Default);
		}
		if (this.class707_0._meshesOffsets == null)
		{
			this.class707_0._meshesOffsets = this.method_22<MeshOffsets>(this._sceneData._meshesOffsetsList, WindowsManager.PiecesInstancesRingSize, "", ComputeBufferType.Default);
		}
		if (this.class707_0._meshesVerticesCounts == null)
		{
			this.class707_0._meshesVerticesCounts = this.method_22<int>(this._sceneData._meshesVerticesCount, WindowsManager.PiecesVerticesRingSize, "", ComputeBufferType.Default);
		}
		if (this.class707_0._instanceIdToStartVertexId == null)
		{
			this.class707_0._instanceIdToStartVertexId = this.method_22<int>(this._sceneData._instanceIdToStartVertexId, WindowsManager.PiecesInstancesRingSize, "", ComputeBufferType.Default);
		}
		if (this.class707_0._texturesOffsetsBuffer == null)
		{
			this.class707_0._texturesOffsetsBuffer = this.method_22<TexturesOffsets>(this._instancesGeometry.TexturesOffsetsList, WindowsManager.PiecesInstancesRingSize, "", ComputeBufferType.Default);
		}
		if (this.class707_0._materialsProperties == null)
		{
			this.class707_0._materialsProperties = this.method_22<MaterialParameters>(this._materialsParameters, WindowsManager.PiecesInstancesRingSize, "", ComputeBufferType.Default);
		}
		if (this.class707_0._lightsProperties == null)
		{
			this.class707_0._lightsProperties = this.method_22<LightProperties>(this._lightsProperties, 0, "", ComputeBufferType.Default);
		}
		if (this.class707_0._instancesEnable == null)
		{
			if (this.list_2.Count != this._materialsParameters.Count)
			{
				this.list_2.Clear();
				for (int j = 0; j < this._materialsParameters.Count; j++)
				{
					this.list_2.Add(1);
				}
				for (int k = this._materialsParameters.Count; k < this._materialsParameters.Count + WindowsManager.PiecesInstancesRingSize; k++)
				{
					this.list_2.Add(0);
				}
			}
			this.class707_0._instancesEnable = this.method_22<int>(this.list_2, 0, "", ComputeBufferType.Default);
		}
		if (crd.DrawArgsBufferForeground == null)
		{
			int[] array = new int[4];
			array[0] = this._geometryData._allTriangles.Count;
			array[1] = 1;
			int[] data = array;
			crd.DrawArgsBufferForeground = this.method_23<int>(data, 0, "Windows_" + camera.name + "_drawArgsFrgrnd", ComputeBufferType.DrawIndirect);
			crd.DrawArgsBufferBackground = this.method_23<int>(data, 0, "Windows_" + camera.name + "_drawArgsBckgrnd", ComputeBufferType.DrawIndirect);
		}
		if (crd.FrustumPlanes == null)
		{
			float farClipPlane = camera.farClipPlane;
			float nearClipPlane = camera.nearClipPlane;
			camera.farClipPlane = this.BackgroundSplitDistance;
			Plane[] array2 = GeometryUtility.CalculateFrustumPlanes(camera);
			for (int l = 0; l < 6; l++)
			{
				this.vector4_0[l] = new Vector4(array2[l].normal.x, array2[l].normal.y, array2[l].normal.z, array2[l].distance);
			}
			camera.nearClipPlane = this.BackgroundSplitDistance;
			camera.farClipPlane = farClipPlane;
			array2 = GeometryUtility.CalculateFrustumPlanes(camera);
			for (int m = 0; m < 6; m++)
			{
				this.vector4_0[m + 6] = new Vector4(array2[m].normal.x, array2[m].normal.y, array2[m].normal.z, array2[m].distance);
			}
			camera.nearClipPlane = nearClipPlane;
			camera.farClipPlane = farClipPlane;
			crd.FrustumPlanes = this.method_23<Vector4>(this.vector4_0, 0, "", ComputeBufferType.Default);
		}
		if (crd.FrustumPNFactors == null)
		{
			WindowsManager.smethod_4(camera, ref crd.PNFactorsBuffer);
			crd.FrustumPNFactors = this.method_23<Vector3>(crd.PNFactorsBuffer, 0, "", ComputeBufferType.Default);
		}
		if (crd.InstancesIDsAfterFrustumCullingForeground == null)
		{
			int[] array3 = new int[this.class707_0._allTransformsBuffer.count + WindowsManager.PiecesInstancesRingSize];
			for (int n = 0; n < array3.Length; n++)
			{
				array3[n] = n;
			}
			crd.InstancesIDsAfterFrustumCullingForeground = this.method_23<int>(array3, 0, "InstancesIDsAfterFrustumCullingForeground", ComputeBufferType.Default);
			crd.InstancesIDsAfterFrustumCullingBackground = this.method_23<int>(array3, 0, "InstancesIDsAfterFrustumCullingBackground", ComputeBufferType.Default);
		}
		if (crd.InstancesIDsCountForeground == null)
		{
			int[] data2 = new int[]
			{
				0,
				1,
				1
			};
			crd.InstancesIDsCountForeground = this.method_23<int>(data2, 0, "Windows_" + camera.name + "_instancesIDsCountFrgrnd", ComputeBufferType.DrawIndirect);
			crd.InstancesIDsCountBackground = this.method_23<int>(data2, 0, "Windows_" + camera.name + "_instancesIDsCountBckgrnd", ComputeBufferType.DrawIndirect);
		}
		if (crd.OcclusionComputeGroupsCountForegroundBuffer == null)
		{
			int[] data3 = new int[]
			{
				1,
				1,
				1
			};
			crd.OcclusionComputeGroupsCountForegroundBuffer = this.method_23<int>(data3, 0, "Windows_" + camera.name + "_occlusionGroupsCountFrgrnd", ComputeBufferType.DrawIndirect);
			crd.OcclusionComputeGroupsCountBackgroundBuffer = this.method_23<int>(data3, 0, "Windows_" + camera.name + "_occlusionGroupsCountBckgrnd", ComputeBufferType.DrawIndirect);
		}
		if (crd.CameraProjViewMatrixBuffer == null)
		{
			crd.CameraProjViewMatrixBuffer = this.method_22<Matrix4x4>(crd.ProjViewMatrix, 0, "", ComputeBufferType.Default);
		}
		if (crd.CameraParameters == null)
		{
			WindowsManager.float_0[0] = camera.nearClipPlane;
			WindowsManager.float_0[1] = camera.farClipPlane;
			WindowsManager.float_0[2] = camera.farClipPlane - camera.nearClipPlane;
			WindowsManager.float_0[3] = this.BackgroundSplitDistance;
			crd.CameraParameters = this.method_23<float>(WindowsManager.float_0, 0, "", ComputeBufferType.Default);
		}
		if (crd.WindowsMaterial == null)
		{
			crd.WindowsMaterial = new Material(this.WindowsMaterial);
		}
		if (crd.UnpackedOffsetsBuffer == null)
		{
			List<GeometryBuffers.Struct178> list2 = new List<GeometryBuffers.Struct178>();
			for (uint num = 0U; num < (uint)this._sceneData._verticesInstances.Count; num += 1U)
			{
				list2.Add(new GeometryBuffers.Struct178(num, num + 1U));
			}
			crd.UnpackedOffsetsBuffer = this.method_22<GeometryBuffers.Struct178>(list2, 0, "UnpackedOffsets", ComputeBufferType.Structured);
		}
		if (this.bool_1 && this.gclass1000_0 != null)
		{
			this.gclass1000_0.ProcessJobs();
		}
		crd.CmdBufAfterTransparent.Blit(BuiltinRenderTextureType.CameraTarget, crd._transparentsRTI);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_4, this.class707_0._verticesInstances);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_5, this.class707_0._verticesLocalOffsets);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_6, this.class707_0._instancesMeshesIndices);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_7, this.class707_0._meshesOffsets);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_8, this.class707_0._meshesVerticesCounts);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_9, this.class707_0._allVerticesBuffer);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_10, this.class707_0._allBoundsBuffer);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_11, this.class707_0._allTransformsBuffer);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_12, this.class707_0._allTrianglesBuffer);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_13, this.class707_0._texturesOffsetsBuffer);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_14, this.class707_0._instanceIdToStartVertexId);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_15, this.class707_0._materialsProperties);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_2, crd.CameraParameters);
		crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_16, this.class707_0._lightsProperties);
		crd.CmdBufAfterTransparent.SetGlobalFloat(WindowsManager.int_17, 0.2f);
		crd.CmdBufAfterTransparent.SetGlobalFloat(WindowsManager.int_18, 1f);
		crd.CmdBufAfterTransparent.SetGlobalFloat(WindowsManager.int_19, 1f);
		crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_20, this._texture2DArray);
		crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_21, this._cubemapArray);
		crd.CmdBufAfterTransparent.SetGlobalFloat(WindowsManager.int_1, 1f);
		GraphicsFormat format = GraphicsFormat.R16G16B16A16_SFloat;
		int cameraWidth = crd.GetCameraWidth(camera);
		int cameraHeight = crd.GetCameraHeight(camera);
		this.method_28(ref crd, camera, cameraWidth, cameraHeight, GraphicsFormat.R16G16B16A16_SFloat, GraphicsFormat.R16_SFloat);
		if (crd._ssaa != null)
		{
			crd._ssaa.SetAfterTransparentRT(crd.TransparentsRT);
		}
		if (crd._intermediateRT == null)
		{
			crd._intermediateRT = this.method_25(null, cameraWidth, cameraHeight, "IntermediateRT", format, true, 0);
			crd._intermediateRTI = new RenderTargetIdentifier(crd._intermediateRT);
			crd._intermediateRTOut = this.method_25(null, cameraWidth, cameraHeight, "IntermediateRTOut", format, true, 0);
			crd._rtisToClear[4] = crd._intermediateRTI;
			crd._rtisToClearBackground[4] = crd._intermediateRTI;
		}
		crd.CmdBufAfterTransparent.SetRenderTarget(crd._intermediateRTI, BuiltinRenderTextureType.CameraTarget);
		crd.CmdBufAfterTransparent.ClearRenderTarget(false, true, Color.black);
		crd.CmdBufBeforeTransparent.SetGlobalFloat(WindowsManager.int_1, 1f);
		crd.CmdBufBeforeTransparent.SetGlobalBuffer(WindowsManager.int_2, crd.CameraParameters);
		crd.CmdBufBeforeTransparent.Blit(BuiltinRenderTextureType.CameraTarget, crd._opaqueRTI);
		crd.CmdBufAfterTransparent.ClearRandomWriteTargets();
		if (this.bool_1 && this.gclass1000_0 != null)
		{
			this.gclass1000_0.BeforeRendering(crd.CmdBufAfterTransparent);
		}
		if (crd.MBOITScatter())
		{
			float farClipPlane2 = camera.farClipPlane;
			float nearClipPlane2 = camera.nearClipPlane;
			for (int num2 = 0; num2 < WindowsManager.float_1.Length; num2++)
			{
				float num3 = Mathf.Pow((float)num2 / 9f, crd.MBOITScattering.SlicesDistributionExponent) * crd.MBOITScattering.SlicesFarDistance;
				float num4 = (farClipPlane2 - nearClipPlane2) * num3 + nearClipPlane2;
				num4 = (Mathf.Log(num4) - Mathf.Log(nearClipPlane2)) / (Mathf.Log(farClipPlane2) - Mathf.Log(nearClipPlane2)) * 2f - 1f;
				WindowsManager.float_1[num2] = num4;
			}
			crd.CmdBufBeforeTransparent.SetGlobalFloatArray(WindowsManager.int_53, WindowsManager.float_1);
			crd.CmdBufAfterTransparent.SetGlobalFloatArray(WindowsManager.int_53, WindowsManager.float_1);
		}
		for (int num5 = 0; num5 < 2; num5++)
		{
			string name = "Layer" + num5.ToString();
			crd.CmdBufAfterTransparent.BeginSample(name);
			ComputeBuffer value = (num5 == 0) ? this.class707_0._verticesIDsForeground : this.class707_0._verticesIDsBackground;
			crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_3, value);
			crd.CmdBufAfterTransparent.EnableShaderKeyword("MBOITOUT");
			bool flag = true;
			if (crd.MBOITScatter())
			{
				crd._distantShadowLowResDepth = (crd.DistantShadowComponent ? crd.DistantShadowComponent.LowResDepth : null);
				RenderTexture moments0UAV = (num5 == 0) ? crd.MomentsRT : crd.MomentsRTBackground;
				RenderTexture moments1UAV = (num5 == 0) ? crd.MomentsRT1 : crd.MomentsRT1Background;
				RenderTexture fogAlpha = (num5 == 0) ? crd.FogAlphaRT : crd.FogAlphaRTBackground;
				crd.MBOITScattering.RenderMoments(crd.CmdBufAfterTransparent, crd._distantShadowLowResDepth, moments0UAV, moments1UAV, fogAlpha);
				flag = false;
			}
			if (flag)
			{
				RenderTargetIdentifier[] colors = (num5 == 0) ? crd._rtisToClear : crd._rtisToClearBackground;
				crd.CmdBufAfterTransparent.SetRenderTarget(colors, BuiltinRenderTextureType.CameraTarget);
				crd.CmdBufAfterTransparent.ClearRenderTarget(false, true, new Color(0f, 0f, 0f, 0f));
			}
			RenderTargetIdentifier[] colors2 = (num5 == 0) ? crd._oitRTIs0 : crd._oitRTIsBackground;
			crd.CmdBufAfterTransparent.SetRenderTarget(colors2, BuiltinRenderTextureType.CameraTarget);
			if (this.bool_1 && this.gclass1000_0 != null)
			{
				if (crd._particlesRenderers != null)
				{
					crd.CmdBufAfterTransparent.BeginSample("Particles_Moments");
					this.method_31(crd.CmdBufAfterTransparent, "MBOIT_PARTICLES_MOMENTS");
					this.gclass1000_0.RenderParticles(crd.CmdBufAfterTransparent, camera);
					crd.CmdBufBeforeTransparent.SetRandomWriteTarget(2, this.gclass1000_0.ParticlesVertices);
					crd.CmdBufBeforeTransparent.SetRandomWriteTarget(3, this.gclass1000_0.IndirectDataBuffer);
					crd.CmdBufBeforeTransparent.SetRandomWriteTarget(4, this.gclass1000_0.ParticlesOffsets);
					crd.CmdBufAfterTransparent.EndSample("Particles_Moments");
				}
				this.method_31(crd.CmdBufBeforeTransparent, "MBOIT_PARTICLES_ON");
			}
			else
			{
				this.method_31(crd.CmdBufBeforeTransparent, "MBOIT_PARTICLES_OFF");
			}
			crd.CmdBufAfterTransparent.EnableShaderKeyword("MBOIT_OUT");
			if (num5 == 1)
			{
				crd.CmdBufAfterTransparent.EnableShaderKeyword("UNPACK_OFFSETS");
				crd.WindowsMaterial.SetBuffer(WindowsManager.int_51, crd.UnpackedOffsetsBuffer);
				crd.CmdBufAfterTransparent.SetRandomWriteTarget(2, crd.UnpackedOffsetsBuffer);
			}
			ComputeBuffer bufferWithArgs = (num5 == 0) ? crd.DrawArgsBufferForeground : crd.DrawArgsBufferBackground;
			crd.CmdBufAfterTransparent.DrawProceduralIndirect(Matrix4x4.identity, crd.WindowsMaterial, 0, MeshTopology.Triangles, bufferWithArgs);
			crd.CmdBufAfterTransparent.DisableShaderKeyword("UNPACK_OFFSETS");
			crd.CmdBufAfterTransparent.DisableShaderKeyword("MBOIT_OUT");
			crd.CmdBufAfterTransparent.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget);
			crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_22, crd.MomentsRT);
			crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_23, crd.MomentsRT1);
			if (num5 == 0)
			{
				crd.CmdBufAfterTransparent.SetComputeTextureParam(this.FrustumCullShader, 3, "Moments1", crd.MomentsRT1);
				crd.CmdBufAfterTransparent.SetComputeTextureParam(this.FrustumCullShader, 3, "Moments1LowRes", crd.MomentsRT1_Quarter);
				crd.CmdBufAfterTransparent.SetComputeIntParams(this.FrustumCullShader, "MomentsLowResResolution", new int[]
				{
					crd.MomentsRT1.width / 2,
					crd.MomentsRT1.height / 2
				});
				crd.CmdBufAfterTransparent.DispatchCompute(this.FrustumCullShader, 3, crd.MomentsRT1.width / 2 / 8 + 1, crd.MomentsRT1.height / 2 / 8 + 1, 1);
				crd.CmdBufAfterTransparent.SetGlobalTexture("zeroth_moment_foreground_lowres", crd.MomentsRT1_Quarter);
			}
			else
			{
				crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_23, crd.MomentsRT1Background);
				crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_24, crd.MomentsRT1);
				crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_25, crd._opaqueRTI);
				crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_26, BuiltinRenderTextureType.ResolvedDepth);
				crd.CmdBufAfterTransparent.SetGlobalTexture("_MBOITTransparents", crd.TransparentsRT);
				crd.CmdBufAfterTransparent.SetGlobalTexture("_MBOITScatterAlphaForeground", crd.FogAlphaRT);
				crd.CmdBufAfterTransparent.SetGlobalTexture("_MBOITScatterAlphaBackground", crd.FogAlphaRTBackground);
				crd.CmdBufAfterTransparent.SetGlobalInt("FogBlurScamplesCountRoot", this.FogBlurSamplesCount);
				crd.CmdBufAfterTransparent.SetGlobalFloat("FogBlurRadiusScale", this.FogBlurRadiusScale);
				crd.CmdBufAfterTransparent.Blit(crd._opaqueRTI, crd._intermediateRTI, this.MBOITBlitOpaque, 0);
			}
			crd.CmdBufAfterTransparent.SetGlobalFloat(WindowsManager.int_1, -1f);
			crd.CmdBufAfterTransparent.EndSample(name);
		}
		crd.CmdBufAfterTransparent.EnableShaderKeyword("MBOIT");
		crd.CmdBufAfterTransparent.ClearRandomWriteTargets();
		crd.CmdBufCulling.SetComputeIntParam(this.FrustumCullShader, WindowsManager.int_27, this.class707_0._allTransformsBuffer.count);
		crd.CmdBufCulling.SetComputeBufferParam(this.FrustumCullShader, 2, WindowsManager.int_28, crd.FrustumPlanes);
		crd.CmdBufCulling.SetComputeBufferParam(this.FrustumCullShader, 2, WindowsManager.int_29, crd.FrustumPNFactors);
		crd.CmdBufCulling.SetComputeBufferParam(this.FrustumCullShader, 2, WindowsManager.int_6, this.class707_0._instancesMeshesIndices);
		crd.CmdBufCulling.SetComputeBufferParam(this.FrustumCullShader, 2, WindowsManager.int_8, this.class707_0._meshesVerticesCounts);
		crd.CmdBufCulling.SetComputeBufferParam(this.FrustumCullShader, 2, WindowsManager.int_30, this.class707_0._allBoundsBuffer);
		crd.CmdBufCulling.SetComputeBufferParam(this.FrustumCullShader, 2, WindowsManager.int_14, this.class707_0._instanceIdToStartVertexId);
		crd.CmdBufCulling.SetComputeBufferParam(this.FrustumCullShader, 2, WindowsManager.int_31, crd.InstancesIDsCountForeground);
		crd.CmdBufCulling.SetComputeBufferParam(this.FrustumCullShader, 2, WindowsManager.int_32, crd.InstancesIDsAfterFrustumCullingForeground);
		crd.CmdBufCulling.SetComputeBufferParam(this.FrustumCullShader, 2, WindowsManager.int_33, crd.InstancesIDsCountBackground);
		crd.CmdBufCulling.SetComputeBufferParam(this.FrustumCullShader, 2, WindowsManager.int_34, crd.InstancesIDsAfterFrustumCullingBackground);
		crd.CmdBufCulling.DispatchCompute(this.FrustumCullShader, 2, (this.class707_0._allTransformsBuffer.count >> 6) + 1, 1, 1);
		crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 1, WindowsManager.int_35, crd.InstancesIDsCountForeground);
		crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 1, WindowsManager.int_36, crd.OcclusionComputeGroupsCountForegroundBuffer);
		crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 1, WindowsManager.int_37, crd.InstancesIDsCountBackground);
		crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 1, WindowsManager.int_38, crd.OcclusionComputeGroupsCountBackgroundBuffer);
		crd.CmdBufCulling.DispatchCompute(this.OcclusionCullShader, 1, 1, 1, 1);
		for (int num6 = 0; num6 < 2; num6++)
		{
			ComputeBuffer buffer = (num6 == 0) ? crd.InstancesIDsCountForeground : crd.InstancesIDsCountBackground;
			crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 0, WindowsManager.int_27, buffer);
			crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 0, WindowsManager.int_6, this.class707_0._instancesMeshesIndices);
			crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 0, WindowsManager.int_8, this.class707_0._meshesVerticesCounts);
			crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 0, WindowsManager.int_30, this.class707_0._allBoundsBuffer);
			crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 0, WindowsManager.int_14, this.class707_0._instanceIdToStartVertexId);
			ComputeBuffer buffer2 = (num6 == 0) ? crd.DrawArgsBufferForeground : crd.DrawArgsBufferBackground;
			crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 0, WindowsManager.int_39, buffer2);
			ComputeBuffer buffer3 = (num6 == 0) ? this.class707_0._verticesIDsForeground : this.class707_0._verticesIDsBackground;
			crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 0, WindowsManager.int_40, buffer3);
			ComputeBuffer buffer4 = (num6 == 0) ? crd.InstancesIDsAfterFrustumCullingForeground : crd.InstancesIDsAfterFrustumCullingBackground;
			crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 0, WindowsManager.int_41, buffer4);
			crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 0, WindowsManager.int_42, crd.CameraProjViewMatrixBuffer);
			crd.CmdBufCulling.SetComputeBufferParam(this.OcclusionCullShader, 0, WindowsManager.int_43, this.class707_0._instancesEnable);
			crd.CmdBufCulling.SetComputeIntParam(this.OcclusionCullShader, WindowsManager.int_44, this.OcclusionAccuracy);
			crd.CmdBufCulling.SetComputeFloatParam(this.OcclusionCullShader, WindowsManager.int_45, this.OcclusionOffset);
			crd.CmdBufCulling.SetComputeTextureParam(this.OcclusionCullShader, 0, WindowsManager.int_46, crd.HiZGenerator.hiZDepthTexture);
			crd.CmdBufCulling.SetComputeVectorParam(this.OcclusionCullShader, WindowsManager.int_47, crd.HiZGenerator.hiZTextureSize);
			ComputeBuffer indirectBuffer = (num6 == 0) ? crd.OcclusionComputeGroupsCountForegroundBuffer : crd.OcclusionComputeGroupsCountBackgroundBuffer;
			crd.CmdBufCulling.DispatchCompute(this.OcclusionCullShader, 0, indirectBuffer, 0U);
		}
		crd.CmdBufAfterTransparent.SetGlobalFloat("MBOITForeground", 1f);
		for (int num7 = 0; num7 < 2; num7++)
		{
			string name2 = "Layer" + num7.ToString();
			crd.CmdBufAfterTransparent.BeginSample(name2);
			crd.CmdBufAfterTransparent.ClearRandomWriteTargets();
			crd.CmdBufAfterTransparent.EnableShaderKeyword("MBOIT");
			crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_22, crd.MomentsRT);
			crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_23, crd.MomentsRT1);
			crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_48, crd.MomentsRT_Quarter);
			crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_49, crd.MomentsRT1_Quarter);
			ComputeBuffer value2 = (num7 == 0) ? this.class707_0._verticesIDsForeground : this.class707_0._verticesIDsBackground;
			crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_3, value2);
			crd.CmdBufAfterTransparent.EnableShaderKeyword("MBOITOUT");
			if (num7 == 1)
			{
				crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_22, crd.MomentsRTBackground);
				crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_23, crd.MomentsRT1Background);
				crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_24, crd.MomentsRT1);
			}
			crd.CmdBufAfterTransparent.EnableShaderKeyword("WINDOWS_CULLING");
			crd.CmdBufAfterTransparent.BeginSample("CONSERVATIVE_OUT");
			crd.CmdBufAfterTransparent.DisableShaderKeyword("MBOIT");
			crd.CmdBufAfterTransparent.EnableShaderKeyword("MBOIT_ENERGY_CONSERVATIVE_OUT");
			if (crd.MBOITScatter())
			{
				RenderTexture moments0UAV2 = (num7 == 0) ? crd.MomentsRT : crd.MomentsRTBackground;
				RenderTexture moments1UAV2 = (num7 == 0) ? crd.MomentsRT1 : crd.MomentsRT1Background;
				RenderTexture momentsRcp = (num7 == 0) ? crd.TransmittanceSumRcp : crd.TransmittanceSumRcpBackground;
				crd.MBOITScattering.RenderNormalizationFactor(crd.CmdBufAfterTransparent, moments0UAV2, moments1UAV2, momentsRcp);
			}
			RenderTargetIdentifier color = (num7 == 0) ? crd._oitSumRcp : crd._oitSumRcpBackground;
			crd.CmdBufAfterTransparent.SetRenderTarget(color, BuiltinRenderTextureType.CameraTarget);
			if (num7 == 1)
			{
				crd.CmdBufAfterTransparent.EnableShaderKeyword("USE_UNPACKED_OFFSETS1");
				crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_51, crd.UnpackedOffsetsBuffer);
			}
			ComputeBuffer bufferWithArgs2 = (num7 == 0) ? crd.DrawArgsBufferForeground : crd.DrawArgsBufferBackground;
			crd.CmdBufAfterTransparent.DrawProceduralIndirect(Matrix4x4.identity, crd.WindowsMaterial, 0, MeshTopology.Triangles, bufferWithArgs2);
			crd.CmdBufAfterTransparent.ClearRandomWriteTargets();
			crd.CmdBufAfterTransparent.DisableShaderKeyword("USE_UNPACKED_OFFSETS1");
			if (this.bool_1 && this.gclass1000_0 != null && crd._particlesRenderers != null)
			{
				crd.CmdBufAfterTransparent.BeginSample("Particles_MomentsNorm");
				this.method_31(crd.CmdBufAfterTransparent, "MBOIT_PARTICLES_NORM");
				this.gclass1000_0.RenderParticles(crd.CmdBufAfterTransparent, camera);
				crd.CmdBufAfterTransparent.EndSample("Particles_MomentsNorm");
			}
			crd.CmdBufAfterTransparent.DisableShaderKeyword("MBOIT_ENERGY_CONSERVATIVE_OUT");
			crd.CmdBufAfterTransparent.EnableShaderKeyword("MBOIT_ENERGY_CONSERVATIVE_IN");
			if (crd.MBOITScatter())
			{
				RenderTexture moments0UAV3 = (num7 == 0) ? crd.MomentsRT : crd.MomentsRTBackground;
				RenderTexture moments1UAV3 = (num7 == 0) ? crd.MomentsRT1 : crd.MomentsRT1Background;
				RenderTexture momentsRcp2 = (num7 == 0) ? crd.TransmittanceSumRcp : crd.TransmittanceSumRcpBackground;
				crd.MBOITScattering.RenderWithMBOIT(crd.CmdBufAfterTransparent, moments0UAV3, moments1UAV3, momentsRcp2, crd.TransparentOutput_HiRes);
			}
			crd.CmdBufAfterTransparent.SetRenderTarget(crd._intermediateRTI, BuiltinRenderTextureType.CameraTarget);
			RenderTexture tex = (num7 == 0) ? crd.TransmittanceSumRcp : crd.TransmittanceSumRcpBackground;
			crd.CmdBufAfterTransparent.SetGlobalTexture(WindowsManager.int_50, tex);
			this.method_27(crd.CmdBufAfterTransparent, crd.TransparentOutput_HiRes);
			crd.CmdBufAfterTransparent.EndSample("CONSERVATIVE_OUT");
			crd.CmdBufAfterTransparent.BeginSample("MBOIT_FINAL_OUTPUT");
			if (this.bool_1 && this.gclass1000_0 != null)
			{
				if (crd._particlesRenderers != null)
				{
					crd.CmdBufAfterTransparent.BeginSample("Particles_MBOITFinal");
					this.method_31(crd.CmdBufAfterTransparent, "MBOIT_PARTICLES_OUT");
					this.gclass1000_0.RenderParticles(crd.CmdBufAfterTransparent, camera);
					crd.CmdBufAfterTransparent.EndSample("Particles_MBOITFinal");
				}
				this.method_31(crd.CmdBufAfterTransparent, "MBOIT_PARTICLES_OFF");
			}
			if (num7 == 1)
			{
				crd.CmdBufAfterTransparent.EnableShaderKeyword("USE_UNPACKED_OFFSETS2");
				crd.CmdBufAfterTransparent.SetGlobalBuffer(WindowsManager.int_51, crd.UnpackedOffsetsBuffer);
			}
			ComputeBuffer bufferWithArgs3 = (num7 == 0) ? crd.DrawArgsBufferForeground : crd.DrawArgsBufferBackground;
			crd.CmdBufAfterTransparent.DrawProceduralIndirect(Matrix4x4.identity, crd.WindowsMaterial, 0, MeshTopology.Triangles, bufferWithArgs3);
			crd.CmdBufAfterTransparent.DisableShaderKeyword("USE_UNPACKED_OFFSETS2");
			crd.CmdBufAfterTransparent.DisableShaderKeyword("MBOIT_ENERGY_CONSERVATIVE_IN");
			crd.CmdBufAfterTransparent.EndSample("MBOIT_FINAL_OUTPUT");
			crd.CmdBufAfterTransparent.SetGlobalFloat("MBOITForeground", -1f);
			crd.CmdBufAfterTransparent.EndSample(name2);
		}
		SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
		if (instance != null)
		{
			this.ScatterBlur = instance.Graphics.Settings.HighQualityFog;
		}
		if (this.ScatterBlur)
		{
			crd.CmdBufAfterTransparent.SetComputeTextureParam(this.MBOITFogBlurShader, 0, "FogAlphaBackground", crd.FogAlphaRT);
			crd.CmdBufAfterTransparent.SetComputeTextureParam(this.MBOITFogBlurShader, 0, "FogAlphaForeground", crd.FogAlphaRTBackground);
			crd.CmdBufAfterTransparent.SetComputeTextureParam(this.MBOITFogBlurShader, 0, "Source", crd._intermediateRT);
			crd.CmdBufAfterTransparent.SetComputeTextureParam(this.MBOITFogBlurShader, 0, "rwBuffer0", crd.ScatterBlurBuffer0);
			crd.CmdBufAfterTransparent.SetComputeTextureParam(this.MBOITFogBlurShader, 0, "rwBuffer1", crd.ScatterBlurBuffer1);
			crd.CmdBufAfterTransparent.SetComputeTextureParam(this.MBOITFogBlurShader, 0, "Result", crd._intermediateRTOut);
			crd.CmdBufAfterTransparent.SetComputeTextureParam(this.MBOITFogBlurShader, 1, "FogAlphaBackground", crd.FogAlphaRT);
			crd.CmdBufAfterTransparent.SetComputeTextureParam(this.MBOITFogBlurShader, 1, "FogAlphaForeground", crd.FogAlphaRTBackground);
			crd.CmdBufAfterTransparent.SetComputeTextureParam(this.MBOITFogBlurShader, 1, "Source", crd._intermediateRT);
			crd.CmdBufAfterTransparent.SetComputeTextureParam(this.MBOITFogBlurShader, 1, "rwBuffer0", crd.ScatterBlurBuffer0);
			crd.CmdBufAfterTransparent.SetComputeTextureParam(this.MBOITFogBlurShader, 1, "rwBuffer1", crd.ScatterBlurBuffer1);
			int cameraWidth2 = crd.GetCameraWidth(camera);
			int cameraHeight2 = crd.GetCameraHeight(camera);
			crd.CmdBufAfterTransparent.SetComputeVectorParam(this.MBOITFogBlurShader, "Resolution", new Vector4((float)cameraWidth2, (float)cameraHeight2, 1f / (float)cameraWidth2, 1f / (float)cameraHeight2));
			crd.CmdBufAfterTransparent.DispatchCompute(this.MBOITFogBlurShader, 1, cameraWidth2, cameraHeight2, 1);
			crd.CmdBufAfterTransparent.DispatchCompute(this.MBOITFogBlurShader, 0, cameraWidth2, cameraHeight2, 1);
			crd.CmdBufAfterTransparent.SetGlobalTexture("intBuffer0", crd.ScatterBlurBuffer0);
			crd.CmdBufAfterTransparent.SetGlobalTexture("intBuffer1", crd.ScatterBlurBuffer1);
			crd.CmdBufAfterTransparent.SetGlobalVector("intBufferResolution", new Vector4((float)crd.ScatterBlurBuffer0.width, (float)crd.ScatterBlurBuffer0.height, 1f / (float)crd.ScatterBlurBuffer0.width, 1f / (float)crd.ScatterBlurBuffer0.height));
			crd.CmdBufAfterTransparent.Blit(crd._intermediateRTOut, crd._finalOutputTarget, this.MBOITBlitOpaque, 1);
		}
		else
		{
			crd.CmdBufAfterTransparent.Blit(crd._intermediateRT, crd._finalOutputTarget);
		}
		crd.CmdBufAfterTransparent.SetComputeBufferParam(this.FrustumCullShader, 1, WindowsManager.int_31, crd.DrawArgsBufferForeground);
		crd.CmdBufAfterTransparent.SetComputeBufferParam(this.FrustumCullShader, 1, WindowsManager.int_33, crd.DrawArgsBufferBackground);
		crd.CmdBufAfterTransparent.SetComputeBufferParam(this.FrustumCullShader, 1, WindowsManager.int_32, crd.InstancesIDsCountForeground);
		crd.CmdBufAfterTransparent.SetComputeBufferParam(this.FrustumCullShader, 1, WindowsManager.int_34, crd.InstancesIDsCountBackground);
		crd.CmdBufAfterTransparent.DispatchCompute(this.FrustumCullShader, 1, 1, 1, 1);
		if (this.bool_1 && this.gclass1000_0 != null)
		{
			this.gclass1000_0.ClearIndirectDrawData(crd.CmdBufAfterTransparent);
		}
		crd.CmdBufAfterTransparent.DisableShaderKeyword("MBOIT");
		crd.CmdBufAfterTransparent.ClearRandomWriteTargets();
	}

	// Token: 0x06004E84 RID: 20100 RVA: 0x001AC47F File Offset: 0x001AA67F
	public void EnableMBOITParticles(bool enable)
	{
		this.bool_1 = enable;
		this.ClearRenderData(false);
		this.PopulateRenderersForOITMomentsLists();
	}

	// Token: 0x06004E85 RID: 20101 RVA: 0x003BE16C File Offset: 0x003BC36C
	public bool TryGetCameraParameters(Camera cam, out ComputeBuffer parameters)
	{
		Class706 @class;
		bool flag = this.dictionary_0.TryGetValue(cam.GetInstanceID(), out @class);
		parameters = (flag ? @class.CameraParameters : null);
		return flag;
	}

	// Token: 0x06004E86 RID: 20102 RVA: 0x001AC495 File Offset: 0x001AA695
	public void method_31(CommandBuffer cmdBuf, string keyword)
	{
		cmdBuf.DisableShaderKeyword("MBOIT_PARTICLES_OFF");
		cmdBuf.DisableShaderKeyword("MBOIT_PARTICLES_ON");
		cmdBuf.DisableShaderKeyword("MBOIT_PARTICLES_MOMENTS");
		cmdBuf.DisableShaderKeyword("MBOIT_PARTICLES_NORM");
		cmdBuf.DisableShaderKeyword("MBOIT_PARTICLES_OUT");
		cmdBuf.EnableShaderKeyword(keyword);
	}

	// Token: 0x06004E87 RID: 20103 RVA: 0x003BE19C File Offset: 0x003BC39C
	public void BreakWindow(string breakerId)
	{
		if (!this.IsActive)
		{
			return;
		}
		if (this.dictionary_5.ContainsKey(breakerId))
		{
			if (this.class707_0._instancesEnable != null)
			{
				int computeBufferStartIndex = this.dictionary_5[breakerId];
				if (this.list_17.Count != 0)
				{
					this.list_17[0] = 0;
				}
				else
				{
					this.list_17.Add(0);
				}
				this.class707_0._instancesEnable.SetData<int>(this.list_17, 0, computeBufferStartIndex, 1);
				return;
			}
			this.list_3.Add(breakerId);
		}
	}

	// Token: 0x06004E88 RID: 20104 RVA: 0x003BE228 File Offset: 0x003BC428
	public void PopulateRenderersForOITMomentsLists()
	{
		List<Renderer> list = new List<Renderer>();
		for (int i = 0; i < WindowsManager.int_0; i++)
		{
			WindowsManager.particleSystemRenderer_0[i] = null;
		}
		WindowsManager.dictionary_2.Clear();
		WindowsManager.hashSet_0.Clear();
		this.hashSet_1.Clear();
		WindowsManager.bool_0 = true;
		if (this.bool_1)
		{
			List<ParticleSystemRenderer> list2 = this.FindSuitableParticlesSources();
			if (list2 != null)
			{
				foreach (ParticleSystemRenderer item in list2)
				{
					list.Add(item);
				}
			}
		}
		this.renderer_0 = list.ToArray();
		if (this.gclass1000_0 != null)
		{
			this.gclass1000_0.Cleanup();
		}
		this.gclass1000_0 = null;
		this.method_2();
	}

	// Token: 0x06004E89 RID: 20105 RVA: 0x003BE2FC File Offset: 0x003BC4FC
	public List<ParticleSystemRenderer> FindSuitableParticlesSources()
	{
		List<ParticleSystemRenderer> list = new List<ParticleSystemRenderer>();
		foreach (ParticleSystemRenderer particleSystemRenderer in UnityEngine.Object.FindObjectsOfType<ParticleSystemRenderer>())
		{
			if (WindowsManager.IsParticleSystemRendererSuitableForMBOIT(particleSystemRenderer))
			{
				list.Add(particleSystemRenderer);
			}
		}
		return list;
	}

	// Token: 0x06004E8A RID: 20106 RVA: 0x003BE338 File Offset: 0x003BC538
	public static bool IsParticleSystemRendererSuitableForMBOIT(ParticleSystemRenderer psr)
	{
		if (psr == null)
		{
			return false;
		}
		Material sharedMaterial = psr.sharedMaterial;
		return !(sharedMaterial == null) && WindowsManager.hashSet_2.Contains(sharedMaterial.shader.name);
	}

	// Token: 0x06004E8B RID: 20107 RVA: 0x003BE378 File Offset: 0x003BC578
	public static void smethod_5(int count)
	{
		ParticleSystemRenderer[] destinationArray = new ParticleSystemRenderer[WindowsManager.particleSystemRenderer_0.Length + count];
		Array.Copy(WindowsManager.particleSystemRenderer_0, destinationArray, WindowsManager.particleSystemRenderer_0.Length);
		WindowsManager.particleSystemRenderer_0 = destinationArray;
	}

	// Token: 0x06004E8C RID: 20108 RVA: 0x003BE3AC File Offset: 0x003BC5AC
	public static void AddParticleSystem(ParticleSystem ps)
	{
		if (WindowsManager.dictionary_2.Count == 0)
		{
			ParticleSystemRenderer component = ps.GetComponent<ParticleSystemRenderer>();
			WindowsManager.dictionary_2.Add(component.GetInstanceID(), 0);
			WindowsManager.particleSystemRenderer_0 = new ParticleSystemRenderer[10];
			WindowsManager.particleSystemRenderer_0[0] = component;
			WindowsManager.int_0 = 1;
		}
		else
		{
			if (WindowsManager.int_0 == WindowsManager.particleSystemRenderer_0.Length)
			{
				WindowsManager.smethod_5(10);
			}
			ParticleSystemRenderer component2 = ps.GetComponent<ParticleSystemRenderer>();
			int instanceID = component2.GetInstanceID();
			if (!WindowsManager.dictionary_2.ContainsKey(instanceID))
			{
				WindowsManager.dictionary_2.Add(instanceID, WindowsManager.int_0);
				WindowsManager.particleSystemRenderer_0[WindowsManager.int_0] = component2;
				WindowsManager.int_0++;
			}
		}
		if (!WindowsManager.hashSet_0.Contains(ps))
		{
			WindowsManager.hashSet_0.Add(ps);
			WindowsManager.bool_0 = true;
		}
	}

	// Token: 0x06004E8D RID: 20109 RVA: 0x003BE470 File Offset: 0x003BC670
	public static void AddParticleSystemsList(List<ParticleSystem> psList)
	{
		if (WindowsManager.dictionary_2.Count == 0)
		{
			WindowsManager.particleSystemRenderer_0 = new ParticleSystemRenderer[psList.Count + 10];
			WindowsManager.int_0 = 0;
		}
		if (psList.Count > WindowsManager.particleSystemRenderer_0.Length - WindowsManager.int_0)
		{
			WindowsManager.smethod_5(psList.Count + 10);
		}
		for (int i = 0; i < psList.Count; i++)
		{
			ParticleSystemRenderer component = psList[i].GetComponent<ParticleSystemRenderer>();
			int instanceID = component.GetInstanceID();
			if (!WindowsManager.dictionary_2.ContainsKey(instanceID) && WindowsManager.IsParticleSystemRendererSuitableForMBOIT(component))
			{
				WindowsManager.dictionary_2.Add(instanceID, WindowsManager.int_0);
				WindowsManager.particleSystemRenderer_0[WindowsManager.int_0] = component;
				WindowsManager.int_0++;
			}
		}
		for (int j = 0; j < psList.Count; j++)
		{
			if (!WindowsManager.hashSet_0.Contains(psList[j]))
			{
				ParticleSystem particleSystem = psList[j];
				if (WindowsManager.IsParticleSystemRendererSuitableForMBOIT(particleSystem.GetComponent<ParticleSystemRenderer>()))
				{
					WindowsManager.hashSet_0.Add(particleSystem);
					WindowsManager.bool_0 = true;
				}
			}
		}
	}

	// Token: 0x06004E8E RID: 20110 RVA: 0x003BE578 File Offset: 0x003BC778
	public static void RemoveParticleSystemsList(List<ParticleSystem> psList)
	{
		for (int i = 0; i < psList.Count; i++)
		{
			ParticleSystemRenderer component = psList[i].GetComponent<ParticleSystemRenderer>();
			int instanceID = component.GetInstanceID();
			if (!WindowsManager.dictionary_2.ContainsKey(instanceID) && WindowsManager.IsParticleSystemRendererSuitableForMBOIT(component))
			{
				int num = WindowsManager.dictionary_2[instanceID];
				int num2 = Math.Max(WindowsManager.int_0 - 1, 0);
				WindowsManager.particleSystemRenderer_0[num] = WindowsManager.particleSystemRenderer_0[num2];
				WindowsManager.particleSystemRenderer_0[num2] = null;
				WindowsManager.dictionary_2[WindowsManager.particleSystemRenderer_0[num].GetInstanceID()] = num;
				WindowsManager.int_0--;
			}
		}
		for (int j = 0; j < psList.Count; j++)
		{
			if (WindowsManager.hashSet_0.Contains(psList[j]))
			{
				WindowsManager.hashSet_0.Remove(psList[j]);
				WindowsManager.bool_0 = true;
			}
		}
	}

	// Token: 0x06004E8F RID: 20111 RVA: 0x003BE660 File Offset: 0x003BC860
	public static void RemoveParticleSystem(ParticleSystem ps)
	{
		int instanceID = ps.GetComponent<ParticleSystemRenderer>().GetInstanceID();
		if (WindowsManager.dictionary_2.ContainsKey(instanceID))
		{
			int num = WindowsManager.dictionary_2[instanceID];
			WindowsManager.dictionary_2.Remove(instanceID);
			int num2 = Math.Max(WindowsManager.int_0 - 1, 0);
			WindowsManager.particleSystemRenderer_0[num] = WindowsManager.particleSystemRenderer_0[num2];
			WindowsManager.particleSystemRenderer_0[num2] = null;
			if (WindowsManager.particleSystemRenderer_0[num] != null)
			{
				WindowsManager.dictionary_2[WindowsManager.particleSystemRenderer_0[num].GetInstanceID()] = num;
			}
			WindowsManager.int_0--;
		}
		if (WindowsManager.hashSet_0.Contains(ps))
		{
			WindowsManager.hashSet_0.Remove(ps);
			WindowsManager.bool_0 = true;
		}
	}

	// Token: 0x0400453B RID: 17723
	private static WindowsManager windowsManager_0 = null;

	// Token: 0x0400453C RID: 17724
	private Dictionary<int, Class706> dictionary_0 = new Dictionary<int, Class706>();

	// Token: 0x0400453D RID: 17725
	private Dictionary<int, Camera> dictionary_1 = new Dictionary<int, Camera>();

	// Token: 0x0400453E RID: 17726
	public Material WindowsMaterial;

	// Token: 0x0400453F RID: 17727
	public Material CopyCubemapMaterial;

	// Token: 0x04004540 RID: 17728
	public Material MBOITBlitOpaque;

	// Token: 0x04004541 RID: 17729
	public Material QuarterMomentsUpscaler;

	// Token: 0x04004542 RID: 17730
	public ComputeShader FrustumCullShader;

	// Token: 0x04004543 RID: 17731
	public ComputeShader OcclusionCullShader;

	// Token: 0x04004544 RID: 17732
	public ComputeShader ParticlesIndirectArgsCleaner;

	// Token: 0x04004545 RID: 17733
	public ComputeShader ParticlesTexturesCopyShader;

	// Token: 0x04004546 RID: 17734
	public ComputeShader ParticlesRenderDataCopyShader;

	// Token: 0x04004547 RID: 17735
	public ComputeShader MBOITFogBlurShader;

	// Token: 0x04004548 RID: 17736
	public int OcclusionAccuracy = 1;

	// Token: 0x04004549 RID: 17737
	public float OcclusionOffset;

	// Token: 0x0400454A RID: 17738
	public bool IsActive = true;

	// Token: 0x0400454B RID: 17739
	public bool ScatterBlur;

	// Token: 0x0400454C RID: 17740
	public int FogBlurSamplesCount = 3;

	// Token: 0x0400454D RID: 17741
	public float FogBlurRadiusScale = 1f;

	// Token: 0x0400454E RID: 17742
	public float BackgroundSplitDistance = 30f;

	// Token: 0x0400454F RID: 17743
	private Renderer[] renderer_0;

	// Token: 0x04004550 RID: 17744
	private static bool bool_0 = false;

	// Token: 0x04004551 RID: 17745
	private static Dictionary<int, int> dictionary_2 = new Dictionary<int, int>();

	// Token: 0x04004552 RID: 17746
	private static ParticleSystemRenderer[] particleSystemRenderer_0;

	// Token: 0x04004553 RID: 17747
	private static HashSet<ParticleSystem> hashSet_0 = new HashSet<ParticleSystem>();

	// Token: 0x04004554 RID: 17748
	private static int int_0 = -1;

	// Token: 0x04004555 RID: 17749
	private HashSet<ParticleSystem> hashSet_1 = new HashSet<ParticleSystem>();

	// Token: 0x04004556 RID: 17750
	public static bool EnableIsManageFunction = true;

	// Token: 0x04004557 RID: 17751
	public static bool UseUnityMathCullingForParticles = false;

	// Token: 0x04004558 RID: 17752
	public static bool EnableParticlesCulling = true;

	// Token: 0x04004559 RID: 17753
	private bool bool_1;

	// Token: 0x0400455A RID: 17754
	private static int int_1 = Shader.PropertyToID("MBOITForeground");

	// Token: 0x0400455B RID: 17755
	private static int int_2 = Shader.PropertyToID("CameraParameters");

	// Token: 0x0400455C RID: 17756
	private static int int_3 = Shader.PropertyToID("WindowsVerticesIDs");

	// Token: 0x0400455D RID: 17757
	private static int int_4 = Shader.PropertyToID("WindowsVerticesInstances");

	// Token: 0x0400455E RID: 17758
	private static int int_5 = Shader.PropertyToID("WindowsVerticesLocalOffsets");

	// Token: 0x0400455F RID: 17759
	private static int int_6 = Shader.PropertyToID("WindowsInstancesMeshesIndices");

	// Token: 0x04004560 RID: 17760
	private static int int_7 = Shader.PropertyToID("WindowsInstancesMeshesOffsets");

	// Token: 0x04004561 RID: 17761
	private static int int_8 = Shader.PropertyToID("WindowsMeshesVerticesCount");

	// Token: 0x04004562 RID: 17762
	private static int int_9 = Shader.PropertyToID("WindowsVertices");

	// Token: 0x04004563 RID: 17763
	private static int int_10 = Shader.PropertyToID("WindowsBounds");

	// Token: 0x04004564 RID: 17764
	private static int int_11 = Shader.PropertyToID("WindowsLocalToWorld");

	// Token: 0x04004565 RID: 17765
	private static int int_12 = Shader.PropertyToID("WindowsTriangles");

	// Token: 0x04004566 RID: 17766
	private static int int_13 = Shader.PropertyToID("WindowsTexturesOffsets");

	// Token: 0x04004567 RID: 17767
	private static int int_14 = Shader.PropertyToID("_InstanceIdToStartVertexId");

	// Token: 0x04004568 RID: 17768
	private static int int_15 = Shader.PropertyToID("MaterialsProperties");

	// Token: 0x04004569 RID: 17769
	private static int int_16 = Shader.PropertyToID("LightsParameters");

	// Token: 0x0400456A RID: 17770
	private static int int_17 = Shader.PropertyToID("_GlobalReflectionStrength");

	// Token: 0x0400456B RID: 17771
	private static int int_18 = Shader.PropertyToID("_CustomFogStrength");

	// Token: 0x0400456C RID: 17772
	private static int int_19 = Shader.PropertyToID("_ScatterStrength");

	// Token: 0x0400456D RID: 17773
	private static int int_20 = Shader.PropertyToID("WindowsSpecTex");

	// Token: 0x0400456E RID: 17774
	private static int int_21 = Shader.PropertyToID("WindowsCubeTex");

	// Token: 0x0400456F RID: 17775
	private static int int_22 = Shader.PropertyToID("moments");

	// Token: 0x04004570 RID: 17776
	private static int int_23 = Shader.PropertyToID("zeroth_moment");

	// Token: 0x04004571 RID: 17777
	private static int int_24 = Shader.PropertyToID("zeroth_moment_foreground");

	// Token: 0x04004572 RID: 17778
	private static int int_25 = Shader.PropertyToID("_MainTex");

	// Token: 0x04004573 RID: 17779
	private static int int_26 = Shader.PropertyToID("_DepthTex");

	// Token: 0x04004574 RID: 17780
	private static int int_27 = Shader.PropertyToID("_WindowsInstancesCount");

	// Token: 0x04004575 RID: 17781
	private static int int_28 = Shader.PropertyToID("FrustumPlanes");

	// Token: 0x04004576 RID: 17782
	private static int int_29 = Shader.PropertyToID("FrustumPlanesPNFactors");

	// Token: 0x04004577 RID: 17783
	private static int int_30 = Shader.PropertyToID("_InstancesBounds");

	// Token: 0x04004578 RID: 17784
	private static int int_31 = Shader.PropertyToID("_VerticesCountForeground");

	// Token: 0x04004579 RID: 17785
	private static int int_32 = Shader.PropertyToID("_VerticesIDsForeground");

	// Token: 0x0400457A RID: 17786
	private static int int_33 = Shader.PropertyToID("_VerticesCountBackground");

	// Token: 0x0400457B RID: 17787
	private static int int_34 = Shader.PropertyToID("_VerticesIDsBackground");

	// Token: 0x0400457C RID: 17788
	private static int int_35 = Shader.PropertyToID("_WindowsInstancesCountForeground");

	// Token: 0x0400457D RID: 17789
	private static int int_36 = Shader.PropertyToID("OcclusionGroupsCountForeground");

	// Token: 0x0400457E RID: 17790
	private static int int_37 = Shader.PropertyToID("_WindowsInstancesCountBackground");

	// Token: 0x0400457F RID: 17791
	private static int int_38 = Shader.PropertyToID("OcclusionGroupsCountBackground");

	// Token: 0x04004580 RID: 17792
	private static int int_39 = Shader.PropertyToID("_VerticesCount");

	// Token: 0x04004581 RID: 17793
	private static int int_40 = Shader.PropertyToID("_VerticesIDs");

	// Token: 0x04004582 RID: 17794
	private static int int_41 = Shader.PropertyToID("InstancesId");

	// Token: 0x04004583 RID: 17795
	private static int int_42 = Shader.PropertyToID("ProjViewMatrix");

	// Token: 0x04004584 RID: 17796
	private static int int_43 = Shader.PropertyToID("_WindowsInstancesEnabled");

	// Token: 0x04004585 RID: 17797
	private static int int_44 = Shader.PropertyToID("occlusionAccuracy");

	// Token: 0x04004586 RID: 17798
	private static int int_45 = Shader.PropertyToID("occlusionOffset");

	// Token: 0x04004587 RID: 17799
	private static int int_46 = Shader.PropertyToID("hiZMap");

	// Token: 0x04004588 RID: 17800
	private static int int_47 = Shader.PropertyToID("hiZTxtrSize");

	// Token: 0x04004589 RID: 17801
	private static int int_48 = Shader.PropertyToID("momentsLowRes");

	// Token: 0x0400458A RID: 17802
	private static int int_49 = Shader.PropertyToID("zeroth_momentLowRes");

	// Token: 0x0400458B RID: 17803
	private static int int_50 = Shader.PropertyToID("transmittance_sum_rcp");

	// Token: 0x0400458C RID: 17804
	private static int int_51 = Shader.PropertyToID("UnpackedVertexOffsetInstanceId");

	// Token: 0x0400458D RID: 17805
	private static int int_52 = Shader.PropertyToID("_FrustumCornersWS");

	// Token: 0x0400458E RID: 17806
	private Dictionary<Mesh, MeshOffsets> dictionary_3 = new Dictionary<Mesh, MeshOffsets>();

	// Token: 0x0400458F RID: 17807
	private List<Texture2D> list_0 = new List<Texture2D>();

	// Token: 0x04004590 RID: 17808
	private List<Cubemap> list_1 = new List<Cubemap>();

	// Token: 0x04004591 RID: 17809
	[SerializeField]
	private List<LightProperties> _lightsProperties = new List<LightProperties>();

	// Token: 0x04004592 RID: 17810
	[SerializeField]
	private List<MaterialParameters> _materialsParameters = new List<MaterialParameters>();

	// Token: 0x04004593 RID: 17811
	private Vector4[] vector4_0 = new Vector4[12];

	// Token: 0x04004594 RID: 17812
	private Vector3 vector3_0;

	// Token: 0x04004595 RID: 17813
	public static int PiecesInstancesRingSize = 2000;

	// Token: 0x04004596 RID: 17814
	public static int PiecesVerticesRingSize = 20000;

	// Token: 0x04004597 RID: 17815
	public static int PiecesIndicesRingSize = 100000;

	// Token: 0x04004598 RID: 17816
	private Dictionary<int, Class708> dictionary_4 = new Dictionary<int, Class708>();

	// Token: 0x04004599 RID: 17817
	private Queue<Class708> queue_0 = new Queue<Class708>();

	// Token: 0x0400459A RID: 17818
	private Class708 class708_0;

	// Token: 0x0400459B RID: 17819
	private Class708 class708_1;

	// Token: 0x0400459C RID: 17820
	private Class708 class708_2;

	// Token: 0x0400459D RID: 17821
	[SerializeField]
	private InstancesBuffers _instancesGeometry;

	// Token: 0x0400459E RID: 17822
	[SerializeField]
	private GeometryBuffers _geometryData;

	// Token: 0x0400459F RID: 17823
	[SerializeField]
	private SceneDataContainer _sceneData;

	// Token: 0x040045A0 RID: 17824
	private Class707 class707_0 = new Class707();

	// Token: 0x040045A1 RID: 17825
	private GClass1000 gclass1000_0;

	// Token: 0x040045A2 RID: 17826
	private bool bool_2;

	// Token: 0x040045A3 RID: 17827
	private Light light_0;

	// Token: 0x040045A4 RID: 17828
	[SerializeField]
	private Texture2DArray _texture2DArray;

	// Token: 0x040045A5 RID: 17829
	[SerializeField]
	private CubemapArray _cubemapArray;

	// Token: 0x040045A6 RID: 17830
	private List<int> list_2 = new List<int>();

	// Token: 0x040045A7 RID: 17831
	private Dictionary<string, int> dictionary_5 = new Dictionary<string, int>();

	// Token: 0x040045A8 RID: 17832
	[SerializeField]
	private List<WindowsManager.BreakerIdInstanceIdPair> _breakerIdInstanceIdList = new List<WindowsManager.BreakerIdInstanceIdPair>();

	// Token: 0x040045A9 RID: 17833
	private Dictionary<string, List<int>> dictionary_6 = new Dictionary<string, List<int>>();

	// Token: 0x040045AA RID: 17834
	[SerializeField]
	private List<WindowsManager.InteractableIdInstancesIdsPair> _interactableIdInstanceIdList = new List<WindowsManager.InteractableIdInstancesIdsPair>();

	// Token: 0x040045AB RID: 17835
	[SerializeField]
	private List<WindowsManager.BreakerTextureOffsetsPair> _breakersTexturesOffsetsList = new List<WindowsManager.BreakerTextureOffsetsPair>();

	// Token: 0x040045AC RID: 17836
	private Dictionary<int, TexturesOffsets> dictionary_7 = new Dictionary<int, TexturesOffsets>();

	// Token: 0x040045AD RID: 17837
	private static float4[] float4_0 = new float4[6];

	// Token: 0x040045AE RID: 17838
	private Plane[] plane_0;

	// Token: 0x040045AF RID: 17839
	private Plane[] plane_1;

	// Token: 0x040045B0 RID: 17840
	private Dictionary<int, WindowsManager.Struct176> dictionary_8 = new Dictionary<int, WindowsManager.Struct176>();

	// Token: 0x040045B1 RID: 17841
	private List<string> list_3 = new List<string>();

	// Token: 0x040045B2 RID: 17842
	private List<MaterialParameters> list_4 = new List<MaterialParameters>();

	// Token: 0x040045B3 RID: 17843
	private List<MeshOffsets> list_5 = new List<MeshOffsets>();

	// Token: 0x040045B4 RID: 17844
	private List<int> list_6 = new List<int>();

	// Token: 0x040045B5 RID: 17845
	private List<WindowVertex> list_7 = new List<WindowVertex>();

	// Token: 0x040045B6 RID: 17846
	private List<int> list_8 = new List<int>();

	// Token: 0x040045B7 RID: 17847
	private WindowVertex windowVertex_0;

	// Token: 0x040045B8 RID: 17848
	private List<int> list_9 = new List<int>();

	// Token: 0x040045B9 RID: 17849
	private List<int> list_10 = new List<int>();

	// Token: 0x040045BA RID: 17850
	private List<int> list_11 = new List<int>();

	// Token: 0x040045BB RID: 17851
	private Class708 class708_3 = new Class708();

	// Token: 0x040045BC RID: 17852
	private List<Matrix4x4> list_12 = new List<Matrix4x4>();

	// Token: 0x040045BD RID: 17853
	private List<Vector3> list_13 = new List<Vector3>();

	// Token: 0x040045BE RID: 17854
	private List<int> list_14 = new List<int>();

	// Token: 0x040045BF RID: 17855
	private List<TexturesOffsets> list_15 = new List<TexturesOffsets>();

	// Token: 0x040045C0 RID: 17856
	private List<int> list_16 = new List<int>();

	// Token: 0x040045C1 RID: 17857
	private Dictionary<string, Matrix4x4> dictionary_9 = new Dictionary<string, Matrix4x4>();

	// Token: 0x040045C2 RID: 17858
	private static Vector3 vector3_1 = new Vector3(-1f, 1f, 1f).normalized;

	// Token: 0x040045C3 RID: 17859
	private static Vector3 vector3_2 = new Vector3(-1f, 1f, -1f).normalized;

	// Token: 0x040045C4 RID: 17860
	private static Vector3 vector3_3 = new Vector3(1f, 1f, 1f).normalized;

	// Token: 0x040045C5 RID: 17861
	private static Vector3 vector3_4 = new Vector3(1f, -1f, 1f).normalized;

	// Token: 0x040045C6 RID: 17862
	private static Vector3[] vector3_5 = new Vector3[]
	{
		WindowsManager.vector3_1,
		WindowsManager.vector3_2,
		WindowsManager.vector3_3,
		WindowsManager.vector3_4
	};

	// Token: 0x040045C7 RID: 17863
	private static XYCellSizeStruct[] gstruct29_0 = new XYCellSizeStruct[]
	{
		new XYCellSizeStruct(0, 7),
		new XYCellSizeStruct(1, 6),
		new XYCellSizeStruct(4, 3),
		new XYCellSizeStruct(5, 2)
	};

	// Token: 0x040045C8 RID: 17864
	private static Vector3[] vector3_6 = new Vector3[]
	{
		new Vector3(1f, 0f, 0f),
		new Vector3(1f, 0f, 1f),
		new Vector3(1f, 1f, 0f),
		new Vector3(1f, 1f, 1f),
		new Vector3(0f, 0f, 0f),
		new Vector3(0f, 0f, 1f),
		new Vector3(0f, 1f, 0f),
		new Vector3(0f, 1f, 1f)
	};

	// Token: 0x040045C9 RID: 17865
	private static float[] float_0 = new float[20];

	// Token: 0x040045CA RID: 17866
	private static readonly float[] float_1 = new float[10];

	// Token: 0x040045CB RID: 17867
	private static readonly int int_53 = Shader.PropertyToID("_CameraLogarithmicDepthSliceData");

	// Token: 0x040045CC RID: 17868
	private List<int> list_17 = new List<int>();

	// Token: 0x040045CD RID: 17869
	private static HashSet<string> hashSet_2 = new HashSet<string>
	{
		"Particles/Smoke Distorted",
		"Legacy Shaders/Particles/Additive",
		"CustomFX/HDRFireParticle",
		"Particles/Smoke Distorted Grenade",
		"Particles/Smoke Distorted Grenade Custom Billboard"
	};

	// Token: 0x020025ED RID: 9709
	[Serializable]
	public class MyKeyValuePair<KeyType, ValueType>
	{
		// Token: 0x0400DEAA RID: 57002
		public KeyType key;

		// Token: 0x0400DEAB RID: 57003
		public ValueType value;
	}

	// Token: 0x020025EE RID: 9710
	[Serializable]
	public class BreakerIdInstanceIdPair : WindowsManager.MyKeyValuePair<string, int>
	{
		// Token: 0x0601184E RID: 71758 RVA: 0x006665DC File Offset: 0x006647DC
		public static List<WindowsManager.BreakerIdInstanceIdPair> ListFromDictionary(Dictionary<string, int> dict)
		{
			List<WindowsManager.BreakerIdInstanceIdPair> list = new List<WindowsManager.BreakerIdInstanceIdPair>();
			foreach (KeyValuePair<string, int> keyValuePair in dict)
			{
				list.Add(new WindowsManager.BreakerIdInstanceIdPair
				{
					key = keyValuePair.Key,
					value = keyValuePair.Value
				});
			}
			return list;
		}

		// Token: 0x0601184F RID: 71759 RVA: 0x00666650 File Offset: 0x00664850
		public static Dictionary<string, int> DictFromList(List<WindowsManager.BreakerIdInstanceIdPair> list)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (WindowsManager.BreakerIdInstanceIdPair breakerIdInstanceIdPair in list)
			{
				dictionary[breakerIdInstanceIdPair.key] = breakerIdInstanceIdPair.value;
			}
			return dictionary;
		}
	}

	// Token: 0x020025EF RID: 9711
	[Serializable]
	public class InteractableIdInstancesIdsPair : WindowsManager.MyKeyValuePair<string, List<int>>
	{
		// Token: 0x06011851 RID: 71761 RVA: 0x006666B4 File Offset: 0x006648B4
		public static List<WindowsManager.InteractableIdInstancesIdsPair> ListFromDictionary(Dictionary<string, List<int>> dict)
		{
			List<WindowsManager.InteractableIdInstancesIdsPair> list = new List<WindowsManager.InteractableIdInstancesIdsPair>();
			foreach (KeyValuePair<string, List<int>> keyValuePair in dict)
			{
				list.Add(new WindowsManager.InteractableIdInstancesIdsPair
				{
					key = keyValuePair.Key,
					value = keyValuePair.Value
				});
			}
			return list;
		}

		// Token: 0x06011852 RID: 71762 RVA: 0x00666728 File Offset: 0x00664928
		public static Dictionary<string, List<int>> DictFromList(List<WindowsManager.InteractableIdInstancesIdsPair> list)
		{
			Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
			foreach (WindowsManager.InteractableIdInstancesIdsPair interactableIdInstancesIdsPair in list)
			{
				dictionary[interactableIdInstancesIdsPair.key] = interactableIdInstancesIdsPair.value;
			}
			return dictionary;
		}
	}

	// Token: 0x020025F0 RID: 9712
	[Serializable]
	public class BreakerTextureOffsetsPair : WindowsManager.MyKeyValuePair<int, TexturesOffsets>
	{
		// Token: 0x06011854 RID: 71764 RVA: 0x0066678C File Offset: 0x0066498C
		public static List<WindowsManager.BreakerTextureOffsetsPair> ListFromDictionary(Dictionary<int, TexturesOffsets> dict)
		{
			List<WindowsManager.BreakerTextureOffsetsPair> list = new List<WindowsManager.BreakerTextureOffsetsPair>();
			foreach (KeyValuePair<int, TexturesOffsets> keyValuePair in dict)
			{
				list.Add(new WindowsManager.BreakerTextureOffsetsPair
				{
					key = keyValuePair.Key,
					value = keyValuePair.Value
				});
			}
			return list;
		}

		// Token: 0x06011855 RID: 71765 RVA: 0x00666800 File Offset: 0x00664A00
		public static Dictionary<int, TexturesOffsets> DictFromList(List<WindowsManager.BreakerTextureOffsetsPair> list)
		{
			Dictionary<int, TexturesOffsets> dictionary = new Dictionary<int, TexturesOffsets>();
			foreach (WindowsManager.BreakerTextureOffsetsPair breakerTextureOffsetsPair in list)
			{
				dictionary[breakerTextureOffsetsPair.key] = breakerTextureOffsetsPair.value;
			}
			return dictionary;
		}
	}

	// Token: 0x020025F1 RID: 9713
	public struct Struct176
	{
		// Token: 0x0400DEAC RID: 57004
		public string breakerId;

		// Token: 0x0400DEAD RID: 57005
		public string pieceId;

		// Token: 0x0400DEAE RID: 57006
		public MeshRenderer renderer;

		// Token: 0x0400DEAF RID: 57007
		public Mesh mesh;

		// Token: 0x0400DEB0 RID: 57008
		public Material material;
	}
}
