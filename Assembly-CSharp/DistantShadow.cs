using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Bsg.GameSettings;
using Comfort.Common;
using EFT.Impostors;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Token: 0x02000892 RID: 2194
[ExecuteInEditMode]
public class DistantShadow : MonoBehaviour
{
	// Token: 0x17000ABA RID: 2746
	// (get) Token: 0x0600474F RID: 18255 RVA: 0x001A7235 File Offset: 0x001A5435
	public RenderTexture LowResDepth
	{
		get
		{
			return this.renderTexture_0;
		}
	}

	// Token: 0x06004750 RID: 18256 RVA: 0x0038F36C File Offset: 0x0038D56C
	public void Awake()
	{
		this.ssaa_0 = base.GetComponent<SSAA>();
		if (this.ShouldApplySettings)
		{
			this.method_0();
		}
		this.method_14();
		this.renderTexture_11 = this.renderTexture_10[this.int_29];
		for (int i = 0; i < this.int_34; i++)
		{
			this.list_0.Add(new DistantShadow.Class613());
		}
		this.method_15();
	}

	// Token: 0x06004751 RID: 18257 RVA: 0x0038F3D4 File Offset: 0x0038D5D4
	public void method_0()
	{
		if (!Singleton<SharedGameSettingsClass>.Instantiated)
		{
			return;
		}
		GameSetting<int> shadowsQuality = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.ShadowsQuality;
		if (shadowsQuality == 0)
		{
			this.int_34 = 3;
			this.EnableShadowsBlend = true;
			this.ObjectsPerFrame = 10;
			return;
		}
		if (shadowsQuality == 1)
		{
			this.int_34 = 3;
			this.EnableShadowsBlend = true;
			this.ObjectsPerFrame = 20;
			return;
		}
		if (shadowsQuality == 2)
		{
			this.int_34 = 3;
			this.EnableShadowsBlend = true;
			this.ObjectsPerFrame = 35;
			return;
		}
		if (shadowsQuality == 3)
		{
			this.int_34 = 3;
			this.EnableShadowsBlend = true;
			this.ObjectsPerFrame = 50;
			return;
		}
		Debug.LogError("Unsupported shadows quality level in DistantShadow!");
	}

	// Token: 0x06004752 RID: 18258 RVA: 0x0038F488 File Offset: 0x0038D688
	public int method_1()
	{
		this.list_1.Clear();
		foreach (LODGroup lodgroup in DistantShadow.FindObjectsOfTypeAll<LODGroup>())
		{
			LOD[] lods = lodgroup.GetLODs();
			if (lods.Length >= 1)
			{
				int num = lods.Length - 1;
				Renderer[] renderers = lods[num].renderers;
				num = Math.Max(0, num - 1);
				List<DistantShadow.Class614> list = null;
				IL_2AD:
				while (num >= 0 && list == null)
				{
					renderers = lods[num].renderers;
					bool flag = false;
					for (int i = 0; i < renderers.Length; i++)
					{
						if (renderers[i] != null && renderers[i].shadowCastingMode != ShadowCastingMode.Off)
						{
							flag = true;
							IL_9C:
							if (flag)
							{
								list = new List<DistantShadow.Class614>();
								for (int j = 0; j < renderers.Length; j++)
								{
									if (renderers[j] != null && renderers[j].shadowCastingMode != ShadowCastingMode.Off && renderers[j].sharedMaterial != null && renderers[j].gameObject.activeInHierarchy)
									{
										MeshFilter component = renderers[j].gameObject.GetComponent<MeshFilter>();
										if (!(component == null) && !(component.sharedMesh == null) && Mathf.Max(renderers[j].bounds.size.x, Mathf.Max(renderers[j].bounds.size.y, renderers[j].bounds.size.z)) >= this.ObjectSizeFilter)
										{
											for (int k = 0; k < component.sharedMesh.subMeshCount; k++)
											{
												Material material = renderers[j].sharedMaterial;
												if (renderers[j].sharedMaterials != null && k < renderers[j].sharedMaterials.Length)
												{
													material = renderers[j].sharedMaterials[k];
												}
												if (material)
												{
													if (material.enableInstancing)
													{
														Matrix4x4[] matrices = new Matrix4x4[]
														{
															renderers[j].gameObject.transform.localToWorldMatrix
														};
														this.commandBuffer_0.DrawMeshInstanced(component.sharedMesh, k, material, 0, matrices);
													}
													else
													{
														this.commandBuffer_0.DrawMesh(component.sharedMesh, renderers[j].gameObject.transform.localToWorldMatrix, material, k, 0);
													}
													list.Add(new DistantShadow.Class614
													{
														mesh = component.sharedMesh,
														material = material,
														submeshIdx = k,
														drawTransform = renderers[j].gameObject.transform.localToWorldMatrix
													});
												}
											}
										}
									}
								}
							}
							num--;
							goto IL_2AD;
						}
					}
					goto IL_9C;
				}
				if (list != null)
				{
					this.list_1.AddRange(list);
				}
			}
		}
		return this.list_1.Count;
	}

	// Token: 0x06004753 RID: 18259 RVA: 0x001A723D File Offset: 0x001A543D
	public Matrix4x4 method_2()
	{
		return Matrix4x4.Ortho(-this.GlobalShadowHalfSize, this.GlobalShadowHalfSize, -this.GlobalShadowHalfSize, this.GlobalShadowHalfSize, -this.NearPlane, -this.FarPlane);
	}

	// Token: 0x06004754 RID: 18260 RVA: 0x0038F7A0 File Offset: 0x0038D9A0
	public static List<T> FindObjectsOfTypeAll<T>()
	{
		List<T> list = new List<T>();
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (sceneAt.isLoaded)
			{
				foreach (GameObject gameObject in sceneAt.GetRootGameObjects())
				{
					list.AddRange(gameObject.GetComponentsInChildren<T>(true));
				}
			}
		}
		return list;
	}

	// Token: 0x06004755 RID: 18261 RVA: 0x0038F804 File Offset: 0x0038DA04
	public float method_3(double angleCosSpeed, double angleCos)
	{
		return (float)(-2428668480.0 * angleCosSpeed + 7136641.3 * angleCos - 1821580210.0 * angleCosSpeed * angleCos + 484576146000.0 * angleCosSpeed * angleCosSpeed + 4623877.04 * angleCos * angleCos + 3052001.66);
	}

	// Token: 0x06004756 RID: 18262 RVA: 0x001A726C File Offset: 0x001A546C
	public int method_4()
	{
		if (!(this.ssaa_0 != null))
		{
			return Screen.width;
		}
		return this.ssaa_0.GetInputWidth();
	}

	// Token: 0x06004757 RID: 18263 RVA: 0x001A728D File Offset: 0x001A548D
	public int method_5()
	{
		if (!(this.ssaa_0 != null))
		{
			return Screen.height;
		}
		return this.ssaa_0.GetInputHeight();
	}

	// Token: 0x06004758 RID: 18264 RVA: 0x001A72AE File Offset: 0x001A54AE
	public void method_6(RenderTexture renderTexture)
	{
		renderTexture.Release();
		UnityEngine.Object.DestroyImmediate(renderTexture);
	}

	// Token: 0x06004759 RID: 18265 RVA: 0x0038F860 File Offset: 0x0038DA60
	public RenderTexture method_7(RenderTexture initialRenderTexture, int width, int height, string name, GraphicsFormat format, bool UAV = false, int depth = 0)
	{
		if (initialRenderTexture != null)
		{
			this.method_6(initialRenderTexture);
		}
		RenderTexture renderTexture = new RenderTexture(width, height, depth, format);
		renderTexture.name = name;
		if (UAV)
		{
			if (renderTexture.IsCreated())
			{
				renderTexture.Release();
			}
			renderTexture.enableRandomWrite = UAV;
			renderTexture.Create();
		}
		return renderTexture;
	}

	// Token: 0x0600475A RID: 18266 RVA: 0x0038F8B4 File Offset: 0x0038DAB4
	public RenderTexture method_8(RenderTexture initialRenderTexture, int width, int height, string name, RenderTextureFormat format, bool UAV = false, int depth = 0)
	{
		if (initialRenderTexture != null)
		{
			this.method_6(initialRenderTexture);
		}
		RenderTexture renderTexture = new RenderTexture(width, height, depth, format);
		renderTexture.name = name;
		if (UAV)
		{
			if (renderTexture.IsCreated())
			{
				renderTexture.Release();
			}
			renderTexture.enableRandomWrite = UAV;
			renderTexture.Create();
		}
		return renderTexture;
	}

	// Token: 0x0600475B RID: 18267 RVA: 0x0038F908 File Offset: 0x0038DB08
	public void OnDestroy()
	{
		RenderTexture renderTexture = this.renderTexture_0;
		if (renderTexture != null)
		{
			renderTexture.Release();
		}
		this.renderTexture_0 = null;
		RenderTexture renderTexture2 = this.renderTexture_2;
		if (renderTexture2 != null)
		{
			renderTexture2.Release();
		}
		this.renderTexture_2 = null;
		RenderTexture renderTexture3 = this.renderTexture_6;
		if (renderTexture3 != null)
		{
			renderTexture3.Release();
		}
		this.renderTexture_6 = null;
		RenderTexture renderTexture4 = this.renderTexture_7;
		if (renderTexture4 != null)
		{
			renderTexture4.Release();
		}
		this.renderTexture_7 = null;
		RenderTexture renderTexture5 = this.renderTexture_4;
		if (renderTexture5 != null)
		{
			renderTexture5.Release();
		}
		this.renderTexture_4 = null;
		RenderTexture renderTexture6 = this.renderTexture_1;
		if (renderTexture6 != null)
		{
			renderTexture6.Release();
		}
		this.renderTexture_1 = null;
		RenderTexture renderTexture7 = this.renderTexture_3;
		if (renderTexture7 != null)
		{
			renderTexture7.Release();
		}
		this.renderTexture_3 = null;
		RenderTexture renderTexture8 = this.renderTexture_8;
		if (renderTexture8 != null)
		{
			renderTexture8.Release();
		}
		this.renderTexture_8 = null;
		RenderTexture renderTexture9 = this.renderTexture_9;
		if (renderTexture9 != null)
		{
			renderTexture9.Release();
		}
		this.renderTexture_9 = null;
		RenderTexture renderTexture10 = this.renderTexture_5;
		if (renderTexture10 != null)
		{
			renderTexture10.Release();
		}
		this.renderTexture_5 = null;
		for (int i = 0; i < this.renderTexture_10.Length; i++)
		{
			RenderTexture renderTexture11 = this.renderTexture_10[i];
			if (renderTexture11 != null)
			{
				renderTexture11.Release();
			}
			this.renderTexture_10[i] = null;
		}
		CommandBuffer commandBuffer = this.commandBuffer_0;
		if (commandBuffer != null)
		{
			commandBuffer.Dispose();
		}
		this.commandBuffer_0 = null;
		CommandBuffer commandBuffer2 = this.commandBuffer_1;
		if (commandBuffer2 != null)
		{
			commandBuffer2.Dispose();
		}
		this.commandBuffer_1 = null;
		CommandBuffer commandBuffer3 = this.commandBuffer_2;
		if (commandBuffer3 != null)
		{
			commandBuffer3.Dispose();
		}
		this.commandBuffer_2 = null;
		CommandBuffer commandBuffer4 = this.commandBuffer_3;
		if (commandBuffer4 != null)
		{
			commandBuffer4.Dispose();
		}
		this.commandBuffer_3 = null;
		CommandBuffer commandBuffer5 = this.commandBuffer_4;
		if (commandBuffer5 != null)
		{
			commandBuffer5.Dispose();
		}
		this.commandBuffer_4 = null;
		CommandBuffer commandBuffer6 = this.commandBuffer_5;
		if (commandBuffer6 != null)
		{
			commandBuffer6.Dispose();
		}
		this.commandBuffer_5 = null;
		CommandBuffer commandBuffer7 = this.commandBuffer_6;
		if (commandBuffer7 != null)
		{
			commandBuffer7.Dispose();
		}
		this.commandBuffer_6 = null;
		CommandBuffer commandBuffer8 = this.commandBuffer_7;
		if (commandBuffer8 != null)
		{
			commandBuffer8.Dispose();
		}
		this.commandBuffer_7 = null;
		ComputeBuffer computeBuffer = this.computeBuffer_0;
		if (computeBuffer != null)
		{
			computeBuffer.Dispose();
		}
		this.computeBuffer_0 = null;
	}

	// Token: 0x0600475C RID: 18268 RVA: 0x0038FB0C File Offset: 0x0038DD0C
	public void Update()
	{
		if (!GClass4.IsAvailable)
		{
			return;
		}
		if (!this.MasterCamera.enabled)
		{
			return;
		}
		if (this.ssaa_0 == null)
		{
			this.ssaa_0 = this.MasterCamera.GetComponent<SSAA>();
		}
		if (!this.method_15())
		{
			return;
		}
		if (this.int_25 == 0)
		{
			this.float_6 += Time.deltaTime;
		}
		if (this.computeBuffer_0 == null)
		{
			Vector2[] data = new Vector2[]
			{
				new Vector2(-0.74528f, 0.10120783f),
				new Vector2(-0.34528f, 0.38692212f),
				new Vector2(0.05472f, 0.6726364f),
				new Vector2(0.45472f, 0.95835066f),
				new Vector2(0.85472f, -0.7151187f),
				new Vector2(-0.66528f, -0.4294044f),
				new Vector2(-0.26528f, -0.14369012f),
				new Vector2(0.13472f, 0.14202416f),
				new Vector2(0.53472f, 0.42773843f),
				new Vector2(0.93472f, 0.71345276f),
				new Vector2(-0.96928f, 0.999167f),
				new Vector2(-0.56928f, -0.999881f),
				new Vector2(-0.16928f, -0.7141667f),
				new Vector2(0.23072f, -0.42845243f),
				new Vector2(0.63072f, -0.14273815f),
				new Vector2(-0.88928f, 0.14297614f),
				new Vector2(-0.48928f, 0.42869043f),
				new Vector2(-0.08928f, 0.7144047f),
				new Vector2(0.31072f, -0.95906466f),
				new Vector2(0.71072f, -0.6733504f),
				new Vector2(-0.80928f, -0.3876361f),
				new Vector2(-0.40928f, -0.10192182f),
				new Vector2(-0.00928f, 0.18379247f),
				new Vector2(0.39072f, 0.46950674f),
				new Vector2(0.79072f, 0.755221f)
			};
			int stride = Marshal.SizeOf(typeof(Vector2));
			this.computeBuffer_0 = new ComputeBuffer(25, stride, ComputeBufferType.Default);
			this.computeBuffer_0.SetData(data);
		}
		int num = this.method_4();
		int num2 = this.method_5();
		switch (this.CurrentMaskResolution)
		{
		case DistantShadow.ResolutionState.QUARTER:
			this.int_33 = 4;
			break;
		case DistantShadow.ResolutionState.HALF:
			this.int_33 = 2;
			break;
		case DistantShadow.ResolutionState.FULL:
			this.int_33 = 1;
			break;
		}
		int num3 = num / this.int_33;
		int num4 = num2 / this.int_33;
		if (this.renderTexture_0 == null || num3 != this.renderTexture_0.width || num4 != this.renderTexture_0.height)
		{
			this.renderTexture_0 = this.method_7(this.renderTexture_0, num3, num4, "DSLowResDepth", GraphicsFormat.R32_SFloat, true, 0);
			this.renderTexture_2 = this.method_7(this.renderTexture_2, num3, num4, "DSShadowMaskQuarter", GraphicsFormat.R8_UNorm, true, 0);
			this.renderTexture_6 = this.method_7(this.renderTexture_6, num, num2, "DSShadowMaskFull", GraphicsFormat.R8_UNorm, true, 0);
			this.renderTexture_7 = this.method_7(this.renderTexture_7, num, num2, "DSShadowMaskFullBuf", GraphicsFormat.R8_UNorm, false, 0);
			this.renderTexture_4 = this.method_7(this.renderTexture_4, num, num2, "DSBlurMask", GraphicsFormat.R8_UNorm, true, 0);
		}
		if (this.camera_0 == null)
		{
			this.camera_0 = CameraClass.Instance.OpticCameraManager.Camera;
			if (this.camera_0 != null)
			{
				this.camera_0.AddCommandBuffer(CameraEvent.BeforeGBuffer, this.commandBuffer_5);
				this.camera_0.AddCommandBuffer(CameraEvent.AfterEverything, this.commandBuffer_4);
				this.camera_0.AddCommandBuffer(CameraEvent.BeforeLighting, this.commandBuffer_7);
			}
		}
		if (this.camera_0 != null && this.camera_0.targetTexture != null && (this.renderTexture_1 == null || this.camera_0.targetTexture.width / this.int_33 != this.renderTexture_1.width || this.camera_0.targetTexture.height / this.int_33 != this.renderTexture_1.height))
		{
			this.renderTexture_1 = this.method_7(this.renderTexture_1, this.camera_0.targetTexture.width / this.int_33, this.camera_0.targetTexture.height / this.int_33, "DSLowResDepthOptic", GraphicsFormat.R32_SFloat, true, 0);
			this.renderTexture_3 = this.method_7(this.renderTexture_3, this.camera_0.targetTexture.width / this.int_33, this.camera_0.targetTexture.height / this.int_33, "DSShadowMaskQuarterOptic", GraphicsFormat.R8_UNorm, true, 0);
			this.renderTexture_8 = this.method_7(this.renderTexture_8, this.camera_0.targetTexture.width, this.camera_0.targetTexture.height, "DSShadowMaskFullOptic", GraphicsFormat.R8_UNorm, true, 0);
			this.renderTexture_9 = this.method_7(this.renderTexture_9, this.camera_0.targetTexture.width, this.camera_0.targetTexture.height, "DSShadowMaskFullOpticBuf", GraphicsFormat.R8_UNorm, false, 0);
			this.renderTexture_5 = this.method_7(this.renderTexture_5, this.camera_0.targetTexture.width, this.camera_0.targetTexture.height, "DSBlurMaskOptic", GraphicsFormat.R8_UNorm, true, 0);
		}
		this.method_14();
		while (this.int_34 > this.list_0.Count)
		{
			this.list_0.Add(new DistantShadow.Class613());
		}
		this.method_13();
		bool flag = false;
		if (this.int_30 == 0 && this.int_31 == 0)
		{
			if (this.InvalidateRenderersOnNextUpdate && this.method_1() > 0)
			{
				this.InvalidateRenderersOnNextUpdate = false;
			}
			flag = true;
			this.float_8 = 0f;
			if (this.float_9 > 0f)
			{
				this.float_10 = Time.time - this.float_9;
				DistantShadow.LastTimeToUpdateInfo = this.float_10;
				this.LastTimeToUpdate = this.float_10;
			}
			this.float_9 = Time.time;
			this.int_27 = this.int_28;
			this.int_28 = this.int_29;
			this.int_29 = (this.int_29 + 1) % this.renderTexture_10.Length;
			this.renderTexture_11 = this.renderTexture_10[this.int_29];
			this.method_12(this.int_29);
			this.int_30 = this.list_1.Count;
			ImpostorsRenderer instance = MonoBehaviourSingleton<ImpostorsRenderer>.Instance;
			this.int_31 = ((instance != null) ? instance.ImpostorsToRenderCount : 0);
		}
		int num5 = this.ObjectsPerFrame;
		if (this.int_24 > 0)
		{
			this.float_5 += Time.deltaTime;
			if (this.float_5 > GClass4.Instance.UpdateInterval)
			{
				this.int_24--;
				this.float_5 = 0f;
				num5 = this.int_30;
			}
			else
			{
				num5 = 1;
			}
			this.int_31 = 1;
		}
		DistantShadow.ObjectsToRenderInfo = this.int_30 + this.int_31;
		DistantShadow.ObjectsToRenderPerFrameInfo = num5;
		this.commandBuffer_0.Clear();
		this.commandBuffer_0.SetViewMatrix(this.list_0[this.int_29]._cachedGlobalShadowWorldToView);
		Matrix4x4 cachedGlobalShadowProj = this.list_0[this.int_29]._cachedGlobalShadowProj;
		this.commandBuffer_0.SetProjectionMatrix(cachedGlobalShadowProj);
		this.commandBuffer_0.SetRenderTarget(this.renderTexture_11);
		if (flag)
		{
			this.commandBuffer_0.ClearRenderTarget(true, false, Color.white);
		}
		int num6 = 0;
		while (num6 < num5 && this.int_30 > 0)
		{
			this.int_30--;
			DistantShadow.Class614 @class = this.list_1[this.int_30];
			this.commandBuffer_0.DrawMesh(@class.mesh, @class.drawTransform, @class.material, @class.submeshIdx, 0);
			num6++;
			if (this.int_30 == 0)
			{
				ImpostorsRenderer instance2 = MonoBehaviourSingleton<ImpostorsRenderer>.Instance;
				this.int_31 = ((instance2 != null) ? instance2.ImpostorsToRenderCount : 0);
			}
		}
		if (this.int_30 == 0 && this.int_31 > 0)
		{
			int num7 = num5 - num6;
			if (num7 > 0)
			{
				uint impostorsPerFrame = (uint)((long)num7 * (long)((ulong)this.uint_0));
				ImpostorsRenderer instance3 = MonoBehaviourSingleton<ImpostorsRenderer>.Instance;
				if (instance3 != null)
				{
					instance3.method_12(this.MasterCamera, this.commandBuffer_0, impostorsPerFrame, out this.int_31);
				}
			}
		}
		int num8 = this.int_28;
		int num9 = this.int_27;
		Vector4 vector = new Vector4(1f / (float)this.renderTexture_10[0].width, 1f / (float)this.renderTexture_10[0].height, (float)this.renderTexture_10[0].width, (float)this.renderTexture_10[0].height);
		float y = (QualitySettings.shadowCascades < 4) ? 1f : 0f;
		this.float_8 += Time.smoothDeltaTime;
		float num10 = Mathf.Min(this.BlendTime, Mathf.Max(this.float_10, 0.01f));
		Vector4 vector2 = new Vector4(0.25f, y, this.float_8 / num10, this.list_0[num8]._cachedFarPlane);
		if (this.PreComputeMask)
		{
			if (this.commandBuffer_6 != null && this.DownscaleDepthMaterial != null && this.ComputeShadowMaskMaterial != null && this.UpscaleShadowMaskMaterial != null)
			{
				this.commandBuffer_6.Clear();
				this.method_9(this.commandBuffer_6, num8, num9, vector2, vector, new Rect(0f, 0f, (float)this.renderTexture_0.width, (float)this.renderTexture_0.height), new Rect(0f, 0f, (float)this.renderTexture_6.width, (float)this.renderTexture_6.height), this.CurrentMaskResolution, this.renderTexture_0, this.renderTexture_2, this.renderTexture_4, this.renderTexture_6, this.renderTexture_7);
				if (this.camera_0 != null && this.camera_0.targetTexture != null)
				{
					this.commandBuffer_7.Clear();
					this.method_9(this.commandBuffer_7, num8, num9, vector2, vector, new Rect(0f, 0f, (float)this.renderTexture_1.width, (float)this.renderTexture_1.height), new Rect(0f, 0f, (float)this.renderTexture_8.width, (float)this.renderTexture_8.height), this.CurrentMaskResolution, this.renderTexture_1, this.renderTexture_3, this.renderTexture_5, this.renderTexture_8, this.renderTexture_9);
				}
			}
			if (this.commandBuffer_1 != null)
			{
				this.commandBuffer_1.Clear();
			}
		}
		else if (this.commandBuffer_1 != null)
		{
			this.commandBuffer_1.Clear();
			this.commandBuffer_1.SetGlobalTexture(this.int_32, this.renderTexture_10[num8]);
			this.commandBuffer_1.SetGlobalTexture(DistantShadow.int_0, this.renderTexture_10[num8]);
			this.commandBuffer_1.SetGlobalMatrix(DistantShadow.int_1, this.list_0[num8]._cachedGlobalShadowWorldToScreen);
			this.commandBuffer_1.SetGlobalMatrix(DistantShadow.int_2, this.list_0[num8]._cachedGlobalShadowWorldToView);
			this.commandBuffer_1.SetGlobalMatrix(DistantShadow.int_3, this.list_0[num8]._cachedGlobalShadowProjGPU);
			float x = this.EnableAdaptiveBias ? 1f : 0f;
			float adaptiveBiasK = this.AdaptiveBiasK;
			Vector4 value = new Vector4(x, this.ConstantBias, adaptiveBiasK, this.PCFShift);
			this.commandBuffer_1.SetGlobalVector(DistantShadow.int_4, value);
			if (this.EnableShadowsBlend)
			{
				this.commandBuffer_1.SetGlobalTexture(DistantShadow.int_5, this.renderTexture_10[num9]);
				this.commandBuffer_1.SetGlobalMatrix(DistantShadow.int_6, this.list_0[num9]._cachedGlobalShadowWorldToScreen);
				this.commandBuffer_1.SetGlobalMatrix(DistantShadow.int_7, this.list_0[num9]._cachedGlobalShadowWorldToView);
				this.commandBuffer_1.SetGlobalMatrix(DistantShadow.int_8, this.list_0[num9]._cachedGlobalShadowProjGPU);
			}
			this.commandBuffer_1.SetGlobalVector(DistantShadow.int_9, vector2);
			this.commandBuffer_1.SetGlobalVector(DistantShadow.int_10, vector);
			Vector4 value2 = new Vector4(this.SamplingRotation / 180f, 0f, 0f, 0f);
			this.commandBuffer_1.SetGlobalVector(DistantShadow.int_11, value2);
			this.commandBuffer_1.SetGlobalVector(DistantShadow.int_12, this.list_0[num8]._cachedLightDirection);
			this.commandBuffer_1.SetGlobalVector(DistantShadow.int_13, -GClass4.Instance.LightObject.transform.forward);
		}
		if (GClass4.IsAvailable)
		{
			this.float_2 += Time.deltaTime;
			if (!this.bool_0)
			{
				this.float_1 = GClass4.Instance.LightObject.transform.forward.y;
				this.float_0 = 0f;
				this.bool_0 = true;
			}
			if (this.float_1 != GClass4.Instance.LightObject.transform.forward.y)
			{
				this.float_0 = Mathf.Abs(this.float_1 - GClass4.Instance.LightObject.transform.forward.y) / this.float_2;
				this.float_2 = 0f;
			}
			else if (this.float_2 > GClass4.Instance.UpdateInterval)
			{
				this.float_0 = 0f;
			}
			this.float_1 = GClass4.Instance.LightObject.transform.forward.y;
		}
	}

	// Token: 0x0600475D RID: 18269 RVA: 0x003909CC File Offset: 0x0038EBCC
	public void method_9(CommandBuffer cmdBuf, int targetIdx, int targetIdxOld, Vector4 GlobalShadowProj, Vector4 TextureParams, Rect lowResViewport, Rect fullResViewport, DistantShadow.ResolutionState resState, RenderTexture lowResDepth, RenderTexture lowResShadowMask, RenderTexture blurMask, RenderTexture hiResShadowMask, RenderTexture hiResShadowMaskBuf)
	{
		cmdBuf.SetGlobalTexture(this.int_32, this.renderTexture_10[targetIdx]);
		cmdBuf.SetGlobalTexture(DistantShadow.int_0, this.renderTexture_10[targetIdx]);
		cmdBuf.SetGlobalMatrix(DistantShadow.int_1, this.list_0[targetIdx]._cachedGlobalShadowWorldToScreen);
		cmdBuf.SetGlobalMatrix(DistantShadow.int_2, this.list_0[targetIdx]._cachedGlobalShadowWorldToView);
		cmdBuf.SetGlobalMatrix(DistantShadow.int_3, this.list_0[targetIdx]._cachedGlobalShadowProjGPU);
		float num = this.float_3;
		if (this.bool_1)
		{
			float num2;
			if (this.float_0 != 0f)
			{
				num2 = this.method_3((double)this.float_0, (double)this.float_1);
				num2 = Mathf.Max(num2, 0f);
			}
			num2 = Mathf.Min(num, this.float_3);
			num = Mathf.Lerp(num, num2, this.float_4);
		}
		num *= Mathf.Clamp01(this.float_6 / 10f);
		cmdBuf.SetGlobalFloat(DistantShadow.int_14, num);
		float x = this.EnableAdaptiveBias ? 1f : 0f;
		float adaptiveBiasK = this.AdaptiveBiasK;
		Vector4 value = new Vector4(x, this.ConstantBias, adaptiveBiasK, this.PCFShift);
		cmdBuf.SetGlobalVector(DistantShadow.int_4, value);
		Vector4 value2 = new Vector4((float)this.method_4(), (float)this.method_5(), 1f / (float)this.method_4(), 1f / (float)this.method_5());
		cmdBuf.SetGlobalVector(DistantShadow.int_15, value2);
		if (this.EnableShadowsBlend)
		{
			cmdBuf.SetGlobalTexture(DistantShadow.int_5, this.renderTexture_10[targetIdxOld]);
			cmdBuf.SetGlobalMatrix(DistantShadow.int_6, this.list_0[targetIdxOld]._cachedGlobalShadowWorldToScreen);
			cmdBuf.SetGlobalMatrix(DistantShadow.int_7, this.list_0[targetIdxOld]._cachedGlobalShadowWorldToView);
			cmdBuf.SetGlobalMatrix(DistantShadow.int_8, this.list_0[targetIdxOld]._cachedGlobalShadowProjGPU);
		}
		cmdBuf.SetGlobalVector(DistantShadow.int_9, GlobalShadowProj);
		cmdBuf.SetGlobalVector(DistantShadow.int_10, TextureParams);
		Vector4 value3 = new Vector4(this.SamplingRotation / 180f, 0f, 0f, 0f);
		cmdBuf.SetGlobalVector(DistantShadow.int_11, value3);
		cmdBuf.SetGlobalVector(DistantShadow.int_12, this.list_0[targetIdx]._cachedLightDirection);
		cmdBuf.SetGlobalVector(DistantShadow.int_16, this.list_0[targetIdxOld]._cachedLightDirection);
		if (GClass4.IsAvailable)
		{
			cmdBuf.SetGlobalVector(DistantShadow.int_13, -GClass4.Instance.LightObject.transform.forward);
		}
		if (resState == DistantShadow.ResolutionState.QUARTER || resState == DistantShadow.ResolutionState.HALF)
		{
			cmdBuf.SetRenderTarget(lowResDepth);
			cmdBuf.SetViewport(lowResViewport);
			if (resState == DistantShadow.ResolutionState.QUARTER)
			{
				cmdBuf.EnableShaderKeyword("QUARTER_DEPTH");
			}
			else
			{
				cmdBuf.EnableShaderKeyword("HALF_DEPTH");
			}
			cmdBuf.DrawMesh(this.mesh_0, Matrix4x4.identity, this.DownscaleDepthMaterial);
		}
		if (resState == DistantShadow.ResolutionState.FULL)
		{
			cmdBuf.SetRenderTarget(hiResShadowMask);
			cmdBuf.SetViewport(fullResViewport);
			cmdBuf.DisableShaderKeyword("LOWRES_DEPTH");
		}
		else
		{
			cmdBuf.SetRenderTarget(lowResShadowMask);
			cmdBuf.SetViewport(lowResViewport);
			cmdBuf.SetGlobalTexture(DistantShadow.int_22, lowResDepth);
			cmdBuf.EnableShaderKeyword("LOWRES_DEPTH");
		}
		cmdBuf.SetGlobalBuffer(DistantShadow.int_17, this.computeBuffer_0);
		cmdBuf.DrawMesh(this.mesh_0, Matrix4x4.identity, this.ComputeShadowMaskMaterial, 0, 0);
		if (resState == DistantShadow.ResolutionState.QUARTER || resState == DistantShadow.ResolutionState.HALF)
		{
			cmdBuf.SetGlobalTexture(DistantShadow.int_18, lowResShadowMask);
			if (this.EnableShadowmaskBlur && this.EnableBlurMask && resState == DistantShadow.ResolutionState.QUARTER)
			{
				cmdBuf.SetRenderTarget(blurMask);
				cmdBuf.SetViewport(fullResViewport);
				cmdBuf.DrawMesh(this.mesh_0, Matrix4x4.identity, this.ComputeShadowMaskMaterial, 0, 1);
				cmdBuf.SetGlobalTexture(DistantShadow.int_19, blurMask);
			}
			cmdBuf.SetRenderTarget(hiResShadowMask);
			cmdBuf.SetViewport(fullResViewport);
			if (this.EnableBlurMask)
			{
				cmdBuf.ClearRenderTarget(false, true, Color.white);
			}
			cmdBuf.DrawMesh(this.mesh_0, Matrix4x4.identity, this.UpscaleShadowMaskMaterial);
		}
		if (this.EnableShadowmaskBlur)
		{
			if (this.FixGlowEffect)
			{
				cmdBuf.EnableShaderKeyword(this.string_13);
			}
			cmdBuf.SetRenderTarget(hiResShadowMaskBuf);
			cmdBuf.SetGlobalFloat(DistantShadow.int_23, this.BlurDepthThreshold);
			if (this.EnableBlurMask)
			{
				cmdBuf.ClearRenderTarget(false, true, Color.white);
			}
			if (this.materialPropertyBlock_0 == null)
			{
				this.materialPropertyBlock_0 = new MaterialPropertyBlock();
			}
			this.materialPropertyBlock_0.Clear();
			this.materialPropertyBlock_0.SetTexture(DistantShadow.int_20, hiResShadowMask);
			cmdBuf.DrawMesh(this.mesh_0, Matrix4x4.identity, this.ShadowMaskBlurMaterial, 0, 0, this.materialPropertyBlock_0);
			cmdBuf.SetRenderTarget(hiResShadowMask);
			if (this.EnableBlurMask)
			{
				cmdBuf.ClearRenderTarget(false, true, Color.white);
			}
			if (this.materialPropertyBlock_1 == null)
			{
				this.materialPropertyBlock_1 = new MaterialPropertyBlock();
			}
			this.materialPropertyBlock_1.Clear();
			this.materialPropertyBlock_1.SetTexture(DistantShadow.int_20, hiResShadowMaskBuf);
			cmdBuf.DrawMesh(this.mesh_0, Matrix4x4.identity, this.ShadowMaskBlurMaterial, 0, 1, this.materialPropertyBlock_1);
			cmdBuf.DisableShaderKeyword(this.string_13);
		}
		if (this.PreComputeMask)
		{
			cmdBuf.SetGlobalTexture(DistantShadow.int_21, hiResShadowMask);
		}
	}

	// Token: 0x0600475E RID: 18270 RVA: 0x001A72BC File Offset: 0x001A54BC
	public void WarmupForFrames(int frames)
	{
		this.int_24 = frames;
	}

	// Token: 0x0600475F RID: 18271 RVA: 0x00390F50 File Offset: 0x0038F150
	public void method_10(CommandBuffer cmdBuf, bool opticCamera)
	{
		if (this.EnableShadowsBlend)
		{
			cmdBuf.EnableShaderKeyword(this.string_0);
		}
		else
		{
			cmdBuf.DisableShaderKeyword(this.string_0);
		}
		if (this.EnableAdaptiveBias)
		{
			cmdBuf.EnableShaderKeyword(this.string_1);
		}
		else
		{
			cmdBuf.DisableShaderKeyword(this.string_1);
		}
		if (this.EnableDistantShadowKeyword)
		{
			cmdBuf.EnableShaderKeyword(this.string_2);
		}
		else
		{
			cmdBuf.DisableShaderKeyword(this.string_2);
		}
		if (this.EnableDistantShadowPCF)
		{
			cmdBuf.EnableShaderKeyword(this.string_3);
		}
		else
		{
			cmdBuf.DisableShaderKeyword(this.string_3);
		}
		if (this.EnableMultiviewTiles)
		{
			cmdBuf.EnableShaderKeyword(this.string_4);
		}
		else
		{
			cmdBuf.DisableShaderKeyword(this.string_4);
		}
		if (this.EnablePCFShift)
		{
			cmdBuf.EnableShaderKeyword(this.string_5);
		}
		else
		{
			cmdBuf.DisableShaderKeyword(this.string_5);
		}
		if (this.DisableWind)
		{
			cmdBuf.EnableShaderKeyword(this.string_6);
		}
		else
		{
			cmdBuf.DisableShaderKeyword(this.string_6);
		}
		if (this.PreComputeMask)
		{
			cmdBuf.EnableShaderKeyword(this.string_9);
		}
		else
		{
			cmdBuf.DisableShaderKeyword(this.string_9);
		}
		if (this.EnableParallax && this.int_25 == 0)
		{
			cmdBuf.EnableShaderKeyword(this.string_10);
		}
		else
		{
			cmdBuf.DisableShaderKeyword(this.string_10);
		}
		if (this.UseGaussDistribution)
		{
			cmdBuf.EnableShaderKeyword(this.string_8);
		}
		else
		{
			cmdBuf.DisableShaderKeyword(this.string_8);
		}
		if (this.ReduceBlurSamples)
		{
			cmdBuf.EnableShaderKeyword(this.string_11);
		}
		else
		{
			cmdBuf.DisableShaderKeyword(this.string_11);
		}
		if (opticCamera)
		{
			cmdBuf.EnableShaderKeyword(this.string_7);
		}
		if (this.EnableShadowmaskBlur && this.EnableBlurMask && this.CurrentMaskResolution == DistantShadow.ResolutionState.QUARTER)
		{
			cmdBuf.EnableShaderKeyword(this.string_12);
			return;
		}
		cmdBuf.DisableShaderKeyword(this.string_12);
	}

	// Token: 0x06004760 RID: 18272 RVA: 0x0039111C File Offset: 0x0038F31C
	public void method_11(CommandBuffer cmdBuf)
	{
		cmdBuf.DisableShaderKeyword(this.string_0);
		cmdBuf.DisableShaderKeyword(this.string_1);
		cmdBuf.DisableShaderKeyword(this.string_2);
		cmdBuf.DisableShaderKeyword(this.string_3);
		cmdBuf.DisableShaderKeyword(this.string_4);
		cmdBuf.DisableShaderKeyword(this.string_5);
		cmdBuf.DisableShaderKeyword(this.string_6);
		cmdBuf.DisableShaderKeyword(this.string_9);
		cmdBuf.DisableShaderKeyword(this.string_10);
		cmdBuf.DisableShaderKeyword(this.string_7);
		cmdBuf.DisableShaderKeyword(this.string_12);
		cmdBuf.DisableShaderKeyword(this.string_11);
	}

	// Token: 0x06004761 RID: 18273 RVA: 0x003911BC File Offset: 0x0038F3BC
	public void method_12(int idx)
	{
		if (this.int_24 == 0 && this.int_25 > 0)
		{
			this.int_25--;
		}
		this.list_0[idx]._cachedShadowCameraPosition = base.transform.position;
		this.list_0[idx]._cachedLightDirection = -base.transform.forward;
		Matrix4x4 matrix4x = this.method_2();
		this.list_0[idx]._cachedGlobalShadowWorldToScreen = GL.GetGPUProjectionMatrix(matrix4x, false) * base.transform.worldToLocalMatrix;
		this.list_0[idx]._cachedGlobalShadowWorldToView = base.transform.worldToLocalMatrix;
		this.list_0[idx]._cachedGlobalShadowProjGPU = GL.GetGPUProjectionMatrix(matrix4x, false);
		this.list_0[idx]._cachedGlobalShadowProj = matrix4x;
		this.list_0[idx]._cachedNearPlane = this.NearPlane;
		this.list_0[idx]._cachedFarPlane = this.FarPlane;
		this.list_0[idx]._cachedShadowCameraForward = base.transform.forward;
		this.list_0[idx]._cachedShadowCameraRight = base.transform.right;
		this.list_0[idx]._cachedShadowCameraUp = base.transform.up;
		this.list_0[idx]._buffersDataIsPropagated = false;
	}

	// Token: 0x06004762 RID: 18274 RVA: 0x00391330 File Offset: 0x0038F530
	public void method_13()
	{
		float d = 0f;
		Vector3 position = this.MasterCamera.transform.position;
		Vector3 forward = this.MasterCamera.transform.forward;
		if (GClass4.IsAvailable)
		{
			this.vector3_0 = GClass4.Instance.LightDirectionExtrapolated(this.float_10 * this.LightDirectionExtrapolateFactor);
		}
		base.transform.position = position + this.vector3_0 * this.OffsetTowardsLight + d * forward;
		base.transform.LookAt(base.transform.position - this.vector3_0);
	}

	// Token: 0x06004763 RID: 18275 RVA: 0x003913D8 File Offset: 0x0038F5D8
	public void method_14()
	{
		if (this.renderTexture_10 == null || this.renderTexture_10.Length != this.int_34)
		{
			this.renderTexture_10 = new RenderTexture[this.int_34];
			this.int_27 = 0;
			this.int_28 = 1;
			this.int_29 = 2 % this.int_34;
			this.int_30 = 0;
		}
		for (int i = 0; i < this.int_34; i++)
		{
			if (this.renderTexture_10[i] == null || this.renderTexture_10[i].width != this.ShadowPixelsSize || this.renderTexture_10[i].height != this.ShadowPixelsSize)
			{
				string name = "DSDepthRT_" + i.ToString();
				this.renderTexture_10[i] = this.method_8(this.renderTexture_10[i], this.ShadowPixelsSize, this.ShadowPixelsSize, name, RenderTextureFormat.Depth, false, 16);
				this.int_30 = 0;
			}
		}
	}

	// Token: 0x06004764 RID: 18276 RVA: 0x003914C0 File Offset: 0x0038F6C0
	public bool method_15()
	{
		if (this.MasterCamera == null)
		{
			return false;
		}
		if (this.commandBuffer_0 == null)
		{
			this.commandBuffer_0 = new CommandBuffer();
			this.commandBuffer_0.name = "DistantShadowObjects";
			this.MasterCamera.AddCommandBuffer(CameraEvent.AfterEverything, this.commandBuffer_0);
		}
		if (this.commandBuffer_1 == null)
		{
			this.commandBuffer_1 = new CommandBuffer();
			this.commandBuffer_1.name = "SetupDistantShadow";
			this.MasterCamera.AddCommandBuffer(CameraEvent.BeforeLighting, this.commandBuffer_1);
		}
		if (this.commandBuffer_2 == null)
		{
			this.commandBuffer_2 = new CommandBuffer();
			this.commandBuffer_2.name = "DisableDistantShadowKeywords";
			this.MasterCamera.AddCommandBuffer(CameraEvent.AfterEverything, this.commandBuffer_2);
			this.method_11(this.commandBuffer_2);
		}
		if (this.commandBuffer_3 == null)
		{
			this.commandBuffer_3 = new CommandBuffer();
			this.commandBuffer_3.name = "EnableDistantShadowKeywords";
			this.MasterCamera.AddCommandBuffer(CameraEvent.BeforeGBuffer, this.commandBuffer_3);
		}
		if (this.commandBuffer_6 == null)
		{
			this.commandBuffer_6 = new CommandBuffer();
			this.commandBuffer_6.name = "ComputeDistantShadowMask";
			this.MasterCamera.AddCommandBuffer(CameraEvent.BeforeLighting, this.commandBuffer_6);
			this.commandBuffer_7 = new CommandBuffer();
			this.commandBuffer_7.name = "ComputeOpticDistantShadowMask";
		}
		if (this.commandBuffer_4 == null)
		{
			this.commandBuffer_4 = new CommandBuffer();
			this.commandBuffer_4.name = "DisableDistantShadowOpticKeywords";
			this.method_11(this.commandBuffer_4);
		}
		if (this.commandBuffer_5 == null)
		{
			this.commandBuffer_5 = new CommandBuffer();
			this.commandBuffer_5.name = "EnableDistantShadowOpticKeywords";
		}
		if (this.mesh_0 == null)
		{
			this.mesh_0 = new Mesh();
			Vector3[] array = new Vector3[4];
			array[0] = new Vector3(-1f, -1f, 0f);
			array[1] = new Vector3(-1f, 3f, 0f);
			array[2] = new Vector3(3f, -1f, 0f);
			this.mesh_0.vertices = array;
			Vector2[] array2 = new Vector2[4];
			array2[0] = new Vector2(0f, 0f);
			array2[1] = new Vector2(0f, 2f);
			array2[2] = new Vector2(2f, 0f);
			this.mesh_0.uv = array2;
			int[] array3 = new int[6];
			array3[0] = 0;
			array3[1] = 1;
			array3[2] = 2;
			this.mesh_0.triangles = array3;
		}
		this.commandBuffer_3.Clear();
		this.method_10(this.commandBuffer_3, false);
		this.commandBuffer_5.Clear();
		this.method_10(this.commandBuffer_5, true);
		return true;
	}

	// Token: 0x06004765 RID: 18277 RVA: 0x00391788 File Offset: 0x0038F988
	public void DisableFeature()
	{
		if (this.commandBuffer_0 != null)
		{
			this.commandBuffer_0.Clear();
		}
		if (this.commandBuffer_6 != null)
		{
			this.commandBuffer_6.Clear();
		}
		if (this.commandBuffer_7 != null)
		{
			this.commandBuffer_7.Clear();
		}
		if (this.commandBuffer_1 != null)
		{
			this.commandBuffer_1.Clear();
		}
		if (this.commandBuffer_3 != null)
		{
			this.method_11(this.commandBuffer_3);
		}
		if (this.commandBuffer_5 != null)
		{
			this.method_11(this.commandBuffer_5);
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x06004766 RID: 18278 RVA: 0x001A72C5 File Offset: 0x001A54C5
	public void EnableFeature()
	{
		if (this.EnableDistantShadowKeyword)
		{
			if (this.commandBuffer_3 != null)
			{
				this.method_10(this.commandBuffer_3, false);
			}
			if (this.commandBuffer_5 != null)
			{
				this.method_10(this.commandBuffer_5, true);
			}
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x04003BFC RID: 15356
	private static readonly int int_0 = Shader.PropertyToID("GlobalShadowSampled");

	// Token: 0x04003BFD RID: 15357
	private static readonly int int_1 = Shader.PropertyToID("GlobalShadowWorldToScreen");

	// Token: 0x04003BFE RID: 15358
	private static readonly int int_2 = Shader.PropertyToID("GlobalShadowWorldToView");

	// Token: 0x04003BFF RID: 15359
	private static readonly int int_3 = Shader.PropertyToID("GlobalShadowProjection");

	// Token: 0x04003C00 RID: 15360
	private static readonly int int_4 = Shader.PropertyToID("GlobalShadowSettings");

	// Token: 0x04003C01 RID: 15361
	private static readonly int int_5 = Shader.PropertyToID("GlobalShadowSampled2");

	// Token: 0x04003C02 RID: 15362
	private static readonly int int_6 = Shader.PropertyToID("GlobalShadowWorldToScreen2");

	// Token: 0x04003C03 RID: 15363
	private static readonly int int_7 = Shader.PropertyToID("GlobalShadowWorldToView2");

	// Token: 0x04003C04 RID: 15364
	private static readonly int int_8 = Shader.PropertyToID("GlobalShadowProjection2");

	// Token: 0x04003C05 RID: 15365
	private static readonly int int_9 = Shader.PropertyToID("GlobalShadowProj");

	// Token: 0x04003C06 RID: 15366
	private static readonly int int_10 = Shader.PropertyToID("GlobalShadowTexelSize");

	// Token: 0x04003C07 RID: 15367
	private static readonly int int_11 = Shader.PropertyToID("DebugParams");

	// Token: 0x04003C08 RID: 15368
	private static readonly int int_12 = Shader.PropertyToID("GlobalShadowL0");

	// Token: 0x04003C09 RID: 15369
	private static readonly int int_13 = Shader.PropertyToID("GlobalShadowL1");

	// Token: 0x04003C0A RID: 15370
	private static readonly int int_14 = Shader.PropertyToID("ParallaxSearchMul");

	// Token: 0x04003C0B RID: 15371
	private static readonly int int_15 = Shader.PropertyToID("DepthTexture_TexelSize");

	// Token: 0x04003C0C RID: 15372
	private static readonly int int_16 = Shader.PropertyToID("GlobalShadowL0Old");

	// Token: 0x04003C0D RID: 15373
	private static readonly int int_17 = Shader.PropertyToID("HaltonOffsets");

	// Token: 0x04003C0E RID: 15374
	private static readonly int int_18 = Shader.PropertyToID("ShadowMaskLowRes");

	// Token: 0x04003C0F RID: 15375
	private static readonly int int_19 = Shader.PropertyToID("_BlurMask");

	// Token: 0x04003C10 RID: 15376
	private static readonly int int_20 = Shader.PropertyToID("_MainTex");

	// Token: 0x04003C11 RID: 15377
	private static readonly int int_21 = Shader.PropertyToID("PreComputedGlobalShadow");

	// Token: 0x04003C12 RID: 15378
	private static readonly int int_22 = Shader.PropertyToID("_LowResDepth");

	// Token: 0x04003C13 RID: 15379
	private static readonly int int_23 = Shader.PropertyToID("DSBlurThreshold");

	// Token: 0x04003C14 RID: 15380
	public Camera MasterCamera;

	// Token: 0x04003C15 RID: 15381
	private SSAA ssaa_0;

	// Token: 0x04003C16 RID: 15382
	public bool EnableShadowsBlend = true;

	// Token: 0x04003C17 RID: 15383
	public bool EnableAdaptiveBias;

	// Token: 0x04003C18 RID: 15384
	public float AdaptiveBiasK = 0.0003f;

	// Token: 0x04003C19 RID: 15385
	public float ConstantBias = 0.001f;

	// Token: 0x04003C1A RID: 15386
	public float PCFShift = 0.0003f;

	// Token: 0x04003C1B RID: 15387
	public int ShadowPixelsSize = 4096;

	// Token: 0x04003C1C RID: 15388
	public bool DisableWind = true;

	// Token: 0x04003C1D RID: 15389
	public bool ShouldApplySettings = true;

	// Token: 0x04003C1E RID: 15390
	public float GlobalShadowHalfSize = 500f;

	// Token: 0x04003C1F RID: 15391
	public float OffsetTowardsLight = 100f;

	// Token: 0x04003C20 RID: 15392
	public float BlendTime = 0.5f;

	// Token: 0x04003C21 RID: 15393
	public float LightDirectionExtrapolateFactor = 1.5f;

	// Token: 0x04003C22 RID: 15394
	public float ObjectSizeFilter = 1f;

	// Token: 0x04003C23 RID: 15395
	public bool FixGlowEffect = true;

	// Token: 0x04003C24 RID: 15396
	public bool EnableDistantShadowKeyword = true;

	// Token: 0x04003C25 RID: 15397
	public bool EnableDistantShadowPCF;

	// Token: 0x04003C26 RID: 15398
	public bool EnableMultiviewTiles;

	// Token: 0x04003C27 RID: 15399
	public bool EnablePCFShift;

	// Token: 0x04003C28 RID: 15400
	public bool ReduceBlurSamples = true;

	// Token: 0x04003C29 RID: 15401
	public float BlurDepthThreshold = 1f;

	// Token: 0x04003C2A RID: 15402
	[NonSerialized]
	public bool InvalidateRenderersOnNextUpdate = true;

	// Token: 0x04003C2B RID: 15403
	private float float_0;

	// Token: 0x04003C2C RID: 15404
	private float float_1;

	// Token: 0x04003C2D RID: 15405
	private float float_2;

	// Token: 0x04003C2E RID: 15406
	private bool bool_0;

	// Token: 0x04003C2F RID: 15407
	public bool PreComputeMask;

	// Token: 0x04003C30 RID: 15408
	public bool EnableShadowmaskBlur = true;

	// Token: 0x04003C31 RID: 15409
	public bool EnableBlurMask = true;

	// Token: 0x04003C32 RID: 15410
	public bool EnableParallax;

	// Token: 0x04003C33 RID: 15411
	private float float_3 = 300000f;

	// Token: 0x04003C34 RID: 15412
	private bool bool_1 = true;

	// Token: 0x04003C35 RID: 15413
	[Range(0.01f, 1f)]
	private float float_4 = 0.5f;

	// Token: 0x04003C36 RID: 15414
	public static int ObjectsToRenderInfo = 0;

	// Token: 0x04003C37 RID: 15415
	public static int ObjectsToRenderPerFrameInfo = 0;

	// Token: 0x04003C38 RID: 15416
	public static float LastTimeToUpdateInfo = 0f;

	// Token: 0x04003C39 RID: 15417
	public float LastTimeToUpdate;

	// Token: 0x04003C3A RID: 15418
	private float float_5;

	// Token: 0x04003C3B RID: 15419
	public float NearPlane = 0.1f;

	// Token: 0x04003C3C RID: 15420
	public float FarPlane = 500f;

	// Token: 0x04003C3D RID: 15421
	public int ObjectsPerFrame = 150;

	// Token: 0x04003C3E RID: 15422
	private int int_24 = 2;

	// Token: 0x04003C3F RID: 15423
	private int int_25 = 1;

	// Token: 0x04003C40 RID: 15424
	private float float_6;

	// Token: 0x04003C41 RID: 15425
	private const float float_7 = 10f;

	// Token: 0x04003C42 RID: 15426
	public bool UseGaussDistribution = true;

	// Token: 0x04003C43 RID: 15427
	public float SamplingRotation = 60f;

	// Token: 0x04003C44 RID: 15428
	private uint uint_0 = 100U;

	// Token: 0x04003C45 RID: 15429
	private CommandBuffer commandBuffer_0;

	// Token: 0x04003C46 RID: 15430
	private CommandBuffer commandBuffer_1;

	// Token: 0x04003C47 RID: 15431
	private CommandBuffer commandBuffer_2;

	// Token: 0x04003C48 RID: 15432
	private CommandBuffer commandBuffer_3;

	// Token: 0x04003C49 RID: 15433
	private CommandBuffer commandBuffer_4;

	// Token: 0x04003C4A RID: 15434
	private CommandBuffer commandBuffer_5;

	// Token: 0x04003C4B RID: 15435
	private CommandBuffer commandBuffer_6;

	// Token: 0x04003C4C RID: 15436
	private CommandBuffer commandBuffer_7;

	// Token: 0x04003C4D RID: 15437
	private RenderTexture renderTexture_0;

	// Token: 0x04003C4E RID: 15438
	private RenderTexture renderTexture_1;

	// Token: 0x04003C4F RID: 15439
	private const GraphicsFormat graphicsFormat_0 = GraphicsFormat.R32_SFloat;

	// Token: 0x04003C50 RID: 15440
	private RenderTexture renderTexture_2;

	// Token: 0x04003C51 RID: 15441
	private RenderTexture renderTexture_3;

	// Token: 0x04003C52 RID: 15442
	private RenderTexture renderTexture_4;

	// Token: 0x04003C53 RID: 15443
	private RenderTexture renderTexture_5;

	// Token: 0x04003C54 RID: 15444
	private const GraphicsFormat graphicsFormat_1 = GraphicsFormat.R8_UNorm;

	// Token: 0x04003C55 RID: 15445
	private RenderTexture renderTexture_6;

	// Token: 0x04003C56 RID: 15446
	private RenderTexture renderTexture_7;

	// Token: 0x04003C57 RID: 15447
	private RenderTexture renderTexture_8;

	// Token: 0x04003C58 RID: 15448
	private RenderTexture renderTexture_9;

	// Token: 0x04003C59 RID: 15449
	private const int int_26 = 25;

	// Token: 0x04003C5A RID: 15450
	private ComputeBuffer computeBuffer_0;

	// Token: 0x04003C5B RID: 15451
	private int int_27;

	// Token: 0x04003C5C RID: 15452
	private int int_28 = 1;

	// Token: 0x04003C5D RID: 15453
	private int int_29 = 2;

	// Token: 0x04003C5E RID: 15454
	private float float_8;

	// Token: 0x04003C5F RID: 15455
	private int int_30;

	// Token: 0x04003C60 RID: 15456
	private int int_31;

	// Token: 0x04003C61 RID: 15457
	private string string_0 = "DISTANT_SHADOWS_BLEND";

	// Token: 0x04003C62 RID: 15458
	private string string_1 = "ADAPTIVE_DEPTH_BIAS";

	// Token: 0x04003C63 RID: 15459
	private string string_2 = "ENABLE_DISTANT_SHADOW";

	// Token: 0x04003C64 RID: 15460
	private string string_3 = "ENABLE_DISTANT_SHADOW_PCF";

	// Token: 0x04003C65 RID: 15461
	private string string_4 = "DISTANT_SHADOW_MULTIPROJECTION";

	// Token: 0x04003C66 RID: 15462
	private string string_5 = "ENABLE_PCF_SHIFT";

	// Token: 0x04003C67 RID: 15463
	private string string_6 = "DISABLE_WIND_EFT";

	// Token: 0x04003C68 RID: 15464
	private string string_7 = "RENDER_FOR_SCOPE";

	// Token: 0x04003C69 RID: 15465
	private string string_8 = "USE_GAUSS_DISTRIBUTION";

	// Token: 0x04003C6A RID: 15466
	private string string_9 = "PRECOMPUTE_MASK";

	// Token: 0x04003C6B RID: 15467
	private string string_10 = "ENABLE_PARALLAX";

	// Token: 0x04003C6C RID: 15468
	private string string_11 = "REDUCE_SAMPLES";

	// Token: 0x04003C6D RID: 15469
	private string string_12 = "ENABLE_BLUR_MASK";

	// Token: 0x04003C6E RID: 15470
	private string string_13 = "DISTANT_SHADOW_FIX_GLOW";

	// Token: 0x04003C6F RID: 15471
	private int int_32 = Shader.PropertyToID("GlobalShadow");

	// Token: 0x04003C70 RID: 15472
	private Camera camera_0;

	// Token: 0x04003C71 RID: 15473
	public DistantShadow.ResolutionState CurrentMaskResolution;

	// Token: 0x04003C72 RID: 15474
	private int int_33 = 4;

	// Token: 0x04003C73 RID: 15475
	private List<DistantShadow.Class613> list_0 = new List<DistantShadow.Class613>();

	// Token: 0x04003C74 RID: 15476
	private float float_9;

	// Token: 0x04003C75 RID: 15477
	private float float_10;

	// Token: 0x04003C76 RID: 15478
	private Vector3 vector3_0 = new Vector3(0f, 1f, 0f);

	// Token: 0x04003C77 RID: 15479
	private RenderTexture[] renderTexture_10;

	// Token: 0x04003C78 RID: 15480
	private int int_34 = 3;

	// Token: 0x04003C79 RID: 15481
	private RenderTexture renderTexture_11;

	// Token: 0x04003C7A RID: 15482
	private List<DistantShadow.Class614> list_1 = new List<DistantShadow.Class614>();

	// Token: 0x04003C7B RID: 15483
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x04003C7C RID: 15484
	private MaterialPropertyBlock materialPropertyBlock_1;

	// Token: 0x04003C7D RID: 15485
	public Material DownscaleDepthMaterial;

	// Token: 0x04003C7E RID: 15486
	public Material ComputeShadowMaskMaterial;

	// Token: 0x04003C7F RID: 15487
	public Material UpscaleShadowMaskMaterial;

	// Token: 0x04003C80 RID: 15488
	public Material ShadowMaskBlurMaterial;

	// Token: 0x04003C81 RID: 15489
	private Mesh mesh_0;

	// Token: 0x02002553 RID: 9555
	public enum ResolutionState
	{
		// Token: 0x0400DBF4 RID: 56308
		QUARTER,
		// Token: 0x0400DBF5 RID: 56309
		HALF,
		// Token: 0x0400DBF6 RID: 56310
		FULL
	}

	// Token: 0x02002554 RID: 9556
	public class Class613
	{
		// Token: 0x0400DBF7 RID: 56311
		public Vector3 _cachedLightDirection = new Vector3(0f, -1f, 0f);

		// Token: 0x0400DBF8 RID: 56312
		public Vector3 _cachedShadowCameraPosition = new Vector3(0f, -1f, 0f);

		// Token: 0x0400DBF9 RID: 56313
		public Vector3 _cachedShadowCameraForward = new Vector3(0f, 0f, 0f);

		// Token: 0x0400DBFA RID: 56314
		public Vector3 _cachedShadowCameraRight = new Vector3(0f, 0f, 0f);

		// Token: 0x0400DBFB RID: 56315
		public Vector3 _cachedShadowCameraUp = new Vector3(0f, 0f, 0f);

		// Token: 0x0400DBFC RID: 56316
		public Matrix4x4 _cachedGlobalShadowWorldToScreen = Matrix4x4.identity;

		// Token: 0x0400DBFD RID: 56317
		public Matrix4x4 _cachedGlobalShadowWorldToView = Matrix4x4.identity;

		// Token: 0x0400DBFE RID: 56318
		public Matrix4x4 _cachedGlobalShadowProjGPU = Matrix4x4.identity;

		// Token: 0x0400DBFF RID: 56319
		public Matrix4x4 _cachedGlobalShadowProj = Matrix4x4.identity;

		// Token: 0x0400DC00 RID: 56320
		public float _cachedNearPlane = 1f;

		// Token: 0x0400DC01 RID: 56321
		public float _cachedFarPlane = 1f;

		// Token: 0x0400DC02 RID: 56322
		public bool _buffersDataIsPropagated;

		// Token: 0x0400DC03 RID: 56323
		public Matrix4x4[] _cachedGlobalShadowWorldToScreenData;

		// Token: 0x0400DC04 RID: 56324
		public Matrix4x4[] _cachedGlobalShadowWorldToViewData;

		// Token: 0x0400DC05 RID: 56325
		public Matrix4x4[] _cachedGlobalShadowProjData;

		// Token: 0x0400DC06 RID: 56326
		public Vector4[] _cachedOffsetScaleData;

		// Token: 0x0400DC07 RID: 56327
		public ComputeBuffer _cachedGlobalShadowWorldToScreenBuffer;

		// Token: 0x0400DC08 RID: 56328
		public ComputeBuffer _cachedGlobalShadowWorldToViewBuffer;

		// Token: 0x0400DC09 RID: 56329
		public ComputeBuffer _cachedGlobalShadowProjBuffer;

		// Token: 0x0400DC0A RID: 56330
		public ComputeBuffer _cachedOffsetScaleBuffer;
	}

	// Token: 0x02002555 RID: 9557
	public class Class614
	{
		// Token: 0x0400DC0B RID: 56331
		public Mesh mesh;

		// Token: 0x0400DC0C RID: 56332
		public Material material;

		// Token: 0x0400DC0D RID: 56333
		public int submeshIdx;

		// Token: 0x0400DC0E RID: 56334
		public Matrix4x4 drawTransform;
	}
}
