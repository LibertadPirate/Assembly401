using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using GPUInstancer;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

// Token: 0x02000C60 RID: 3168
public abstract class GClass1274
{
	// Token: 0x060061C9 RID: 25033 RVA: 0x00408858 File Offset: 0x00406A58
	public static void InitializeGPUBuffers<T>(List<T> runtimeDataList) where T : GClass1270
	{
		if (runtimeDataList != null && runtimeDataList.Count != 0)
		{
			for (int i = 0; i < runtimeDataList.Count; i++)
			{
				GClass1274.InitializeGPUBuffer<T>(runtimeDataList[i]);
			}
			return;
		}
	}

	// Token: 0x060061CA RID: 25034 RVA: 0x00408890 File Offset: 0x00406A90
	public static void InitializeGPUBuffer<T>(T runtimeData) where T : GClass1270
	{
		if (runtimeData == null || runtimeData.bufferSize == 0)
		{
			return;
		}
		if (runtimeData.instanceLODs != null && runtimeData.instanceLODs.Count != 0)
		{
			if (GClass1274.dummyHiZTex == null)
			{
				GClass1274.dummyHiZTex = new Texture2D(1, 1);
			}
			if (runtimeData.transformationMatrixVisibilityBuffer == null || runtimeData.transformationMatrixVisibilityBuffer.count != runtimeData.bufferSize)
			{
				ComputeBuffer transformationMatrixVisibilityBuffer = runtimeData.transformationMatrixVisibilityBuffer;
				if (transformationMatrixVisibilityBuffer != null)
				{
					transformationMatrixVisibilityBuffer.Release();
				}
				runtimeData.transformationMatrixVisibilityBuffer = new ComputeBuffer(runtimeData.bufferSize, GClass1262.STRIDE_SIZE_MATRIX4X4);
				if (runtimeData.instanceDataArray != null)
				{
					runtimeData.transformationMatrixVisibilityBuffer.SetData(runtimeData.instanceDataArray);
				}
			}
			if (runtimeData.instanceLODDataBuffer == null || runtimeData.instanceLODDataBuffer.count != runtimeData.bufferSize)
			{
				ComputeBuffer instanceLODDataBuffer = runtimeData.instanceLODDataBuffer;
				if (instanceLODDataBuffer != null)
				{
					instanceLODDataBuffer.Release();
				}
				runtimeData.instanceLODDataBuffer = new ComputeBuffer(runtimeData.bufferSize, GClass1262.STRIDE_SIZE_FLOAT4);
			}
			if (runtimeData.argsBuffer == null)
			{
				int num = 0;
				for (int i = 0; i < runtimeData.instanceLODs.Count; i++)
				{
					for (int j = 0; j < runtimeData.instanceLODs[i].renderers.Count; j++)
					{
						num += runtimeData.instanceLODs[i].renderers[j].mesh.subMeshCount;
					}
				}
				runtimeData.args = new uint[5 * num];
				int argsBufferOffset = 0;
				for (int k = 0; k < runtimeData.instanceLODs.Count; k++)
				{
					for (int l = 0; l < runtimeData.instanceLODs[k].renderers.Count; l++)
					{
						runtimeData.instanceLODs[k].renderers[l].argsBufferOffset = argsBufferOffset;
						for (int m = 0; m < runtimeData.instanceLODs[k].renderers[l].mesh.subMeshCount; m++)
						{
							runtimeData.args[argsBufferOffset++] = runtimeData.instanceLODs[k].renderers[l].mesh.GetIndexCount(m);
							runtimeData.args[argsBufferOffset++] = 0U;
							runtimeData.args[argsBufferOffset++] = runtimeData.instanceLODs[k].renderers[l].mesh.GetIndexStart(m);
							runtimeData.args[argsBufferOffset++] = 0U;
							runtimeData.args[argsBufferOffset++] = 0U;
						}
					}
				}
				if (runtimeData.args.Length != 0)
				{
					runtimeData.argsBuffer = new ComputeBuffer(runtimeData.args.Length, 4, ComputeBufferType.DrawIndirect);
					runtimeData.argsBuffer.SetData(runtimeData.args);
					if (runtimeData.hasShadowCasterBuffer)
					{
						runtimeData.shadowArgs = runtimeData.args.ToArray<uint>();
						ComputeBuffer shadowArgsBuffer = runtimeData.shadowArgsBuffer;
						if (shadowArgsBuffer != null)
						{
							shadowArgsBuffer.Release();
						}
						runtimeData.shadowArgsBuffer = new ComputeBuffer(runtimeData.args.Length, 4, ComputeBufferType.DrawIndirect);
						runtimeData.shadowArgsBuffer.SetData(runtimeData.args);
					}
				}
			}
			GClass1274.SetAppendBuffers<T>(runtimeData);
			runtimeData.InitializeData();
			return;
		}
		Debug.LogError("instance prototype with an empty LOD list detected. There must be at least one LOD defined per instance prototype.");
	}

	// Token: 0x060061CB RID: 25035 RVA: 0x00408CBC File Offset: 0x00406EBC
	public static void SetAppendBuffers<T>(T runtimeData) where T : GClass1270
	{
		GPUIMatrixHandlingType gpuimatrixHandlingType = GClass1274.matrixHandlingType;
		if (gpuimatrixHandlingType == GPUIMatrixHandlingType.MatrixAppend)
		{
			GClass1274.smethod_1<T>(runtimeData);
			return;
		}
		if (gpuimatrixHandlingType != GPUIMatrixHandlingType.CopyToTexture)
		{
			GClass1274.smethod_0<T>(runtimeData);
			return;
		}
		GClass1274.smethod_2<T>(runtimeData);
	}

	// Token: 0x060061CC RID: 25036 RVA: 0x00408CEC File Offset: 0x00406EEC
	public static void smethod_0<T>(T runtimeData) where T : GClass1270
	{
		int num = 0;
		foreach (GClass1271 gclass in runtimeData.instanceLODs)
		{
			if (gclass.transformationMatrixAppendBuffer == null || gclass.transformationMatrixAppendBuffer.count != runtimeData.bufferSize)
			{
				ComputeBuffer transformationMatrixAppendBuffer = gclass.transformationMatrixAppendBuffer;
				if (transformationMatrixAppendBuffer != null)
				{
					transformationMatrixAppendBuffer.Release();
				}
				gclass.transformationMatrixAppendBuffer = new ComputeBuffer(runtimeData.bufferSize, GClass1262.STRIDE_SIZE_INT, ComputeBufferType.Append);
				if (runtimeData.hasShadowCasterBuffer)
				{
					ComputeBuffer shadowAppendBuffer = gclass.shadowAppendBuffer;
					if (shadowAppendBuffer != null)
					{
						shadowAppendBuffer.Release();
					}
					gclass.shadowAppendBuffer = new ComputeBuffer(runtimeData.bufferSize, GClass1262.STRIDE_SIZE_INT, ComputeBufferType.Append);
				}
			}
			foreach (GClass1272 gclass2 in gclass.renderers)
			{
				gclass2.mpb.SetBuffer(GClass1262.GClass1264.TRANSFORMATION_MATRIX_BUFFER, gclass.transformationMatrixAppendBuffer);
				gclass2.mpb.SetBuffer(GClass1262.GClass1264.INSTANCE_DATA_BUFFER, runtimeData.transformationMatrixVisibilityBuffer);
				gclass2.mpb.SetBuffer(GClass1262.GClass1264.INSTANCE_LOD_BUFFER, runtimeData.instanceLODDataBuffer);
				gclass2.mpb.SetMatrix(GClass1262.GClass1264.RENDERER_TRANSFORM_OFFSET, gclass2.transformOffset);
				gclass2.mpb.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_LOD_LEVEL, (float)(runtimeData.prototype.isLODCrossFade ? num : -1));
				if (runtimeData.prototype.isLODCrossFade)
				{
					if (runtimeData.prototype.isLODCrossFadeAnimate)
					{
						gclass2.mpb.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_FADE_LEVEL_MULTIPLIER, 0.01f);
					}
					else
					{
						gclass2.mpb.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_FADE_LEVEL_MULTIPLIER, 1f);
					}
				}
				if (runtimeData.hasShadowCasterBuffer)
				{
					gclass2.shadowMPB.SetBuffer(GClass1262.GClass1264.TRANSFORMATION_MATRIX_BUFFER, gclass.shadowAppendBuffer);
					gclass2.shadowMPB.SetBuffer(GClass1262.GClass1264.INSTANCE_DATA_BUFFER, runtimeData.transformationMatrixVisibilityBuffer);
					gclass2.shadowMPB.SetMatrix(GClass1262.GClass1264.RENDERER_TRANSFORM_OFFSET, gclass2.transformOffset);
					gclass2.shadowMPB.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_LOD_LEVEL, -1f);
				}
			}
			num++;
		}
	}

	// Token: 0x060061CD RID: 25037 RVA: 0x00408F7C File Offset: 0x0040717C
	public static void smethod_1<T>(T runtimeData) where T : GClass1270
	{
		for (int i = 0; i < runtimeData.instanceLODs.Count; i++)
		{
			if (runtimeData.instanceLODs[i].transformationMatrixAppendBuffer == null || runtimeData.instanceLODs[i].transformationMatrixAppendBuffer.count != runtimeData.bufferSize)
			{
				if (runtimeData.instanceLODs[i].transformationMatrixAppendBuffer != null)
				{
					runtimeData.instanceLODs[i].transformationMatrixAppendBuffer.Release();
				}
				runtimeData.instanceLODs[i].transformationMatrixAppendBuffer = new ComputeBuffer(runtimeData.bufferSize, GClass1262.STRIDE_SIZE_MATRIX4X4, ComputeBufferType.Append);
				if (runtimeData.hasShadowCasterBuffer)
				{
					if (runtimeData.instanceLODs[i].shadowAppendBuffer != null)
					{
						runtimeData.instanceLODs[i].shadowAppendBuffer.Release();
					}
					runtimeData.instanceLODs[i].shadowAppendBuffer = new ComputeBuffer(runtimeData.bufferSize, GClass1262.STRIDE_SIZE_MATRIX4X4, ComputeBufferType.Append);
				}
			}
			for (int j = 0; j < runtimeData.instanceLODs[i].renderers.Count; j++)
			{
				runtimeData.instanceLODs[i].renderers[j].mpb.SetBuffer(GClass1262.GClass1264.TRANSFORMATION_MATRIX_BUFFER, runtimeData.instanceLODs[i].transformationMatrixAppendBuffer);
				runtimeData.instanceLODs[i].renderers[j].mpb.SetMatrix(GClass1262.GClass1264.RENDERER_TRANSFORM_OFFSET, runtimeData.instanceLODs[i].renderers[j].transformOffset);
				if (runtimeData.hasShadowCasterBuffer)
				{
					runtimeData.instanceLODs[i].renderers[j].shadowMPB.SetBuffer(GClass1262.GClass1264.TRANSFORMATION_MATRIX_BUFFER, runtimeData.instanceLODs[i].shadowAppendBuffer);
					runtimeData.instanceLODs[i].renderers[j].shadowMPB.SetMatrix(GClass1262.GClass1264.RENDERER_TRANSFORM_OFFSET, runtimeData.instanceLODs[i].renderers[j].transformOffset);
				}
			}
		}
	}

	// Token: 0x060061CE RID: 25038 RVA: 0x00409210 File Offset: 0x00407410
	public static void smethod_2<T>(T runtimeData) where T : GClass1270
	{
		for (int i = 0; i < runtimeData.instanceLODs.Count; i++)
		{
			if (runtimeData.instanceLODs[i].transformationMatrixAppendBuffer == null || runtimeData.instanceLODs[i].transformationMatrixAppendBuffer.count != runtimeData.bufferSize)
			{
				if (runtimeData.instanceLODs[i].transformationMatrixAppendBuffer != null)
				{
					runtimeData.instanceLODs[i].transformationMatrixAppendBuffer.Release();
				}
				runtimeData.instanceLODs[i].transformationMatrixAppendBuffer = new ComputeBuffer(runtimeData.bufferSize, GClass1262.STRIDE_SIZE_INT, ComputeBufferType.Append);
			}
			if (runtimeData.instanceLODs[i].transformationMatrixAppendTexture == null || runtimeData.instanceLODs[i].transformationMatrixAppendTexture.width != runtimeData.bufferSize)
			{
				if (runtimeData.instanceLODs[i].transformationMatrixAppendTexture != null)
				{
					UnityEngine.Object.DestroyImmediate(runtimeData.instanceLODs[i].transformationMatrixAppendTexture);
				}
				int num = Mathf.CeilToInt((float)runtimeData.bufferSize / (float)GClass1262.TEXTURE_MAX_SIZE);
				runtimeData.instanceLODs[i].transformationMatrixAppendTexture = new RenderTexture((num == 1) ? runtimeData.bufferSize : GClass1262.TEXTURE_MAX_SIZE, 4 * num, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
				runtimeData.instanceLODs[i].transformationMatrixAppendTexture.isPowerOfTwo = false;
				runtimeData.instanceLODs[i].transformationMatrixAppendTexture.enableRandomWrite = true;
				runtimeData.instanceLODs[i].transformationMatrixAppendTexture.filterMode = FilterMode.Point;
				runtimeData.instanceLODs[i].transformationMatrixAppendTexture.useMipMap = false;
				runtimeData.instanceLODs[i].transformationMatrixAppendTexture.autoGenerateMips = false;
				runtimeData.instanceLODs[i].transformationMatrixAppendTexture.Create();
			}
			if (runtimeData.hasShadowCasterBuffer)
			{
				if (runtimeData.instanceLODs[i].shadowAppendBuffer != null)
				{
					runtimeData.instanceLODs[i].shadowAppendBuffer.Release();
				}
				runtimeData.instanceLODs[i].shadowAppendBuffer = new ComputeBuffer(runtimeData.bufferSize, GClass1262.STRIDE_SIZE_INT, ComputeBufferType.Append);
				if (runtimeData.instanceLODs[i].shadowAppendTexture != null)
				{
					UnityEngine.Object.Destroy(runtimeData.instanceLODs[i].shadowAppendTexture);
				}
				int num2 = Mathf.CeilToInt((float)runtimeData.bufferSize / (float)GClass1262.TEXTURE_MAX_SIZE);
				runtimeData.instanceLODs[i].shadowAppendTexture = new RenderTexture((num2 == 1) ? runtimeData.bufferSize : GClass1262.TEXTURE_MAX_SIZE, 4 * num2, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
				runtimeData.instanceLODs[i].shadowAppendTexture.isPowerOfTwo = false;
				runtimeData.instanceLODs[i].shadowAppendTexture.enableRandomWrite = true;
				runtimeData.instanceLODs[i].shadowAppendTexture.filterMode = FilterMode.Point;
				runtimeData.instanceLODs[i].shadowAppendTexture.useMipMap = false;
				runtimeData.instanceLODs[i].shadowAppendTexture.autoGenerateMips = false;
				runtimeData.instanceLODs[i].shadowAppendTexture.Create();
			}
			for (int j = 0; j < runtimeData.instanceLODs[i].renderers.Count; j++)
			{
				runtimeData.instanceLODs[i].renderers[j].mpb.SetTexture(GClass1262.GClass1263.TRANSFORMATION_MATRIX_TEXTURE, runtimeData.instanceLODs[i].transformationMatrixAppendTexture);
				runtimeData.instanceLODs[i].renderers[j].mpb.SetMatrix(GClass1262.GClass1264.RENDERER_TRANSFORM_OFFSET, runtimeData.instanceLODs[i].renderers[j].transformOffset);
				runtimeData.instanceLODs[i].renderers[j].mpb.SetFloat(GClass1274.Int_45, (float)runtimeData.bufferSize);
				runtimeData.instanceLODs[i].renderers[j].mpb.SetFloat(GClass1274.Int_46, (float)GClass1262.TEXTURE_MAX_SIZE);
				if (runtimeData.hasShadowCasterBuffer)
				{
					runtimeData.instanceLODs[i].renderers[j].shadowMPB.SetTexture(GClass1262.GClass1263.TRANSFORMATION_MATRIX_TEXTURE, runtimeData.instanceLODs[i].shadowAppendTexture);
					runtimeData.instanceLODs[i].renderers[j].shadowMPB.SetMatrix(GClass1262.GClass1264.RENDERER_TRANSFORM_OFFSET, runtimeData.instanceLODs[i].renderers[j].transformOffset);
					runtimeData.instanceLODs[i].renderers[j].shadowMPB.SetFloat(GClass1274.Int_45, (float)runtimeData.bufferSize);
					runtimeData.instanceLODs[i].renderers[j].shadowMPB.SetFloat(GClass1274.Int_46, (float)GClass1262.TEXTURE_MAX_SIZE);
				}
			}
		}
	}

	// Token: 0x060061CF RID: 25039 RVA: 0x00409820 File Offset: 0x00407A20
	public static void UpdateGPUBuffers<T>(ComputeShader cameraComputeShader, int[] cameraComputeKernelIDs, ComputeShader visibilityComputeShader, int[] instanceVisibilityComputeKernelIDs, List<T> runtimeDataList, GPUInstancerTerrainSettings terrainSetting, GPUInstancerCameraData cameraData, bool isManagerFrustumCulling, bool isManagerOcclusionCulling, bool showRenderedAmount, bool isInitial) where T : GClass1270
	{
		if (runtimeDataList == null)
		{
			return;
		}
		float frustumOffset = 0.6f;
		if (terrainSetting != null)
		{
			frustumOffset = terrainSetting.frustumOffset;
		}
		cameraData.CalculateAngularFrustumOffset(frustumOffset);
		for (int i = 0; i < runtimeDataList.Count; i++)
		{
			GClass1274.UpdateGPUBuffer<T>(cameraComputeShader, cameraComputeKernelIDs, visibilityComputeShader, instanceVisibilityComputeKernelIDs, runtimeDataList[i], terrainSetting, cameraData, isManagerFrustumCulling, isManagerOcclusionCulling, showRenderedAmount, isInitial);
		}
	}

	// Token: 0x060061D0 RID: 25040 RVA: 0x00409884 File Offset: 0x00407A84
	public static void UpdateGPUBuffer<T>(ComputeShader cameraComputeShader, int[] cameraComputeKernelIDs, ComputeShader visibilityComputeShader, int[] instanceVisibilityComputeKernelIDs, T runtimeData, GPUInstancerTerrainSettings terrainSetting, GPUInstancerCameraData cameraData, bool isManagerFrustumCulling, bool isManagerOcclusionCulling, bool showRenderedAmount, bool isInitial) where T : GClass1270
	{
		if (runtimeData == null)
		{
			return;
		}
		if (runtimeData.transformationMatrixVisibilityBuffer != null && runtimeData.bufferSize != 0 && runtimeData.instanceCount != 0)
		{
			bool flag = Singleton<SharedGameSettingsClass>.Instantiated && Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.GrassShadow;
			GClass1274.DispatchCSInstancedCameraCalculation<T>(cameraComputeShader, cameraComputeKernelIDs, runtimeData, terrainSetting, cameraData, isManagerFrustumCulling, isManagerOcclusionCulling, isInitial);
			int count = runtimeData.instanceLODs.Count;
			int instanceVisibilityComputeKernelId = instanceVisibilityComputeKernelIDs[(count > GClass1262.COMPUTE_MAX_LOD_BUFFER) ? (GClass1262.COMPUTE_MAX_LOD_BUFFER - 1) : (count - 1)];
			GClass1274.DispatchCSInstancedVisibilityCalculation<T>(visibilityComputeShader, instanceVisibilityComputeKernelId, runtimeData, false, 0, 0);
			if (runtimeData.hasShadowCasterBuffer && flag)
			{
				GClass1274.DispatchCSInstancedVisibilityCalculation<T>(visibilityComputeShader, instanceVisibilityComputeKernelId, runtimeData, true, 0, 1);
			}
			if (!isInitial && runtimeData.prototype.isLODCrossFade)
			{
				GClass1274.DispatchCSInstancedVisibilityCalculation<T>(visibilityComputeShader, instanceVisibilityComputeKernelId, runtimeData, false, 0, 2);
			}
			if (count > GClass1262.COMPUTE_MAX_LOD_BUFFER)
			{
				instanceVisibilityComputeKernelId = instanceVisibilityComputeKernelIDs[count - GClass1262.COMPUTE_MAX_LOD_BUFFER - 1];
				GClass1274.DispatchCSInstancedVisibilityCalculation<T>(visibilityComputeShader, instanceVisibilityComputeKernelId, runtimeData, false, GClass1262.COMPUTE_MAX_LOD_BUFFER, 0);
				if (runtimeData.hasShadowCasterBuffer && flag)
				{
					GClass1274.DispatchCSInstancedVisibilityCalculation<T>(visibilityComputeShader, instanceVisibilityComputeKernelId, runtimeData, true, GClass1262.COMPUTE_MAX_LOD_BUFFER, 1);
				}
				if (!isInitial && runtimeData.prototype.isLODCrossFade)
				{
					GClass1274.DispatchCSInstancedVisibilityCalculation<T>(visibilityComputeShader, instanceVisibilityComputeKernelId, runtimeData, false, GClass1262.COMPUTE_MAX_LOD_BUFFER, 2);
				}
			}
			for (int i = 0; i < count; i++)
			{
				GClass1271 gclass = runtimeData.instanceLODs[i];
				for (int j = 0; j < gclass.renderers.Count; j++)
				{
					GClass1272 gclass2 = gclass.renderers[j];
					for (int k = 0; k < gclass2.mesh.subMeshCount; k++)
					{
						int dstOffsetBytes = gclass2.argsBufferOffset * GClass1262.STRIDE_SIZE_INT + k * GClass1262.STRIDE_SIZE_INT * 5 + GClass1262.STRIDE_SIZE_INT;
						ComputeBuffer.CopyCount(gclass.transformationMatrixAppendBuffer, runtimeData.argsBuffer, dstOffsetBytes);
						if (runtimeData.hasShadowCasterBuffer && flag)
						{
							ComputeBuffer.CopyCount(gclass.shadowAppendBuffer, runtimeData.shadowArgsBuffer, dstOffsetBytes);
						}
					}
				}
			}
			if (showRenderedAmount && runtimeData.argsBuffer != null && runtimeData.args != null && runtimeData.args.Length != 0)
			{
				runtimeData.argsBuffer.GetData(runtimeData.args);
				if (runtimeData.hasShadowCasterBuffer)
				{
					runtimeData.shadowArgsBuffer.GetData(runtimeData.shadowArgs);
				}
			}
			return;
		}
		if (showRenderedAmount && runtimeData.args != null)
		{
			for (int l = 0; l < runtimeData.instanceLODs.Count; l++)
			{
				runtimeData.args[runtimeData.instanceLODs[l].argsBufferOffset + 1] = 0U;
				if (runtimeData.hasShadowCasterBuffer && runtimeData.shadowArgs != null)
				{
					runtimeData.shadowArgs[runtimeData.instanceLODs[l].argsBufferOffset + 1] = 0U;
				}
			}
		}
	}

	// Token: 0x060061D1 RID: 25041 RVA: 0x00409BDC File Offset: 0x00407DDC
	public static void DispatchCSInstancedCameraCalculation<T>(ComputeShader cameraComputeShader, int[] cameraComputeKernelIDs, T runtimeData, GPUInstancerTerrainSettings terrainSettings, GPUInstancerCameraData cameraData, bool isManagerFrustumCulling, bool isManagerOcclusionCulling, bool isInitial) where T : GClass1270
	{
		bool flag = false;
		if (terrainSettings == null)
		{
			flag = cameraData.IsOptic;
		}
		int count = runtimeData.instanceLODs.Count;
		int kernelIndex = cameraComputeKernelIDs[(isInitial || !runtimeData.prototype.isLODCrossFade) ? 0 : 1];
		cameraComputeShader.SetBuffer(kernelIndex, GClass1262.GClass1264.INSTANCE_LOD_BUFFER, runtimeData.instanceLODDataBuffer);
		cameraComputeShader.SetBuffer(kernelIndex, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, runtimeData.transformationMatrixVisibilityBuffer);
		cameraComputeShader.SetFloats(GClass1262.GClass1264.BUFFER_PARAMETER_MVP_MATRIX, cameraData.mvpMatrixFloats);
		cameraComputeShader.SetVector(GClass1262.GClass1264.BUFFER_PARAMETER_BOUNDS_CENTER, runtimeData.instanceBounds.center);
		cameraComputeShader.SetVector(GClass1262.GClass1264.BUFFER_PARAMETER_BOUNDS_EXTENTS, runtimeData.instanceBounds.extents);
		cameraComputeShader.SetBool(GClass1262.GClass1264.BUFFER_PARAMETER_FRUSTUM_CULL_SWITCH, isManagerFrustumCulling && runtimeData.prototype.isFrustumCulling);
		cameraComputeShader.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_MIN_VIEW_DISTANCE, flag ? runtimeData.prototype.minDistanceOptic : runtimeData.prototype.minDistance);
		cameraComputeShader.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_MAX_VIEW_DISTANCE, flag ? runtimeData.prototype.maxDistanceOptic : runtimeData.prototype.maxDistance);
		cameraComputeShader.SetVector(GClass1262.GClass1264.BUFFER_PARAMETER_CAMERA_POSITION, cameraData.cameraPosition);
		cameraComputeShader.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_OCCLUSION_OFFSET, runtimeData.prototype.occlusionOffset);
		cameraComputeShader.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_OCCLUSION_ACCURACY, runtimeData.prototype.occlusionAccuracy);
		cameraComputeShader.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_MIN_CULLING_DISTANCE, runtimeData.prototype.isShadowCasting ? runtimeData.prototype.shadowDistance : runtimeData.prototype.minCullingDistance);
		cameraComputeShader.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_BUFFER_SIZE, runtimeData.instanceCount);
		cameraComputeShader.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_FRUSTUM_OFFSET, cameraData.LastAngularFrustumOffset);
		float val = -1f;
		if (runtimeData.hasShadowCasterBuffer)
		{
			runtimeData.prototype.shadowDistance = (runtimeData.prototype.useCustomShadowDistance ? runtimeData.prototype.shadowDistance : QualitySettings.shadowDistance);
			val = runtimeData.prototype.shadowDistance;
			cameraComputeShader.SetFloats(GClass1262.GClass1264.BUFFER_PARAMETER_SHADOW_LOD_MAP, runtimeData.prototype.shadowLODMap);
			cameraComputeShader.SetBool(GClass1262.GClass1264.BUFFER_PARAMETER_CULL_SHADOW, runtimeData.prototype.cullShadows);
		}
		cameraComputeShader.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_SHADOW_DISTANCE, val);
		cameraComputeShader.SetFloats(GClass1262.GClass1264.BUFFER_PARAMETER_LOD_SIZES, runtimeData.lodSizes);
		cameraComputeShader.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_LOD_COUNT, count);
		cameraComputeShader.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_HALF_ANGLE, cameraData.halfAngle);
		if (!isInitial && runtimeData.prototype.isLODCrossFade)
		{
			cameraComputeShader.SetBool(GClass1262.GClass1264.BUFFER_PARAMETER_ANIMATE_CROSS_FADE, runtimeData.prototype.isLODCrossFadeAnimate);
			if (runtimeData.prototype.isLODCrossFadeAnimate)
			{
				cameraComputeShader.SetFloat(GClass1262.GClass1264.BUFFER_PARAMETER_DELTA_TIME, GPUInstancerManager.timeSinceLastDrawCall);
			}
		}
		if (isManagerOcclusionCulling && cameraData.hasOcclusionGenerator)
		{
			cameraComputeShader.SetBool(GClass1262.GClass1264.BUFFER_PARAMETER_OCCLUSION_CULL_SWITCH, runtimeData.prototype.isOcclusionCulling);
			if (cameraData.hiZOcclusionGenerator.isVREnabled && GClass1262.gpuiSettings.testBothEyesForVROcclusion)
			{
				cameraComputeShader.SetFloats(GClass1262.GClass1264.BUFFER_PARAMETER_MVP_MATRIX2, cameraData.mvpMatrix2Floats);
			}
			cameraComputeShader.SetTexture(kernelIndex, GClass1262.GClass1264.BUFFER_PARAMETER_HIERARCHICAL_Z_TEXTURE_MAP, cameraData.hiZOcclusionGenerator.hiZDepthTexture);
			cameraComputeShader.SetVector(GClass1262.GClass1264.BUFFER_PARAMETER_HIERARCHICAL_Z_TEXTURE_SIZE, cameraData.hiZOcclusionGenerator.hiZTextureSize);
		}
		else
		{
			cameraComputeShader.SetBool(GClass1262.GClass1264.BUFFER_PARAMETER_OCCLUSION_CULL_SWITCH, false);
			cameraComputeShader.SetTexture(kernelIndex, GClass1262.GClass1264.BUFFER_PARAMETER_HIERARCHICAL_Z_TEXTURE_MAP, GClass1274.dummyHiZTex);
		}
		cameraComputeShader.Dispatch(kernelIndex, Mathf.CeilToInt((float)runtimeData.instanceCount / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
	}

	// Token: 0x060061D2 RID: 25042 RVA: 0x00409FD4 File Offset: 0x004081D4
	public static void DispatchCSInstancedVisibilityCalculation<T>(ComputeShader visibilityComputeShader, int instanceVisibilityComputeKernelId, T runtimeData, bool isShadow, int lodShift, int lodAppendIndex) where T : GClass1270
	{
		int count = runtimeData.instanceLODs.Count;
		visibilityComputeShader.SetBuffer(instanceVisibilityComputeKernelId, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, runtimeData.transformationMatrixVisibilityBuffer);
		visibilityComputeShader.SetBuffer(instanceVisibilityComputeKernelId, GClass1262.GClass1264.INSTANCE_LOD_BUFFER, runtimeData.instanceLODDataBuffer);
		int num = 0;
		while (num < count - lodShift && num < GClass1262.COMPUTE_MAX_LOD_BUFFER)
		{
			GClass1271 gclass = runtimeData.instanceLODs[num + lodShift];
			if (isShadow)
			{
				gclass.shadowAppendBuffer.SetCounterValue(0U);
				visibilityComputeShader.SetBuffer(instanceVisibilityComputeKernelId, GClass1262.GClass1264.TRANSFORMATION_MATRIX_APPEND_BUFFERS[num], gclass.shadowAppendBuffer);
			}
			else
			{
				if (lodAppendIndex == 0)
				{
					gclass.transformationMatrixAppendBuffer.SetCounterValue(0U);
				}
				visibilityComputeShader.SetBuffer(instanceVisibilityComputeKernelId, GClass1262.GClass1264.TRANSFORMATION_MATRIX_APPEND_BUFFERS[num], gclass.transformationMatrixAppendBuffer);
			}
			num++;
		}
		visibilityComputeShader.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_BUFFER_SIZE, runtimeData.instanceCount);
		visibilityComputeShader.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_LOD_SHIFT, lodShift);
		visibilityComputeShader.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_LOD_APPEND_INDEX, lodAppendIndex);
		visibilityComputeShader.Dispatch(instanceVisibilityComputeKernelId, Mathf.CeilToInt((float)runtimeData.instanceCount / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
	}

	// Token: 0x060061D3 RID: 25043 RVA: 0x0040A0E8 File Offset: 0x004082E8
	public static void DrawPrePass<T>(CommandBuffer motionVectorsCb, List<T> runtimeDataList, Bounds instancingBounds, GPUInstancerCameraData cameraData, bool generateMotionVectors, int layerMask = -1) where T : GClass1270
	{
		if (runtimeDataList != null && motionVectorsCb != null)
		{
			for (int i = 0; i < runtimeDataList.Count; i++)
			{
				T t = runtimeDataList[i];
				T t2 = t;
				if (((t2 != null) ? t2.transformationMatrixVisibilityBuffer : null) != null && t.bufferSize != 0 && t.instanceCount != 0)
				{
					for (int j = 0; j < t.instanceLODs.Count; j++)
					{
						GClass1271 gclass = t.instanceLODs[j];
						for (int k = 0; k < gclass.renderers.Count; k++)
						{
							GClass1272 gclass2 = gclass.renderers[k];
							if (GClass1274.IsInLayer(layerMask, gclass2.layer))
							{
								for (int l = 0; l < gclass2.materials.Count; l++)
								{
									Material material = gclass2.materials[l];
									int num = material.FindPass(generateMotionVectors ? "MotionVectors" : "DepthPrePass");
									if (num >= 0)
									{
										int num2 = Math.Min(l, gclass2.mesh.subMeshCount - 1);
										int argsOffset = (gclass2.argsBufferOffset + 5 * num2) * GClass1262.STRIDE_SIZE_INT;
										motionVectorsCb.DrawMeshInstancedIndirect(gclass2.mesh, num2, material, num, t.argsBuffer, argsOffset, gclass2.mpb);
									}
								}
							}
						}
					}
				}
			}
			return;
		}
	}

	// Token: 0x060061D4 RID: 25044 RVA: 0x0040A274 File Offset: 0x00408474
	public static void GPUIDrawMeshInstancedIndirect<T>(List<T> runtimeDataList, Bounds instancingBounds, GPUInstancerCameraData cameraData, int layerMask = -1) where T : GClass1270
	{
		if (runtimeDataList == null)
		{
			return;
		}
		bool flag = Singleton<SharedGameSettingsClass>.Instantiated && Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.GrassShadow;
		Camera mainCamera = cameraData.mainCamera;
		for (int i = 0; i < runtimeDataList.Count; i++)
		{
			T t = runtimeDataList[i];
			T t2 = t;
			if (((t2 != null) ? t2.transformationMatrixVisibilityBuffer : null) != null && t.bufferSize != 0 && t.instanceCount != 0)
			{
				for (int j = 0; j < t.instanceLODs.Count; j++)
				{
					GClass1271 gclass = t.instanceLODs[j];
					for (int k = 0; k < gclass.renderers.Count; k++)
					{
						GClass1272 gclass2 = gclass.renderers[k];
						if (GClass1274.IsInLayer(layerMask, gclass2.layer))
						{
							for (int l = 0; l < gclass2.materials.Count; l++)
							{
								Material material = gclass2.materials[l];
								int num = Math.Min(l, gclass2.mesh.subMeshCount - 1);
								int argsOffset = (gclass2.argsBufferOffset + 5 * num) * GClass1262.STRIDE_SIZE_INT;
								Graphics.DrawMeshInstancedIndirect(gclass2.mesh, num, material, instancingBounds, t.argsBuffer, argsOffset, gclass2.mpb, ShadowCastingMode.Off, true, gclass2.layer, mainCamera, LightProbeUsage.BlendProbes);
								if (t.hasShadowCasterBuffer && t.prototype.isShadowCasting && gclass2.castShadows && flag)
								{
									Graphics.DrawMeshInstancedIndirect(gclass2.mesh, num, t.prototype.useOriginalShaderForShadow ? material : t.shadowCasterMaterial, instancingBounds, t.shadowArgsBuffer, argsOffset, gclass2.shadowMPB, ShadowCastingMode.ShadowsOnly, false, gclass2.layer, mainCamera, LightProbeUsage.BlendProbes);
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x060061D5 RID: 25045 RVA: 0x0040A490 File Offset: 0x00408690
	public static void DispatchBufferToTexture<T>(List<T> runtimeDataList, ComputeShader bufferToTextureComputeShader, int bufferToTextureComputeKernelID) where T : GClass1270
	{
		if (runtimeDataList == null)
		{
			return;
		}
		foreach (T t in runtimeDataList)
		{
			if (t != null && t.args != null && t.transformationMatrixVisibilityBuffer != null && t.bufferSize != 0)
			{
				for (int i = 0; i < t.instanceLODs.Count; i++)
				{
					bufferToTextureComputeShader.SetBuffer(bufferToTextureComputeKernelID, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, t.transformationMatrixVisibilityBuffer);
					bufferToTextureComputeShader.SetBuffer(bufferToTextureComputeKernelID, GClass1262.GClass1264.TRANSFORMATION_MATRIX_BUFFER, t.instanceLODs[i].transformationMatrixAppendBuffer);
					bufferToTextureComputeShader.SetTexture(bufferToTextureComputeKernelID, GClass1262.GClass1263.TRANSFORMATION_MATRIX_TEXTURE, t.instanceLODs[i].transformationMatrixAppendTexture);
					bufferToTextureComputeShader.SetBuffer(bufferToTextureComputeKernelID, "argsBuffer", t.argsBuffer);
					bufferToTextureComputeShader.SetInt("argsBufferIndex", t.instanceLODs[i].argsBufferOffset + 1);
					bufferToTextureComputeShader.SetInt("maxTextureSize", GClass1262.TEXTURE_MAX_SIZE);
					bufferToTextureComputeShader.Dispatch(bufferToTextureComputeKernelID, Mathf.CeilToInt((float)t.bufferSize / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
					if (t.hasShadowCasterBuffer)
					{
						bufferToTextureComputeShader.SetBuffer(bufferToTextureComputeKernelID, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, t.transformationMatrixVisibilityBuffer);
						bufferToTextureComputeShader.SetBuffer(bufferToTextureComputeKernelID, GClass1262.GClass1264.TRANSFORMATION_MATRIX_BUFFER, t.instanceLODs[i].shadowAppendBuffer);
						bufferToTextureComputeShader.SetTexture(bufferToTextureComputeKernelID, GClass1262.GClass1263.TRANSFORMATION_MATRIX_TEXTURE, t.instanceLODs[i].shadowAppendTexture);
						bufferToTextureComputeShader.SetBuffer(bufferToTextureComputeKernelID, "argsBuffer", t.argsBuffer);
						bufferToTextureComputeShader.SetInt("argsBufferIndex", t.instanceLODs[i].argsBufferOffset + 1);
						bufferToTextureComputeShader.SetInt("maxTextureSize", GClass1262.TEXTURE_MAX_SIZE);
						bufferToTextureComputeShader.Dispatch(bufferToTextureComputeKernelID, Mathf.CeilToInt((float)t.bufferSize / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
					}
				}
			}
		}
	}

	// Token: 0x060061D6 RID: 25046 RVA: 0x001B955B File Offset: 0x001B775B
	public static bool IsInLayer(int layerMask, int layer)
	{
		return layerMask == (layerMask | 1 << layer);
	}

	// Token: 0x060061D7 RID: 25047 RVA: 0x0040A6E4 File Offset: 0x004088E4
	public static void ReleaseInstanceBuffers<T>(List<T> runtimeDataList) where T : GClass1270
	{
		if (runtimeDataList == null)
		{
			return;
		}
		for (int i = 0; i < runtimeDataList.Count; i++)
		{
			GClass1274.ReleaseInstanceBuffers<T>(runtimeDataList[i]);
		}
	}

	// Token: 0x060061D8 RID: 25048 RVA: 0x0040A714 File Offset: 0x00408914
	public static void ReleaseInstanceBuffers<T>(T runtimeData) where T : GClass1270
	{
		if (runtimeData == null)
		{
			return;
		}
		if (runtimeData.instanceLODs != null)
		{
			for (int i = 0; i < runtimeData.instanceLODs.Count; i++)
			{
				if (runtimeData.instanceLODs[i].transformationMatrixAppendBuffer != null)
				{
					runtimeData.instanceLODs[i].transformationMatrixAppendBuffer.Release();
				}
				runtimeData.instanceLODs[i].transformationMatrixAppendBuffer = null;
				if (runtimeData.instanceLODs[i].transformationMatrixAppendTexture != null)
				{
					UnityEngine.Object.DestroyImmediate(runtimeData.instanceLODs[i].transformationMatrixAppendTexture);
				}
				runtimeData.instanceLODs[i].transformationMatrixAppendTexture = null;
				if (runtimeData.instanceLODs[i].shadowAppendTexture != null)
				{
					UnityEngine.Object.DestroyImmediate(runtimeData.instanceLODs[i].shadowAppendTexture);
				}
				runtimeData.instanceLODs[i].shadowAppendTexture = null;
				ComputeBuffer shadowAppendBuffer = runtimeData.instanceLODs[i].shadowAppendBuffer;
				if (shadowAppendBuffer != null)
				{
					shadowAppendBuffer.Release();
				}
				runtimeData.instanceLODs[i].shadowAppendBuffer = null;
			}
		}
		ComputeBuffer instanceLODDataBuffer = runtimeData.instanceLODDataBuffer;
		if (instanceLODDataBuffer != null)
		{
			instanceLODDataBuffer.Release();
		}
		runtimeData.instanceLODDataBuffer = null;
		ComputeBuffer transformationMatrixVisibilityBuffer = runtimeData.transformationMatrixVisibilityBuffer;
		if (transformationMatrixVisibilityBuffer != null)
		{
			transformationMatrixVisibilityBuffer.Release();
		}
		runtimeData.transformationMatrixVisibilityBuffer = null;
		ComputeBuffer argsBuffer = runtimeData.argsBuffer;
		if (argsBuffer != null)
		{
			argsBuffer.Release();
		}
		runtimeData.argsBuffer = null;
		ComputeBuffer shadowArgsBuffer = runtimeData.shadowArgsBuffer;
		if (shadowArgsBuffer != null)
		{
			shadowArgsBuffer.Release();
		}
		runtimeData.shadowArgsBuffer = null;
		runtimeData.ReleaseBuffers();
	}

	// Token: 0x060061D9 RID: 25049 RVA: 0x0040A910 File Offset: 0x00408B10
	public static void ReleaseSPBuffers(GClass1273<GClass1258> spData)
	{
		if (spData != null && spData.activeCellList != null)
		{
			for (int i = 0; i < spData.activeCellList.Count; i++)
			{
				GClass1274.ReleaseSPCell(spData.activeCellList[i]);
			}
			return;
		}
	}

	// Token: 0x060061DA RID: 25050 RVA: 0x0040A950 File Offset: 0x00408B50
	public static void ReleaseSPCell(GClass1258 spCell)
	{
		if (spCell != null && spCell is GClass1259)
		{
			GClass1259 gclass = (GClass1259)spCell;
			if (gclass.detailInstanceBuffers != null)
			{
				foreach (ComputeBuffer computeBuffer in gclass.detailInstanceBuffers.Values)
				{
					if (computeBuffer != null)
					{
						computeBuffer.Release();
					}
				}
				gclass.detailInstanceBuffers = null;
			}
		}
	}

	// Token: 0x060061DB RID: 25051 RVA: 0x0040A9CC File Offset: 0x00408BCC
	public static void ClearInstanceData<T>(List<T> runtimeDataList) where T : GClass1270
	{
		if (runtimeDataList == null)
		{
			return;
		}
		for (int i = 0; i < runtimeDataList.Count; i++)
		{
			runtimeDataList[i].instanceDataArray = null;
		}
	}

	// Token: 0x060061DC RID: 25052 RVA: 0x001B9568 File Offset: 0x001B7768
	public static void SetDetailInstancePrototypes(GPUInstancerDetailManager detailManager, List<GPUInstancerPrototype> detailInstancePrototypes, DetailPrototype[] detailPrototypes, int quadCount, GPUInstancerTerrainSettings terrainSettings, bool forceNew, Terrain terrain)
	{
	}

	// Token: 0x060061DD RID: 25053 RVA: 0x0040AA00 File Offset: 0x00408C00
	public static void AddDetailInstancePrototypeFromTerrainPrototype(GPUInstancerDetailManager detailManager, List<GPUInstancerPrototype> detailInstancePrototypes, DetailPrototype terrainDetailPrototype, int detailIndex, int quadCount, GPUInstancerTerrainSettings terrainSettings, GameObject replacementPrefab = null, Terrain terrain = null)
	{
		if (replacementPrefab == null && terrainDetailPrototype.prototype != null)
		{
			replacementPrefab = terrainDetailPrototype.prototype;
			while (replacementPrefab.transform.parent != null)
			{
				replacementPrefab = replacementPrefab.transform.parent.gameObject;
			}
		}
		GPUInstancerDetailPrototype gpuinstancerDetailPrototype = ScriptableObject.CreateInstance<GPUInstancerDetailPrototype>();
		gpuinstancerDetailPrototype.prototypeIndex = detailIndex;
		gpuinstancerDetailPrototype.detailRenderMode = terrainDetailPrototype.renderMode;
		gpuinstancerDetailPrototype.usePrototypeMesh = terrainDetailPrototype.usePrototypeMesh;
		gpuinstancerDetailPrototype.prefabObject = replacementPrefab;
		gpuinstancerDetailPrototype.prototypeTexture = terrainDetailPrototype.prototypeTexture;
		gpuinstancerDetailPrototype.useCrossQuads = (quadCount > 1 && !terrainDetailPrototype.usePrototypeMesh);
		gpuinstancerDetailPrototype.quadCount = quadCount;
		gpuinstancerDetailPrototype.useVertexFit = !terrainDetailPrototype.usePrototypeMesh;
		gpuinstancerDetailPrototype.useTerrainNormal = (!terrainDetailPrototype.usePrototypeMesh && gpuinstancerDetailPrototype.useTerrainNormal);
		gpuinstancerDetailPrototype.detailHealthyColor = terrainDetailPrototype.healthyColor;
		gpuinstancerDetailPrototype.detailDryColor = terrainDetailPrototype.dryColor;
		gpuinstancerDetailPrototype.noiseSpread = terrainDetailPrototype.noiseSpread;
		gpuinstancerDetailPrototype.detailScale = new Vector4(terrainDetailPrototype.minWidth, terrainDetailPrototype.maxWidth, terrainDetailPrototype.minHeight, terrainDetailPrototype.maxHeight);
		gpuinstancerDetailPrototype.windWaveTintColor = terrainSettings.wavingGrassTint;
		string text = ((terrainDetailPrototype.prototype != null) ? GClass1274.GetAssetGUID(terrainDetailPrototype.prototype) : GClass1274.GetAssetGUID(terrainDetailPrototype.prototypeTexture)).Substring(0, 6);
		gpuinstancerDetailPrototype.name = string.Concat(new string[]
		{
			"Detail_",
			detailIndex.ToString(),
			"_",
			(terrainDetailPrototype.prototype != null) ? terrainDetailPrototype.prototype.name : terrainDetailPrototype.prototypeTexture.name,
			"_",
			text
		});
		gpuinstancerDetailPrototype.maxDistance = terrainSettings.maxDetailDistance;
		gpuinstancerDetailPrototype.detailDensity = terrainSettings.detailDensity;
		gpuinstancerDetailPrototype.isBillboardDisabled = !terrainDetailPrototype.usePrototypeMesh;
		gpuinstancerDetailPrototype.windWavesOn = (!terrainDetailPrototype.usePrototypeMesh && gpuinstancerDetailPrototype.windWavesOn);
		if (replacementPrefab != null)
		{
			GClass1274.DetermineTreePrototypeType(gpuinstancerDetailPrototype);
		}
		if (gpuinstancerDetailPrototype.treeType != GPUInstancerTreeType.None || GClass1262.gpuiSettings.isLWRP || GClass1262.gpuiSettings.isHDRP)
		{
			gpuinstancerDetailPrototype.useOriginalShaderForShadow = true;
		}
		gpuinstancerDetailPrototype.isShadowCasting = (GClass1262.gpuiSettings.DEFAULT_GRASS_SHADOW_DISTANCE > 0f && !terrainDetailPrototype.usePrototypeMesh && !detailManager.IsOptic);
		gpuinstancerDetailPrototype.useCustomShadowDistance = gpuinstancerDetailPrototype.isShadowCasting;
		gpuinstancerDetailPrototype.shadowDistance = GClass1262.gpuiSettings.DEFAULT_GRASS_SHADOW_DISTANCE;
		gpuinstancerDetailPrototype.cullShadows = true;
		if (!GClass1262.gpuiSettings.disableAutoGenerateBillboards && GClass1274.IsBillboardGeneratedByDefault(gpuinstancerDetailPrototype))
		{
			gpuinstancerDetailPrototype.isLODCrossFade = true;
			gpuinstancerDetailPrototype.useGeneratedBillboard = true;
			if (gpuinstancerDetailPrototype.billboard == null)
			{
				gpuinstancerDetailPrototype.billboard = new GPUInstancerBillboard();
			}
			GClass1274.GeneratePrototypeBillboard(gpuinstancerDetailPrototype, GClass1262.gpuiSettings);
		}
		GClass1274.AddObjectToAsset(terrainSettings, gpuinstancerDetailPrototype);
		detailInstancePrototypes.Add(gpuinstancerDetailPrototype);
		if (terrainDetailPrototype.usePrototypeMesh)
		{
			GClass1274.GenerateInstancedShadersForGameObject(gpuinstancerDetailPrototype);
			return;
		}
		if (!GClass1262.gpuiSettings.isLWRP)
		{
			GClass1262.gpuiSettings.AddShaderVariantToCollection(GClass1262.SHADER_GPUI_FOLIAGE, null);
			return;
		}
		if (Shader.Find(GClass1262.SHADER_GPUI_FOLIAGE_LWRP) == null)
		{
			GClass1274.ImportFoliageLWRPShader();
			return;
		}
		GClass1262.gpuiSettings.AddShaderVariantToCollection(GClass1262.SHADER_GPUI_FOLIAGE_LWRP, null);
	}

	// Token: 0x060061DE RID: 25054 RVA: 0x001B956A File Offset: 0x001B776A
	public static void ImportFoliageLWRPShader()
	{
	}

	// Token: 0x060061DF RID: 25055 RVA: 0x001B956C File Offset: 0x001B776C
	public static void ImportFoliageLWRPShaderPopup()
	{
	}

	// Token: 0x060061E0 RID: 25056 RVA: 0x001B956E File Offset: 0x001B776E
	public static void OnFoliageLWRPShaderImportCompleted(string foliageShaderPackageName)
	{
	}

	// Token: 0x060061E1 RID: 25057 RVA: 0x0040AD28 File Offset: 0x00408F28
	public static void AddDetailInstanceRuntimeDataToList(Terrain terrain, List<GClass1270> runtimeDataList, List<GPUInstancerPrototype> detailPrototypes, GPUInstancerTerrainSettings terrainSettings, int detailLayer)
	{
		foreach (GPUInstancerPrototype gpuinstancerPrototype in detailPrototypes)
		{
			if (!(gpuinstancerPrototype == null))
			{
				GClass1270 gclass = new GClass1270(gpuinstancerPrototype);
				GPUInstancerDetailPrototype gpuinstancerDetailPrototype = (GPUInstancerDetailPrototype)gpuinstancerPrototype;
				if (gpuinstancerDetailPrototype.usePrototypeMesh)
				{
					if (!gclass.CreateRenderersFromGameObject(gpuinstancerPrototype))
					{
						continue;
					}
					GClass1274.AddBillboardToRuntimeData(gclass);
					if (gpuinstancerDetailPrototype.treeType == GPUInstancerTreeType.SpeedTree || gpuinstancerDetailPrototype.treeType == GPUInstancerTreeType.SpeedTree8 || gpuinstancerDetailPrototype.treeType == GPUInstancerTreeType.TreeCreatorTree)
					{
						GPUInstancerManager.AddTreeProxy(gpuinstancerDetailPrototype, gclass);
					}
					MeshRenderer meshRenderer = gpuinstancerPrototype.prefabObject.GetComponentsInChildren<MeshRenderer>().FirstOrDefault(new Func<MeshRenderer, bool>(GClass1274.Class879.class879_0.method_0));
					Material material = (meshRenderer != null) ? meshRenderer.sharedMaterial : null;
					if (!material)
					{
						goto IL_BF8;
					}
					if (gpuinstancerPrototype.isShadowCasting)
					{
						gclass.hasShadowCasterBuffer = true;
						if (!gpuinstancerPrototype.useOriginalShaderForShadow)
						{
							gclass.shadowCasterMaterial = material;
						}
					}
					using (List<GClass1271>.Enumerator enumerator2 = gclass.instanceLODs.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							GClass1271 gclass2 = enumerator2.Current;
							foreach (GClass1272 gclass3 in gclass2.renderers)
							{
								gclass3.mpb.SetTexture(GClass1274.Int_0, terrainSettings.GetHealthyDryNoiseTexture(gpuinstancerDetailPrototype));
								gclass3.mpb.SetFloat(GClass1274.Int_1, gpuinstancerDetailPrototype.noiseSpread);
								gclass3.mpb.SetTexture(GClass1274.Int_2, terrainSettings.windWaveNormalTexture);
								gclass3.mpb.SetTexture(GClass1274.Int_4, terrain.terrainData.heightmapTexture);
								gclass3.mpb.SetInt(GClass1274.Int_5, terrain.terrainData.heightmapResolution);
								gclass3.mpb.SetVector(GClass1274.Int_6, terrain.transform.position);
								gclass3.mpb.SetVector(GClass1274.Int_7, terrain.terrainData.size);
								gclass3.mpb.SetTexture(GClass1274.Int_8, terrain.normalmapTexture);
								gclass3.mpb.SetFloat(GClass1274.Int_9, gpuinstancerDetailPrototype.gradientNormalHeight);
								if (gpuinstancerDetailPrototype.bumpMap)
								{
									gclass3.mpb.SetTexture(GClass1274.Int_10, gpuinstancerDetailPrototype.bumpMap);
								}
								gclass3.mpb.SetTexture(GClass1274.Int_11, gpuinstancerDetailPrototype.CreateTextureArray(terrain.terrainData.alphamapTextures));
								gclass3.mpb.SetFloatArray(GClass1274.Int_12, gpuinstancerDetailPrototype.CreateAlphaMaskArray());
								if (terrainSettings.densityMapArray && terrainSettings.densityMapArray != null)
								{
									gclass3.mpb.SetTexture(GClass1274.Int_13, terrainSettings.densityMapArray);
									gclass3.mpb.SetInt(GClass1274.Int_14, gpuinstancerDetailPrototype.densityMapIndex);
									gclass3.mpb.SetVector(GClass1274.Int_15, gpuinstancerDetailPrototype.densityChanelMask * gpuinstancerDetailPrototype.densityFadeFactor);
									gclass3.mpb.SetVector(GClass1274.Int_16, gpuinstancerDetailPrototype.densityMinMax);
								}
								gclass3.mpb.SetVector(GClass1274.Int_17, new Vector4(gpuinstancerDetailPrototype.maxDistance - 5f, gpuinstancerDetailPrototype.maxDistance, gpuinstancerDetailPrototype.shadowDistance - 5f, gpuinstancerDetailPrototype.shadowDistance));
								material.DisableKeyword("_VERTEXFIT_ON");
								if (gpuinstancerDetailPrototype.useVertexFit)
								{
									material.EnableKeyword("_VERTEXFIT_ON");
								}
								material.DisableKeyword("_UseTerrainNormal_ON");
								if (gpuinstancerDetailPrototype.useTerrainNormal)
								{
									material.EnableKeyword("_UseTerrainNormal_ON");
								}
								material.DisableKeyword("_UseAlphaMask_ON");
								if (gpuinstancerDetailPrototype.useAlphaMask)
								{
									material.EnableKeyword("_UseAlphaMask_ON");
								}
								material.DisableKeyword("_UseDensityMask_ON");
								if (gpuinstancerDetailPrototype.useDensityMask && terrainSettings.densityMapArray != null)
								{
									material.EnableKeyword("_UseDensityMask_ON");
								}
							}
						}
						goto IL_BF8;
					}
				}
				Material material2;
				if (gpuinstancerDetailPrototype.useCustomMaterialForTextureDetail && gpuinstancerDetailPrototype.textureDetailCustomMaterial != null)
				{
					material2 = GClass1262.gpuiSettings.shaderBindings.GetInstancedMaterial(gpuinstancerDetailPrototype.textureDetailCustomMaterial, null);
					material2.name = "InstancedMaterial_" + gpuinstancerDetailPrototype.prototypeTexture.name;
					if (gpuinstancerPrototype.isShadowCasting)
					{
						gclass.hasShadowCasterBuffer = true;
						if (!gpuinstancerPrototype.useOriginalShaderForShadow)
						{
							gclass.shadowCasterMaterial = material2;
						}
					}
					material2.SetFloat(GClass1274.Int_1, gpuinstancerDetailPrototype.noiseSpread);
					material2.SetFloat(GClass1274.Int_18, gpuinstancerDetailPrototype.ambientOcclusion);
					material2.SetFloat(GClass1274.Int_19, gpuinstancerDetailPrototype.gradientPower);
					material2.SetColor(GClass1274.Int_20, gpuinstancerDetailPrototype.windWaveTintColor);
					material2.SetFloat(GClass1274.Int_21, gpuinstancerDetailPrototype.windIdleSway);
					material2.SetFloat(GClass1274.Int_22, gpuinstancerDetailPrototype.windWavesOn ? 1f : 0f);
					material2.SetFloat(GClass1274.Int_24, gpuinstancerDetailPrototype.windWaveTint);
					material2.SetFloat(GClass1274.Int_25, gpuinstancerDetailPrototype.windWaveSway);
					material2.DisableKeyword("_BILLBOARDFACECAMPOS_ON");
					if (gpuinstancerDetailPrototype.billboardFaceCamPos)
					{
						material2.EnableKeyword("_BILLBOARDFACECAMPOS_ON");
					}
					material2.DisableKeyword("_VERTEXFIT_ON");
					if (gpuinstancerDetailPrototype.useVertexFit)
					{
						material2.EnableKeyword("_VERTEXFIT_ON");
					}
					material2.DisableKeyword("_UseTerrainNormal_ON");
					if (gpuinstancerDetailPrototype.useTerrainNormal)
					{
						material2.EnableKeyword("_UseTerrainNormal_ON");
					}
					material2.DisableKeyword("_UseAlphaMask_ON");
					if (gpuinstancerDetailPrototype.useAlphaMask)
					{
						material2.EnableKeyword("_UseAlphaMask_ON");
					}
					material2.DisableKeyword("_UseDensityMask_ON");
					if (gpuinstancerDetailPrototype.useDensityMask)
					{
						material2.EnableKeyword("_UseDensityMask_ON");
					}
					material2.SetTexture(GClass1274.Int_4, terrain.terrainData.heightmapTexture);
					material2.SetInt(GClass1274.Int_5, terrain.terrainData.heightmapResolution);
					material2.SetVector(GClass1274.Int_6, terrain.transform.position);
					material2.SetVector(GClass1274.Int_7, terrain.terrainData.size);
					material2.SetTexture(GClass1274.Int_8, terrain.normalmapTexture);
					material2.SetFloat(GClass1274.Int_9, gpuinstancerDetailPrototype.gradientNormalHeight);
					material2.SetVector(GClass1274.Int_17, new Vector4(gpuinstancerDetailPrototype.maxDistance - 5f, gpuinstancerDetailPrototype.maxDistance, gpuinstancerDetailPrototype.shadowDistance - 5f, gpuinstancerDetailPrototype.shadowDistance));
					if (gpuinstancerDetailPrototype.bumpMap)
					{
						material2.SetTexture(GClass1274.Int_10, gpuinstancerDetailPrototype.bumpMap);
					}
					if (gpuinstancerDetailPrototype.useAlphaMask)
					{
						material2.SetTexture(GClass1274.Int_11, gpuinstancerDetailPrototype.CreateTextureArray(terrain.terrainData.alphamapTextures));
						material2.SetFloatArray(GClass1274.Int_12, gpuinstancerDetailPrototype.CreateAlphaMaskArray());
					}
					if (gpuinstancerDetailPrototype.useDensityMask && terrainSettings.densityMapArray != null)
					{
						material2.SetTexture(GClass1274.Int_13, terrainSettings.densityMapArray);
						material2.SetInt(GClass1274.Int_14, gpuinstancerDetailPrototype.densityMapIndex);
						material2.SetVector(GClass1274.Int_15, gpuinstancerDetailPrototype.densityChanelMask * gpuinstancerDetailPrototype.densityFadeFactor);
						material2.SetVector(GClass1274.Int_16, gpuinstancerDetailPrototype.densityMinMax);
					}
					gclass.AddLodAndRenderer(GClass1274.CreateCrossQuadsMeshForDetailGrass(1f, 1f, gpuinstancerDetailPrototype.prototypeTexture.name, gpuinstancerDetailPrototype.quadCount), new List<Material>
					{
						material2
					}, new MaterialPropertyBlock(), true, 0f, new MaterialPropertyBlock(), false, detailLayer);
					runtimeDataList.Add(gclass);
					continue;
				}
				material2 = new Material(Shader.Find(GClass1262.gpuiSettings.isLWRP ? GClass1262.SHADER_GPUI_FOLIAGE_LWRP : GClass1262.SHADER_GPUI_FOLIAGE));
				if (gpuinstancerPrototype.isShadowCasting)
				{
					gclass.hasShadowCasterBuffer = true;
					if (!gpuinstancerPrototype.useOriginalShaderForShadow)
					{
						gclass.shadowCasterMaterial = material2;
					}
				}
				material2.SetTexture(GClass1274.Int_0, terrainSettings.GetHealthyDryNoiseTexture(gpuinstancerDetailPrototype));
				material2.SetTexture(GClass1274.Int_2, terrainSettings.windWaveNormalTexture);
				material2.SetFloat(GClass1274.Int_26, gpuinstancerDetailPrototype.useCrossQuads ? 0f : (gpuinstancerDetailPrototype.isBillboard ? 1f : 0f));
				material2.DisableKeyword("_BILLBOARDFACECAMPOS_ON");
				if (gpuinstancerDetailPrototype.billboardFaceCamPos)
				{
					material2.EnableKeyword("_BILLBOARDFACECAMPOS_ON");
				}
				material2.DisableKeyword("_VERTEXFIT_ON");
				if (gpuinstancerDetailPrototype.useVertexFit)
				{
					material2.EnableKeyword("_VERTEXFIT_ON");
				}
				material2.DisableKeyword("_UseTerrainNormal_ON");
				if (gpuinstancerDetailPrototype.useTerrainNormal)
				{
					material2.EnableKeyword("_UseTerrainNormal_ON");
				}
				material2.DisableKeyword("_UseAlphaMask_ON");
				if (gpuinstancerDetailPrototype.useAlphaMask)
				{
					material2.EnableKeyword("_UseAlphaMask_ON");
				}
				material2.DisableKeyword("_UseDensityMask_ON");
				if (gpuinstancerDetailPrototype.useDensityMask && terrainSettings.densityMapArray != null)
				{
					material2.EnableKeyword("_UseDensityMask_ON");
				}
				material2.SetTexture(GClass1274.Int_27, gpuinstancerDetailPrototype.prototypeTexture);
				material2.SetColor(GClass1274.Int_28, gpuinstancerDetailPrototype.detailHealthyColor);
				material2.SetColor(GClass1274.Int_29, gpuinstancerDetailPrototype.detailDryColor);
				material2.SetFloat(GClass1274.Int_1, gpuinstancerDetailPrototype.noiseSpread);
				material2.SetFloat(GClass1274.Int_18, gpuinstancerDetailPrototype.ambientOcclusion);
				material2.SetFloat(GClass1274.Int_19, gpuinstancerDetailPrototype.gradientPower);
				material2.SetColor(GClass1274.Int_20, gpuinstancerDetailPrototype.windWaveTintColor);
				material2.SetFloat(GClass1274.Int_21, gpuinstancerDetailPrototype.windIdleSway);
				material2.SetFloat(GClass1274.Int_22, gpuinstancerDetailPrototype.windWavesOn ? 1f : 0f);
				material2.SetFloat(GClass1274.Int_24, gpuinstancerDetailPrototype.windWaveTint);
				material2.SetFloat(GClass1274.Int_25, gpuinstancerDetailPrototype.windWaveSway);
				material2.SetTexture(GClass1274.Int_4, terrain.terrainData.heightmapTexture);
				material2.SetInt(GClass1274.Int_5, terrain.terrainData.heightmapResolution);
				material2.SetVector(GClass1274.Int_6, terrain.transform.position);
				material2.SetVector(GClass1274.Int_7, terrain.terrainData.size);
				material2.SetTexture(GClass1274.Int_8, terrain.normalmapTexture);
				material2.SetFloat(GClass1274.Int_9, gpuinstancerDetailPrototype.gradientNormalHeight);
				material2.SetVector(GClass1274.Int_17, new Vector4(gpuinstancerDetailPrototype.maxDistance - 5f, gpuinstancerDetailPrototype.maxDistance, gpuinstancerDetailPrototype.shadowDistance - 5f, gpuinstancerDetailPrototype.shadowDistance));
				if (gpuinstancerDetailPrototype.bumpMap)
				{
					material2.SetTexture(GClass1274.Int_10, gpuinstancerDetailPrototype.bumpMap);
				}
				if (gpuinstancerDetailPrototype.useAlphaMask)
				{
					material2.SetTexture(GClass1274.Int_11, gpuinstancerDetailPrototype.CreateTextureArray(terrain.terrainData.alphamapTextures));
					material2.SetFloatArray(GClass1274.Int_12, gpuinstancerDetailPrototype.CreateAlphaMaskArray());
				}
				if (gpuinstancerDetailPrototype.useDensityMask)
				{
					material2.SetTexture(GClass1274.Int_13, terrainSettings.densityMapArray);
					material2.SetInt(GClass1274.Int_14, gpuinstancerDetailPrototype.densityMapIndex);
					material2.SetVector(GClass1274.Int_15, gpuinstancerDetailPrototype.densityChanelMask * gpuinstancerDetailPrototype.densityFadeFactor);
					material2.SetVector(GClass1274.Int_16, gpuinstancerDetailPrototype.densityMinMax);
				}
				material2.name = "InstancedMaterial_" + gpuinstancerDetailPrototype.prototypeTexture.name;
				gclass.AddLodAndRenderer(GClass1274.CreateCrossQuadsMeshForDetailGrass(1f, 1f, gpuinstancerDetailPrototype.prototypeTexture.name, gpuinstancerDetailPrototype.useCrossQuads ? gpuinstancerDetailPrototype.quadCount : 1), new List<Material>
				{
					material2
				}, new MaterialPropertyBlock(), true, gpuinstancerDetailPrototype.useCrossQuads ? GClass1274.GetDistanceRelativeHeight(gpuinstancerDetailPrototype) : 0f, new MaterialPropertyBlock(), false, detailLayer);
				if (gpuinstancerDetailPrototype.useCrossQuads)
				{
					Material material3 = material2;
					material3.SetFloat(GClass1274.Int_26, 0f);
					material3.DisableKeyword("_BILLBOARDFACECAMPOS_ON");
					if (gpuinstancerDetailPrototype.billboardFaceCamPos)
					{
						material3.EnableKeyword("_BILLBOARDFACECAMPOS_ON");
					}
					if (gpuinstancerDetailPrototype.billboardDistanceDebug)
					{
						material3.SetColor(GClass1274.Int_28, gpuinstancerDetailPrototype.billboardDistanceDebugColor);
						material3.SetColor(GClass1274.Int_29, gpuinstancerDetailPrototype.billboardDistanceDebugColor);
					}
					if (gpuinstancerPrototype.isShadowCasting)
					{
						gclass.hasShadowCasterBuffer = true;
						if (!gpuinstancerPrototype.useOriginalShaderForShadow)
						{
							gclass.shadowCasterMaterial = material3;
						}
					}
				}
				IL_BF8:
				runtimeDataList.Add(gclass);
			}
		}
	}

	// Token: 0x060061E2 RID: 25058 RVA: 0x0040B99C File Offset: 0x00409B9C
	public static void UpdateDetailInstanceRuntimeDataList(Terrain terrain, List<GClass1270> runtimeDataList, GPUInstancerTerrainSettings terrainSettings, bool updateMeshes = false, int detailLayer = 0)
	{
		foreach (GClass1270 gclass in runtimeDataList)
		{
			GPUInstancerDetailPrototype gpuinstancerDetailPrototype = (GPUInstancerDetailPrototype)gclass.prototype;
			if (gclass.shadowCasterMaterial)
			{
				gclass.shadowCasterMaterial.SetVector(GClass1274.Int_17, new Vector4(gpuinstancerDetailPrototype.maxDistance - 5f, gpuinstancerDetailPrototype.maxDistance, gpuinstancerDetailPrototype.shadowDistance - 5f, gpuinstancerDetailPrototype.shadowDistance));
			}
			if (gpuinstancerDetailPrototype.usePrototypeMesh)
			{
				MeshRenderer meshRenderer = gpuinstancerDetailPrototype.prefabObject.GetComponentsInChildren<MeshRenderer>().FirstOrDefault(new Func<MeshRenderer, bool>(GClass1274.Class879.class879_0.method_1));
				if (!((meshRenderer != null) ? meshRenderer.sharedMaterial : null))
				{
					continue;
				}
				using (List<GClass1271>.Enumerator enumerator2 = gclass.instanceLODs.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						GClass1271 gclass2 = enumerator2.Current;
						foreach (GClass1272 gclass3 in gclass2.renderers)
						{
							gclass3.mpb.SetTexture(GClass1274.Int_0, terrainSettings.GetHealthyDryNoiseTexture(gpuinstancerDetailPrototype));
							gclass3.mpb.SetFloat(GClass1274.Int_1, gpuinstancerDetailPrototype.noiseSpread);
							gclass3.mpb.SetTexture(GClass1274.Int_2, terrainSettings.windWaveNormalTexture);
							gclass3.mpb.SetTexture(GClass1274.Int_4, terrain.terrainData.heightmapTexture);
							gclass3.mpb.SetInt(GClass1274.Int_5, terrain.terrainData.heightmapResolution);
							gclass3.mpb.SetVector(GClass1274.Int_6, terrain.transform.position);
							gclass3.mpb.SetVector(GClass1274.Int_7, terrain.terrainData.size);
							gclass3.mpb.SetTexture(GClass1274.Int_8, terrain.normalmapTexture);
							gclass3.mpb.SetFloat(GClass1274.Int_9, gpuinstancerDetailPrototype.gradientNormalHeight);
							gclass3.mpb.SetVector(GClass1274.Int_17, new Vector4(gpuinstancerDetailPrototype.maxDistance - 5f, gpuinstancerDetailPrototype.maxDistance, gpuinstancerDetailPrototype.shadowDistance - 5f, gpuinstancerDetailPrototype.shadowDistance));
							if (gpuinstancerDetailPrototype.bumpMap)
							{
								gclass3.mpb.SetTexture(GClass1274.Int_10, gpuinstancerDetailPrototype.bumpMap);
							}
							if (gpuinstancerDetailPrototype.useAlphaMask)
							{
								gclass3.mpb.SetTexture(GClass1274.Int_11, gpuinstancerDetailPrototype.CreateTextureArray(terrain.terrainData.alphamapTextures));
								gclass3.mpb.SetFloatArray(GClass1274.Int_12, gpuinstancerDetailPrototype.CreateAlphaMaskArray());
							}
							if (gpuinstancerDetailPrototype.useDensityMask && terrainSettings.densityMapArray != null)
							{
								gclass3.mpb.SetTexture(GClass1274.Int_13, terrainSettings.densityMapArray);
								gclass3.mpb.SetInt(GClass1274.Int_14, gpuinstancerDetailPrototype.densityMapIndex);
								gclass3.mpb.SetVector(GClass1274.Int_15, gpuinstancerDetailPrototype.densityChanelMask * gpuinstancerDetailPrototype.densityFadeFactor);
								gclass3.mpb.SetVector(GClass1274.Int_16, gpuinstancerDetailPrototype.densityMinMax);
							}
							Material material = gclass3.materials.First<Material>();
							material.DisableKeyword("_VERTEXFIT_ON");
							if (gpuinstancerDetailPrototype.useVertexFit)
							{
								material.EnableKeyword("_VERTEXFIT_ON");
							}
							material.DisableKeyword("_UseTerrainNormal_ON");
							if (gpuinstancerDetailPrototype.useTerrainNormal)
							{
								material.EnableKeyword("_UseTerrainNormal_ON");
							}
							material.DisableKeyword("_UseAlphaMask_ON");
							if (gpuinstancerDetailPrototype.useAlphaMask)
							{
								material.EnableKeyword("_UseAlphaMask_ON");
							}
							material.DisableKeyword("_UseDensityMask_ON");
							if (gpuinstancerDetailPrototype.useDensityMask && terrainSettings.densityMapArray != null)
							{
								material.EnableKeyword("_UseDensityMask_ON");
							}
						}
					}
					continue;
				}
			}
			if (!gpuinstancerDetailPrototype.useCustomMaterialForTextureDetail || (gpuinstancerDetailPrototype.useCustomMaterialForTextureDetail && gpuinstancerDetailPrototype.textureDetailCustomMaterial != null))
			{
				if (updateMeshes)
				{
					if (gpuinstancerDetailPrototype.useCrossQuads)
					{
						GClass1271 gclass4 = gclass.instanceLODs[gclass.instanceLODs.Count - 1];
						ComputeBuffer transformationMatrixAppendBuffer = gclass.instanceLODs[0].transformationMatrixAppendBuffer;
						if (transformationMatrixAppendBuffer != null)
						{
							transformationMatrixAppendBuffer.Release();
						}
						gclass.instanceLODs[0].transformationMatrixAppendBuffer = null;
						gclass.instanceLODs.Clear();
						gclass.AddLodAndRenderer(GClass1274.CreateCrossQuadsMeshForDetailGrass(1f, 1f, gpuinstancerDetailPrototype.prototypeTexture.name, gpuinstancerDetailPrototype.quadCount), new List<Material>
						{
							gclass4.renderers[0].materials[0]
						}, new MaterialPropertyBlock(), true, 1f, new MaterialPropertyBlock(), false, detailLayer);
						gclass.instanceLODs.Add(gclass4);
						gclass.lodSizes[1] = 0f;
						ComputeBuffer argsBuffer = gclass.argsBuffer;
						if (argsBuffer != null)
						{
							argsBuffer.Release();
						}
						gclass.argsBuffer = null;
						GClass1274.InitializeGPUBuffer<GClass1270>(gclass);
					}
					else if (gclass.instanceLODs.Count == 2)
					{
						ComputeBuffer transformationMatrixAppendBuffer2 = gclass.instanceLODs[0].transformationMatrixAppendBuffer;
						if (transformationMatrixAppendBuffer2 != null)
						{
							transformationMatrixAppendBuffer2.Release();
						}
						gclass.instanceLODs[0].transformationMatrixAppendBuffer = null;
						gclass.instanceLODs.RemoveAt(0);
						ComputeBuffer argsBuffer2 = gclass.argsBuffer;
						if (argsBuffer2 != null)
						{
							argsBuffer2.Release();
						}
						gclass.argsBuffer = null;
						gclass.lodSizes[0] = 0f;
						gclass.lodSizes[1] = -1f;
						GClass1274.InitializeGPUBuffer<GClass1270>(gclass);
					}
				}
				for (int i = 0; i < gclass.instanceLODs.Count; i++)
				{
					MaterialPropertyBlock mpb = gclass.instanceLODs[i].renderers[0].mpb;
					mpb.SetTexture(GClass1274.Int_0, terrainSettings.GetHealthyDryNoiseTexture(gpuinstancerDetailPrototype));
					mpb.SetTexture(GClass1274.Int_2, terrainSettings.windWaveNormalTexture);
					mpb.SetColor(GClass1274.Int_28, gpuinstancerDetailPrototype.detailHealthyColor);
					mpb.SetColor(GClass1274.Int_29, gpuinstancerDetailPrototype.detailDryColor);
					mpb.SetFloat(GClass1274.Int_1, gpuinstancerDetailPrototype.noiseSpread);
					mpb.SetFloat(GClass1274.Int_18, gpuinstancerDetailPrototype.ambientOcclusion);
					mpb.SetFloat(GClass1274.Int_19, gpuinstancerDetailPrototype.gradientPower);
					mpb.SetColor(GClass1274.Int_20, gpuinstancerDetailPrototype.windWaveTintColor);
					mpb.SetFloat(GClass1274.Int_21, gpuinstancerDetailPrototype.windIdleSway);
					mpb.SetFloat(GClass1274.Int_22, gpuinstancerDetailPrototype.windWavesOn ? 1f : 0f);
					mpb.SetFloat(GClass1274.Int_24, gpuinstancerDetailPrototype.windWaveTint);
					mpb.SetFloat(GClass1274.Int_25, gpuinstancerDetailPrototype.windWaveSway);
					mpb.SetFloat(GClass1274.Int_26, (!gpuinstancerDetailPrototype.useCrossQuads || i != 0) ? ((gpuinstancerDetailPrototype.isBillboard || gpuinstancerDetailPrototype.useCrossQuads) ? 1f : 0f) : 0f);
					mpb.SetTexture(GClass1274.Int_4, terrain.terrainData.heightmapTexture);
					mpb.SetInt(GClass1274.Int_5, terrain.terrainData.heightmapResolution);
					mpb.SetVector(GClass1274.Int_6, terrain.transform.position);
					mpb.SetVector(GClass1274.Int_7, terrain.terrainData.size);
					mpb.SetTexture(GClass1274.Int_8, terrain.normalmapTexture);
					mpb.SetFloat(GClass1274.Int_9, gpuinstancerDetailPrototype.gradientNormalHeight);
					mpb.SetVector(GClass1274.Int_17, new Vector4(gpuinstancerDetailPrototype.maxDistance - 5f, gpuinstancerDetailPrototype.maxDistance, gpuinstancerDetailPrototype.shadowDistance - 5f, gpuinstancerDetailPrototype.shadowDistance));
					if (gpuinstancerDetailPrototype.bumpMap)
					{
						mpb.SetTexture(GClass1274.Int_10, gpuinstancerDetailPrototype.bumpMap);
					}
					if (gpuinstancerDetailPrototype.useAlphaMask)
					{
						mpb.SetTexture(GClass1274.Int_11, gpuinstancerDetailPrototype.CreateTextureArray(terrain.terrainData.alphamapTextures));
						mpb.SetFloatArray(GClass1274.Int_12, gpuinstancerDetailPrototype.CreateAlphaMaskArray());
					}
					if (gpuinstancerDetailPrototype.useDensityMask && terrainSettings.densityMapArray != null)
					{
						mpb.SetTexture(GClass1274.Int_13, terrainSettings.densityMapArray);
						mpb.SetInt(GClass1274.Int_14, gpuinstancerDetailPrototype.densityMapIndex);
						mpb.SetVector(GClass1274.Int_15, gpuinstancerDetailPrototype.densityChanelMask * gpuinstancerDetailPrototype.densityFadeFactor);
						mpb.SetVector(GClass1274.Int_16, gpuinstancerDetailPrototype.densityMinMax);
					}
					Material material2 = gclass.instanceLODs[i].renderers[0].materials.First<Material>();
					material2.DisableKeyword("_VERTEXFIT_ON");
					if (gpuinstancerDetailPrototype.useVertexFit)
					{
						material2.EnableKeyword("_VERTEXFIT_ON");
					}
					material2.DisableKeyword("_UseTerrainNormal_ON");
					if (gpuinstancerDetailPrototype.useTerrainNormal)
					{
						material2.EnableKeyword("_UseTerrainNormal_ON");
					}
					material2.DisableKeyword("_UseAlphaMask_ON");
					if (gpuinstancerDetailPrototype.useAlphaMask)
					{
						material2.EnableKeyword("_UseAlphaMask_ON");
					}
					material2.DisableKeyword("_UseDensityMask_ON");
					if (gpuinstancerDetailPrototype.useDensityMask)
					{
						material2.EnableKeyword("_UseDensityMask_ON");
					}
				}
			}
			if (gpuinstancerDetailPrototype.useCrossQuads)
			{
				gclass.lodSizes[0] = GClass1274.GetDistanceRelativeHeight(gpuinstancerDetailPrototype);
				if (gpuinstancerDetailPrototype.billboardDistanceDebug)
				{
					MaterialPropertyBlock mpb2 = gclass.instanceLODs[1].renderers[0].mpb;
					mpb2.SetColor(GClass1274.Int_28, gpuinstancerDetailPrototype.billboardDistanceDebugColor);
					mpb2.SetColor(GClass1274.Int_29, gpuinstancerDetailPrototype.billboardDistanceDebugColor);
				}
			}
		}
	}

	// Token: 0x060061E3 RID: 25059 RVA: 0x0040C368 File Offset: 0x0040A568
	public static void UpdateTerrainNormalMapDetailInstance(Terrain terrain, List<GClass1270> runtimeDataList)
	{
		if (runtimeDataList == null)
		{
			return;
		}
		foreach (GClass1270 gclass in runtimeDataList)
		{
			foreach (GClass1271 gclass2 in gclass.instanceLODs)
			{
				foreach (GClass1272 gclass3 in gclass2.renderers)
				{
					gclass3.mpb.SetTexture(GClass1274.Int_8, terrain.normalmapTexture);
				}
			}
		}
	}

	// Token: 0x060061E4 RID: 25060 RVA: 0x001B9570 File Offset: 0x001B7770
	public static float GetDistanceRelativeHeight(GPUInstancerDetailPrototype detailPrototype)
	{
		return 1f - detailPrototype.billboardDistance;
	}

	// Token: 0x060061E5 RID: 25061 RVA: 0x0040C440 File Offset: 0x0040A640
	public static void SetPrefabInstancePrototypes(GameObject gameObject, List<GPUInstancerPrototype> prototypeList, List<GameObject> prefabList, bool forceNew)
	{
		if (prefabList == null)
		{
			return;
		}
		using (List<GameObject>.Enumerator enumerator = prefabList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass1274.Class881 @class = new GClass1274.Class881();
				@class.go = enumerator.Current;
				if (forceNew || !prototypeList.Exists(new Predicate<GPUInstancerPrototype>(@class.method_0)))
				{
					prototypeList.Add(GClass1274.GeneratePrefabPrototype(@class.go, forceNew));
				}
			}
		}
	}

	// Token: 0x060061E6 RID: 25062 RVA: 0x0040C4C0 File Offset: 0x0040A6C0
	public static GPUInstancerPrefabPrototype GeneratePrefabPrototype(GameObject go, bool forceNew)
	{
		GPUInstancerPrefab gpuinstancerPrefab = go.GetComponent<GPUInstancerPrefab>();
		if (gpuinstancerPrefab == null)
		{
			gpuinstancerPrefab = go.AddComponent<GPUInstancerPrefab>();
		}
		if (gpuinstancerPrefab == null)
		{
			return null;
		}
		GPUInstancerPrefabPrototype gpuinstancerPrefabPrototype = gpuinstancerPrefab.prefabPrototype;
		if (gpuinstancerPrefabPrototype == null)
		{
			gpuinstancerPrefabPrototype = ScriptableObject.CreateInstance<GPUInstancerPrefabPrototype>();
			gpuinstancerPrefab.prefabPrototype = gpuinstancerPrefabPrototype;
			gpuinstancerPrefabPrototype.prefabObject = go;
			gpuinstancerPrefabPrototype.name = go.name + "_" + go.GetInstanceID().ToString();
			GClass1274.DetermineTreePrototypeType(gpuinstancerPrefabPrototype);
			if (gpuinstancerPrefabPrototype.treeType != GPUInstancerTreeType.None || GClass1262.gpuiSettings.isLWRP || GClass1262.gpuiSettings.isHDRP)
			{
				gpuinstancerPrefabPrototype.useOriginalShaderForShadow = true;
			}
			if (go.GetComponent<Rigidbody>() != null)
			{
				gpuinstancerPrefabPrototype.enableRuntimeModifications = true;
				gpuinstancerPrefabPrototype.autoUpdateTransformData = true;
			}
			if (!gpuinstancerPrefabPrototype.useOriginalShaderForShadow)
			{
				MeshRenderer[] componentsInChildren = go.GetComponentsInChildren<MeshRenderer>();
				int i = 0;
				IL_150:
				while (i < componentsInChildren.Length)
				{
					Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
					int j = 0;
					while (j < sharedMaterials.Length)
					{
						Material material = sharedMaterials[j];
						if (!material.shader.name.Contains("HDRenderPipeline") && !material.shader.name.Contains("LWRenderPipeline") && !material.shader.name.Contains("Lightweight Render Pipeline"))
						{
							j++;
						}
						else
						{
							gpuinstancerPrefabPrototype.useOriginalShaderForShadow = true;
							IL_144:
							if (!gpuinstancerPrefabPrototype.useOriginalShaderForShadow)
							{
								i++;
								goto IL_150;
							}
							goto IL_159;
						}
					}
					goto IL_144;
				}
			}
			IL_159:
			if (!GClass1262.gpuiSettings.disableAutoGenerateBillboards && GClass1274.IsBillboardGeneratedByDefault(gpuinstancerPrefabPrototype))
			{
				gpuinstancerPrefabPrototype.isLODCrossFade = true;
				gpuinstancerPrefabPrototype.useGeneratedBillboard = true;
				if (gpuinstancerPrefabPrototype.billboard == null)
				{
					gpuinstancerPrefabPrototype.billboard = new GPUInstancerBillboard();
				}
				GClass1274.GeneratePrototypeBillboard(gpuinstancerPrefabPrototype, false);
			}
			GClass1274.GenerateInstancedShadersForGameObject(gpuinstancerPrefabPrototype);
		}
		return gpuinstancerPrefabPrototype;
	}

	// Token: 0x060061E7 RID: 25063 RVA: 0x0040C66C File Offset: 0x0040A86C
	public static void SetTreeInstancePrototypes(GameObject gameObject, List<GPUInstancerPrototype> treeIntancePrototypes, TreePrototype[] treePrototypes, GPUInstancerTerrainSettings terrainSettings, bool forceNew)
	{
		if (forceNew)
		{
			GClass1274.RemoveAssetsOfType(terrainSettings, typeof(GPUInstancerTreePrototype));
		}
		for (int i = 0; i < treePrototypes.Length; i++)
		{
			if (forceNew || treeIntancePrototypes.Count <= i)
			{
				GClass1274.AddTreeInstancePrototypeFromTerrainPrototype(gameObject, treeIntancePrototypes, treePrototypes[i], i, terrainSettings);
			}
		}
		GClass1274.RemoveUnusedAssets<GPUInstancerPrototype>(terrainSettings, treeIntancePrototypes, typeof(GPUInstancerTreePrototype));
	}

	// Token: 0x060061E8 RID: 25064 RVA: 0x0040C6C8 File Offset: 0x0040A8C8
	public static void AddTreeInstancePrototypeFromTerrainPrototype(GameObject gameObject, List<GPUInstancerPrototype> treeInstancePrototypes, TreePrototype terrainTreePrototype, int treeIndex, GPUInstancerTerrainSettings terrainSettings)
	{
		GPUInstancerTreePrototype gpuinstancerTreePrototype = ScriptableObject.CreateInstance<GPUInstancerTreePrototype>();
		gpuinstancerTreePrototype.prototypeIndex = treeIndex;
		gpuinstancerTreePrototype.prefabObject = terrainTreePrototype.prefab;
		gpuinstancerTreePrototype.name = "Tree_" + treeIndex.ToString() + "_" + terrainTreePrototype.prefab.name;
		gpuinstancerTreePrototype.maxDistance = terrainSettings.maxTreeDistance;
		gpuinstancerTreePrototype.useOriginalShaderForShadow = true;
		GClass1274.DetermineTreePrototypeType(gpuinstancerTreePrototype);
		if (gpuinstancerTreePrototype.treeType == GPUInstancerTreeType.None)
		{
			gpuinstancerTreePrototype.treeType = GPUInstancerTreeType.MeshTree;
		}
		gpuinstancerTreePrototype.isLODCrossFade = true;
		if (!GClass1262.gpuiSettings.disableAutoGenerateBillboards && gpuinstancerTreePrototype.treeType != GPUInstancerTreeType.SpeedTree8)
		{
			gpuinstancerTreePrototype.useGeneratedBillboard = true;
			if (gpuinstancerTreePrototype.billboard == null)
			{
				gpuinstancerTreePrototype.billboard = new GPUInstancerBillboard();
			}
			GClass1274.GeneratePrototypeBillboard(gpuinstancerTreePrototype, false);
		}
		GClass1274.AddObjectToAsset(terrainSettings, gpuinstancerTreePrototype);
		treeInstancePrototypes.Add(gpuinstancerTreePrototype);
		GClass1274.GenerateInstancedShadersForGameObject(gpuinstancerTreePrototype);
	}

	// Token: 0x060061E9 RID: 25065 RVA: 0x0040C790 File Offset: 0x0040A990
	public static void AddTreeInstanceRuntimeDataToList(List<GClass1270> runtimeDataList, List<GPUInstancerPrototype> treePrototypes, GPUInstancerTerrainSettings terrainSettings)
	{
		for (int i = 0; i < treePrototypes.Count; i++)
		{
			GPUInstancerTreePrototype gpuinstancerTreePrototype = (GPUInstancerTreePrototype)treePrototypes[i];
			if (GClass1262.gpuiSettings.isLWRP || GClass1262.gpuiSettings.isHDRP)
			{
				gpuinstancerTreePrototype.useOriginalShaderForShadow = true;
			}
			GClass1270 gclass = new GClass1270(gpuinstancerTreePrototype);
			if (gclass.CreateRenderersFromGameObject(gpuinstancerTreePrototype))
			{
				GClass1274.AddBillboardToRuntimeData(gclass);
				if (gpuinstancerTreePrototype.treeType == GPUInstancerTreeType.SpeedTree || gpuinstancerTreePrototype.treeType == GPUInstancerTreeType.SpeedTree8 || gpuinstancerTreePrototype.treeType == GPUInstancerTreeType.TreeCreatorTree)
				{
					GPUInstancerManager.AddTreeProxy(gpuinstancerTreePrototype, gclass);
				}
				gclass.hasShadowCasterBuffer = gpuinstancerTreePrototype.isShadowCasting;
				runtimeDataList.Add(gclass);
			}
		}
	}

	// Token: 0x060061EA RID: 25066 RVA: 0x0040C828 File Offset: 0x0040AA28
	public static void DetermineTreePrototypeType(GPUInstancerPrototype prototype)
	{
		if (prototype.prefabObject != null)
		{
			if (prototype.prefabObject.GetComponent<MeshFilter>() != null && prototype.prefabObject.GetComponent<MeshRenderer>() != null && prototype.prefabObject.GetComponent<MeshRenderer>().sharedMaterials != null && prototype.prefabObject.GetComponent<MeshRenderer>().sharedMaterials.Length != 0)
			{
				if (prototype.prefabObject.GetComponent<MeshRenderer>().sharedMaterials[0].shader.name.Contains("Tree Creator"))
				{
					prototype.treeType = GPUInstancerTreeType.TreeCreatorTree;
					return;
				}
				if (prototype.prefabObject.GetComponent<MeshRenderer>().sharedMaterials[0].shader.name == GClass1262.SHADER_UNITY_SPEED_TREE || prototype.prefabObject.GetComponent<MeshRenderer>().sharedMaterials[0].shader.name == GClass1262.SHADER_GPUI_SPEED_TREE)
				{
					prototype.treeType = GPUInstancerTreeType.SpeedTree;
					return;
				}
				if (prototype.prefabObject.GetComponent<MeshRenderer>().sharedMaterials[0].shader.name == GClass1262.SHADER_UNITY_SPEED_TREE_8 || prototype.prefabObject.GetComponent<MeshRenderer>().sharedMaterials[0].shader.name == GClass1262.SHADER_GPUI_SPEED_TREE_8)
				{
					prototype.treeType = GPUInstancerTreeType.SpeedTree8;
					GClass1274.ImportSpeedTree8Shader();
					return;
				}
			}
			if (prototype.prefabObject.GetComponent<LODGroup>() != null && prototype.prefabObject.GetComponent<LODGroup>().GetLODs() != null && prototype.prefabObject.GetComponent<LODGroup>().GetLODs().Length != 0 && prototype.prefabObject.GetComponent<LODGroup>().GetLODs()[0].renderers != null && prototype.prefabObject.GetComponent<LODGroup>().GetLODs()[0].renderers.Length != 0 && prototype.prefabObject.GetComponent<LODGroup>().GetLODs()[0].renderers[0].sharedMaterials != null && prototype.prefabObject.GetComponent<LODGroup>().GetLODs()[0].renderers[0].sharedMaterials.Length != 0)
			{
				if (prototype.prefabObject.GetComponent<LODGroup>().GetLODs()[0].renderers[0].sharedMaterials[0].shader.name == GClass1262.SHADER_UNITY_SPEED_TREE || prototype.prefabObject.GetComponent<LODGroup>().GetLODs()[0].renderers[0].sharedMaterials[0].shader.name == GClass1262.SHADER_GPUI_SPEED_TREE)
				{
					prototype.treeType = GPUInstancerTreeType.SpeedTree;
					return;
				}
				if (prototype.prefabObject.GetComponent<LODGroup>().GetLODs()[0].renderers[0].sharedMaterials[0].shader.name == GClass1262.SHADER_UNITY_SPEED_TREE_8 || prototype.prefabObject.GetComponent<LODGroup>().GetLODs()[0].renderers[0].sharedMaterials[0].shader.name == GClass1262.SHADER_GPUI_SPEED_TREE_8)
				{
					prototype.treeType = GPUInstancerTreeType.SpeedTree8;
					GClass1274.ImportSpeedTree8Shader();
					return;
				}
			}
			if (prototype.prefabObject.GetComponentsInChildren<MeshRenderer>().Any(new Func<MeshRenderer, bool>(GClass1274.Class879.class879_0.method_2)))
			{
				prototype.treeType = GPUInstancerTreeType.SoftOcclusionTree;
				return;
			}
		}
		prototype.treeType = GPUInstancerTreeType.None;
	}

	// Token: 0x060061EB RID: 25067 RVA: 0x001B957E File Offset: 0x001B777E
	public static void ImportSpeedTree8Shader()
	{
	}

	// Token: 0x060061EC RID: 25068 RVA: 0x001B9580 File Offset: 0x001B7780
	public static void ImportSpeedTree8ShaderPopup()
	{
	}

	// Token: 0x060061ED RID: 25069 RVA: 0x0040CB9C File Offset: 0x0040AD9C
	public static Mesh CreateCrossQuadsMeshForDetailGrass(float width, float height, string name, int quality)
	{
		GameObject gameObject = new GameObject(name, new Type[]
		{
			typeof(MeshFilter)
		});
		gameObject.transform.position = Vector3.zero;
		CombineInstance[] array = new CombineInstance[quality];
		for (int i = 0; i < quality; i++)
		{
			GameObject gameObject2 = new GameObject("quadToCombine_" + i.ToString(), new Type[]
			{
				typeof(MeshFilter)
			});
			Mesh mesh = GClass1274.GenerateQuadMesh(width, height, new Rect?(new Rect(0f, 0f, 1f, 1f)), true, 0f, 0f);
			for (int j = 0; j < mesh.normals.Length; j++)
			{
				mesh.normals[i] = Vector3.up;
			}
			gameObject2.GetComponent<MeshFilter>().sharedMesh = mesh;
			gameObject2.transform.parent = gameObject.transform;
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity * Quaternion.AngleAxis(180f / (float)quality * (float)i, Vector3.up);
			gameObject2.transform.localScale = Vector3.one;
			array[i] = new CombineInstance
			{
				mesh = gameObject2.GetComponent<MeshFilter>().sharedMesh,
				transform = gameObject2.transform.localToWorldMatrix
			};
		}
		gameObject.GetComponent<MeshFilter>().sharedMesh = new Mesh();
		gameObject.GetComponent<MeshFilter>().sharedMesh.CombineMeshes(array, true, true);
		Mesh sharedMesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
		sharedMesh.name = name;
		UnityEngine.Object.DestroyImmediate(gameObject);
		return sharedMesh;
	}

	// Token: 0x060061EE RID: 25070 RVA: 0x0040CD4C File Offset: 0x0040AF4C
	public static Mesh GenerateQuadMesh(float width, float height, Rect? uvRect = null, bool centerPivotAtBottom = false, float pivotOffsetX = 0f, float pivotOffsetY = 0f)
	{
		Mesh mesh = new Mesh();
		mesh.name = "QuadMesh";
		mesh.vertices = new Vector3[]
		{
			new Vector3(centerPivotAtBottom ? (-width / 2f - pivotOffsetX) : (-pivotOffsetX), -pivotOffsetY, 0f),
			new Vector3(centerPivotAtBottom ? (-width / 2f - pivotOffsetX) : (-pivotOffsetX), height - pivotOffsetY, 0f),
			new Vector3(centerPivotAtBottom ? (width / 2f - pivotOffsetX) : (width - pivotOffsetX), height - pivotOffsetY, 0f),
			new Vector3(centerPivotAtBottom ? (width / 2f - pivotOffsetX) : (width - pivotOffsetX), -pivotOffsetY, 0f)
		};
		if (uvRect != null)
		{
			mesh.uv = new Vector2[]
			{
				new Vector2(uvRect.Value.x, uvRect.Value.y),
				new Vector2(uvRect.Value.x, uvRect.Value.y + uvRect.Value.height),
				new Vector2(uvRect.Value.x + uvRect.Value.width, uvRect.Value.y + uvRect.Value.height),
				new Vector2(uvRect.Value.x + uvRect.Value.width, uvRect.Value.y)
			};
		}
		mesh.triangles = new int[]
		{
			0,
			1,
			3,
			1,
			2,
			3
		};
		Vector3 vector = new Vector3(0f, 0f, -1f);
		Vector4 vector2 = new Vector4(1f, 0f, 0f, -1f);
		mesh.normals = new Vector3[]
		{
			vector,
			vector,
			vector,
			vector
		};
		mesh.tangents = new Vector4[]
		{
			vector2,
			vector2,
			vector2,
			vector2
		};
		Color[] array = new Color[mesh.vertices.Length];
		for (int i = 0; i < mesh.vertices.Length; i++)
		{
			array[i] = Color.Lerp(Color.clear, Color.red, mesh.vertices[i].y);
		}
		mesh.colors = array;
		return mesh;
	}

	// Token: 0x060061EF RID: 25071 RVA: 0x0040D018 File Offset: 0x0040B218
	public static List<int[]> GetDetailMapsFromTerrain(Terrain terrain, List<GPUInstancerPrototype> detailPrototypeList)
	{
		List<int[]> list = new List<int[]>();
		for (int i = 0; i < detailPrototypeList.Count; i++)
		{
			int[,] detailLayer = terrain.terrainData.GetDetailLayer(0, 0, terrain.terrainData.detailResolution, terrain.terrainData.detailResolution, i);
			list.Add(new int[detailLayer.GetLength(0) * detailLayer.GetLength(1)]);
			for (int j = 0; j < detailLayer.GetLength(0); j++)
			{
				for (int k = 0; k < detailLayer.GetLength(1); k++)
				{
					list[i][k + j * detailLayer.GetLength(0)] = detailLayer[j, k];
				}
			}
		}
		return list;
	}

	// Token: 0x060061F0 RID: 25072 RVA: 0x0040D0C8 File Offset: 0x0040B2C8
	public static Bounds GenerateBoundsFromTerrainPositionAndSize(Vector3 position, Vector3 size)
	{
		return new Bounds(new Vector3(position.x + size.x / 2f, position.y + size.y / 2f, position.z + size.z / 2f), size);
	}

	// Token: 0x060061F1 RID: 25073 RVA: 0x001B9582 File Offset: 0x001B7782
	public static float SampleTerrainHeight(float px, float py, float leftBottomH, float leftTopH, float rightBottomH, float rightTopH)
	{
		return Mathf.Lerp(Mathf.Lerp(leftBottomH, rightBottomH, px), Mathf.Lerp(leftTopH, rightTopH, px), py);
	}

	// Token: 0x060061F2 RID: 25074 RVA: 0x0040D11C File Offset: 0x0040B31C
	public static Vector3 ComputeTerrainNormal(float leftBottomH, float leftTopH, float rightBottomH, float scale)
	{
		Vector3 b = new Vector3(0f, leftBottomH * scale, 0f);
		Vector3 a = new Vector3(0f, leftTopH * scale, 1f);
		Vector3 vector = new Vector3(1f, rightBottomH * scale, 0f);
		return Vector3.Cross(a - vector, vector - b).normalized;
	}

	// Token: 0x060061F3 RID: 25075 RVA: 0x001B959C File Offset: 0x001B779C
	public static int GCD(int[] numbers)
	{
		return numbers.Aggregate(new Func<int, int, int>(GClass1274.GCD));
	}

	// Token: 0x060061F4 RID: 25076 RVA: 0x001B95B0 File Offset: 0x001B77B0
	public static int GCD(int a, int b)
	{
		if (b != 0)
		{
			return GClass1274.GCD(b, a % b);
		}
		return a;
	}

	// Token: 0x060061F5 RID: 25077 RVA: 0x0040D180 File Offset: 0x0040B380
	public static IEnumerable<int> GetDivisors(int n)
	{
		GClass1274.Class882 @class = new GClass1274.Class882();
		@class.n = n;
		return Enumerable.Range(2, @class.n / 2).Where(new Func<int, bool>(@class.method_0));
	}

	// Token: 0x060061F6 RID: 25078 RVA: 0x0040D1BC File Offset: 0x0040B3BC
	public static void AssignBillboardBinding(GPUInstancerPrototype prototype)
	{
		if (prototype.billboard == null)
		{
			prototype.billboard = new GPUInstancerBillboard();
		}
		if (prototype.billboard.albedoAtlasTexture == null)
		{
			BillboardAtlasBinding billboardAtlasBinding = GClass1262.gpuiSettings.billboardAtlasBindings.GetBillboardAtlasBinding(prototype.prefabObject, prototype.billboard.atlasResolution, prototype.billboard.frameCount);
			if (billboardAtlasBinding != null)
			{
				prototype.billboard.albedoAtlasTexture = billboardAtlasBinding.albedoAtlasTexture;
				prototype.billboard.normalAtlasTexture = billboardAtlasBinding.normalAtlasTexture;
				prototype.billboard.quadSize = billboardAtlasBinding.quadSize;
				prototype.billboard.yPivotOffset = billboardAtlasBinding.yPivotOffset;
			}
		}
	}

	// Token: 0x060061F7 RID: 25079 RVA: 0x0040D264 File Offset: 0x0040B464
	public static void GeneratePrototypeBillboard(GPUInstancerPrototype prototype, bool forceRegenerate = false)
	{
		if (prototype.billboard == null)
		{
			prototype.billboard = new GPUInstancerBillboard();
		}
		if (prototype.billboard.useCustomBillboard)
		{
			return;
		}
		if (!GClass1262.gpuiSettings.isLWRP && !GClass1262.gpuiSettings.isHDRP)
		{
			GClass1274.DetermineTreePrototypeType(prototype);
			BillboardAtlasBinding billboardAtlasBinding = GClass1262.gpuiSettings.billboardAtlasBindings.GetBillboardAtlasBinding(prototype.prefabObject, prototype.billboard.atlasResolution, prototype.billboard.frameCount);
			if (billboardAtlasBinding != null)
			{
				if (!forceRegenerate)
				{
					prototype.billboard.albedoAtlasTexture = billboardAtlasBinding.albedoAtlasTexture;
					prototype.billboard.normalAtlasTexture = billboardAtlasBinding.normalAtlasTexture;
					prototype.billboard.quadSize = billboardAtlasBinding.quadSize;
					prototype.billboard.yPivotOffset = billboardAtlasBinding.yPivotOffset;
					return;
				}
				GClass1262.gpuiSettings.billboardAtlasBindings.RemoveBillboardAtlas(billboardAtlasBinding);
			}
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			try
			{
				RenderTexture active = RenderTexture.active;
				int num = prototype.billboard.atlasResolution / prototype.billboard.frameCount;
				prototype.billboard.albedoAtlasTexture = new Texture2D(prototype.billboard.atlasResolution, num);
				prototype.billboard.normalAtlasTexture = new Texture2D(prototype.billboard.atlasResolution, num);
				RenderTexture temporary = RenderTexture.GetTemporary(num, num, 32, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
				temporary.enableRandomWrite = true;
				temporary.Create();
				gameObject = UnityEngine.Object.Instantiate<GameObject>(prototype.prefabObject, Vector3.zero, Quaternion.identity);
				gameObject.transform.localScale = Vector3.one;
				gameObject.hideFlags = HideFlags.DontSave;
				int num2 = 31;
				MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
				if (componentsInChildren == null || componentsInChildren.Length == 0)
				{
					Debug.LogError("Cannot create GPU Instancer billboard for " + prototype.name + " : no mesh renderers found in prototype prefab!");
					UnityEngine.Object.DestroyImmediate(gameObject);
					prototype.useGeneratedBillboard = false;
					return;
				}
				Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.layer = num2;
					for (int j = 0; j < componentsInChildren[i].sharedMaterials.Length; j++)
					{
						if (componentsInChildren[i].sharedMaterials[j].HasProperty("_MainTexture"))
						{
							componentsInChildren[i].sharedMaterials[j].SetTexture(GClass1274.Int_27, componentsInChildren[i].sharedMaterials[j].GetTexture(GClass1274.Int_30));
						}
					}
					if (componentsInChildren[i].enabled)
					{
						MeshFilter component = componentsInChildren[i].GetComponent<MeshFilter>();
						if (!(component == null) && !(component.sharedMesh == null) && component.sharedMesh.vertices != null)
						{
							Vector3[] vertices = component.sharedMesh.vertices;
							for (int k = 0; k < vertices.Length; k++)
							{
								bounds.Encapsulate(componentsInChildren[i].transform.localToWorldMatrix.MultiplyPoint3x4(vertices[k]));
							}
						}
					}
				}
				float num3 = Mathf.Max(bounds.size.x, bounds.size.z) * 2f;
				num3 = Mathf.Max(num3, bounds.size.y);
				Shader shader = Shader.Find(GClass1262.SHADER_GPUI_BILLBOARD_ALBEDO_BAKER);
				Shader shader2 = Shader.Find(GClass1262.SHADER_GPUI_BILLBOARD_NORMAL_BAKER);
				Shader.SetGlobalFloat(GClass1274.Int_31, prototype.billboard.billboardBrightness);
				Shader.SetGlobalFloat(GClass1274.Int_32, prototype.billboard.cutoffOverride);
				gameObject2 = new GameObject("GPUI_BillboardCameraPivot");
				Camera camera = new GameObject().AddComponent<Camera>();
				camera.transform.SetParent(gameObject2.transform);
				camera.gameObject.hideFlags = HideFlags.DontSave;
				camera.cullingMask = 1 << num2;
				camera.clearFlags = CameraClearFlags.Color;
				camera.backgroundColor = Color.clear;
				camera.orthographic = true;
				camera.nearClipPlane = 0.05f;
				camera.farClipPlane = num3;
				camera.orthographicSize = num3 * 0.5f;
				camera.allowMSAA = false;
				camera.enabled = false;
				camera.renderingPath = RenderingPath.Forward;
				camera.targetTexture = temporary;
				camera.transform.localPosition = new Vector3(0f, bounds.center.y, -num3 / 2f);
				float num4 = 360f / (float)prototype.billboard.frameCount;
				for (int l = 0; l < prototype.billboard.frameCount; l++)
				{
					gameObject2.transform.rotation = Quaternion.AngleAxis(num4 * (float)l, Vector3.up);
					RenderTexture.active = temporary;
					camera.RenderWithShader(shader, string.Empty);
					prototype.billboard.albedoAtlasTexture.ReadPixels(new Rect(0f, 0f, (float)num, (float)num), l * num, 0);
					camera.RenderWithShader(shader2, string.Empty);
					prototype.billboard.normalAtlasTexture.ReadPixels(new Rect(0f, 0f, (float)num, (float)num), l * num, 0);
				}
				prototype.billboard.albedoAtlasTexture.Apply();
				prototype.billboard.normalAtlasTexture.Apply();
				prototype.billboard.albedoAtlasTexture = GClass1274.DilateBillboardTexture(prototype.billboard.albedoAtlasTexture, prototype.billboard.frameCount, false);
				prototype.billboard.normalAtlasTexture = GClass1274.DilateBillboardTexture(prototype.billboard.normalAtlasTexture, prototype.billboard.frameCount, true);
				prototype.billboard.quadSize = num3;
				prototype.billboard.yPivotOffset = gameObject.transform.position.y + (num3 / 2f - bounds.extents.y - bounds.min.y);
				GClass1262.gpuiSettings.billboardAtlasBindings.AddBillboardAtlas(prototype.prefabObject, prototype.billboard.atlasResolution, prototype.billboard.frameCount, prototype.billboard.albedoAtlasTexture, prototype.billboard.normalAtlasTexture, prototype.billboard.quadSize, prototype.billboard.yPivotOffset);
				RenderTexture.active = active;
			}
			catch (Exception ex)
			{
				Debug.LogError("Error on billboard generation for: " + ((prototype != null) ? prototype.ToString() : null));
				if (gameObject)
				{
					UnityEngine.Object.DestroyImmediate(gameObject);
				}
				if (gameObject2)
				{
					UnityEngine.Object.DestroyImmediate(gameObject2);
				}
				throw ex;
			}
			UnityEngine.Object.DestroyImmediate(gameObject);
			UnityEngine.Object.DestroyImmediate(gameObject2);
			return;
		}
	}

	// Token: 0x060061F8 RID: 25080 RVA: 0x0040D8E4 File Offset: 0x0040BAE4
	public static Texture2D DilateBillboardTexture(Texture2D billboardTexture, int frameCount, bool isNormal)
	{
		ComputeShader computeShader = (ComputeShader)Resources.Load(GClass1262.COMPUTE_BILLBOARD_RESOURCE_PATH);
		int kernelIndex = computeShader.FindKernel(GClass1262.COMPUTE_BILLBOARD_DILATION_KERNEL);
		RenderTexture temporary = RenderTexture.GetTemporary(billboardTexture.width, billboardTexture.height, 32, RenderTextureFormat.ARGB32);
		temporary.enableRandomWrite = true;
		temporary.Create();
		computeShader.SetTexture(kernelIndex, "result", temporary);
		computeShader.SetTexture(kernelIndex, "billboardSource", billboardTexture);
		computeShader.SetInts("billboardSize", new int[]
		{
			billboardTexture.width,
			billboardTexture.height
		});
		computeShader.SetInt("frameCount", frameCount);
		computeShader.SetBool("isNormal", isNormal);
		computeShader.Dispatch(kernelIndex, Mathf.CeilToInt((float)billboardTexture.width / (GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D * (float)frameCount)), Mathf.CeilToInt((float)billboardTexture.height / GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D), frameCount);
		RenderTexture.active = temporary;
		Texture2D texture2D = new Texture2D(billboardTexture.width, billboardTexture.height);
		texture2D.ReadPixels(new Rect(0f, 0f, (float)billboardTexture.width, (float)billboardTexture.height), 0, 0);
		texture2D.Apply();
		RenderTexture.active = null;
		temporary.Release();
		return texture2D;
	}

	// Token: 0x060061F9 RID: 25081 RVA: 0x0040DA04 File Offset: 0x0040BC04
	public static void AddBillboardToRuntimeData(GClass1270 runtimeData)
	{
		if (runtimeData.prototype.useGeneratedBillboard && runtimeData.prototype.billboard != null)
		{
			bool castShadows = false;
			if (runtimeData.prototype.billboard.useCustomBillboard && runtimeData.prototype.billboard.customBillboardInLODGroup)
			{
				return;
			}
			Mesh mesh;
			Material item;
			if (runtimeData.prototype.billboard.useCustomBillboard && runtimeData.prototype.billboard.customBillboardMesh != null && runtimeData.prototype.billboard.customBillboardMaterial != null)
			{
				mesh = runtimeData.prototype.billboard.customBillboardMesh;
				item = GClass1262.gpuiSettings.shaderBindings.GetInstancedMaterial(runtimeData.prototype.billboard.customBillboardMaterial, null);
				castShadows = runtimeData.prototype.billboard.isBillboardShadowCasting;
			}
			else
			{
				if (runtimeData.prototype.billboard.albedoAtlasTexture == null || runtimeData.prototype.billboard.normalAtlasTexture == null)
				{
					return;
				}
				mesh = GClass1274.GenerateQuadMesh(runtimeData.prototype.billboard.quadSize, runtimeData.prototype.billboard.quadSize, new Rect?(new Rect(0f, 0f, 1f, 1f)), true, 0f, runtimeData.prototype.billboard.yPivotOffset);
				item = GClass1274.GetBillboardMaterial(runtimeData.prototype);
			}
			if (runtimeData.prototype.treeType == GPUInstancerTreeType.SpeedTree || runtimeData.prototype.treeType == GPUInstancerTreeType.SpeedTree8)
			{
				LODGroup component = runtimeData.prototype.prefabObject.GetComponent<LODGroup>();
				if (component != null)
				{
					for (int i = 0; i < component.GetLODs().Length; i++)
					{
						bool flag = false;
						if (runtimeData.prototype.treeType == GPUInstancerTreeType.SpeedTree)
						{
							flag = component.GetLODs()[i].renderers.Any(new Func<Renderer, bool>(GClass1274.Class879.class879_0.method_4));
						}
						if (runtimeData.prototype.treeType == GPUInstancerTreeType.SpeedTree8)
						{
							flag = component.GetLODs()[i].renderers.Any(new Func<Renderer, bool>(GClass1274.Class879.class879_0.method_5));
						}
						if (flag)
						{
							runtimeData.AddLodAndRenderer(mesh, new List<Material>
							{
								item
							}, new MaterialPropertyBlock(), castShadows, component.GetLODs()[i].screenRelativeTransitionHeight, new MaterialPropertyBlock(), true, runtimeData.prototype.prefabObject.layer);
							return;
						}
					}
					runtimeData.AddLodAndRenderer(mesh, new List<Material>
					{
						item
					}, new MaterialPropertyBlock(), castShadows, 0f, new MaterialPropertyBlock(), true, runtimeData.prototype.prefabObject.layer);
					return;
				}
			}
			if (runtimeData.prototype.prefabObject.GetComponent<LODGroup>() != null && runtimeData.prototype.billboard.replaceLODCullWithBillboard)
			{
				runtimeData.AddLodAndRenderer(mesh, new List<Material>
				{
					item
				}, new MaterialPropertyBlock(), castShadows, 0f, new MaterialPropertyBlock(), true, runtimeData.prototype.prefabObject.layer);
				return;
			}
			float num = (1f - runtimeData.prototype.billboard.billboardDistance) / QualitySettings.lodBias;
			int num2 = (runtimeData.instanceLODs.Count - 1) * 4;
			if (num > runtimeData.lodSizes[num2])
			{
				runtimeData.lodSizes[num2] = num;
				if (runtimeData.prototype.isLODCrossFade && !runtimeData.prototype.isLODCrossFadeAnimate)
				{
					runtimeData.lodSizes[num2 + 2] = num + (1f - num) * runtimeData.prototype.lodFadeTransitionWidth;
				}
			}
			runtimeData.AddLodAndRenderer(mesh, new List<Material>
			{
				item
			}, new MaterialPropertyBlock(), castShadows, 0f, new MaterialPropertyBlock(), true, runtimeData.prototype.prefabObject.layer);
		}
	}

	// Token: 0x060061FA RID: 25082 RVA: 0x0040DDFC File Offset: 0x0040BFFC
	public static Material GetBillboardMaterial(GPUInstancerPrototype prototype)
	{
		Material material = null;
		switch (prototype.treeType)
		{
		case GPUInstancerTreeType.TreeCreatorTree:
		{
			material = new Material(Shader.Find(GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_TREECREATOR));
			MeshRenderer[] componentsInChildren = prototype.prefabObject.GetComponentsInChildren<MeshRenderer>();
			bool flag = false;
			int i = 0;
			IL_11F:
			while (i < componentsInChildren.Length)
			{
				int j = 0;
				while (j < componentsInChildren[i].sharedMaterials.Length)
				{
					if (!(componentsInChildren[i].sharedMaterials[j].shader.name == GClass1262.SHADER_UNITY_TREE_CREATOR_LEAVES_OPTIMIZED) && !(componentsInChildren[i].sharedMaterials[j].shader.name == GClass1262.SHADER_GPUI_TREE_CREATOR_LEAVES_OPTIMIZED))
					{
						j++;
					}
					else
					{
						material.SetColor(GClass1274.Int_38, componentsInChildren[i].sharedMaterials[j].GetColor(GClass1274.Int_38));
						material.SetFloat(GClass1274.Int_39, componentsInChildren[i].sharedMaterials[j].GetFloat(GClass1274.Int_39));
						material.SetFloat(GClass1274.Int_40, componentsInChildren[i].sharedMaterials[j].GetFloat(GClass1274.Int_40));
						flag = true;
						IL_113:
						if (!flag)
						{
							i++;
							goto IL_11F;
						}
						goto IL_223;
					}
				}
				goto IL_113;
			}
			break;
		}
		case GPUInstancerTreeType.SoftOcclusionTree:
			material = new Material(Shader.Find(GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_SOFTOCCLUSION));
			break;
		case GPUInstancerTreeType.SpeedTree:
		case GPUInstancerTreeType.SpeedTree8:
		{
			material = new Material(Shader.Find(GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_TREE));
			Renderer renderer = prototype.prefabObject.GetComponentsInChildren<MeshRenderer>().FirstOrDefault(new Func<MeshRenderer, bool>(GClass1274.Class879.class879_0.method_6));
			if (renderer != null)
			{
				if (renderer.sharedMaterial.IsKeywordEnabled("EFFECT_HUE_VARIATION"))
				{
					material.EnableKeyword("SPDTREE_HUE_VARIATION");
					material.SetFloat(GClass1274.Int_34, 1f);
					if (renderer.sharedMaterial.HasProperty("_HueVariation"))
					{
						material.SetVector(GClass1274.Int_35, renderer.sharedMaterial.GetVector(GClass1274.Int_36));
					}
					if (renderer.sharedMaterial.HasProperty("_HueVariationColor"))
					{
						material.SetVector(GClass1274.Int_35, renderer.sharedMaterial.GetVector(GClass1274.Int_37));
					}
				}
				else
				{
					material.DisableKeyword("SPDTREE_HUE_VARIATION");
				}
			}
			break;
		}
		}
		IL_223:
		if (material == null)
		{
			MeshRenderer[] componentsInChildren2 = prototype.prefabObject.GetComponentsInChildren<MeshRenderer>();
			int k = 0;
			IL_315:
			while (k < componentsInChildren2.Length)
			{
				int l = 0;
				while (l < componentsInChildren2[k].sharedMaterials.Length)
				{
					if (!(componentsInChildren2[k].sharedMaterials[l].shader.name == GClass1262.SHADER_UNITY_STANDARD) && !(componentsInChildren2[k].sharedMaterials[l].shader.name == GClass1262.SHADER_UNITY_STANDARD_SPECULAR) && !(componentsInChildren2[k].sharedMaterials[l].shader.name == GClass1262.SHADER_GPUI_STANDARD) && !(componentsInChildren2[k].sharedMaterials[l].shader.name == GClass1262.SHADER_GPUI_STANDARD_SPECULAR))
					{
						l++;
					}
					else
					{
						material = new Material(Shader.Find(GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_STANDARD));
						IL_306:
						if (!(material != null))
						{
							k++;
							goto IL_315;
						}
						goto IL_320;
					}
				}
				goto IL_306;
			}
		}
		IL_320:
		if (material == null)
		{
			material = new Material(Shader.Find(GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_TREE));
			material.DisableKeyword("SPDTREE_HUE_VARIATION");
		}
		material.SetTexture(GClass1274.Int_41, prototype.billboard.albedoAtlasTexture);
		material.SetTexture(GClass1274.Int_42, prototype.billboard.normalAtlasTexture);
		material.SetFloat(GClass1274.Int_43, (float)prototype.billboard.frameCount);
		material.SetFloat(GClass1274.Int_44, 0.3f);
		material.DisableKeyword("_BILLBOARDFACECAMPOS_ON");
		if (prototype.billboard.billboardFaceCamPos)
		{
			material.EnableKeyword("_BILLBOARDFACECAMPOS_ON");
		}
		return material;
	}

	// Token: 0x060061FB RID: 25083 RVA: 0x0040E1C4 File Offset: 0x0040C3C4
	public static string GetBillboardShaderName(GPUInstancerPrototype prototype)
	{
		if (prototype.billboard == null)
		{
			return null;
		}
		if (prototype.billboard.useCustomBillboard && prototype.billboard.customBillboardMaterial != null && prototype.billboard.customBillboardMaterial.shader != null)
		{
			return prototype.billboard.customBillboardMaterial.shader.name;
		}
		string text = null;
		MeshRenderer[] componentsInChildren = prototype.prefabObject.GetComponentsInChildren<MeshRenderer>();
		int i = 0;
		IL_1B3:
		while (i < componentsInChildren.Length)
		{
			int j = 0;
			while (j < componentsInChildren[i].sharedMaterials.Length)
			{
				if (!(componentsInChildren[i].sharedMaterials[j].shader.name == GClass1262.SHADER_UNITY_STANDARD) && !(componentsInChildren[i].sharedMaterials[j].shader.name == GClass1262.SHADER_UNITY_STANDARD_SPECULAR) && !(componentsInChildren[i].sharedMaterials[j].shader.name == GClass1262.SHADER_GPUI_STANDARD) && !(componentsInChildren[i].sharedMaterials[j].shader.name == GClass1262.SHADER_GPUI_STANDARD_SPECULAR))
				{
					if (!(componentsInChildren[i].sharedMaterials[j].shader.name == GClass1262.SHADER_UNITY_TREE_CREATOR_LEAVES_OPTIMIZED) && !(componentsInChildren[i].sharedMaterials[j].shader.name == GClass1262.SHADER_GPUI_TREE_CREATOR_LEAVES_OPTIMIZED))
					{
						if (!(componentsInChildren[i].sharedMaterials[j].shader.name == GClass1262.SHADER_UNITY_TREE_SOFT_OCCLUSION_LEAVES) && !(componentsInChildren[i].sharedMaterials[j].shader.name == GClass1262.SHADER_GPUI_TREE_SOFT_OCCLUSION_LEAVES))
						{
							j++;
							continue;
						}
						text = GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_SOFTOCCLUSION;
					}
					else
					{
						text = GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_TREECREATOR;
					}
				}
				else
				{
					text = GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_STANDARD;
				}
				IL_1AC:
				if (text == null)
				{
					i++;
					goto IL_1B3;
				}
				goto IL_1BC;
			}
			goto IL_1AC;
		}
		IL_1BC:
		if (text == null)
		{
			text = GClass1262.SHADER_GPUI_BILLBOARD_2D_RENDERER_TREE;
		}
		return text;
	}

	// Token: 0x060061FC RID: 25084 RVA: 0x001B95C0 File Offset: 0x001B77C0
	public static bool IsBillboardGeneratedByDefault(GPUInstancerPrototype prototype)
	{
		return prototype.treeType == GPUInstancerTreeType.SpeedTree || prototype.treeType == GPUInstancerTreeType.TreeCreatorTree || (prototype.billboard != null && prototype.billboard.useCustomBillboard);
	}

	// Token: 0x060061FD RID: 25085 RVA: 0x0040E398 File Offset: 0x0040C598
	public static void ShowBillboardQuad(GPUInstancerPrototype prototype, Vector3 quadPos)
	{
		if (prototype.billboard.useCustomBillboard)
		{
			if (prototype.billboard.customBillboardMesh != null && prototype.billboard.customBillboardMaterial != null)
			{
				GameObject gameObject = new GameObject();
				gameObject.name = "GPUI Billboard (" + prototype.name + ")";
				MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
				MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.shadowCastingMode = (prototype.billboard.isBillboardShadowCasting ? ShadowCastingMode.On : ShadowCastingMode.Off);
				meshFilter.mesh = prototype.billboard.customBillboardMesh;
				meshRenderer.sharedMaterial = prototype.billboard.customBillboardMaterial;
				return;
			}
		}
		else
		{
			GameObject gameObject2 = new GameObject();
			gameObject2.name = "GPUI Billboard (" + prototype.name + ")";
			MeshFilter meshFilter2 = gameObject2.AddComponent<MeshFilter>();
			MeshRenderer meshRenderer2 = gameObject2.AddComponent<MeshRenderer>();
			meshRenderer2.shadowCastingMode = ShadowCastingMode.Off;
			meshFilter2.mesh = GClass1274.GenerateQuadMesh(prototype.billboard.quadSize, prototype.billboard.quadSize, new Rect?(new Rect(0f, 0f, 1f, 1f)), true, 0f, prototype.billboard.yPivotOffset);
			meshRenderer2.sharedMaterial = GClass1274.GetBillboardMaterial(prototype);
		}
	}

	// Token: 0x060061FE RID: 25086 RVA: 0x001B95EB File Offset: 0x001B77EB
	public static void RemoveAssetsOfType(UnityEngine.Object baseAsset, Type type)
	{
	}

	// Token: 0x060061FF RID: 25087 RVA: 0x001B95ED File Offset: 0x001B77ED
	public static void RemoveUnusedAssets<T>(UnityEngine.Object baseAsset, List<T> prototypeList, Type prototypeType) where T : GPUInstancerPrototype
	{
	}

	// Token: 0x06006200 RID: 25088 RVA: 0x001B95EF File Offset: 0x001B77EF
	public static void AddObjectToAsset(UnityEngine.Object baseAsset, UnityEngine.Object objectToAdd)
	{
	}

	// Token: 0x06006201 RID: 25089 RVA: 0x001B95F1 File Offset: 0x001B77F1
	public static void SetPrototypeListFromAssets<T>(UnityEngine.Object baseAsset, List<T> prototypeList, Type prototypeType) where T : GPUInstancerPrototype
	{
	}

	// Token: 0x06006202 RID: 25090 RVA: 0x001B95F3 File Offset: 0x001B77F3
	public static string GetAssetGUID(UnityEngine.Object assetObject)
	{
		return null;
	}

	// Token: 0x06006203 RID: 25091 RVA: 0x0040E4D4 File Offset: 0x0040C6D4
	public static void CalculateSpatialPartitioningValuesFromTerrain(GClass1273<GClass1258> spData, Terrain terrain, float maxDetailDistance, float preferedCellSize = 0f)
	{
		GClass1274.Class880 @class = new GClass1274.Class880();
		@class.spData = spData;
		if (preferedCellSize == 0f)
		{
			preferedCellSize = maxDetailDistance / 2f;
		}
		float num = Mathf.Max(terrain.terrainData.size.x, terrain.terrainData.size.z);
		@class.spData.cellRowAndCollumnCountPerTerrain = Mathf.FloorToInt(num / preferedCellSize);
		if (@class.spData.cellRowAndCollumnCountPerTerrain == 0)
		{
			@class.spData.cellRowAndCollumnCountPerTerrain = 1;
		}
		else if (terrain.terrainData.detailResolution % @class.spData.cellRowAndCollumnCountPerTerrain != 0 || (terrain.terrainData.heightmapResolution - 1) % @class.spData.cellRowAndCollumnCountPerTerrain != 0)
		{
			int num2 = GClass1274.GCD(terrain.terrainData.detailResolution, terrain.terrainData.heightmapResolution - 1);
			List<int> list = GClass1274.GetDivisors(num2).ToList<int>();
			list.Add(num2);
			list.RemoveAll(new Predicate<int>(@class.method_0));
			if (list.Any<int>())
			{
				@class.spData.cellRowAndCollumnCountPerTerrain = list.Last<int>();
			}
		}
		float num3 = terrain.terrainData.size.x / (float)@class.spData.cellRowAndCollumnCountPerTerrain;
		float y = terrain.terrainData.size.y;
		float num4 = terrain.terrainData.size.z / (float)@class.spData.cellRowAndCollumnCountPerTerrain;
		float num5 = maxDetailDistance * 2.5f;
		for (int i = 0; i < @class.spData.cellRowAndCollumnCountPerTerrain; i++)
		{
			for (int j = 0; j < @class.spData.cellRowAndCollumnCountPerTerrain; j++)
			{
				GClass1259 gclass = new GClass1259(j, i);
				gclass.cellBounds = new Bounds(new Vector3(terrain.transform.position.x + (float)j * num3 + num3 / 2f, terrain.transform.position.y + y / 2f, terrain.transform.position.z + (float)i * num4 + num4 / 2f), new Vector3(num3 + num5, y + num5, num4 + num5));
				gclass.cellInnerBounds = new Bounds(new Vector3(terrain.transform.position.x + (float)j * num3 + num3 / 2f, terrain.transform.position.y + y / 2f, terrain.transform.position.z + (float)i * num4 + num4 / 2f), new Vector3(num3, y, num4));
				gclass.instanceStartPosition = new Vector3(terrain.transform.position.x + (float)j * num3, terrain.transform.position.y, terrain.transform.position.z + (float)i * num4);
				@class.spData.AddCell(gclass);
			}
		}
	}

	// Token: 0x06006204 RID: 25092 RVA: 0x0040E7D4 File Offset: 0x0040C9D4
	public static void GenerateInstancedShadersForGameObject(GPUInstancerPrototype prototype)
	{
		if (prototype.prefabObject == null)
		{
			return;
		}
		MeshRenderer[] componentsInChildren = prototype.prefabObject.GetComponentsInChildren<MeshRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				if (!(sharedMaterials[j] == null) && !(sharedMaterials[j].shader == null))
				{
					if (GClass1262.gpuiSettings.shaderBindings.IsShadersInstancedVersionExists(sharedMaterials[j].shader.name, null))
					{
						if (!GClass1262.gpuiSettings.disableAutoVariantHandling)
						{
							GClass1262.gpuiSettings.AddShaderVariantToCollection(sharedMaterials[j], null);
						}
					}
					else if (!Application.isPlaying)
					{
						if (GClass1274.IsShaderInstanced(sharedMaterials[j].shader))
						{
							GClass1262.gpuiSettings.shaderBindings.AddShaderInstance(sharedMaterials[j].shader.name, sharedMaterials[j].shader, true, null);
							if (!GClass1262.gpuiSettings.disableAutoVariantHandling)
							{
								GClass1262.gpuiSettings.AddShaderVariantToCollection(sharedMaterials[j], null);
							}
						}
						else if (!GClass1262.gpuiSettings.disableAutoShaderConversion)
						{
							Shader shader = GClass1274.CreateInstancedShader(sharedMaterials[j].shader, false);
							if (shader != null)
							{
								GClass1262.gpuiSettings.shaderBindings.AddShaderInstance(sharedMaterials[j].shader.name, shader, false, null);
								if (!GClass1262.gpuiSettings.disableAutoVariantHandling)
								{
									GClass1262.gpuiSettings.AddShaderVariantToCollection(sharedMaterials[j], null);
								}
							}
						}
					}
				}
			}
		}
		if (prototype.useGeneratedBillboard && prototype.billboard != null && !GClass1262.gpuiSettings.disableAutoVariantHandling)
		{
			GClass1262.gpuiSettings.AddShaderVariantToCollection(GClass1274.GetBillboardMaterial(prototype), null);
		}
	}

	// Token: 0x06006205 RID: 25093 RVA: 0x001B95F6 File Offset: 0x001B77F6
	public static bool IsShaderInstanced(Shader shader)
	{
		return false;
	}

	// Token: 0x06006206 RID: 25094 RVA: 0x001B95F9 File Offset: 0x001B77F9
	public static Shader CreateInstancedShader(Shader originalShader, bool useOriginal = false)
	{
		return null;
	}

	// Token: 0x06006207 RID: 25095 RVA: 0x0040E978 File Offset: 0x0040CB78
	public static T[] MirrorAndFlatten<T>(this T[,] array2D)
	{
		T[] array = new T[array2D.GetLength(0) * array2D.GetLength(1)];
		for (int i = 0; i < array2D.GetLength(0); i++)
		{
			for (int j = 0; j < array2D.GetLength(1); j++)
			{
				array[j + i * array2D.GetLength(0)] = array2D[i, j];
			}
		}
		return array;
	}

	// Token: 0x06006208 RID: 25096 RVA: 0x0040E9D8 File Offset: 0x0040CBD8
	public static T[] MirrorAndFlatten<T>(this T[,] array2D, int xBase, int yBase, int width, int height)
	{
		T[] array = new T[width * height];
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				array[j + i * width] = array2D[i + yBase, j + xBase];
			}
		}
		return array;
	}

	// Token: 0x06006209 RID: 25097 RVA: 0x001B95FC File Offset: 0x001B77FC
	public static float Range(this System.Random prng, float min, float max)
	{
		return (float)((double)min + prng.NextDouble() * (double)(max - min));
	}

	// Token: 0x0600620A RID: 25098 RVA: 0x0040EA20 File Offset: 0x0040CC20
	public static void Matrix4x4ToFloatArray(this Matrix4x4 matrix4x4, float[] floatArray)
	{
		floatArray[0] = matrix4x4[0, 0];
		floatArray[1] = matrix4x4[1, 0];
		floatArray[2] = matrix4x4[2, 0];
		floatArray[3] = matrix4x4[3, 0];
		floatArray[4] = matrix4x4[0, 1];
		floatArray[5] = matrix4x4[1, 1];
		floatArray[6] = matrix4x4[2, 1];
		floatArray[7] = matrix4x4[3, 1];
		floatArray[8] = matrix4x4[0, 2];
		floatArray[9] = matrix4x4[1, 2];
		floatArray[10] = matrix4x4[2, 2];
		floatArray[11] = matrix4x4[3, 2];
		floatArray[12] = matrix4x4[0, 3];
		floatArray[13] = matrix4x4[1, 3];
		floatArray[14] = matrix4x4[2, 3];
		floatArray[15] = matrix4x4[3, 3];
	}

	// Token: 0x0600620B RID: 25099 RVA: 0x0040EAF4 File Offset: 0x0040CCF4
	public static Matrix4x4 Matrix4x4FromString(string matrixStr)
	{
		Matrix4x4 result = default(Matrix4x4);
		string[] array = matrixStr.Split(';', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			result[i / 4, i % 4] = float.Parse(array[i]);
		}
		return result;
	}

	// Token: 0x0600620C RID: 25100 RVA: 0x0040EB38 File Offset: 0x0040CD38
	public static string Matrix4x4ToString(Matrix4x4 matrix4x4)
	{
		string text = matrix4x4.ToString().Replace("\n", ";").Replace("\t", ";");
		return text.Substring(0, text.Length - 1);
	}

	// Token: 0x0600620D RID: 25101 RVA: 0x0040EB84 File Offset: 0x0040CD84
	public static void SetMatrix4x4ToTransform(this Transform transform, Matrix4x4 matrix)
	{
		transform.position = matrix.GetColumn(3);
		transform.localScale = new Vector3(matrix.GetColumn(0).magnitude, matrix.GetColumn(1).magnitude, matrix.GetColumn(2).magnitude);
		transform.rotation = Quaternion.LookRotation(matrix.GetColumn(2), matrix.GetColumn(1));
	}

	// Token: 0x0600620E RID: 25102 RVA: 0x0040EC04 File Offset: 0x0040CE04
	public static float[] Matrix4x4ToFloatArray(this Matrix4x4 matrix4x4)
	{
		float[] array = new float[16];
		matrix4x4.Matrix4x4ToFloatArray(array);
		return array;
	}

	// Token: 0x0600620F RID: 25103 RVA: 0x001B960D File Offset: 0x001B780D
	public static void SetDataSingle(this ComputeBuffer computeBuffer, Matrix4x4[] data, int managedBufferStartIndex, int computeBufferStartIndex)
	{
		computeBuffer.SetData(data, managedBufferStartIndex, computeBufferStartIndex, 1);
	}

	// Token: 0x06006210 RID: 25104 RVA: 0x001B9619 File Offset: 0x001B7819
	public static void SetDataPartial(this ComputeBuffer computeBuffer, Matrix4x4[] data, int managedBufferStartIndex, int computeBufferStartIndex, int count, ComputeBuffer managedBuffer = null, Matrix4x4[] managedData = null)
	{
		if (managedBufferStartIndex == 0 && computeBufferStartIndex == 0 && count == data.Length)
		{
			computeBuffer.SetData(data);
		}
		computeBuffer.SetData(data, managedBufferStartIndex, computeBufferStartIndex, count);
	}

	// Token: 0x06006211 RID: 25105 RVA: 0x0040EC24 File Offset: 0x0040CE24
	public static void CopyComputeBuffer(this ComputeBuffer computeBuffer, int computeBufferStartIndex, int count, ComputeBuffer managedBuffer)
	{
		GClass1262.computeBufferSetDataPartial.SetBuffer(GClass1262.computeBufferSetDataPartialKernelId, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, computeBuffer);
		GClass1262.computeBufferSetDataPartial.SetBuffer(GClass1262.computeBufferSetDataPartialKernelId, GClass1262.GClass1265.BUFFER_PARAMETER_MANAGED_BUFFER_DATA, managedBuffer);
		GClass1262.computeBufferSetDataPartial.SetInt(GClass1262.GClass1265.BUFFER_PARAMETER_COMPUTE_BUFFER_START_INDEX, computeBufferStartIndex);
		GClass1262.computeBufferSetDataPartial.SetInt(GClass1262.GClass1265.BUFFER_PARAMETER_COUNT, count);
		GClass1262.computeBufferSetDataPartial.Dispatch(GClass1262.computeBufferSetDataPartialKernelId, Mathf.CeilToInt((float)count / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
	}

	// Token: 0x06006212 RID: 25106 RVA: 0x0040EC9C File Offset: 0x0040CE9C
	public static ComputeBuffer MergeComputeBuffers(this ComputeBuffer computeBuffer, ComputeBuffer bufferToMerge, bool releaseMergedBuffers)
	{
		ComputeBuffer computeBuffer2 = new ComputeBuffer(computeBuffer.count + bufferToMerge.count, computeBuffer.stride);
		GClass1262.computeBufferSetDataPartial.SetBuffer(GClass1262.computeBufferSetDataPartialKernelId, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, computeBuffer2);
		GClass1262.computeBufferSetDataPartial.SetBuffer(GClass1262.computeBufferSetDataPartialKernelId, GClass1262.GClass1265.BUFFER_PARAMETER_MANAGED_BUFFER_DATA, computeBuffer);
		GClass1262.computeBufferSetDataPartial.SetInt(GClass1262.GClass1265.BUFFER_PARAMETER_COMPUTE_BUFFER_START_INDEX, 0);
		GClass1262.computeBufferSetDataPartial.SetInt(GClass1262.GClass1265.BUFFER_PARAMETER_COUNT, computeBuffer.count);
		GClass1262.computeBufferSetDataPartial.Dispatch(GClass1262.computeBufferSetDataPartialKernelId, Mathf.CeilToInt((float)computeBuffer.count / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
		GClass1262.computeBufferSetDataPartial.SetBuffer(GClass1262.computeBufferSetDataPartialKernelId, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, computeBuffer2);
		GClass1262.computeBufferSetDataPartial.SetBuffer(GClass1262.computeBufferSetDataPartialKernelId, GClass1262.GClass1265.BUFFER_PARAMETER_MANAGED_BUFFER_DATA, bufferToMerge);
		GClass1262.computeBufferSetDataPartial.SetInt(GClass1262.GClass1265.BUFFER_PARAMETER_COMPUTE_BUFFER_START_INDEX, computeBuffer.count);
		GClass1262.computeBufferSetDataPartial.SetInt(GClass1262.GClass1265.BUFFER_PARAMETER_COUNT, bufferToMerge.count);
		GClass1262.computeBufferSetDataPartial.Dispatch(GClass1262.computeBufferSetDataPartialKernelId, Mathf.CeilToInt((float)bufferToMerge.count / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
		if (releaseMergedBuffers)
		{
			computeBuffer.Release();
			bufferToMerge.Release();
		}
		return computeBuffer2;
	}

	// Token: 0x06006213 RID: 25107 RVA: 0x0040EDBC File Offset: 0x0040CFBC
	public static void SetGlobalPositionOffset(GPUInstancerManager manager, Vector3 offsetPosition)
	{
		if (manager.runtimeDataList != null)
		{
			manager.SetGlobalPositionOffset(offsetPosition);
			foreach (GClass1270 gclass in manager.runtimeDataList)
			{
				if (gclass == null)
				{
					Debug.LogWarning("SetGlobalPositionOffset called before manager initialization. Offset will not be applied.");
					break;
				}
				if (gclass.instanceCount == 0 || gclass.bufferSize == 0)
				{
					break;
				}
				if (gclass.transformationMatrixVisibilityBuffer == null)
				{
					Debug.LogWarning("SetGlobalPositionOffset called before buffers are initialized. Offset will not be applied.");
					break;
				}
				GClass1262.computeRuntimeModification.SetBuffer(GClass1262.computeBufferTransformOffsetId, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, gclass.transformationMatrixVisibilityBuffer);
				GClass1262.computeRuntimeModification.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_BUFFER_SIZE, gclass.bufferSize);
				GClass1262.computeRuntimeModification.SetVector(GClass1262.GClass1269.BUFFER_PARAMETER_POSITION_OFFSET, offsetPosition);
				GClass1262.computeRuntimeModification.Dispatch(GClass1262.computeBufferTransformOffsetId, Mathf.CeilToInt((float)gclass.bufferSize / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
			}
		}
	}

	// Token: 0x06006214 RID: 25108 RVA: 0x0040EECC File Offset: 0x0040D0CC
	public static void RemoveInstancesInsideBounds(ComputeBuffer instanceDataBuffer, Vector3 center, Vector3 extents, float offset)
	{
		if (instanceDataBuffer != null)
		{
			GClass1262.computeRuntimeModification.SetBuffer(GClass1262.computeRemoveInsideBoundsId, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, instanceDataBuffer);
			GClass1262.computeRuntimeModification.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_BUFFER_SIZE, instanceDataBuffer.count);
			GClass1262.computeRuntimeModification.SetVector(GClass1262.GClass1264.BUFFER_PARAMETER_BOUNDS_CENTER, center);
			GClass1262.computeRuntimeModification.SetVector(GClass1262.GClass1264.BUFFER_PARAMETER_BOUNDS_EXTENTS, extents + Vector3.one * offset);
			GClass1262.computeRuntimeModification.Dispatch(GClass1262.computeRemoveInsideBoundsId, Mathf.CeilToInt((float)instanceDataBuffer.count / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
		}
	}

	// Token: 0x06006215 RID: 25109 RVA: 0x0040EF68 File Offset: 0x0040D168
	public static void RemoveInstancesInsideBoxCollider(ComputeBuffer instanceDataBuffer, BoxCollider boxCollider, float offset)
	{
		if (instanceDataBuffer != null)
		{
			GClass1262.computeRuntimeModification.SetBuffer(GClass1262.computeRemoveInsideBoxId, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, instanceDataBuffer);
			GClass1262.computeRuntimeModification.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_BUFFER_SIZE, instanceDataBuffer.count);
			GClass1262.computeRuntimeModification.SetVector(GClass1262.GClass1264.BUFFER_PARAMETER_BOUNDS_CENTER, boxCollider.center);
			GClass1262.computeRuntimeModification.SetVector(GClass1262.GClass1264.BUFFER_PARAMETER_BOUNDS_EXTENTS, boxCollider.size / 2f + Vector3.one * offset);
			GClass1262.computeRuntimeModification.SetMatrix(GClass1262.GClass1269.BUFFER_PARAMETER_MODIFIER_TRANSFORM, boxCollider.transform.localToWorldMatrix);
			GClass1262.computeRuntimeModification.Dispatch(GClass1262.computeRemoveInsideBoxId, Mathf.CeilToInt((float)instanceDataBuffer.count / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
		}
	}

	// Token: 0x06006216 RID: 25110 RVA: 0x0040F030 File Offset: 0x0040D230
	public static void RemoveInstancesInsideSphereCollider(ComputeBuffer instanceDataBuffer, SphereCollider sphereCollider, float offset)
	{
		if (instanceDataBuffer != null)
		{
			GClass1262.computeRuntimeModification.SetBuffer(GClass1262.computeRemoveInsideSphereId, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, instanceDataBuffer);
			GClass1262.computeRuntimeModification.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_BUFFER_SIZE, instanceDataBuffer.count);
			GClass1262.computeRuntimeModification.SetVector(GClass1262.GClass1264.BUFFER_PARAMETER_BOUNDS_CENTER, sphereCollider.center + sphereCollider.transform.position);
			GClass1262.computeRuntimeModification.SetFloat(GClass1262.GClass1269.BUFFER_PARAMETER_MODIFIER_RADIUS, sphereCollider.radius * Mathf.Max(Mathf.Max(sphereCollider.transform.localScale.x, sphereCollider.transform.localScale.y), sphereCollider.transform.localScale.z) + offset);
			GClass1262.computeRuntimeModification.Dispatch(GClass1262.computeRemoveInsideSphereId, Mathf.CeilToInt((float)instanceDataBuffer.count / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
		}
	}

	// Token: 0x06006217 RID: 25111 RVA: 0x0040F10C File Offset: 0x0040D30C
	public static void RemoveInstancesInsideCapsuleCollider(ComputeBuffer instanceDataBuffer, CapsuleCollider capsuleCollider, float offset)
	{
		if (instanceDataBuffer != null)
		{
			GClass1262.computeRuntimeModification.SetBuffer(GClass1262.computeRemoveInsideCapsuleId, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, instanceDataBuffer);
			GClass1262.computeRuntimeModification.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_BUFFER_SIZE, instanceDataBuffer.count);
			GClass1262.computeRuntimeModification.SetVector(GClass1262.GClass1264.BUFFER_PARAMETER_BOUNDS_CENTER, capsuleCollider.center);
			GClass1262.computeRuntimeModification.SetFloat(GClass1262.GClass1269.BUFFER_PARAMETER_MODIFIER_RADIUS, capsuleCollider.radius * Mathf.Max(Mathf.Max((capsuleCollider.direction == 0) ? 0f : capsuleCollider.transform.localScale.x, (capsuleCollider.direction == 1) ? 0f : capsuleCollider.transform.localScale.y), (capsuleCollider.direction == 2) ? 0f : capsuleCollider.transform.localScale.z) + offset);
			GClass1262.computeRuntimeModification.SetFloat(GClass1262.GClass1269.BUFFER_PARAMETER_MODIFIER_HEIGHT, capsuleCollider.height * ((capsuleCollider.direction == 0) ? capsuleCollider.transform.localScale.x : ((capsuleCollider.direction == 1) ? capsuleCollider.transform.localScale.y : ((capsuleCollider.direction == 2) ? capsuleCollider.transform.localScale.z : 0f))));
			GClass1262.computeRuntimeModification.SetMatrix(GClass1262.GClass1269.BUFFER_PARAMETER_MODIFIER_TRANSFORM, capsuleCollider.transform.localToWorldMatrix);
			GClass1262.computeRuntimeModification.SetVector(GClass1262.GClass1269.BUFFER_PARAMETER_MODIFIER_AXIS, (capsuleCollider.direction == 0) ? Vector3.right : ((capsuleCollider.direction == 1) ? Vector3.up : Vector3.forward));
			GClass1262.computeRuntimeModification.Dispatch(GClass1262.computeRemoveInsideCapsuleId, Mathf.CeilToInt((float)instanceDataBuffer.count / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
		}
	}

	// Token: 0x06006218 RID: 25112 RVA: 0x0040F2C4 File Offset: 0x0040D4C4
	public static void InitializeWithMatrix4x4Array(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prototype, Matrix4x4[] matrix4x4Array)
	{
		prototype.enableRuntimeModifications = false;
		prefabManager.InitializeRuntimeDataAndBuffers(false);
		GClass1270 gclass = prefabManager.GetRuntimeData(prototype, false);
		if (gclass == null)
		{
			gclass = prefabManager.InitializeRuntimeDataForPrefabPrototype(prototype, 0);
			if (gclass == null)
			{
				Debug.LogError("Can not find runtime data for prototype: " + ((prototype != null) ? prototype.ToString() : null) + ". Please check if the prototype was added to the Prefab Manager.");
				return;
			}
		}
		gclass.instanceDataArray = matrix4x4Array;
		gclass.bufferSize = matrix4x4Array.Length;
		gclass.instanceCount = matrix4x4Array.Length;
		GClass1274.ReleaseInstanceBuffers<GClass1270>(gclass);
		if (prototype.treeType == GPUInstancerTreeType.SpeedTree || prototype.treeType == GPUInstancerTreeType.SpeedTree8 || prototype.treeType == GPUInstancerTreeType.TreeCreatorTree)
		{
			GPUInstancerManager.AddTreeProxy(prototype, gclass);
		}
		GClass1274.InitializeGPUBuffer<GClass1270>(gclass);
	}

	// Token: 0x06006219 RID: 25113 RVA: 0x0040F360 File Offset: 0x0040D560
	public static void UpdateVisibilityBufferWithMatrix4x4Array(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prototype, Matrix4x4[] matrix4x4Array, int arrayStartIndex = 0, int bufferStartIndex = 0, int count = 0)
	{
		GClass1270 runtimeData = prefabManager.GetRuntimeData(prototype, true);
		if (runtimeData == null)
		{
			return;
		}
		if (runtimeData.bufferSize == 0)
		{
			Debug.LogError("Can not find runtime data for prototype: " + ((prototype != null) ? prototype.ToString() : null) + ". Please check if the prototype was added to the Prefab Manager and the initialize method was called before update.");
			return;
		}
		if (count > 0)
		{
			runtimeData.transformationMatrixVisibilityBuffer.SetData(matrix4x4Array, arrayStartIndex, bufferStartIndex, count);
			return;
		}
		runtimeData.transformationMatrixVisibilityBuffer.SetData(matrix4x4Array);
	}

	// Token: 0x0600621A RID: 25114 RVA: 0x0040F3C8 File Offset: 0x0040D5C8
	public static void CopyTextureWithComputeShader(Texture source, Texture destination, int offsetX, int sourceMip = 0, int destinationMip = 0, bool reverseZ = true)
	{
		GClass1262.computeTextureUtils.SetTexture(GClass1262.computeTextureUtilsCopyTextureId, GClass1262.GClass1266.SOURCE_TEXTURE, source, sourceMip);
		GClass1262.computeTextureUtils.SetTexture(GClass1262.computeTextureUtilsCopyTextureId, GClass1262.GClass1266.DESTINATION_TEXTURE, destination, destinationMip);
		GClass1262.computeTextureUtils.SetInt(GClass1262.GClass1266.OFFSET_X, offsetX);
		GClass1262.computeTextureUtils.SetInt(GClass1262.GClass1266.SOURCE_SIZE_X, source.width);
		GClass1262.computeTextureUtils.SetInt(GClass1262.GClass1266.SOURCE_SIZE_Y, source.height);
		GClass1262.computeTextureUtils.SetBool(GClass1262.GClass1266.REVERSE_Z, reverseZ);
		GClass1262.computeTextureUtils.Dispatch(GClass1262.computeTextureUtilsCopyTextureId, Mathf.CeilToInt((float)source.width / GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D), Mathf.CeilToInt((float)source.height / GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D), 1);
	}

	// Token: 0x0600621B RID: 25115 RVA: 0x0040F484 File Offset: 0x0040D684
	public static void ReduceTextureWithComputeShader(Texture source, Texture destination, int offsetX)
	{
		GClass1262.computeTextureUtils.SetTexture(1, GClass1262.GClass1266.SOURCE_TEXTURE, source);
		GClass1262.computeTextureUtils.SetTexture(1, GClass1262.GClass1266.DESTINATION_TEXTURE, destination);
		GClass1262.computeTextureUtils.SetInt(GClass1262.GClass1266.OFFSET_X, offsetX);
		GClass1262.computeTextureUtils.SetInt(GClass1262.GClass1266.SOURCE_SIZE_X, source.width);
		GClass1262.computeTextureUtils.SetInt(GClass1262.GClass1266.SOURCE_SIZE_Y, source.height);
		GClass1262.computeTextureUtils.SetInt(GClass1262.GClass1266.DESTINATION_SIZE_X, destination.width);
		GClass1262.computeTextureUtils.SetInt(GClass1262.GClass1266.DESTINATION_SIZE_Y, destination.height);
		GClass1262.computeTextureUtils.Dispatch(1, Mathf.CeilToInt((float)destination.width / GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D), Mathf.CeilToInt((float)destination.height / GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D), 1);
	}

	// Token: 0x0600621C RID: 25116 RVA: 0x0040F548 File Offset: 0x0040D748
	public static void StartListening(GPUInstancerEventType eventType, UnityAction listener)
	{
		if (GClass1274.Dictionary_0 == null)
		{
			GClass1274.Dictionary_0 = new Dictionary<GPUInstancerEventType, UnityEvent>();
		}
		UnityEvent unityEvent = null;
		if (GClass1274.Dictionary_0.TryGetValue(eventType, out unityEvent))
		{
			unityEvent.RemoveListener(listener);
			unityEvent.AddListener(listener);
			return;
		}
		unityEvent = new UnityEvent();
		unityEvent.AddListener(listener);
		GClass1274.Dictionary_0.Add(eventType, unityEvent);
	}

	// Token: 0x0600621D RID: 25117 RVA: 0x0040F5A0 File Offset: 0x0040D7A0
	public static void StopListening(GPUInstancerEventType eventType, UnityAction listener)
	{
		if (GClass1274.Dictionary_0 == null)
		{
			return;
		}
		UnityEvent unityEvent = null;
		if (GClass1274.Dictionary_0.TryGetValue(eventType, out unityEvent))
		{
			unityEvent.RemoveListener(listener);
		}
	}

	// Token: 0x0600621E RID: 25118 RVA: 0x0040F5D0 File Offset: 0x0040D7D0
	public static void TriggerEvent(GPUInstancerEventType eventType)
	{
		if (GClass1274.Dictionary_0 != null && GClass1274.Dictionary_0.ContainsKey(eventType))
		{
			UnityEvent unityEvent = null;
			if (GClass1274.Dictionary_0.TryGetValue(eventType, out unityEvent))
			{
				unityEvent.Invoke();
			}
			return;
		}
	}

	// Token: 0x0600621F RID: 25119 RVA: 0x001B963A File Offset: 0x001B783A
	public static void VersionControlCheckout(UnityEngine.Object assetObject)
	{
	}

	// Token: 0x06006220 RID: 25120 RVA: 0x001B963C File Offset: 0x001B783C
	public static void VersionControlCheckout(string path)
	{
	}

	// Token: 0x06006221 RID: 25121 RVA: 0x0040F60C File Offset: 0x0040D80C
	public static void SetPlatformDependentVariables()
	{
		GPUIPlatform platform = GClass1274.DeterminePlatform();
		GClass1274.matrixHandlingType = GClass1262.gpuiSettings.GetMatrixHandlingType(platform);
		switch (GClass1262.gpuiSettings.GetComputeThreadCount(platform))
		{
		case GPUIComputeThreadCount.x64:
			GClass1262.COMPUTE_SHADER_THREAD_COUNT = 64f;
			GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D = 8f;
			return;
		case GPUIComputeThreadCount.x128:
			GClass1262.COMPUTE_SHADER_THREAD_COUNT = 128f;
			GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D = 8f;
			return;
		case GPUIComputeThreadCount.x256:
			GClass1262.COMPUTE_SHADER_THREAD_COUNT = 256f;
			GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D = 16f;
			return;
		case GPUIComputeThreadCount.x512:
			GClass1262.COMPUTE_SHADER_THREAD_COUNT = 512f;
			GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D = 16f;
			return;
		case GPUIComputeThreadCount.x1024:
			GClass1262.COMPUTE_SHADER_THREAD_COUNT = 1024f;
			GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D = 32f;
			return;
		default:
			GClass1262.COMPUTE_SHADER_THREAD_COUNT = 512f;
			GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D = 16f;
			return;
		}
	}

	// Token: 0x06006222 RID: 25122 RVA: 0x0040F6D4 File Offset: 0x0040D8D4
	public static GPUIPlatform DeterminePlatform()
	{
		switch (SystemInfo.graphicsDeviceType)
		{
		case GraphicsDeviceType.OpenGLES3:
			return GPUIPlatform.GLES31;
		case GraphicsDeviceType.PlayStation4:
			return GPUIPlatform.PS4;
		case GraphicsDeviceType.XboxOne:
			return GPUIPlatform.XBoxOne;
		case GraphicsDeviceType.Metal:
			return GPUIPlatform.Metal;
		case GraphicsDeviceType.OpenGLCore:
			return GPUIPlatform.OpenGLCore;
		case GraphicsDeviceType.Vulkan:
			return GPUIPlatform.Vulkan;
		}
		return GPUIPlatform.Default;
	}

	// Token: 0x06006223 RID: 25123 RVA: 0x001B963E File Offset: 0x001B783E
	public static void UpdatePlatformDependentFiles()
	{
	}

	// Token: 0x04005767 RID: 22375
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("_HealthyDryNoiseTexture");

	// Token: 0x04005768 RID: 22376
	[NonSerialized]
	public static int Int_1 = Shader.PropertyToID("_NoiseSpread");

	// Token: 0x04005769 RID: 22377
	[NonSerialized]
	public static int Int_2 = Shader.PropertyToID("_WindWaveNormalTexture");

	// Token: 0x0400576A RID: 22378
	[NonSerialized]
	public static int Int_3 = Shader.PropertyToID("_WindVector");

	// Token: 0x0400576B RID: 22379
	[NonSerialized]
	public static int Int_4 = Shader.PropertyToID("_HeightMap");

	// Token: 0x0400576C RID: 22380
	[NonSerialized]
	public static int Int_5 = Shader.PropertyToID("_HeightResolution");

	// Token: 0x0400576D RID: 22381
	[NonSerialized]
	public static int Int_6 = Shader.PropertyToID("_TerrainWorldPos");

	// Token: 0x0400576E RID: 22382
	[NonSerialized]
	public static int Int_7 = Shader.PropertyToID("_TerrainSize");

	// Token: 0x0400576F RID: 22383
	[NonSerialized]
	public static int Int_8 = Shader.PropertyToID("_TerrainNormalMap");

	// Token: 0x04005770 RID: 22384
	[NonSerialized]
	public static int Int_9 = Shader.PropertyToID("_GradientNormalHeight");

	// Token: 0x04005771 RID: 22385
	[NonSerialized]
	public static int Int_10 = Shader.PropertyToID("_NormalMap");

	// Token: 0x04005772 RID: 22386
	[NonSerialized]
	public static int Int_11 = Shader.PropertyToID("_AlphaMapArray");

	// Token: 0x04005773 RID: 22387
	[NonSerialized]
	public static int Int_12 = Shader.PropertyToID("_AlphaChannelMask");

	// Token: 0x04005774 RID: 22388
	[NonSerialized]
	public static int Int_13 = Shader.PropertyToID("_DensityMapArray");

	// Token: 0x04005775 RID: 22389
	[NonSerialized]
	public static int Int_14 = Shader.PropertyToID("_DensityMapIndex");

	// Token: 0x04005776 RID: 22390
	[NonSerialized]
	public static int Int_15 = Shader.PropertyToID("_DensityChanelMask");

	// Token: 0x04005777 RID: 22391
	[NonSerialized]
	public static int Int_16 = Shader.PropertyToID("_DensityMinMax");

	// Token: 0x04005778 RID: 22392
	[NonSerialized]
	public static int Int_17 = Shader.PropertyToID("_CutoffFade");

	// Token: 0x04005779 RID: 22393
	[NonSerialized]
	public static int Int_18 = Shader.PropertyToID("_AmbientOcclusion");

	// Token: 0x0400577A RID: 22394
	[NonSerialized]
	public static int Int_19 = Shader.PropertyToID("_GradientPower");

	// Token: 0x0400577B RID: 22395
	[NonSerialized]
	public static int Int_20 = Shader.PropertyToID("_WindWaveTintColor");

	// Token: 0x0400577C RID: 22396
	[NonSerialized]
	public static int Int_21 = Shader.PropertyToID("_WindIdleSway");

	// Token: 0x0400577D RID: 22397
	[NonSerialized]
	public static int Int_22 = Shader.PropertyToID("_WindWavesOn");

	// Token: 0x0400577E RID: 22398
	[NonSerialized]
	public static int Int_23 = Shader.PropertyToID("_WindWaveSize");

	// Token: 0x0400577F RID: 22399
	[NonSerialized]
	public static int Int_24 = Shader.PropertyToID("_WindWaveTint");

	// Token: 0x04005780 RID: 22400
	[NonSerialized]
	public static int Int_25 = Shader.PropertyToID("_WindWaveSway");

	// Token: 0x04005781 RID: 22401
	[NonSerialized]
	public static int Int_26 = Shader.PropertyToID("_IsBillboard");

	// Token: 0x04005782 RID: 22402
	[NonSerialized]
	public static int Int_27 = Shader.PropertyToID("_MainTex");

	// Token: 0x04005783 RID: 22403
	[NonSerialized]
	public static int Int_28 = Shader.PropertyToID("_HealthyColor");

	// Token: 0x04005784 RID: 22404
	[NonSerialized]
	public static int Int_29 = Shader.PropertyToID("_DryColor");

	// Token: 0x04005785 RID: 22405
	[NonSerialized]
	public static int Int_30 = Shader.PropertyToID("_MainTexture");

	// Token: 0x04005786 RID: 22406
	[NonSerialized]
	public static int Int_31 = Shader.PropertyToID("_GPUIBillboardBrightness");

	// Token: 0x04005787 RID: 22407
	[NonSerialized]
	public static int Int_32 = Shader.PropertyToID("_GPUIBillboardCutoffOverride");

	// Token: 0x04005788 RID: 22408
	[NonSerialized]
	public static int Int_33 = Shader.PropertyToID("_IsLinearSpace");

	// Token: 0x04005789 RID: 22409
	[NonSerialized]
	public static int Int_34 = Shader.PropertyToID("_UseSPDHueVariation");

	// Token: 0x0400578A RID: 22410
	[NonSerialized]
	public static int Int_35 = Shader.PropertyToID("_SPDHueVariation");

	// Token: 0x0400578B RID: 22411
	[NonSerialized]
	public static int Int_36 = Shader.PropertyToID("_HueVariation");

	// Token: 0x0400578C RID: 22412
	[NonSerialized]
	public static int Int_37 = Shader.PropertyToID("_HueVariationColor");

	// Token: 0x0400578D RID: 22413
	[NonSerialized]
	public static int Int_38 = Shader.PropertyToID("_TranslucencyColor");

	// Token: 0x0400578E RID: 22414
	[NonSerialized]
	public static int Int_39 = Shader.PropertyToID("_TranslucencyViewDependency");

	// Token: 0x0400578F RID: 22415
	[NonSerialized]
	public static int Int_40 = Shader.PropertyToID("_ShadowStrength");

	// Token: 0x04005790 RID: 22416
	[NonSerialized]
	public static int Int_41 = Shader.PropertyToID("_AlbedoAtlas");

	// Token: 0x04005791 RID: 22417
	[NonSerialized]
	public static int Int_42 = Shader.PropertyToID("_NormalAtlas");

	// Token: 0x04005792 RID: 22418
	[NonSerialized]
	public static int Int_43 = Shader.PropertyToID("_FrameCount");

	// Token: 0x04005793 RID: 22419
	[NonSerialized]
	public static int Int_44 = Shader.PropertyToID("_CutOff");

	// Token: 0x04005794 RID: 22420
	[NonSerialized]
	public static int Int_45 = Shader.PropertyToID("bufferSize");

	// Token: 0x04005795 RID: 22421
	[NonSerialized]
	public static int Int_46 = Shader.PropertyToID("maxTextureSize");

	// Token: 0x04005796 RID: 22422
	public static Texture2D dummyHiZTex;

	// Token: 0x04005797 RID: 22423
	public static GPUIMatrixHandlingType matrixHandlingType;

	// Token: 0x04005798 RID: 22424
	[NonSerialized]
	public static Dictionary<GPUInstancerEventType, UnityEvent> Dictionary_0;

	// Token: 0x0200273A RID: 10042
	[CompilerGenerated]
	[Serializable]
	public class Class879
	{
		// Token: 0x06011BC0 RID: 72640 RVA: 0x002388B5 File Offset: 0x00236AB5
		public bool method_0(MeshRenderer r)
		{
			return r.sharedMaterial.shader.name == GClass1262.SHADER_GPUI_FOLIAGE || r.sharedMaterial.shader.name == GClass1262.SHADER_GPUI_FOLIAGE_LWRP;
		}

		// Token: 0x06011BC1 RID: 72641 RVA: 0x002388EF File Offset: 0x00236AEF
		public bool method_1(MeshRenderer r)
		{
			return r.sharedMaterial.shader.name == GClass1262.SHADER_GPUI_FOLIAGE || r.sharedMaterial.shader.name == GClass1262.SHADER_GPUI_FOLIAGE_LWRP;
		}

		// Token: 0x06011BC2 RID: 72642 RVA: 0x00238929 File Offset: 0x00236B29
		public bool method_2(MeshRenderer mr)
		{
			return mr.sharedMaterials.Where(new Func<Material, bool>(GClass1274.Class879.class879_0.method_3)).FirstOrDefault<Material>();
		}

		// Token: 0x06011BC3 RID: 72643 RVA: 0x00670380 File Offset: 0x0066E580
		public bool method_3(Material m)
		{
			return m.shader.name == GClass1262.SHADER_UNITY_TREE_SOFT_OCCLUSION_BARK || m.shader.name == GClass1262.SHADER_GPUI_TREE_SOFT_OCCLUSION_BARK || m.shader.name == GClass1262.SHADER_UNITY_TREE_SOFT_OCCLUSION_LEAVES || m.shader.name == GClass1262.SHADER_GPUI_TREE_SOFT_OCCLUSION_LEAVES;
		}

		// Token: 0x06011BC4 RID: 72644 RVA: 0x0023895F File Offset: 0x00236B5F
		public bool method_4(Renderer r)
		{
			return r.GetComponent<BillboardRenderer>() != null;
		}

		// Token: 0x06011BC5 RID: 72645 RVA: 0x0023896D File Offset: 0x00236B6D
		public bool method_5(Renderer r)
		{
			return r.sharedMaterials[0].IsKeywordEnabled("EFFECT_BILLBOARD");
		}

		// Token: 0x06011BC6 RID: 72646 RVA: 0x006703EC File Offset: 0x0066E5EC
		public bool method_6(MeshRenderer r)
		{
			return r.sharedMaterials != null && r.sharedMaterials.Length != 0 && (r.sharedMaterials[0].shader.name == GClass1262.SHADER_UNITY_SPEED_TREE || r.sharedMaterials[0].shader.name == GClass1262.SHADER_GPUI_SPEED_TREE || r.sharedMaterials[0].shader.name == GClass1262.SHADER_UNITY_SPEED_TREE_8 || r.sharedMaterials[0].shader.name == GClass1262.SHADER_GPUI_SPEED_TREE_8);
		}

		// Token: 0x0400E3D9 RID: 58329
		public static readonly GClass1274.Class879 class879_0 = new GClass1274.Class879();

		// Token: 0x0400E3DA RID: 58330
		public static Func<MeshRenderer, bool> func_0;

		// Token: 0x0400E3DB RID: 58331
		public static Func<MeshRenderer, bool> func_1;

		// Token: 0x0400E3DC RID: 58332
		public static Func<Material, bool> func_2;

		// Token: 0x0400E3DD RID: 58333
		public static Func<MeshRenderer, bool> func_3;

		// Token: 0x0400E3DE RID: 58334
		public static Func<Renderer, bool> func_4;

		// Token: 0x0400E3DF RID: 58335
		public static Func<Renderer, bool> func_5;

		// Token: 0x0400E3E0 RID: 58336
		public static Func<MeshRenderer, bool> func_6;
	}

	// Token: 0x0200273B RID: 10043
	[CompilerGenerated]
	public class Class880
	{
		// Token: 0x06011BC8 RID: 72648 RVA: 0x00238989 File Offset: 0x00236B89
		public bool method_0(int d)
		{
			return d > this.spData.cellRowAndCollumnCountPerTerrain;
		}

		// Token: 0x0400E3E1 RID: 58337
		public GClass1273<GClass1258> spData;
	}

	// Token: 0x0200273C RID: 10044
	[CompilerGenerated]
	public class Class881
	{
		// Token: 0x06011BCA RID: 72650 RVA: 0x002389A1 File Offset: 0x00236BA1
		public bool method_0(GPUInstancerPrototype p)
		{
			return p.prefabObject == this.go;
		}

		// Token: 0x0400E3E2 RID: 58338
		public GameObject go;
	}

	// Token: 0x0200273D RID: 10045
	[CompilerGenerated]
	public class Class882
	{
		// Token: 0x06011BCC RID: 72652 RVA: 0x002389BC File Offset: 0x00236BBC
		public bool method_0(int a)
		{
			return this.n % a == 0;
		}

		// Token: 0x0400E3E3 RID: 58339
		public int n;
	}
}
