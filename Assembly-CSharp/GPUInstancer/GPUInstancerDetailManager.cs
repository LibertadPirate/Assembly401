using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C62 RID: 3170
	public class GPUInstancerDetailManager : GPUInstancerTerrainManager
	{
		// Token: 0x06006229 RID: 25129 RVA: 0x0040FA50 File Offset: 0x0040DC50
		public override void Awake()
		{
			if (GPUInstancerDetailManager.computeShader_0 == null)
			{
				GPUInstancerDetailManager.computeShader_0 = (ComputeShader)Resources.Load(GClass1262.GRASS_INSTANTIATION_RESOURCE_PATH);
			}
			base.terrain.freeUnusedRenderingResources = false;
			base.Awake();
			CameraClass.Instance.OnCameraChanged -= this.method_0;
			CameraClass.Instance.OnCameraChanged += this.method_0;
			this.method_0();
		}

		// Token: 0x0600622A RID: 25130 RVA: 0x001B9673 File Offset: 0x001B7873
		public void method_0()
		{
			this.method_5(this.method_1());
		}

		// Token: 0x0600622B RID: 25131 RVA: 0x001B9681 File Offset: 0x001B7881
		public IEnumerator method_1()
		{
			yield return null;
			yield return null;
			yield return null;
			yield return null;
			GClass1257.UpdateTerrainNormalMapDetailInstance(this);
			yield break;
		}

		// Token: 0x0600622C RID: 25132 RVA: 0x001B9690 File Offset: 0x001B7890
		public override void OnDisable()
		{
			base.OnDisable();
			ComputeBuffer computeBuffer = this.computeBuffer_0;
			if (computeBuffer == null)
			{
				return;
			}
			computeBuffer.Release();
		}

		// Token: 0x0600622D RID: 25133 RVA: 0x001B96A8 File Offset: 0x001B78A8
		public override void OnDestroy()
		{
			base.OnDestroy();
			CameraClass.Instance.OnCameraChanged -= this.method_0;
		}

		// Token: 0x0600622E RID: 25134 RVA: 0x0040FAC4 File Offset: 0x0040DCC4
		public override void ClearInstancingData()
		{
			base.ClearInstancingData();
			if (base.terrain != null && base.terrain.detailObjectDistance <= 0f)
			{
				base.terrain.detailObjectDistance = this.terrainSettings.maxDetailDistanceLegacy;
			}
			ComputeBuffer computeBuffer = this.computeBuffer_1;
			if (computeBuffer != null)
			{
				computeBuffer.Release();
			}
			this.computeBuffer_1 = null;
		}

		// Token: 0x0600622F RID: 25135 RVA: 0x0040FB28 File Offset: 0x0040DD28
		public override void GeneratePrototypes(bool forceNew = false)
		{
			base.GeneratePrototypes(forceNew);
			if (this.terrainSettings != null && base.terrain != null && base.terrain.terrainData != null)
			{
				GClass1274.SetDetailInstancePrototypes(this, this.prototypeList, base.terrain.terrainData.detailPrototypes, 2, this.terrainSettings, forceNew, base.terrain);
			}
		}

		// Token: 0x06006230 RID: 25136 RVA: 0x0040FB98 File Offset: 0x0040DD98
		public override void InitializeRuntimeDataAndBuffers(bool forceNew = true)
		{
			base.InitializeRuntimeDataAndBuffers(forceNew);
			if (!forceNew && this.isInitialized)
			{
				return;
			}
			if (this.terrainSettings == null || base.terrain == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(this.terrainSettings.warningText))
			{
				Debug.LogError("A GPU Instancer Detail Manager currently has errors. Please refer to the error description in the Detail manager.");
				return;
			}
			this.replacingInstances = false;
			this.initalizingInstances = true;
			base.terrain.detailObjectDistance = 0f;
			this.InitializeSpatialPartitioning();
			List<GPUInstancerPrototype> prototypeList = this.prototypeList;
			if (prototypeList != null && prototypeList.Count > 0)
			{
				GClass1274.AddDetailInstanceRuntimeDataToList(base.terrain, this.runtimeDataList, this.prototypeList, this.terrainSettings, this.detailLayer);
			}
			this.isInitialized = true;
		}

		// Token: 0x06006231 RID: 25137 RVA: 0x0040FC60 File Offset: 0x0040DE60
		public override void UpdateSpatialPartitioningCells(GPUInstancerCameraData renderingCameraData)
		{
			base.UpdateSpatialPartitioningCells(renderingCameraData);
			if (!(this.terrainSettings == null) && this.spData != null)
			{
				if (!this.initalizingInstances && !this.replacingInstances && this.spData.IsActiveCellUpdateRequired(renderingCameraData.mainCamera.transform.position))
				{
					this.replacingInstances = true;
					this.method_5(GClass1262.DETAIL_STORE_INSTANCE_DATA ? this.method_6() : this.method_7());
				}
				return;
			}
		}

		// Token: 0x06006232 RID: 25138 RVA: 0x0040FCDC File Offset: 0x0040DEDC
		public override void DeletePrototype(GPUInstancerPrototype prototype, bool removeSO = true)
		{
			if (this.terrainSettings != null && base.terrain != null && base.terrain.terrainData != null)
			{
				int num = this.prototypeList.IndexOf(prototype);
				DetailPrototype[] detailPrototypes = base.terrain.terrainData.detailPrototypes;
				List<DetailPrototype> list = new List<DetailPrototype>();
				List<int[,]> list2 = new List<int[,]>();
				for (int i = 0; i < detailPrototypes.Length; i++)
				{
					if (i != num)
					{
						list.Add(detailPrototypes[i]);
						list2.Add(base.terrain.terrainData.GetDetailLayer(0, 0, base.terrain.terrainData.detailResolution, base.terrain.terrainData.detailResolution, i));
					}
					base.terrain.terrainData.SetDetailLayer(0, 0, i, new int[base.terrain.terrainData.detailResolution, base.terrain.terrainData.detailResolution]);
				}
				base.terrain.terrainData.detailPrototypes = list.ToArray();
				for (int j = 0; j < list2.Count; j++)
				{
					base.terrain.terrainData.SetDetailLayer(0, 0, j, list2[j]);
				}
				base.terrain.terrainData.RefreshPrototypes();
				if (removeSO)
				{
					base.DeletePrototype(prototype, removeSO);
				}
				this.GeneratePrototypes(false);
				if (!removeSO)
				{
					base.DeletePrototype(prototype, removeSO);
					return;
				}
			}
			else
			{
				base.DeletePrototype(prototype, removeSO);
			}
		}

		// Token: 0x06006233 RID: 25139 RVA: 0x0040FE64 File Offset: 0x0040E064
		public override void RemoveInstancesInsideBounds(Bounds bounds, float offset, List<GPUInstancerPrototype> prototypeFilter = null)
		{
			base.RemoveInstancesInsideBounds(bounds, offset, prototypeFilter);
			if (this.spData != null && !this.initalizingInstances)
			{
				int num = base.terrain.terrainData.detailResolution / this.spData.cellRowAndCollumnCountPerTerrain;
				float num2 = base.terrain.terrainData.size.x / (float)this.spData.cellRowAndCollumnCountPerTerrain / (float)num;
				float num3 = base.terrain.terrainData.size.z / (float)this.spData.cellRowAndCollumnCountPerTerrain / (float)num;
				int num4 = Mathf.CeilToInt((bounds.extents.x * 2f + offset) / num2);
				int num5 = Mathf.CeilToInt((bounds.extents.z * 2f + offset) / num3);
				foreach (GClass1258 gclass in this.spData.GetCellList())
				{
					GClass1259 gclass2 = (GClass1259)gclass;
					if (gclass2.cellInnerBounds.Intersects(bounds))
					{
						if (gclass2.isActive && gclass2.detailInstanceBuffers != null)
						{
							foreach (int num6 in gclass2.detailInstanceBuffers.Keys)
							{
								if (prototypeFilter == null || prototypeFilter.Contains(this.prototypeList[num6]))
								{
									GClass1274.RemoveInstancesInsideBounds(gclass2.detailInstanceBuffers[num6], bounds.center, bounds.extents, offset);
								}
							}
						}
						int num7 = Mathf.FloorToInt((bounds.center.x - bounds.extents.x - gclass2.instanceStartPosition.x - offset) / num2);
						int num8 = Mathf.FloorToInt((bounds.center.z - bounds.extents.z - gclass2.instanceStartPosition.z - offset) / num3);
						for (int i = 0; i < gclass2.detailMapData.Count; i++)
						{
							if (prototypeFilter == null || prototypeFilter.Contains(this.prototypeList[i]))
							{
								for (int j = num8; j < num5 + num8; j++)
								{
									if (j >= 0 && j < num)
									{
										for (int k = num7; k < num4 + num7; k++)
										{
											if (k >= 0 && k < num)
											{
												gclass2.detailMapData[i][k + j * num] = 0;
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06006234 RID: 25140 RVA: 0x0041012C File Offset: 0x0040E32C
		public override void RemoveInstancesInsideCollider(Collider collider, float offset, List<GPUInstancerPrototype> prototypeFilter = null)
		{
			base.RemoveInstancesInsideCollider(collider, offset, prototypeFilter);
			if (this.spData != null && !this.initalizingInstances)
			{
				Bounds bounds = collider.bounds;
				int num = base.terrain.terrainData.detailResolution / this.spData.cellRowAndCollumnCountPerTerrain;
				float num2 = base.terrain.terrainData.size.x / (float)this.spData.cellRowAndCollumnCountPerTerrain / (float)num;
				float num3 = base.terrain.terrainData.size.z / (float)this.spData.cellRowAndCollumnCountPerTerrain / (float)num;
				int num4 = Mathf.CeilToInt((bounds.extents.x * 2f + offset) / num2);
				int num5 = Mathf.CeilToInt((bounds.extents.z * 2f + offset) / num3);
				Vector3 zero = Vector3.zero;
				Vector3 zero2 = Vector3.zero;
				foreach (GClass1258 gclass in this.spData.GetCellList())
				{
					GClass1259 gclass2 = (GClass1259)gclass;
					if (gclass2.cellInnerBounds.Intersects(bounds))
					{
						if (gclass2.isActive && gclass2.detailInstanceBuffers != null)
						{
							foreach (int num6 in gclass2.detailInstanceBuffers.Keys)
							{
								if (prototypeFilter == null || prototypeFilter.Contains(this.prototypeList[num6]))
								{
									if (collider is BoxCollider)
									{
										GClass1274.RemoveInstancesInsideBoxCollider(gclass2.detailInstanceBuffers[num6], (BoxCollider)collider, offset);
									}
									else if (collider is SphereCollider)
									{
										GClass1274.RemoveInstancesInsideSphereCollider(gclass2.detailInstanceBuffers[num6], (SphereCollider)collider, offset);
									}
									else if (collider is CapsuleCollider)
									{
										GClass1274.RemoveInstancesInsideCapsuleCollider(gclass2.detailInstanceBuffers[num6], (CapsuleCollider)collider, offset);
									}
									else
									{
										GClass1274.RemoveInstancesInsideBounds(gclass2.detailInstanceBuffers[num6], collider.bounds.center, collider.bounds.extents, offset);
									}
								}
							}
						}
						int num7 = Mathf.FloorToInt((bounds.center.x - bounds.extents.x - gclass2.instanceStartPosition.x - offset) / num2);
						int num8 = Mathf.FloorToInt((bounds.center.z - bounds.extents.z - gclass2.instanceStartPosition.z - offset) / num3);
						for (int i = num8; i < num5 + num8; i++)
						{
							if (i >= 0 && i < num)
							{
								for (int j = num7; j < num4 + num7; j++)
								{
									if (j >= 0 && j < num)
									{
										zero.x = gclass2.instanceStartPosition.x + (float)j * num2;
										zero.z = gclass2.instanceStartPosition.z + (float)i * num3;
										zero.y = base.terrain.SampleHeight(zero);
										if (Vector3.Distance(collider.ClosestPoint(zero), zero) <= num2 + offset)
										{
											for (int k = 0; k < gclass2.detailMapData.Count; k++)
											{
												if (prototypeFilter == null || prototypeFilter.Contains(this.prototypeList[k]))
												{
													gclass2.detailMapData[k][j + i * num] = 0;
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06006235 RID: 25141 RVA: 0x00410504 File Offset: 0x0040E704
		public override void SetGlobalPositionOffset(Vector3 offsetPosition)
		{
			base.SetGlobalPositionOffset(offsetPosition);
			if (this.spData != null)
			{
				foreach (GClass1258 gclass in this.spData.GetCellList())
				{
					GClass1259 gclass2 = (GClass1259)gclass;
					if (gclass2 != null)
					{
						gclass2.instanceStartPosition += offsetPosition;
						GClass1259 gclass3 = gclass2;
						gclass3.cellBounds.center = gclass3.cellBounds.center + offsetPosition;
						if (gclass2.detailInstanceBuffers != null)
						{
							foreach (ComputeBuffer computeBuffer in gclass2.detailInstanceBuffers.Values)
							{
								if (computeBuffer != null)
								{
									GClass1262.computeRuntimeModification.SetBuffer(GClass1262.computeBufferTransformOffsetId, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, computeBuffer);
									GClass1262.computeRuntimeModification.SetInt(GClass1262.GClass1264.BUFFER_PARAMETER_BUFFER_SIZE, computeBuffer.count);
									GClass1262.computeRuntimeModification.SetVector(GClass1262.GClass1269.BUFFER_PARAMETER_POSITION_OFFSET, offsetPosition);
									GClass1262.computeRuntimeModification.Dispatch(GClass1262.computeBufferTransformOffsetId, Mathf.CeilToInt((float)computeBuffer.count / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
								}
							}
						}
						if (GClass1262.DETAIL_STORE_INSTANCE_DATA && gclass2.detailInstanceList != null)
						{
							foreach (Matrix4x4[] array in gclass2.detailInstanceList.Values)
							{
								for (int i = 0; i < array.Length; i++)
								{
									array[i].SetColumn(3, array[i].GetColumn(3) + new Vector4(offsetPosition.x, offsetPosition.y, offsetPosition.z, 0f));
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06006236 RID: 25142 RVA: 0x001B96C6 File Offset: 0x001B78C6
		public static int smethod_3(int value, int max, int failValue)
		{
			if (value >= max)
			{
				return failValue;
			}
			return value;
		}

		// Token: 0x06006237 RID: 25143 RVA: 0x00410724 File Offset: 0x0040E924
		public static Matrix4x4[] GetInstanceDataForDetailPrototype(GPUInstancerDetailPrototype detailPrototype, int[] detailMap, float[] heightMapData, int detailMapSize, int heightMapSize, int detailResolution, int heightResolution, Vector3 startPosition, Vector3 terrainSize, int instanceCount)
		{
			Matrix4x4[] array = new Matrix4x4[instanceCount];
			if (instanceCount == 0)
			{
				return array;
			}
			System.Random prng = new System.Random();
			float num = ((float)heightResolution - 1f) / (float)detailResolution;
			int max = heightMapSize * heightMapSize;
			float num2 = terrainSize.x / (float)detailResolution;
			float num3 = terrainSize.z / (float)detailResolution;
			float num4 = (float)heightResolution / (terrainSize.x / terrainSize.y);
			Vector3 zero = Vector3.zero;
			Quaternion quaternion = Quaternion.identity;
			Vector3 zero2 = Vector3.zero;
			Vector3 a = new Vector3(0f, 0f, 1f);
			Vector3 vector = new Vector3(1f, 0f, 0f);
			Vector3 toDirection = Vector3.zero;
			int num5 = 0;
			for (int i = 0; i < detailMapSize; i++)
			{
				for (int j = 0; j < detailMapSize; j++)
				{
					for (int k = 0; k < detailMap[i * detailMapSize + j]; k++)
					{
						Vector3 vector2;
						vector2.x = (float)j + prng.Range(0f, 0.99f);
						vector2.y = 0f;
						vector2.z = (float)i + prng.Range(0f, 0.99f);
						float num6 = vector2.x * num;
						float num7 = vector2.z * num;
						int num8 = Mathf.FloorToInt(num6) + Mathf.FloorToInt(num7) * heightMapSize;
						float num9 = heightMapData[num8];
						float num10 = heightMapData[GPUInstancerDetailManager.smethod_3(num8 + heightMapSize, max, num8)];
						float num11 = heightMapData[num8 + 1];
						float rightTopH = heightMapData[GPUInstancerDetailManager.smethod_3(num8 + heightMapSize + 1, max, num8)];
						vector2.x *= num2;
						vector2.y = GClass1274.SampleTerrainHeight(num6 - Mathf.Floor(num6), num7 - Mathf.Floor(num7), num9, num10, num11, rightTopH) * terrainSize.y;
						vector2.z *= num3;
						vector2 += startPosition;
						zero2.y = num9 * num4;
						a.y = num10 * num4;
						zero2.y = num11 * num4;
						toDirection = Vector3.Cross(a - vector, vector - zero2).normalized;
						quaternion.SetFromToRotation(Vector3.up, toDirection);
						quaternion *= Quaternion.AngleAxis(prng.Range(0f, 360f), Vector3.up);
						float num12 = prng.Range(0f, 1f);
						float num13 = detailPrototype.detailScale.x + (detailPrototype.detailScale.y - detailPrototype.detailScale.x) * num12;
						float y = detailPrototype.detailScale.z + (detailPrototype.detailScale.w - detailPrototype.detailScale.z) * num12;
						zero.x = num13;
						zero.y = y;
						zero.z = num13;
						array[num5].SetTRS(vector2, quaternion, zero);
						num5++;
					}
				}
			}
			return array;
		}

		// Token: 0x06006238 RID: 25144 RVA: 0x00410A20 File Offset: 0x0040EC20
		public Matrix4x4[] method_2(GPUInstancerDetailPrototype detailPrototype, int[] detailMap, float[] heightMapData, int heightMapSize, int heightResolution, Vector3 startPosition, Vector3 terrainSize, int instanceCount, ComputeShader grassInstantiationComputeShader, GPUInstancerTerrainSettings terrainSettings)
		{
			Matrix4x4[] array = new Matrix4x4[instanceCount];
			if (instanceCount == 0)
			{
				return array;
			}
			int num = detailPrototype.detailResolution / this.spData.cellRowAndCollumnCountPerTerrain;
			int grassInstantiationComputeKernelId = grassInstantiationComputeShader.FindKernel(GClass1262.GRASS_INSTANTIATION_KERNEL);
			ComputeBuffer computeBuffer = new ComputeBuffer(heightMapData.Length, GClass1262.STRIDE_SIZE_INT);
			computeBuffer.SetData(heightMapData);
			ComputeBuffer computeBuffer2 = new ComputeBuffer(instanceCount, GClass1262.STRIDE_SIZE_MATRIX4X4);
			this.computeBuffer_1.SetData(this.int_2);
			ComputeBuffer computeBuffer3 = new ComputeBuffer(Mathf.CeilToInt((float)(num * num)), GClass1262.STRIDE_SIZE_INT);
			computeBuffer3.SetData(detailMap);
			this.method_4(grassInstantiationComputeShader, grassInstantiationComputeKernelId, computeBuffer2, computeBuffer3, computeBuffer, new Vector4((float)num, (float)num, (float)heightMapSize, (float)heightMapSize), startPosition, terrainSize, (float)detailPrototype.detailResolution, heightResolution, detailPrototype.detailScale, terrainSettings.GetHealthyDryNoiseTexture(detailPrototype), detailPrototype.noiseSpread, detailPrototype.GetInstanceID(), detailPrototype.detailDensity, detailPrototype.detailGrowDirection);
			computeBuffer3.Release();
			computeBuffer2.GetData(array);
			computeBuffer2.Release();
			computeBuffer.Release();
			return array;
		}

		// Token: 0x06006239 RID: 25145 RVA: 0x00410B1C File Offset: 0x0040ED1C
		public ComputeBuffer method_3(GPUInstancerDetailPrototype detailPrototype, int heightMapSize, int heightResolution, Vector3 startPosition, Vector3 terrainSize, int instanceCount, ComputeShader grassInstantiationComputeShader, GPUInstancerTerrainSettings terrainSettings, ComputeBuffer heightMapBuffer, ComputeBuffer detailMapBuffer)
		{
			if (instanceCount == 0)
			{
				return null;
			}
			int num = detailPrototype.detailResolution / this.spData.cellRowAndCollumnCountPerTerrain;
			int grassInstantiationComputeKernelId = grassInstantiationComputeShader.FindKernel(GClass1262.GRASS_INSTANTIATION_KERNEL);
			ComputeBuffer computeBuffer = new ComputeBuffer(instanceCount, GClass1262.STRIDE_SIZE_MATRIX4X4);
			this.computeBuffer_1.SetData(this.int_2);
			int hashCode = detailPrototype.name.GetHashCode();
			this.method_4(grassInstantiationComputeShader, grassInstantiationComputeKernelId, computeBuffer, detailMapBuffer, heightMapBuffer, new Vector4((float)num, (float)num, (float)heightMapSize, (float)heightMapSize), startPosition, terrainSize, (float)detailPrototype.detailResolution, heightResolution, detailPrototype.detailScale, terrainSettings.GetHealthyDryNoiseTexture(detailPrototype), detailPrototype.noiseSpread, hashCode, detailPrototype.detailDensity, detailPrototype.detailGrowDirection);
			return computeBuffer;
		}

		// Token: 0x0600623A RID: 25146 RVA: 0x00410BC4 File Offset: 0x0040EDC4
		public void method_4(ComputeShader grassComputeShader, int grassInstantiationComputeKernelId, ComputeBuffer visibilityBuffer, ComputeBuffer detailMapBuffer, ComputeBuffer heightMapBuffer, Vector4 detailAndHeightMapSize, Vector3 startPosition, Vector3 terrainSize, float detailResolution, int heightResolution, Vector4 detailScale, Texture healthyDryNoiseTexture, float noiseSpread, int instanceID, float detailDensity, float detailTerrainNormal)
		{
			grassComputeShader.SetBuffer(grassInstantiationComputeKernelId, GClass1262.GClass1264.INSTANCE_DATA_BUFFER, visibilityBuffer);
			grassComputeShader.SetBuffer(grassInstantiationComputeKernelId, GClass1262.GClass1267.DETAIL_MAP_DATA_BUFFER, detailMapBuffer);
			grassComputeShader.SetBuffer(grassInstantiationComputeKernelId, GClass1262.GClass1267.HEIGHT_MAP_DATA_BUFFER, heightMapBuffer);
			grassComputeShader.SetBuffer(grassInstantiationComputeKernelId, GClass1262.GClass1267.COUNTER_BUFFER, this.computeBuffer_1);
			grassComputeShader.SetFloat(GClass1262.GClass1267.TERRAIN_DETAIL_RESOLUTION_DATA, detailResolution);
			grassComputeShader.SetInt(GClass1262.GClass1267.TERRAIN_HEIGHT_RESOLUTION_DATA, heightResolution);
			grassComputeShader.SetVector(GClass1262.GClass1267.GRASS_START_POSITION_DATA, startPosition);
			grassComputeShader.SetVector(GClass1262.GClass1267.TERRAIN_SIZE_DATA, terrainSize);
			grassComputeShader.SetVector(GClass1262.GClass1267.DETAIL_SCALE_DATA, detailScale);
			grassComputeShader.SetVector(GClass1262.GClass1267.DETAIL_AND_HEIGHT_MAP_SIZE_DATA, detailAndHeightMapSize);
			if (healthyDryNoiseTexture != null)
			{
				grassComputeShader.SetTexture(grassInstantiationComputeKernelId, GClass1262.GClass1267.HEALTHY_DRY_NOISE_TEXTURE, healthyDryNoiseTexture);
				grassComputeShader.SetFloat(GClass1262.GClass1267.NOISE_SPREAD, noiseSpread);
			}
			grassComputeShader.SetFloat(GClass1262.GClass1267.DETAIL_UNIQUE_VALUE, (float)instanceID / 1000f);
			grassComputeShader.SetFloat(GClass1262.GClass1267.DETAIL_DENSITY, detailDensity);
			grassComputeShader.SetFloat(GClass1262.GClass1267.DETAIL_TERRAIN_NORMAL, detailTerrainNormal);
			grassComputeShader.Dispatch(grassInstantiationComputeKernelId, Mathf.CeilToInt(detailAndHeightMapSize.x / GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D), 1, Mathf.CeilToInt(detailAndHeightMapSize.y / GClass1262.COMPUTE_SHADER_THREAD_COUNT_2D));
		}

		// Token: 0x0600623B RID: 25147 RVA: 0x001B96CF File Offset: 0x001B78CF
		public void method_5(IEnumerator routine)
		{
			if (Application.isPlaying)
			{
				base.StartCoroutine(routine);
				return;
			}
			while (routine.MoveNext())
			{
			}
		}

		// Token: 0x0600623C RID: 25148 RVA: 0x00410CE4 File Offset: 0x0040EEE4
		public override void InitializeSpatialPartitioning()
		{
			base.InitializeSpatialPartitioning();
			GClass1274.ReleaseSPBuffers(this.spData);
			this.spData = new GClass1273<GClass1258>();
			GClass1274.CalculateSpatialPartitioningValuesFromTerrain(this.spData, base.terrain, this.terrainSettings.maxDetailDistance, (float)(this.terrainSettings.autoSPCellSize ? 0 : this.terrainSettings.preferedSPCellSize));
			this.method_8();
		}

		// Token: 0x0600623D RID: 25149 RVA: 0x001B96E9 File Offset: 0x001B78E9
		public IEnumerator method_6()
		{
			if (this.initalizingInstances)
			{
				yield break;
			}
			List<GClass1270> list = new List<GClass1270>(this.runtimeDataList);
			int num = 0;
			int num2 = 0;
			int i = 0;
			while (i < list.Count)
			{
				GClass1270 gclass = list[i];
				if (this.spData.activeCellList == null || this.spData.activeCellList.Count <= 0)
				{
					goto IL_376;
				}
				int num3 = 0;
				foreach (GClass1258 gclass2 in this.spData.activeCellList)
				{
					GClass1259 gclass3 = (GClass1259)gclass2;
					if (gclass3 != null && gclass3.detailInstanceList != null)
					{
						num3 += gclass3.detailInstanceList[i].Length;
					}
				}
				gclass.bufferSize = num3;
				gclass.instanceCount = num3;
				int num8;
				if (num3 == 0)
				{
					ComputeBuffer transformationMatrixVisibilityBuffer = gclass.transformationMatrixVisibilityBuffer;
					if (transformationMatrixVisibilityBuffer != null)
					{
						transformationMatrixVisibilityBuffer.Release();
					}
					gclass.transformationMatrixVisibilityBuffer = null;
				}
				else
				{
					this.computeBuffer_0 = new ComputeBuffer(num3, GClass1262.STRIDE_SIZE_MATRIX4X4);
					int num4 = 0;
					for (int j = 0; j < this.spData.activeCellList.Count; j = num8 + 1)
					{
						GClass1259 gclass4 = (GClass1259)this.spData.activeCellList[j];
						int num5 = 0;
						while ((float)num5 < Mathf.Ceil((float)gclass4.detailInstanceList[i].Length / (float)GClass1262.BUFFER_COROUTINE_STEP_NUMBER))
						{
							int num6 = num5 * GClass1262.BUFFER_COROUTINE_STEP_NUMBER;
							int num7 = GClass1262.BUFFER_COROUTINE_STEP_NUMBER;
							if (num6 + num7 > gclass4.detailInstanceList[i].Length)
							{
								num7 = gclass4.detailInstanceList[i].Length - num6;
							}
							this.computeBuffer_0.SetDataPartial(gclass4.detailInstanceList[i], num6, num4, num7, null, null);
							num4 += num7;
							num += num7;
							if (num7 + num6 < gclass4.detailInstanceList[i].Length - 1 && num - num2 > GClass1262.BUFFER_COROUTINE_STEP_NUMBER)
							{
								num2 = num;
								yield return null;
							}
							num8 = num5;
							num5 = num8 + 1;
						}
						if (this.initalizingInstances)
						{
							break;
						}
						gclass4 = null;
						num8 = j;
					}
					if (!this.initalizingInstances)
					{
						ComputeBuffer transformationMatrixVisibilityBuffer2 = gclass.transformationMatrixVisibilityBuffer;
						if (transformationMatrixVisibilityBuffer2 != null)
						{
							transformationMatrixVisibilityBuffer2.Release();
						}
						gclass.transformationMatrixVisibilityBuffer = this.computeBuffer_0;
						goto IL_376;
					}
					break;
				}
				IL_16C:
				num8 = i;
				i = num8 + 1;
				continue;
				IL_376:
				if (!this.initalizingInstances)
				{
					GClass1274.InitializeGPUBuffer<GClass1270>(gclass);
					num2 = num;
					yield return null;
					gclass = null;
					goto IL_16C;
				}
				break;
			}
			if (this.initalizingInstances)
			{
				ComputeBuffer computeBuffer = this.computeBuffer_0;
				if (computeBuffer != null)
				{
					computeBuffer.Release();
				}
				GClass1274.ReleaseInstanceBuffers<GClass1270>(list);
				GClass1274.ClearInstanceData<GClass1270>(list);
			}
			this.computeBuffer_0 = null;
			this.replacingInstances = false;
			if (!this.initalizingInstances)
			{
				if (this.bool_0)
				{
					GClass1274.TriggerEvent(GPUInstancerEventType.DetailInitializationFinished);
				}
				this.bool_0 = false;
				this.isInitial = true;
			}
			yield break;
		}

		// Token: 0x0600623E RID: 25150 RVA: 0x001B96F8 File Offset: 0x001B78F8
		public IEnumerator method_7()
		{
			if (this.initalizingInstances)
			{
				yield break;
			}
			List<GClass1270> list = new List<GClass1270>(this.runtimeDataList);
			int heightMapSize = (base.terrain.terrainData.heightmapResolution - 1) / this.spData.cellRowAndCollumnCountPerTerrain + 1;
			int heightmapResolution = base.terrain.terrainData.heightmapResolution;
			Vector3 size = base.terrain.terrainData.size;
			ComputeBuffer computeBuffer = null;
			ComputeBuffer computeBuffer2 = null;
			GClass1259 gclass = null;
			if (this.spData.activeCellList != null && this.spData.activeCellList.Count > 0)
			{
				for (int i = 0; i < this.spData.activeCellList.Count; i++)
				{
					GClass1259 gclass2 = (GClass1259)this.spData.activeCellList[i];
					if (((gclass2 != null) ? gclass2.totalDetailCounts : null) != null)
					{
						if (gclass2.detailInstanceBuffers == null)
						{
							gclass2.detailInstanceBuffers = new Dictionary<int, ComputeBuffer>();
						}
						for (int j = 0; j < gclass2.totalDetailCounts.Count; j++)
						{
							if (gclass2.totalDetailCounts[j] > 0 && (!gclass2.detailInstanceBuffers.ContainsKey(j) || gclass2.detailInstanceBuffers[j] == null))
							{
								if (gclass != gclass2)
								{
									if (computeBuffer == null)
									{
										computeBuffer = new ComputeBuffer(gclass2.heightMapData.Length, GClass1262.STRIDE_SIZE_INT);
									}
									computeBuffer.SetData(gclass2.heightMapData);
									gclass = gclass2;
								}
								GPUInstancerDetailPrototype gpuinstancerDetailPrototype = (GPUInstancerDetailPrototype)this.prototypeList[j];
								int num = gpuinstancerDetailPrototype.detailResolution / this.spData.cellRowAndCollumnCountPerTerrain;
								if (computeBuffer2 != null)
								{
									computeBuffer2.Release();
								}
								computeBuffer2 = new ComputeBuffer(num * num, GClass1262.STRIDE_SIZE_INT);
								computeBuffer2.SetData(gclass2.detailMapData[j]);
								gclass2.detailInstanceBuffers[j] = this.method_3(gpuinstancerDetailPrototype, heightMapSize, heightmapResolution, gclass2.instanceStartPosition, size, gclass2.totalDetailCounts[j], GPUInstancerDetailManager.computeShader_0, this.terrainSettings, computeBuffer, computeBuffer2);
							}
						}
					}
				}
			}
			int k = 0;
			while (k < list.Count)
			{
				GClass1270 gclass3 = list[k];
				if (this.spData.activeCellList == null || this.spData.activeCellList.Count <= 0)
				{
					goto IL_3CA;
				}
				int num2 = 0;
				for (int l = 0; l < this.spData.activeCellList.Count; l++)
				{
					GClass1259 gclass4 = (GClass1259)this.spData.activeCellList[l];
					if (((gclass4 != null) ? gclass4.totalDetailCounts : null) != null)
					{
						num2 += gclass4.totalDetailCounts[k];
					}
				}
				gclass3.bufferSize = num2;
				gclass3.instanceCount = num2;
				if (num2 != 0)
				{
					this.computeBuffer_0 = new ComputeBuffer(num2, GClass1262.STRIDE_SIZE_MATRIX4X4);
					int num3 = 0;
					for (int m = 0; m < this.spData.activeCellList.Count; m++)
					{
						GClass1259 gclass5 = (GClass1259)this.spData.activeCellList[m];
						if (gclass5.detailInstanceBuffers.ContainsKey(k) && gclass5.detailInstanceBuffers[k] != null)
						{
							this.computeBuffer_0.CopyComputeBuffer(num3, gclass5.detailInstanceBuffers[k].count, gclass5.detailInstanceBuffers[k]);
							num3 += gclass5.detailInstanceBuffers[k].count;
						}
					}
					ComputeBuffer transformationMatrixVisibilityBuffer = gclass3.transformationMatrixVisibilityBuffer;
					if (transformationMatrixVisibilityBuffer != null)
					{
						transformationMatrixVisibilityBuffer.Release();
					}
					gclass3.transformationMatrixVisibilityBuffer = this.computeBuffer_0;
					goto IL_3CA;
				}
				ComputeBuffer transformationMatrixVisibilityBuffer2 = gclass3.transformationMatrixVisibilityBuffer;
				if (transformationMatrixVisibilityBuffer2 != null)
				{
					transformationMatrixVisibilityBuffer2.Release();
				}
				gclass3.transformationMatrixVisibilityBuffer = null;
				IL_3D1:
				k++;
				continue;
				IL_3CA:
				GClass1274.InitializeGPUBuffer<GClass1270>(gclass3);
				goto IL_3D1;
			}
			if (computeBuffer != null)
			{
				computeBuffer.Release();
			}
			if (computeBuffer2 != null)
			{
				computeBuffer2.Release();
			}
			this.computeBuffer_0 = null;
			this.replacingInstances = false;
			if (this.bool_0)
			{
				GClass1274.TriggerEvent(GPUInstancerEventType.DetailInitializationFinished);
			}
			this.bool_0 = false;
			yield break;
		}

		// Token: 0x0600623F RID: 25151 RVA: 0x001B9707 File Offset: 0x001B7907
		public void method_8()
		{
			if (this.computeBuffer_1 == null)
			{
				this.computeBuffer_1 = new ComputeBuffer(1, GClass1262.STRIDE_SIZE_INT);
			}
			this.method_5(this.FillCellsDetailData(base.terrain));
		}

		// Token: 0x06006240 RID: 25152 RVA: 0x00410D4C File Offset: 0x0040EF4C
		public void FillCellsDetailDataCallBack()
		{
			base.ClearCompletedThreads();
			if (this.threadHeightMapData == null || (this.runInThreads && this.activeThreads.Count > 0))
			{
				return;
			}
			this.threadHeightMapData = null;
			this.threadDetailMapData = null;
			if (GClass1262.DETAIL_STORE_INSTANCE_DATA)
			{
				int heightMapSize = (base.terrain.terrainData.heightmapResolution - 1) / this.spData.cellRowAndCollumnCountPerTerrain + 1;
				int heightmapResolution = base.terrain.terrainData.heightmapResolution;
				Vector3 size = base.terrain.terrainData.size;
				this.method_5(this.method_10(this.spData, this.prototypeList, heightMapSize, heightmapResolution, size, this.terrainSettings, new Action(this.method_9)));
				return;
			}
			this.method_9();
		}

		// Token: 0x06006241 RID: 25153 RVA: 0x00410E10 File Offset: 0x0040F010
		public void method_9()
		{
			this.initalizingInstances = false;
			foreach (GClass1258 gclass in this.spData.activeCellList)
			{
				gclass.isActive = false;
			}
			this.spData.activeCellList.Clear();
			this.bool_0 = true;
		}

		// Token: 0x06006242 RID: 25154 RVA: 0x00410E88 File Offset: 0x0040F088
		public IEnumerator method_10(GClass1273<GClass1258> spData, List<GPUInstancerPrototype> prototypeList, int heightMapSize, int heightmapResolution, Vector3 terrainSize, GPUInstancerTerrainSettings terrainSettings, Action callback)
		{
			GPUInstancerDetailManager.Class888 @class = new GPUInstancerDetailManager.Class888(0);
			@class.gpuinstancerDetailManager_0 = this;
			@class.spData = spData;
			@class.prototypeList = prototypeList;
			@class.heightMapSize = heightMapSize;
			@class.heightmapResolution = heightmapResolution;
			@class.terrainSize = terrainSize;
			@class.terrainSettings = terrainSettings;
			@class.callback = callback;
			return @class;
		}

		// Token: 0x06006243 RID: 25155 RVA: 0x00410ED8 File Offset: 0x0040F0D8
		public int[,] method_11(int layer, float density, int resizeCount)
		{
			int detailResolution = base.terrain.terrainData.detailResolution;
			int[,] array = base.terrain.terrainData.GetDetailLayer(0, 0, detailResolution, detailResolution, layer);
			if (density == 1f)
			{
				return array;
			}
			float density2 = Mathf.Pow(density, 1f / (float)resizeCount);
			for (int i = 0; i < resizeCount; i++)
			{
				array = this.method_12(array, density2);
			}
			return array;
		}

		// Token: 0x06006244 RID: 25156 RVA: 0x00410F3C File Offset: 0x0040F13C
		public int[,] method_12(int[,] map, float density)
		{
			int length = map.GetLength(0);
			int num = Mathf.RoundToInt((float)length * density);
			int[,] array = new int[num, num];
			float[,] array2 = new float[num, num];
			this.float_0 = 0f;
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num; j++)
				{
					float num2 = 1f * (float)i / (float)num;
					float num3 = 1f * (float)j / (float)num;
					float num4 = num2 * (float)length;
					float num5 = num3 * (float)length;
					float num6 = 1f * (float)(i + 1) / (float)num;
					float num7 = 1f * (float)(j + 1) / (float)num;
					float num8 = num6 * (float)length;
					float num9 = num7 * (float)length;
					int num10 = 8;
					float num11 = (num8 - num4) / 8f;
					float num12 = (num9 - num5) / 8f;
					for (int k = 0; k < num10; k++)
					{
						for (int l = 0; l < num10; l++)
						{
							int num13 = Mathf.Clamp(Mathf.FloorToInt(num4 + num11 * (float)k), 0, length - 1);
							int num14 = Mathf.Clamp(Mathf.FloorToInt(num5 + num12 * (float)l), 0, length - 1);
							this.float_0 += (float)map[num13, num14];
						}
					}
					array2[i, j] = this.float_0 / (float)(num10 * num10);
					this.float_0 = 0f;
					array[i, j] = Mathf.CeilToInt(array2[i, j]);
				}
			}
			return array;
		}

		// Token: 0x06006245 RID: 25157 RVA: 0x001B9734 File Offset: 0x001B7934
		public IEnumerator FillCellsDetailData(Terrain terrain)
		{
			this.threadHeightResolution = terrain.terrainData.heightmapResolution;
			if (this.threadHeightMapData == null)
			{
				this.threadHeightMapData = terrain.terrainData.GetHeights(0, 0, this.threadHeightResolution, this.threadHeightResolution);
			}
			if (this.threadDetailMapData == null)
			{
				this.threadDetailMapData = new List<int[,]>();
				int num;
				for (int i = 0; i < this.prototypeList.Count; i = num + 1)
				{
					GPUInstancerDetailPrototype gpuinstancerDetailPrototype = this.prototypeList[i] as GPUInstancerDetailPrototype;
					if (!(gpuinstancerDetailPrototype == null))
					{
						int[,] array = this.method_13(gpuinstancerDetailPrototype.cachedDensityMapForInstance);
						if (array == null || array.GetLength(0) == 0)
						{
							Debug.LogWarning(gpuinstancerDetailPrototype.name + " cachedDensityMap not found; Realtime generating...");
							float density = Mathf.Floor(Mathf.Sqrt(gpuinstancerDetailPrototype.detailDensity) * 16f) * 0.0625f;
							int resizeDensityCount = this.terrainSettings.resizeDensityCount;
							array = this.method_11(i, density, resizeDensityCount);
						}
						this.threadDetailMapData.Add(array);
						gpuinstancerDetailPrototype.detailResolution = array.GetLength(0);
						if (this.runInThreads && i % 3 == 0)
						{
							yield return null;
						}
					}
					num = i;
				}
			}
			if (this.runInThreads)
			{
				ParameterizedThreadStart start = new ParameterizedThreadStart(this.FillCellsDetailDataThread);
				Thread thread = new Thread(start);
				thread.IsBackground = true;
				Vector4 zero = Vector4.zero;
				zero.z = (float)Mathf.CeilToInt((float)this.spData.cellRowAndCollumnCountPerTerrain / 2f);
				zero.w = (float)this.spData.cellRowAndCollumnCountPerTerrain;
				this.threadStartQueue.Enqueue(new GPUInstancerManager.GClass1261
				{
					thread = thread,
					parameter = zero
				});
				if (this.spData.cellRowAndCollumnCountPerTerrain > 1)
				{
					thread = new Thread(start);
					thread.IsBackground = true;
					zero.x = zero.z;
					zero.z = (float)this.spData.cellRowAndCollumnCountPerTerrain;
					this.threadStartQueue.Enqueue(new GPUInstancerManager.GClass1261
					{
						thread = thread,
						parameter = zero
					});
				}
			}
			else
			{
				Vector4 coord = new Vector4(0f, 0f, (float)this.spData.cellRowAndCollumnCountPerTerrain, (float)this.spData.cellRowAndCollumnCountPerTerrain);
				this.method_5(this.FillCellsDetailDataCoroutine(coord));
			}
			yield break;
		}

		// Token: 0x06006246 RID: 25158 RVA: 0x004110B4 File Offset: 0x0040F2B4
		public void FillCellsDetailDataThread(object parameter)
		{
			try
			{
				Vector4 vector = (Vector4)parameter;
				int num = (int)vector.x;
				int num2 = (int)vector.y;
				int num3 = (int)vector.z;
				int num4 = (int)vector.w;
				int num5 = (this.threadHeightResolution - 1) / this.spData.cellRowAndCollumnCountPerTerrain + 1;
				GClass1258 gclass = null;
				for (int i = num2; i < num4; i++)
				{
					for (int j = num; j < num3; j++)
					{
						int hash = GClass1258.CalculateHash(j, 0, i);
						this.spData.GetCell(hash, out gclass);
						if (gclass == null)
						{
							throw new Exception("Can not find cell!");
						}
						GClass1259 gclass2 = (GClass1259)gclass;
						gclass2.heightMapData = this.threadHeightMapData.MirrorAndFlatten(gclass2.coordX * (num5 - 1), gclass2.coordZ * (num5 - 1), num5, num5);
						gclass2.detailMapData = new List<int[]>();
						gclass2.totalDetailCounts = new List<int>();
						for (int k = 0; k < this.threadDetailMapData.Count; k++)
						{
							int num6 = this.threadDetailMapData[k].GetLength(0) / this.spData.cellRowAndCollumnCountPerTerrain;
							int[] array = this.threadDetailMapData[k].MirrorAndFlatten(gclass2.coordX * num6, gclass2.coordZ * num6, num6, num6);
							gclass2.detailMapData.Add(array);
							int item = array.Sum();
							gclass2.totalDetailCounts.Add(item);
						}
					}
				}
				this.threadQueue.Enqueue(new Action(this.FillCellsDetailDataCallBack));
			}
			catch (Exception threadException)
			{
				this.threadException = threadException;
				this.threadQueue.Enqueue(new Action(base.LogThreadException));
			}
		}

		// Token: 0x06006247 RID: 25159 RVA: 0x001B974A File Offset: 0x001B794A
		public IEnumerator FillCellsDetailDataCoroutine(Vector4 coord)
		{
			GPUInstancerDetailManager.Class884 @class = new GPUInstancerDetailManager.Class884(0);
			@class.gpuinstancerDetailManager_0 = this;
			@class.coord = coord;
			return @class;
		}

		// Token: 0x06006248 RID: 25160 RVA: 0x001B9760 File Offset: 0x001B7960
		public void SetDetailMapData(List<int[,]> detailMapData)
		{
			this.threadDetailMapData = detailMapData;
		}

		// Token: 0x06006249 RID: 25161 RVA: 0x00411294 File Offset: 0x0040F494
		public int[,] GetDetailLayer(int layer)
		{
			if (this.isInitialized && !(base.terrain == null) && this.spData != null)
			{
				int detailResolution = base.terrain.terrainData.detailResolution;
				int num = detailResolution / this.spData.cellRowAndCollumnCountPerTerrain;
				int[,] array = new int[detailResolution, detailResolution];
				for (int i = 0; i < this.spData.cellRowAndCollumnCountPerTerrain; i++)
				{
					for (int j = 0; j < this.spData.cellRowAndCollumnCountPerTerrain; j++)
					{
						GClass1258 gclass;
						if (this.spData.GetCell(GClass1258.CalculateHash(i, 0, j), out gclass))
						{
							GClass1259 gclass2 = (GClass1259)gclass;
							if (gclass2.detailMapData != null)
							{
								for (int k = 0; k < num; k++)
								{
									for (int l = 0; l < num; l++)
									{
										array[l + j * num, k + i * num] = gclass2.detailMapData[layer][k + l * num];
									}
								}
							}
						}
					}
				}
				return array;
			}
			return null;
		}

		// Token: 0x0600624A RID: 25162 RVA: 0x004113A0 File Offset: 0x0040F5A0
		public List<int[,]> GetDetailMapData()
		{
			if (this.isInitialized && !(base.terrain == null) && this.spData != null)
			{
				List<int[,]> list = new List<int[,]>();
				for (int i = 0; i < this.prototypeList.Count; i++)
				{
					list.Add(this.GetDetailLayer(i));
				}
				return list;
			}
			return null;
		}

		// Token: 0x0600624B RID: 25163 RVA: 0x004113F8 File Offset: 0x0040F5F8
		public int[,] method_13(int[] array)
		{
			if (array != null && array.Length != 0)
			{
				int num = Mathf.FloorToInt(Mathf.Sqrt((float)array.Length));
				int[,] array2 = new int[num, num];
				for (int i = 0; i < num; i++)
				{
					for (int j = 0; j < num; j++)
					{
						array2[i, j] = array[i * num + j];
					}
				}
				return array2;
			}
			return new int[0, 0];
		}

		// Token: 0x0600624C RID: 25164 RVA: 0x00411454 File Offset: 0x0040F654
		public int[] method_14(int[,] array)
		{
			int length = array.GetLength(0);
			int[] array2 = new int[length * length];
			for (int i = 0; i < length; i++)
			{
				for (int j = 0; j < length; j++)
				{
					array2[i * length + j] = array[i, j];
				}
			}
			return array2;
		}

		// Token: 0x0400579B RID: 22427
		public int detailLayer;

		// Token: 0x0400579C RID: 22428
		public bool runInThreads = true;

		// Token: 0x0400579D RID: 22429
		public bool doRefresh = true;

		// Token: 0x0400579E RID: 22430
		private static ComputeShader computeShader_0;

		// Token: 0x0400579F RID: 22431
		private ComputeBuffer computeBuffer_0;

		// Token: 0x040057A0 RID: 22432
		private bool bool_0;

		// Token: 0x040057A1 RID: 22433
		private ComputeBuffer computeBuffer_1;

		// Token: 0x040057A2 RID: 22434
		private int[] int_2 = new int[1];

		// Token: 0x040057A3 RID: 22435
		public float[,] threadHeightMapData;

		// Token: 0x040057A4 RID: 22436
		public List<int[,]> threadDetailMapData;

		// Token: 0x040057A5 RID: 22437
		public int threadHeightResolution;

		// Token: 0x040057A6 RID: 22438
		private float float_0;
	}
}
