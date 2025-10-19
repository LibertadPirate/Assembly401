using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C6D RID: 3181
	public class GPUInstancerPrefabManager : GPUInstancerManager
	{
		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x0600628B RID: 25227 RVA: 0x001B9A1A File Offset: 0x001B7C1A
		public override bool isCulled
		{
			get
			{
				return !this.IsActive;
			}
		}

		// Token: 0x0600628C RID: 25228 RVA: 0x001B9A25 File Offset: 0x001B7C25
		public override void Awake()
		{
			base.Awake();
			if (this.prefabList == null)
			{
				this.prefabList = new List<GameObject>();
			}
		}

		// Token: 0x0600628D RID: 25229 RVA: 0x001B9A40 File Offset: 0x001B7C40
		public override void Reset()
		{
			base.Reset();
			this.RegisterPrefabsInScene();
		}

		// Token: 0x0600628E RID: 25230 RVA: 0x0041342C File Offset: 0x0041162C
		public override void Update()
		{
			base.Update();
			if (this.runtimeDataList != null)
			{
				foreach (GClass1270 gclass in this.runtimeDataList)
				{
					if (gclass.prototype.autoUpdateTransformData)
					{
						foreach (GPUInstancerPrefab gpuinstancerPrefab in this._registeredPrefabsRuntimeData[gclass.prototype])
						{
							Transform instanceTransform = gpuinstancerPrefab.GetInstanceTransform(false);
							if (instanceTransform.hasChanged && gpuinstancerPrefab.state == PrefabInstancingState.Instanced)
							{
								instanceTransform.hasChanged = false;
								gclass.instanceDataArray[gpuinstancerPrefab.gpuInstancerID - 1] = instanceTransform.localToWorldMatrix;
								gclass.transformDataModified = true;
							}
						}
					}
					if (gclass.transformDataModified)
					{
						gclass.transformationMatrixVisibilityBuffer.SetData(gclass.instanceDataArray);
						gclass.transformDataModified = false;
					}
				}
			}
		}

		// Token: 0x0600628F RID: 25231 RVA: 0x00413548 File Offset: 0x00411748
		public override void ClearInstancingData()
		{
			base.ClearInstancingData();
			if (Application.isPlaying && this._registeredPrefabsRuntimeData != null && this.enableMROnManagerDisable)
			{
				foreach (GPUInstancerPrototype gpuinstancerPrototype in this._registeredPrefabsRuntimeData.Keys)
				{
					GPUInstancerPrefabPrototype gpuinstancerPrefabPrototype = (GPUInstancerPrefabPrototype)gpuinstancerPrototype;
					if (!gpuinstancerPrefabPrototype.meshRenderersDisabled)
					{
						foreach (GPUInstancerPrefab gpuinstancerPrefab in this._registeredPrefabsRuntimeData[gpuinstancerPrefabPrototype])
						{
							if (gpuinstancerPrefab)
							{
								this.SetRenderersEnabled(gpuinstancerPrefab, true);
							}
						}
					}
				}
			}
			if (this._variationDataList != null)
			{
				foreach (GInterface118 ginterface in this._variationDataList)
				{
					ginterface.ReleaseBuffer();
				}
			}
		}

		// Token: 0x06006290 RID: 25232 RVA: 0x001B9A4E File Offset: 0x001B7C4E
		public void GeneratePrototypesForWinter()
		{
			base.GeneratePrototypes(true);
		}

		// Token: 0x06006291 RID: 25233 RVA: 0x001B9A57 File Offset: 0x001B7C57
		public override void GeneratePrototypes(bool forceNew = false)
		{
			base.GeneratePrototypes(false);
			GClass1274.SetPrefabInstancePrototypes(base.gameObject, this.prototypeList, this.prefabList, forceNew);
		}

		// Token: 0x06006292 RID: 25234 RVA: 0x00413668 File Offset: 0x00411868
		public override void InitializeRuntimeDataAndBuffers(bool forceNew = true)
		{
			base.InitializeRuntimeDataAndBuffers(forceNew);
			if (!forceNew && this.isInitialized)
			{
				return;
			}
			if (this._registeredPrefabsRuntimeData == null)
			{
				this._registeredPrefabsRuntimeData = new Dictionary<GPUInstancerPrototype, List<GPUInstancerPrefab>>();
			}
			if (this.registeredPrefabs != null && this.registeredPrefabs.Count > 0)
			{
				foreach (RegisteredPrefabsData registeredPrefabsData in this.registeredPrefabs)
				{
					if (!this._registeredPrefabsRuntimeData.ContainsKey(registeredPrefabsData.prefabPrototype))
					{
						this._registeredPrefabsRuntimeData.Add(registeredPrefabsData.prefabPrototype, registeredPrefabsData.registeredPrefabs);
					}
					else
					{
						this._registeredPrefabsRuntimeData[registeredPrefabsData.prefabPrototype].AddRange(registeredPrefabsData.registeredPrefabs);
					}
				}
				this.registeredPrefabs.Clear();
			}
			if (this._registeredPrefabsRuntimeData.Count != this.prototypeList.Count)
			{
				foreach (GPUInstancerPrototype key in this.prototypeList)
				{
					if (!this._registeredPrefabsRuntimeData.ContainsKey(key))
					{
						this._registeredPrefabsRuntimeData.Add(key, new List<GPUInstancerPrefab>());
					}
				}
			}
			this.method_0(0);
			GClass1274.InitializeGPUBuffers<GClass1270>(this.runtimeDataList);
			this.isInitial = true;
			this.isInitialized = true;
		}

		// Token: 0x06006293 RID: 25235 RVA: 0x004137E0 File Offset: 0x004119E0
		public override void DeletePrototype(GPUInstancerPrototype prototype, bool removeSO = true)
		{
			base.DeletePrototype(prototype, removeSO);
			this.prefabList.Remove(prototype.prefabObject);
			if (removeSO)
			{
				UnityEngine.Object.DestroyImmediate(prototype.prefabObject.GetComponent<GPUInstancerPrefab>(), true);
				if (prototype.prefabObject.GetComponent<GPUInstancerPrefabRuntimeHandler>() != null)
				{
					UnityEngine.Object.DestroyImmediate(prototype.prefabObject.GetComponent<GPUInstancerPrefabRuntimeHandler>(), true);
				}
			}
			this.GeneratePrototypes(false);
		}

		// Token: 0x06006294 RID: 25236 RVA: 0x00413848 File Offset: 0x00411A48
		public void method_0(int additionalBufferSize = 0)
		{
			if (this.runtimeDataList == null)
			{
				this.runtimeDataList = new List<GClass1270>();
			}
			else
			{
				GClass1274.ClearInstanceData<GClass1270>(this.runtimeDataList);
			}
			if (this.runtimeDataDictionary == null)
			{
				this.runtimeDataDictionary = new Dictionary<GPUInstancerPrototype, GClass1270>();
			}
			foreach (GPUInstancerPrototype gpuinstancerPrototype in this.prototypeList)
			{
				GPUInstancerPrefabPrototype p = (GPUInstancerPrefabPrototype)gpuinstancerPrototype;
				this.InitializeRuntimeDataForPrefabPrototype(p, additionalBufferSize);
			}
		}

		// Token: 0x06006295 RID: 25237 RVA: 0x004138D8 File Offset: 0x00411AD8
		public virtual GClass1270 InitializeRuntimeDataForPrefabPrototype(GPUInstancerPrefabPrototype p, int additionalBufferSize = 0)
		{
			if (GClass1262.gpuiSettings.isLWRP || GClass1262.gpuiSettings.isHDRP)
			{
				p.useOriginalShaderForShadow = true;
			}
			GClass1270 gclass = base.GetRuntimeData(p, false);
			if (gclass == null)
			{
				gclass = new GClass1270(p);
				if (!gclass.CreateRenderersFromGameObject(p))
				{
					return null;
				}
				this.runtimeDataList.Add(gclass);
				this.runtimeDataDictionary.Add(p, gclass);
				if (p.isShadowCasting)
				{
					gclass.hasShadowCasterBuffer = true;
					if (!p.useOriginalShaderForShadow)
					{
						gclass.shadowCasterMaterial = new Material(Shader.Find(GClass1262.SHADER_GPUI_SHADOWS_ONLY));
					}
				}
				GClass1274.AddBillboardToRuntimeData(gclass);
				if (p.treeType == GPUInstancerTreeType.SpeedTree || p.treeType == GPUInstancerTreeType.SpeedTree8 || p.treeType == GPUInstancerTreeType.TreeCreatorTree)
				{
					GPUInstancerManager.AddTreeProxy(p, gclass);
				}
			}
			int num = 0;
			List<GPUInstancerPrefab> list = null;
			if (p.isTransformsSerialized)
			{
				StringReader stringReader = new StringReader(p.serializedTransformData.text);
				List<Matrix4x4> list2 = new List<Matrix4x4>();
				for (;;)
				{
					string text = stringReader.ReadLine();
					if (string.IsNullOrEmpty(text))
					{
						break;
					}
					list2.Add(GClass1274.Matrix4x4FromString(text));
				}
				gclass.instanceDataArray = list2.ToArray();
				gclass.bufferSize = gclass.instanceDataArray.Length + ((!p.enableRuntimeModifications || !p.addRemoveInstancesAtRuntime) ? 0 : p.extraBufferSize) + additionalBufferSize;
				num = gclass.instanceDataArray.Length;
			}
			else if (this._registeredPrefabsRuntimeData.TryGetValue(p, out list))
			{
				gclass.instanceDataArray = new Matrix4x4[list.Count + ((!p.enableRuntimeModifications || !p.addRemoveInstancesAtRuntime) ? 0 : p.extraBufferSize) + additionalBufferSize];
				gclass.bufferSize = gclass.instanceDataArray.Length;
				foreach (GPUInstancerPrefab gpuinstancerPrefab in list)
				{
					if (gpuinstancerPrefab)
					{
						Matrix4x4 matrix4x = gpuinstancerPrefab.GetInstanceTransform(false).localToWorldMatrix;
						gpuinstancerPrefab.GetInstanceTransform(false).hasChanged = false;
						gpuinstancerPrefab.state = PrefabInstancingState.Instanced;
						bool flag = true;
						if (gpuinstancerPrefab.prefabPrototype.enableRuntimeModifications && this._modificationColliders != null && this._modificationColliders.Count > 0)
						{
							bool flag2 = false;
							using (List<GPUInstancerModificationCollider>.Enumerator enumerator2 = this._modificationColliders.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									GPUInstancerModificationCollider gpuinstancerModificationCollider = enumerator2.Current;
									if (gpuinstancerModificationCollider.IsInsideCollider(gpuinstancerPrefab))
									{
										flag2 = true;
										gpuinstancerModificationCollider.AddEnteredInstance(gpuinstancerPrefab);
										matrix4x = GClass1262.zeroMatrix;
										gpuinstancerPrefab.state = PrefabInstancingState.Disabled;
										flag = false;
										break;
									}
								}
								goto IL_2E2;
							}
							IL_263:
							if (gpuinstancerPrefab.prefabPrototype.startWithRigidBody && gpuinstancerPrefab.GetComponent<Rigidbody>() != null)
							{
								flag2 = true;
								this._modificationColliders[0].AddEnteredInstance(gpuinstancerPrefab);
								matrix4x = GClass1262.zeroMatrix;
								gpuinstancerPrefab.state = PrefabInstancingState.Disabled;
								flag = false;
								goto IL_2A8;
							}
							goto IL_2A8;
							IL_2E2:
							if (!flag2)
							{
								goto IL_263;
							}
						}
						IL_2A8:
						if (flag && !gpuinstancerPrefab.prefabPrototype.meshRenderersDisabled)
						{
							this.SetRenderersEnabled(gpuinstancerPrefab, false);
						}
						gclass.instanceDataArray[num] = matrix4x;
						num++;
						gpuinstancerPrefab.gpuInstancerID = num;
					}
				}
			}
			gclass.instanceCount = num;
			if (this._variationDataList != null)
			{
				foreach (GInterface118 ginterface in this._variationDataList)
				{
					if (ginterface.GetPrototype() == p)
					{
						ginterface.InitializeBufferAndArray(gclass.bufferSize, true);
						if (list != null)
						{
							foreach (GPUInstancerPrefab instanceData in list)
							{
								ginterface.SetInstanceData(instanceData);
							}
						}
						ginterface.SetBufferData(0, 0, gclass.bufferSize);
						for (int i = 0; i < gclass.instanceLODs.Count; i++)
						{
							for (int j = 0; j < gclass.instanceLODs[i].renderers.Count; j++)
							{
								ginterface.SetVariation(gclass.instanceLODs[i].renderers[j].mpb);
							}
						}
					}
				}
			}
			return gclass;
		}

		// Token: 0x06006296 RID: 25238 RVA: 0x00413D5C File Offset: 0x00411F5C
		public virtual void SetRenderersEnabled(GPUInstancerPrefab prefabInstance, bool enabled)
		{
			if (prefabInstance && prefabInstance.prefabPrototype && prefabInstance.prefabPrototype.prefabObject)
			{
				MeshRenderer[] componentsInChildren = prefabInstance.GetComponentsInChildren<MeshRenderer>(true);
				if (componentsInChildren != null && componentsInChildren.Length != 0)
				{
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						if (GClass1274.IsInLayer(this.layerMask, componentsInChildren[i].gameObject.layer))
						{
							componentsInChildren[i].enabled = enabled;
						}
					}
				}
				BillboardRenderer[] componentsInChildren2 = prefabInstance.GetComponentsInChildren<BillboardRenderer>(true);
				if (componentsInChildren2 != null && componentsInChildren2.Length != 0)
				{
					for (int j = 0; j < componentsInChildren2.Length; j++)
					{
						if (GClass1274.IsInLayer(this.layerMask, componentsInChildren2[j].gameObject.layer))
						{
							componentsInChildren2[j].enabled = enabled;
						}
					}
				}
				LODGroup component = prefabInstance.GetComponent<LODGroup>();
				if (component != null)
				{
					component.enabled = enabled;
				}
				Rigidbody rigidbody = prefabInstance.GetComponent<Rigidbody>();
				if (enabled)
				{
					if (rigidbody == null)
					{
						GPUInstancerPrefabPrototype.RigidbodyData rigidbodyData = prefabInstance.prefabPrototype.rigidbodyData;
						if (rigidbodyData != null && prefabInstance.prefabPrototype.hasRigidBody)
						{
							rigidbody = prefabInstance.gameObject.AddComponent<Rigidbody>();
							rigidbody.useGravity = rigidbodyData.useGravity;
							rigidbody.angularDrag = rigidbodyData.angularDrag;
							rigidbody.mass = rigidbodyData.mass;
							rigidbody.constraints = rigidbodyData.constraints;
							rigidbody.detectCollisions = true;
							rigidbody.drag = rigidbodyData.drag;
							rigidbody.isKinematic = rigidbodyData.isKinematic;
							rigidbody.interpolation = rigidbodyData.interpolation;
							return;
						}
					}
				}
				else if (rigidbody != null && !prefabInstance.prefabPrototype.autoUpdateTransformData)
				{
					UnityEngine.Object.Destroy(rigidbody);
				}
				return;
			}
		}

		// Token: 0x06006297 RID: 25239 RVA: 0x00413F10 File Offset: 0x00412110
		public void DisableIntancingForInstance(GPUInstancerPrefab prefabInstance, bool setRenderersEnabled = true)
		{
			if (!prefabInstance)
			{
				return;
			}
			GClass1270 runtimeData = base.GetRuntimeData(prefabInstance.prefabPrototype, true);
			if (runtimeData != null && prefabInstance.gpuInstancerID > 0 && prefabInstance.gpuInstancerID <= runtimeData.instanceDataArray.Length)
			{
				prefabInstance.state = PrefabInstancingState.Disabled;
				runtimeData.instanceDataArray[prefabInstance.gpuInstancerID - 1] = GClass1262.zeroMatrix;
				runtimeData.transformationMatrixVisibilityBuffer.SetDataPartial(runtimeData.instanceDataArray, prefabInstance.gpuInstancerID - 1, prefabInstance.gpuInstancerID - 1, 1, null, null);
				if (setRenderersEnabled)
				{
					this.SetRenderersEnabled(prefabInstance, true);
					return;
				}
			}
			else
			{
				Debug.LogWarning("Can not disable instancing for instance with id: " + prefabInstance.gpuInstancerID.ToString());
			}
		}

		// Token: 0x06006298 RID: 25240 RVA: 0x00413FBC File Offset: 0x004121BC
		public void EnableInstancingForInstance(GPUInstancerPrefab prefabInstance, bool setRenderersDisabled = true)
		{
			if (!prefabInstance)
			{
				return;
			}
			GClass1270 runtimeData = base.GetRuntimeData(prefabInstance.prefabPrototype, true);
			if (runtimeData != null && prefabInstance.gpuInstancerID > 0 && prefabInstance.gpuInstancerID <= runtimeData.instanceDataArray.Length)
			{
				prefabInstance.state = PrefabInstancingState.Instanced;
				runtimeData.instanceDataArray[prefabInstance.gpuInstancerID - 1] = prefabInstance.GetInstanceTransform(false).localToWorldMatrix;
				runtimeData.transformationMatrixVisibilityBuffer.SetDataPartial(runtimeData.instanceDataArray, prefabInstance.gpuInstancerID - 1, prefabInstance.gpuInstancerID - 1, 1, null, null);
				if (setRenderersDisabled)
				{
					this.SetRenderersEnabled(prefabInstance, false);
					return;
				}
			}
			else
			{
				Debug.LogWarning("Can not enable instancing for instance with id: " + prefabInstance.gpuInstancerID.ToString());
			}
		}

		// Token: 0x06006299 RID: 25241 RVA: 0x0041406C File Offset: 0x0041226C
		public void UpdateTransformDataForInstance(GPUInstancerPrefab prefabInstance)
		{
			if (!prefabInstance)
			{
				return;
			}
			GClass1270 runtimeData = base.GetRuntimeData(prefabInstance.prefabPrototype, true);
			if (runtimeData != null && prefabInstance.gpuInstancerID > 0 && prefabInstance.gpuInstancerID <= runtimeData.instanceDataArray.Length)
			{
				runtimeData.instanceDataArray[prefabInstance.gpuInstancerID - 1] = prefabInstance.GetInstanceTransform(false).localToWorldMatrix;
				runtimeData.transformDataModified = true;
				return;
			}
			Debug.LogWarning("Can not update transform for instance with id: " + prefabInstance.gpuInstancerID.ToString());
		}

		// Token: 0x0600629A RID: 25242 RVA: 0x004140F0 File Offset: 0x004122F0
		public void AddPrefabInstance(GPUInstancerPrefab prefabInstance, bool automaticallyIncreaseBufferSize = false)
		{
			if (prefabInstance)
			{
				if (prefabInstance.state != PrefabInstancingState.Instanced)
				{
					if (this.runtimeDataList == null)
					{
						return;
					}
					GClass1270 runtimeData = base.GetRuntimeData(prefabInstance.prefabPrototype, true);
					if (runtimeData == null)
					{
						return;
					}
					if (runtimeData.instanceDataArray.Length != runtimeData.instanceCount)
					{
						prefabInstance.state = PrefabInstancingState.Instanced;
						runtimeData.instanceDataArray[runtimeData.instanceCount] = prefabInstance.GetInstanceTransform(false).localToWorldMatrix;
						runtimeData.instanceCount++;
						prefabInstance.gpuInstancerID = runtimeData.instanceCount;
						runtimeData.transformationMatrixVisibilityBuffer.SetDataPartial(runtimeData.instanceDataArray, prefabInstance.gpuInstancerID - 1, prefabInstance.gpuInstancerID - 1, 1, null, null);
						if (!prefabInstance.prefabPrototype.meshRenderersDisabled)
						{
							this.SetRenderersEnabled(prefabInstance, false);
						}
						if (!this._registeredPrefabsRuntimeData.ContainsKey(prefabInstance.prefabPrototype))
						{
							this._registeredPrefabsRuntimeData.Add(prefabInstance.prefabPrototype, new List<GPUInstancerPrefab>());
						}
						this._registeredPrefabsRuntimeData[prefabInstance.prefabPrototype].Add(prefabInstance);
						prefabInstance.GetInstanceTransform(false).hasChanged = false;
						if (this._variationDataList != null)
						{
							foreach (GInterface118 ginterface in this._variationDataList)
							{
								if (ginterface.GetPrototype() == prefabInstance.prefabPrototype)
								{
									ginterface.SetInstanceData(prefabInstance);
									ginterface.SetBufferData(prefabInstance.gpuInstancerID - 1, prefabInstance.gpuInstancerID - 1, 1);
								}
							}
						}
						prefabInstance.SetupPrefabInstance(runtimeData, true);
						return;
					}
					if (!automaticallyIncreaseBufferSize)
					{
						Debug.LogWarning("Can not add instance. Buffer is full.");
						return;
					}
					runtimeData.bufferSize += 1024;
					Matrix4x4[] instanceDataArray = runtimeData.instanceDataArray;
					runtimeData.instanceDataArray = new Matrix4x4[runtimeData.bufferSize];
					Array.Copy(instanceDataArray, runtimeData.instanceDataArray, instanceDataArray.Length);
					runtimeData.instanceDataArray[runtimeData.instanceCount] = prefabInstance.GetInstanceTransform(false).localToWorldMatrix;
					runtimeData.instanceCount++;
					prefabInstance.gpuInstancerID = runtimeData.instanceCount;
					this._registeredPrefabsRuntimeData[prefabInstance.prefabPrototype].Add(prefabInstance);
					if (!prefabInstance.prefabPrototype.meshRenderersDisabled)
					{
						this.SetRenderersEnabled(prefabInstance, false);
					}
					prefabInstance.GetInstanceTransform(false).hasChanged = false;
					prefabInstance.state = PrefabInstancingState.Instanced;
					GClass1274.InitializeGPUBuffer<GClass1270>(runtimeData);
					prefabInstance.SetupPrefabInstance(runtimeData, true);
					if (this._variationDataList != null)
					{
						foreach (GInterface118 ginterface2 in this._variationDataList)
						{
							if (ginterface2.GetPrototype() == prefabInstance.prefabPrototype)
							{
								ginterface2.SetNewBufferSize(runtimeData.bufferSize);
								ginterface2.SetInstanceData(prefabInstance);
								ginterface2.SetBufferData(prefabInstance.gpuInstancerID - 1, prefabInstance.gpuInstancerID - 1, 1);
								for (int i = 0; i < runtimeData.instanceLODs.Count; i++)
								{
									for (int j = 0; j < runtimeData.instanceLODs[i].renderers.Count; j++)
									{
										ginterface2.SetVariation(runtimeData.instanceLODs[i].renderers[j].mpb);
									}
								}
							}
						}
					}
					return;
				}
			}
		}

		// Token: 0x0600629B RID: 25243 RVA: 0x0041444C File Offset: 0x0041264C
		public void SetColorBuffers(List<Color> dryColor, List<Color> healthyColor)
		{
			this.computeBuffer_0 = new ComputeBuffer(dryColor.Count, Marshal.SizeOf(typeof(Color)));
			this.computeBuffer_1 = new ComputeBuffer(healthyColor.Count, Marshal.SizeOf(typeof(Color)));
			this.computeBuffer_0.SetData<Color>(dryColor);
			this.computeBuffer_1.SetData<Color>(healthyColor);
		}

		// Token: 0x0600629C RID: 25244 RVA: 0x004144B4 File Offset: 0x004126B4
		public void AddPrefabInstances(IEnumerable<GPUInstancerPrefab> prefabInstances, bool isThreading = false)
		{
			while (isThreading && this._addRemoveInProgress)
			{
				Thread.Sleep(100);
			}
			this._addRemoveInProgress = true;
			List<GPUInstancerPrefab>[] array = new List<GPUInstancerPrefab>[this.prototypeList.Count];
			Dictionary<GPUInstancerPrototype, int> dictionary = new Dictionary<GPUInstancerPrototype, int>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new List<GPUInstancerPrefab>();
				dictionary.Add(this.prototypeList[i], i);
			}
			foreach (GPUInstancerPrefab gpuinstancerPrefab in prefabInstances)
			{
				array[dictionary[gpuinstancerPrefab.prefabPrototype]].Add(gpuinstancerPrefab);
			}
			for (int j = 0; j < array.Length; j++)
			{
				this.AddPrefabInstances((GPUInstancerPrefabPrototype)this.prototypeList[j], array[j], isThreading);
			}
			if (isThreading)
			{
				this.threadQueue.Enqueue(new Action(this.method_1));
				return;
			}
			this._addRemoveInProgress = false;
		}

		// Token: 0x0600629D RID: 25245 RVA: 0x004145C0 File Offset: 0x004127C0
		public void AddPrefabInstances(GPUInstancerPrefabPrototype prototype, IEnumerable<GPUInstancerPrefab> prefabInstances, bool isThreading = false)
		{
			GPUInstancerPrefabManager.Class893 @class = new GPUInstancerPrefabManager.Class893();
			if (prefabInstances == null || prefabInstances.Count<GPUInstancerPrefab>() == 0)
			{
				return;
			}
			@class.runtimeData = base.GetRuntimeData(prototype, true);
			if (@class.runtimeData == null)
			{
				return;
			}
			int num = prefabInstances.Count<GPUInstancerPrefab>();
			if (@class.runtimeData.instanceCount + num <= @class.runtimeData.bufferSize)
			{
				for (int i = 0; i < num; i++)
				{
					GPUInstancerPrefab gpuinstancerPrefab = prefabInstances.ElementAt(i);
					@class.runtimeData.instanceDataArray[@class.runtimeData.instanceCount + i] = gpuinstancerPrefab.GetLocalToWorldMatrix(false);
					gpuinstancerPrefab.gpuInstancerID = @class.runtimeData.instanceCount + i + 1;
					if (!prototype.meshRenderersDisabled)
					{
						this.SetRenderersEnabled(gpuinstancerPrefab, false);
					}
					gpuinstancerPrefab.state = PrefabInstancingState.Instanced;
				}
				this._registeredPrefabsRuntimeData[prototype].AddRange(prefabInstances);
				if (isThreading)
				{
					this.threadQueue.Enqueue(new Action(@class.method_1));
				}
				else
				{
					@class.runtimeData.transformationMatrixVisibilityBuffer.SetData(@class.runtimeData.instanceDataArray);
				}
				@class.runtimeData.instanceCount += num;
				return;
			}
			@class.runtimeData.bufferSize = @class.runtimeData.instanceCount + num;
			Matrix4x4[] instanceDataArray = @class.runtimeData.instanceDataArray;
			@class.runtimeData.instanceDataArray = new Matrix4x4[@class.runtimeData.bufferSize];
			Array.Copy(instanceDataArray, @class.runtimeData.instanceDataArray, instanceDataArray.Length);
			for (int j = 0; j < num; j++)
			{
				GPUInstancerPrefab gpuinstancerPrefab = prefabInstances.ElementAt(j);
				@class.runtimeData.instanceDataArray[@class.runtimeData.instanceCount + j] = gpuinstancerPrefab.GetLocalToWorldMatrix(false);
				gpuinstancerPrefab.gpuInstancerID = @class.runtimeData.instanceCount + j + 1;
				if (!prototype.meshRenderersDisabled)
				{
					this.SetRenderersEnabled(gpuinstancerPrefab, false);
				}
				gpuinstancerPrefab.state = PrefabInstancingState.Instanced;
			}
			this._registeredPrefabsRuntimeData[prototype].AddRange(prefabInstances);
			@class.runtimeData.instanceCount = @class.runtimeData.bufferSize;
			if (isThreading)
			{
				this.threadQueue.Enqueue(new Action(@class.method_0));
				return;
			}
			GClass1274.InitializeGPUBuffer<GClass1270>(@class.runtimeData);
		}

		// Token: 0x0600629E RID: 25246 RVA: 0x004147F4 File Offset: 0x004129F4
		public void UpdateInstanceDataArray(GClass1270 runtimeData, List<GPUInstancerPrefab> prefabList, bool isThreading = false)
		{
			GPUInstancerPrefabManager.Class894 @class = new GPUInstancerPrefabManager.Class894();
			@class.runtimeData = runtimeData;
			if (@class.runtimeData.instanceDataArray.Length != prefabList.Count)
			{
				@class.runtimeData.instanceDataArray = new Matrix4x4[prefabList.Count];
			}
			for (int i = 0; i < prefabList.Count; i = (prefabList[i].gpuInstancerID = i + 1))
			{
				@class.runtimeData.instanceDataArray[i] = prefabList[i].GetLocalToWorldMatrix(false);
			}
			@class.instanceCount = prefabList.Count;
			@class.bufferSize = @class.instanceCount + ((GPUInstancerPrefabPrototype)@class.runtimeData.prototype).extraBufferSize;
			if (isThreading)
			{
				this.threadQueue.Enqueue(new Action(@class.method_0));
				return;
			}
			@class.runtimeData.instanceCount = @class.instanceCount;
			@class.runtimeData.bufferSize = @class.bufferSize;
			GClass1274.InitializeGPUBuffer<GClass1270>(@class.runtimeData);
		}

		// Token: 0x0600629F RID: 25247 RVA: 0x004148EC File Offset: 0x00412AEC
		public void RemovePrefabInstance(GPUInstancerPrefab prefabInstance, bool setRenderersEnabled = true)
		{
			if (prefabInstance && prefabInstance.state != PrefabInstancingState.None)
			{
				GClass1270 runtimeData = base.GetRuntimeData(prefabInstance.prefabPrototype, false);
				if (runtimeData != null)
				{
					if (prefabInstance.gpuInstancerID > runtimeData.instanceDataArray.Length)
					{
						Debug.LogWarning("Instance can not be removed.");
						return;
					}
					List<GPUInstancerPrefab> list = this._registeredPrefabsRuntimeData[prefabInstance.prefabPrototype];
					if (prefabInstance.gpuInstancerID != runtimeData.instanceCount)
					{
						GPUInstancerPrefab gpuinstancerPrefab = null;
						for (int i = list.Count - 1; i >= 0; i--)
						{
							GPUInstancerPrefab gpuinstancerPrefab2 = list[i];
							if (gpuinstancerPrefab2 == null)
							{
								list.RemoveAt(i);
								i++;
							}
							else if (gpuinstancerPrefab2.gpuInstancerID == runtimeData.instanceCount)
							{
								gpuinstancerPrefab = gpuinstancerPrefab2;
								IL_115:
								if (!gpuinstancerPrefab)
								{
									list.RemoveAll(new Predicate<GPUInstancerPrefab>(GPUInstancerPrefabManager.Class892.class892_0.method_0));
									Debug.LogWarning("Prefab instance was destoyed before being removed from instance list in GPUI Prefab Manager!");
									return;
								}
								prefabInstance.state = PrefabInstancingState.None;
								runtimeData.instanceDataArray[prefabInstance.gpuInstancerID - 1] = runtimeData.instanceDataArray[gpuinstancerPrefab.gpuInstancerID - 1];
								runtimeData.instanceDataArray[gpuinstancerPrefab.gpuInstancerID - 1] = GClass1262.zeroMatrix;
								runtimeData.instanceCount--;
								runtimeData.transformationMatrixVisibilityBuffer.SetDataPartial(runtimeData.instanceDataArray, prefabInstance.gpuInstancerID - 1, prefabInstance.gpuInstancerID - 1, 1, null, null);
								list.RemoveAt(gpuinstancerPrefab.gpuInstancerID - 1);
								gpuinstancerPrefab.gpuInstancerID = prefabInstance.gpuInstancerID;
								list[gpuinstancerPrefab.gpuInstancerID - 1] = gpuinstancerPrefab;
								if (setRenderersEnabled && this.enableMROnRemoveInstance && !prefabInstance.prefabPrototype.meshRenderersDisabled)
								{
									this.SetRenderersEnabled(prefabInstance, true);
								}
								if (this._variationDataList != null)
								{
									foreach (GInterface118 ginterface in this._variationDataList)
									{
										if (ginterface.GetPrototype() == gpuinstancerPrefab.prefabPrototype)
										{
											ginterface.SetInstanceData(gpuinstancerPrefab);
											ginterface.SetBufferData(gpuinstancerPrefab.gpuInstancerID - 1, gpuinstancerPrefab.gpuInstancerID - 1, 1);
										}
									}
								}
								gpuinstancerPrefab.SetupPrefabInstance(runtimeData, false);
								return;
							}
						}
						goto IL_115;
					}
					prefabInstance.state = PrefabInstancingState.None;
					runtimeData.instanceDataArray[prefabInstance.gpuInstancerID - 1] = GClass1262.zeroMatrix;
					runtimeData.instanceCount--;
					list.RemoveAt(prefabInstance.gpuInstancerID - 1);
					if (setRenderersEnabled && this.enableMROnRemoveInstance && !prefabInstance.prefabPrototype.meshRenderersDisabled)
					{
						this.SetRenderersEnabled(prefabInstance, true);
						return;
					}
				}
				return;
			}
		}

		// Token: 0x060062A0 RID: 25248 RVA: 0x00414B90 File Offset: 0x00412D90
		public void RemovePrefabInstances(IEnumerable<GPUInstancerPrefab> prefabInstances, bool isThreading = false)
		{
			while (isThreading && this._addRemoveInProgress)
			{
				Thread.Sleep(100);
			}
			this._addRemoveInProgress = true;
			List<GPUInstancerPrefab>[] array = new List<GPUInstancerPrefab>[this.prototypeList.Count];
			Dictionary<GPUInstancerPrototype, int> dictionary = new Dictionary<GPUInstancerPrototype, int>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new List<GPUInstancerPrefab>();
				dictionary.Add(this.prototypeList[i], i);
			}
			foreach (GPUInstancerPrefab gpuinstancerPrefab in prefabInstances)
			{
				array[dictionary[gpuinstancerPrefab.prefabPrototype]].Add(gpuinstancerPrefab);
			}
			for (int j = 0; j < array.Length; j++)
			{
				this.RemovePrefabInstances((GPUInstancerPrefabPrototype)this.prototypeList[j], array[j], isThreading);
			}
			if (isThreading)
			{
				this.threadQueue.Enqueue(new Action(this.method_2));
				return;
			}
			this._addRemoveInProgress = false;
		}

		// Token: 0x060062A1 RID: 25249 RVA: 0x00414C9C File Offset: 0x00412E9C
		public void RemovePrefabInstances(GPUInstancerPrefabPrototype prototype, IEnumerable<GPUInstancerPrefab> prefabInstances, bool isThreading = false)
		{
			if (prefabInstances == null || prefabInstances.Count<GPUInstancerPrefab>() == 0)
			{
				return;
			}
			int count = prefabInstances.Count<GPUInstancerPrefab>();
			GClass1270 runtimeData = base.GetRuntimeData(prototype, true);
			if (runtimeData == null)
			{
				return;
			}
			List<GPUInstancerPrefab> list = this._registeredPrefabsRuntimeData[prototype];
			list.RemoveRange(prefabInstances.ElementAt(0).gpuInstancerID - 1, count);
			foreach (GPUInstancerPrefab gpuinstancerPrefab in prefabInstances)
			{
				if (this.enableMROnRemoveInstance && !prototype.meshRenderersDisabled)
				{
					this.SetRenderersEnabled(gpuinstancerPrefab, true);
				}
				gpuinstancerPrefab.state = PrefabInstancingState.None;
				gpuinstancerPrefab.gpuInstancerID = 0;
			}
			this.UpdateInstanceDataArray(runtimeData, list, isThreading);
		}

		// Token: 0x060062A2 RID: 25250 RVA: 0x00414D5C File Offset: 0x00412F5C
		public void RegisterPrefabsInScene()
		{
			this.registeredPrefabs.Clear();
			foreach (GPUInstancerPrototype gpuinstancerPrototype in this.prototypeList)
			{
				GPUInstancerPrefabPrototype prefabPrototype = (GPUInstancerPrefabPrototype)gpuinstancerPrototype;
				this.registeredPrefabs.Add(new RegisteredPrefabsData(prefabPrototype));
			}
			foreach (GPUInstancerPrefab prefabInstance in UnityEngine.Object.FindObjectsOfType<GPUInstancerPrefab>())
			{
				this.AddRegisteredPrefab(prefabInstance);
			}
		}

		// Token: 0x060062A3 RID: 25251 RVA: 0x00414DEC File Offset: 0x00412FEC
		public void RegisterPrefabInstanceList(IEnumerable<GPUInstancerPrefab> prefabInstanceList)
		{
			if (this._registeredPrefabsRuntimeData == null)
			{
				this._registeredPrefabsRuntimeData = new Dictionary<GPUInstancerPrototype, List<GPUInstancerPrefab>>();
			}
			if (this._registeredPrefabsRuntimeData.Keys.Count != this.prototypeList.Count)
			{
				foreach (GPUInstancerPrototype key in this.prototypeList)
				{
					if (!this._registeredPrefabsRuntimeData.ContainsKey(key))
					{
						this._registeredPrefabsRuntimeData.Add(key, new List<GPUInstancerPrefab>());
					}
				}
			}
			foreach (GPUInstancerPrefab gpuinstancerPrefab in prefabInstanceList)
			{
				this._registeredPrefabsRuntimeData[gpuinstancerPrefab.prefabPrototype].Add(gpuinstancerPrefab);
			}
		}

		// Token: 0x060062A4 RID: 25252 RVA: 0x00414ED0 File Offset: 0x004130D0
		public void UnregisterPrefabInstanceList(IEnumerable<GPUInstancerPrefab> prefabInstanceList)
		{
			if (this._registeredPrefabsRuntimeData == null)
			{
				this._registeredPrefabsRuntimeData = new Dictionary<GPUInstancerPrototype, List<GPUInstancerPrefab>>();
			}
			if (this._registeredPrefabsRuntimeData.Keys.Count != this.prototypeList.Count)
			{
				foreach (GPUInstancerPrototype key in this.prototypeList)
				{
					if (!this._registeredPrefabsRuntimeData.ContainsKey(key))
					{
						this._registeredPrefabsRuntimeData.Add(key, new List<GPUInstancerPrefab>());
					}
				}
			}
			foreach (GPUInstancerPrefab gpuinstancerPrefab in prefabInstanceList)
			{
				this._registeredPrefabsRuntimeData[gpuinstancerPrefab.prefabPrototype].Remove(gpuinstancerPrefab);
			}
		}

		// Token: 0x060062A5 RID: 25253 RVA: 0x00414FB8 File Offset: 0x004131B8
		public void ClearRegisteredPrefabInstances()
		{
			foreach (GPUInstancerPrototype key in this._registeredPrefabsRuntimeData.Keys)
			{
				this._registeredPrefabsRuntimeData[key].Clear();
			}
		}

		// Token: 0x060062A6 RID: 25254 RVA: 0x001B9A78 File Offset: 0x001B7C78
		public void ClearRegisteredPrefabInstances(GPUInstancerPrototype p)
		{
			if (this._registeredPrefabsRuntimeData.ContainsKey(p))
			{
				this._registeredPrefabsRuntimeData[p].Clear();
			}
		}

		// Token: 0x060062A7 RID: 25255 RVA: 0x0041501C File Offset: 0x0041321C
		public GClass1275<T> DefinePrototypeVariationBuffer<T>(GPUInstancerPrefabPrototype prototype, string bufferName)
		{
			GPUInstancerPrefabManager.Class895<T> @class = new GPUInstancerPrefabManager.Class895<T>();
			@class.prototype = prototype;
			@class.bufferName = bufferName;
			if (this._variationDataList == null)
			{
				this._variationDataList = new List<GInterface118>();
			}
			if (GClass1274.matrixHandlingType != GPUIMatrixHandlingType.Default)
			{
				Debug.LogError("GPUI can not define material variations in this platform and/or with this rendering settings.");
				return null;
			}
			GClass1275<T> gclass = (GClass1275<T>)this._variationDataList.Find(new Predicate<GInterface118>(@class.method_0));
			if (gclass == null)
			{
				gclass = new GClass1275<T>(@class.prototype, @class.bufferName, default(T));
				this._variationDataList.Add(gclass);
				if (this.isInitialized)
				{
					GClass1270 runtimeData = base.GetRuntimeData(@class.prototype, false);
					gclass.InitializeBufferAndArray(runtimeData.bufferSize, true);
					if (this._registeredPrefabsRuntimeData != null && this._registeredPrefabsRuntimeData.ContainsKey(@class.prototype))
					{
						foreach (GPUInstancerPrefab instanceData in this._registeredPrefabsRuntimeData[@class.prototype])
						{
							gclass.SetInstanceData(instanceData);
						}
					}
					gclass.SetBufferData(0, 0, runtimeData.bufferSize);
					for (int i = 0; i < runtimeData.instanceLODs.Count; i++)
					{
						for (int j = 0; j < runtimeData.instanceLODs[i].renderers.Count; j++)
						{
							gclass.SetVariation(runtimeData.instanceLODs[i].renderers[j].mpb);
						}
					}
				}
			}
			return gclass;
		}

		// Token: 0x060062A8 RID: 25256 RVA: 0x004151B8 File Offset: 0x004133B8
		public void UpdateVariationData<T>(GPUInstancerPrefab prefabInstance, string bufferName, T value)
		{
			GPUInstancerPrefabManager.Class896<T> @class = new GPUInstancerPrefabManager.Class896<T>();
			@class.prefabInstance = prefabInstance;
			@class.bufferName = bufferName;
			if (@class.prefabInstance && @class.prefabInstance.prefabPrototype)
			{
				GClass1275<T> gclass = (GClass1275<T>)this._variationDataList.Find(new Predicate<GInterface118>(@class.method_0));
				if (gclass != null && gclass.dataArray != null)
				{
					int num = @class.prefabInstance.gpuInstancerID - 1;
					if (num >= 0 && num < gclass.dataArray.Length)
					{
						gclass.dataArray[num] = value;
						gclass.variationBuffer.SetData(gclass.dataArray, num, num, 1);
					}
				}
				return;
			}
		}

		// Token: 0x060062A9 RID: 25257 RVA: 0x00415260 File Offset: 0x00413460
		public GClass1275<T> DefineAndAddVariationFromArray<T>(GPUInstancerPrefabPrototype prototype, string bufferName, T[] variationArray)
		{
			GClass1275<T> gclass = this.DefinePrototypeVariationBuffer<T>(prototype, bufferName);
			GClass1270 runtimeData = base.GetRuntimeData(prototype, false);
			if (runtimeData != null && gclass != null)
			{
				gclass.SetArrayAndInitializeBuffer(variationArray);
				gclass.SetBufferData(0, 0, runtimeData.bufferSize);
				for (int i = 0; i < runtimeData.instanceLODs.Count; i++)
				{
					for (int j = 0; j < runtimeData.instanceLODs[i].renderers.Count; j++)
					{
						MaterialPropertyBlock mpb = runtimeData.instanceLODs[i].renderers[j].mpb;
						gclass.SetVariation(mpb);
						mpb.SetBuffer(GPUInstancerPrefabManager.string_0, this.computeBuffer_0);
						mpb.SetBuffer(GPUInstancerPrefabManager.string_1, this.computeBuffer_1);
					}
				}
			}
			return gclass;
		}

		// Token: 0x060062AA RID: 25258 RVA: 0x00415324 File Offset: 0x00413524
		public GClass1275<T> UpdateVariationsFromArray<T>(GPUInstancerPrefabPrototype prototype, string bufferName, T[] variationArray, int arrayStartIndex = 0, int bufferStartIndex = 0, int count = 0)
		{
			GPUInstancerPrefabManager.Class897<T> @class = new GPUInstancerPrefabManager.Class897<T>();
			@class.prototype = prototype;
			@class.bufferName = bufferName;
			GClass1275<T> gclass = (GClass1275<T>)this._variationDataList.Find(new Predicate<GInterface118>(@class.method_0));
			if (gclass != null)
			{
				GClass1270 runtimeData = base.GetRuntimeData(@class.prototype, false);
				if (runtimeData != null)
				{
					gclass.dataArray = variationArray;
					if (count > 0)
					{
						gclass.SetBufferData(arrayStartIndex, bufferStartIndex, count);
					}
					else
					{
						gclass.SetBufferData(0, 0, runtimeData.bufferSize);
					}
					for (int i = 0; i < runtimeData.instanceLODs.Count; i++)
					{
						for (int j = 0; j < runtimeData.instanceLODs[i].renderers.Count; j++)
						{
							gclass.SetVariation(runtimeData.instanceLODs[i].renderers[j].mpb);
						}
					}
				}
			}
			return gclass;
		}

		// Token: 0x060062AB RID: 25259 RVA: 0x00415404 File Offset: 0x00413604
		public GPUInstancerPrefabPrototype DefineGameObjectAsPrefabPrototypeAtRuntime(GameObject prototypeGameObject)
		{
			if (!Application.isPlaying)
			{
				Debug.LogWarning("DefineGameObjectAsPrefabPrototypeAtRuntime method is designed to use at runtime. Prototype generation canceled.");
				return null;
			}
			if (this.prefabList == null)
			{
				this.prefabList = new List<GameObject>();
			}
			GPUInstancerPrefabPrototype gpuinstancerPrefabPrototype = GClass1274.GeneratePrefabPrototype(prototypeGameObject, false);
			if (!this.prototypeList.Contains(gpuinstancerPrefabPrototype))
			{
				this.prototypeList.Add(gpuinstancerPrefabPrototype);
			}
			if (!this.prefabList.Contains(prototypeGameObject))
			{
				this.prefabList.Add(prototypeGameObject);
			}
			if (gpuinstancerPrefabPrototype.minCullingDistance < this.minCullingDistance)
			{
				gpuinstancerPrefabPrototype.minCullingDistance = this.minCullingDistance;
			}
			return gpuinstancerPrefabPrototype;
		}

		// Token: 0x060062AC RID: 25260 RVA: 0x00415490 File Offset: 0x00413690
		public void AddInstancesToPrefabPrototypeAtRuntime(GPUInstancerPrefabPrototype prefabPrototype, IEnumerable<GameObject> instances)
		{
			GPUInstancerPrefabManager.Class898 @class = new GPUInstancerPrefabManager.Class898();
			@class.prefabPrototype = prefabPrototype;
			if (!Application.isPlaying)
			{
				Debug.LogWarning("AddInstancesToPrefabPrototypeAtRuntime method is designed to use at runtime. Adding instances canceled.");
				return;
			}
			if (base.isActiveAndEnabled)
			{
				List<GPUInstancerPrefab> list;
				if (!this._registeredPrefabsRuntimeData.TryGetValue(@class.prefabPrototype, out list))
				{
					list = new List<GPUInstancerPrefab>();
					this._registeredPrefabsRuntimeData.Add(@class.prefabPrototype, list);
				}
				foreach (GameObject gameObject in instances)
				{
					GPUInstancerPrefab gpuinstancerPrefab = gameObject.GetComponent<GPUInstancerPrefab>();
					if (gpuinstancerPrefab == null)
					{
						gpuinstancerPrefab = gameObject.AddComponent<GPUInstancerPrefab>();
						gpuinstancerPrefab.prefabPrototype = @class.prefabPrototype;
					}
					if (gpuinstancerPrefab != null && !list.Contains(gpuinstancerPrefab))
					{
						list.Add(gpuinstancerPrefab);
					}
				}
				GClass1270 runtimeData = this.InitializeRuntimeDataForPrefabPrototype(@class.prefabPrototype, 0);
				GClass1274.ReleaseInstanceBuffers<GClass1270>(runtimeData);
				GClass1274.InitializeGPUBuffer<GClass1270>(runtimeData);
				return;
			}
			if (this.registeredPrefabs == null)
			{
				this.registeredPrefabs = new List<RegisteredPrefabsData>();
			}
			RegisteredPrefabsData registeredPrefabsData = this.registeredPrefabs.Find(new Predicate<RegisteredPrefabsData>(@class.method_0));
			if (registeredPrefabsData == null)
			{
				registeredPrefabsData = new RegisteredPrefabsData(@class.prefabPrototype);
				this.registeredPrefabs.Add(registeredPrefabsData);
			}
			foreach (GameObject gameObject2 in instances)
			{
				GPUInstancerPrefab gpuinstancerPrefab2 = gameObject2.GetComponent<GPUInstancerPrefab>();
				if (gpuinstancerPrefab2 == null)
				{
					gpuinstancerPrefab2 = gameObject2.AddComponent<GPUInstancerPrefab>();
					gpuinstancerPrefab2.prefabPrototype = @class.prefabPrototype;
				}
				if (gpuinstancerPrefab2 != null && !registeredPrefabsData.registeredPrefabs.Contains(gpuinstancerPrefab2))
				{
					registeredPrefabsData.registeredPrefabs.Add(gpuinstancerPrefab2);
				}
			}
		}

		// Token: 0x060062AD RID: 25261 RVA: 0x00415650 File Offset: 0x00413850
		public void RemovePrototypeAtRuntime(GPUInstancerPrefabPrototype prefabPrototype)
		{
			GPUInstancerPrefabManager.Class899 @class = new GPUInstancerPrefabManager.Class899();
			@class.prefabPrototype = prefabPrototype;
			if (!Application.isPlaying)
			{
				Debug.LogWarning("RemovePrototypeAtRuntime method is designed to use at runtime. Prototype removal canceled.");
				return;
			}
			GClass1270 runtimeData = base.GetRuntimeData(@class.prefabPrototype, false);
			if (runtimeData != null)
			{
				GClass1274.ReleaseInstanceBuffers<GClass1270>(runtimeData);
				if (this.runtimeDataList != null)
				{
					this.runtimeDataList.Remove(runtimeData);
				}
				if (this.runtimeDataDictionary != null)
				{
					this.runtimeDataDictionary.Remove(runtimeData.prototype);
				}
			}
			if (base.isActiveAndEnabled)
			{
				this._registeredPrefabsRuntimeData.Remove(@class.prefabPrototype);
			}
			else if (this.registeredPrefabs != null)
			{
				RegisteredPrefabsData registeredPrefabsData = this.registeredPrefabs.Find(new Predicate<RegisteredPrefabsData>(@class.method_0));
				if (registeredPrefabsData != null)
				{
					this.registeredPrefabs.Remove(registeredPrefabsData);
				}
			}
			if (this.prototypeList.Contains(@class.prefabPrototype))
			{
				this.prototypeList.Remove(@class.prefabPrototype);
			}
			if (@class.prefabPrototype.prefabObject && this.prefabList.Contains(@class.prefabPrototype.prefabObject))
			{
				this.prefabList.Remove(@class.prefabPrototype.prefabObject);
			}
		}

		// Token: 0x060062AE RID: 25262 RVA: 0x00415774 File Offset: 0x00413974
		public void AddRegisteredPrefab(GPUInstancerPrefab prefabInstance)
		{
			GPUInstancerPrefabManager.Class900 @class = new GPUInstancerPrefabManager.Class900();
			@class.prefabInstance = prefabInstance;
			RegisteredPrefabsData registeredPrefabsData = this.registeredPrefabs.Find(new Predicate<RegisteredPrefabsData>(@class.method_0));
			if (registeredPrefabsData != null)
			{
				registeredPrefabsData.registeredPrefabs.Add(@class.prefabInstance);
			}
		}

		// Token: 0x060062AF RID: 25263 RVA: 0x004157BC File Offset: 0x004139BC
		public void AddRuntimeRegisteredPrefab(GPUInstancerPrefab prefabInstance)
		{
			List<GPUInstancerPrefab> list;
			if (this._registeredPrefabsRuntimeData.ContainsKey(prefabInstance.prefabPrototype))
			{
				list = this._registeredPrefabsRuntimeData[prefabInstance.prefabPrototype];
			}
			else
			{
				list = new List<GPUInstancerPrefab>();
				this._registeredPrefabsRuntimeData.Add(prefabInstance.prefabPrototype, list);
			}
			if (!list.Contains(prefabInstance))
			{
				list.Add(prefabInstance);
			}
		}

		// Token: 0x060062B0 RID: 25264 RVA: 0x001B9A99 File Offset: 0x001B7C99
		public void AddModificationCollider(GPUInstancerModificationCollider modificationCollider)
		{
			if (this._modificationColliders == null)
			{
				this._modificationColliders = new List<GPUInstancerModificationCollider>();
			}
			this._modificationColliders.Add(modificationCollider);
		}

		// Token: 0x060062B1 RID: 25265 RVA: 0x00415818 File Offset: 0x00413A18
		public int GetEnabledPrefabCount()
		{
			int num = 0;
			if (this._modificationColliders != null)
			{
				for (int i = 0; i < this._modificationColliders.Count; i++)
				{
					num += this._modificationColliders[i].GetEnteredInstanceCount();
				}
			}
			return num;
		}

		// Token: 0x060062B2 RID: 25266 RVA: 0x001B9ABA File Offset: 0x001B7CBA
		public Dictionary<GPUInstancerPrototype, List<GPUInstancerPrefab>> GetRegisteredPrefabsRuntimeData()
		{
			return this._registeredPrefabsRuntimeData;
		}

		// Token: 0x060062B5 RID: 25269 RVA: 0x001B9B00 File Offset: 0x001B7D00
		[CompilerGenerated]
		public void method_1()
		{
			this._addRemoveInProgress = false;
		}

		// Token: 0x060062B6 RID: 25270 RVA: 0x001B9B0B File Offset: 0x001B7D0B
		[CompilerGenerated]
		public void method_2()
		{
			this._addRemoveInProgress = false;
		}

		// Token: 0x040057E8 RID: 22504
		[SerializeField]
		public List<RegisteredPrefabsData> registeredPrefabs = new List<RegisteredPrefabsData>();

		// Token: 0x040057E9 RID: 22505
		[SerializeField]
		public List<GameObject> prefabList;

		// Token: 0x040057EA RID: 22506
		public bool enableMROnManagerDisable = true;

		// Token: 0x040057EB RID: 22507
		public bool enableMROnRemoveInstance = true;

		// Token: 0x040057EC RID: 22508
		protected List<GPUInstancerModificationCollider> _modificationColliders;

		// Token: 0x040057ED RID: 22509
		protected Dictionary<GPUInstancerPrototype, List<GPUInstancerPrefab>> _registeredPrefabsRuntimeData;

		// Token: 0x040057EE RID: 22510
		protected List<GInterface118> _variationDataList;

		// Token: 0x040057EF RID: 22511
		protected volatile bool _addRemoveInProgress;

		// Token: 0x040057F0 RID: 22512
		public bool IsActive = true;

		// Token: 0x040057F1 RID: 22513
		private static readonly string string_0 = "_DryColorBuffer";

		// Token: 0x040057F2 RID: 22514
		private static readonly string string_1 = "_HealthyColorBuffer";

		// Token: 0x040057F3 RID: 22515
		private ComputeBuffer computeBuffer_0;

		// Token: 0x040057F4 RID: 22516
		private ComputeBuffer computeBuffer_1;

		// Token: 0x02002747 RID: 10055
		[CompilerGenerated]
		[Serializable]
		public class Class892
		{
			// Token: 0x06011C03 RID: 72707 RVA: 0x00238B56 File Offset: 0x00236D56
			public bool method_0(GPUInstancerPrefab pi)
			{
				return pi == null;
			}

			// Token: 0x0400E41B RID: 58395
			public static readonly GPUInstancerPrefabManager.Class892 class892_0 = new GPUInstancerPrefabManager.Class892();

			// Token: 0x0400E41C RID: 58396
			public static Predicate<GPUInstancerPrefab> predicate_0;
		}

		// Token: 0x02002748 RID: 10056
		[CompilerGenerated]
		public class Class893
		{
			// Token: 0x06011C05 RID: 72709 RVA: 0x00238B67 File Offset: 0x00236D67
			public void method_0()
			{
				GClass1274.InitializeGPUBuffer<GClass1270>(this.runtimeData);
			}

			// Token: 0x06011C06 RID: 72710 RVA: 0x00238B74 File Offset: 0x00236D74
			public void method_1()
			{
				this.runtimeData.transformationMatrixVisibilityBuffer.SetData(this.runtimeData.instanceDataArray);
			}

			// Token: 0x0400E41D RID: 58397
			public GClass1270 runtimeData;
		}

		// Token: 0x02002749 RID: 10057
		[CompilerGenerated]
		public class Class894
		{
			// Token: 0x06011C08 RID: 72712 RVA: 0x00238B99 File Offset: 0x00236D99
			public void method_0()
			{
				this.runtimeData.instanceCount = this.instanceCount;
				this.runtimeData.bufferSize = this.bufferSize;
				GClass1274.InitializeGPUBuffer<GClass1270>(this.runtimeData);
			}

			// Token: 0x0400E41E RID: 58398
			public GClass1270 runtimeData;

			// Token: 0x0400E41F RID: 58399
			public int instanceCount;

			// Token: 0x0400E420 RID: 58400
			public int bufferSize;
		}

		// Token: 0x0200274A RID: 10058
		[CompilerGenerated]
		public class Class895<T>
		{
			// Token: 0x06011C0A RID: 72714 RVA: 0x00238BD0 File Offset: 0x00236DD0
			public bool method_0(GInterface118 v)
			{
				return v.GetPrototype() == this.prototype && v.GetBufferName() == this.bufferName;
			}

			// Token: 0x0400E421 RID: 58401
			public GPUInstancerPrefabPrototype prototype;

			// Token: 0x0400E422 RID: 58402
			public string bufferName;
		}

		// Token: 0x0200274B RID: 10059
		[CompilerGenerated]
		public class Class896<T>
		{
			// Token: 0x06011C0C RID: 72716 RVA: 0x00238C00 File Offset: 0x00236E00
			public bool method_0(GInterface118 v)
			{
				return v.GetPrototype() == this.prefabInstance.prefabPrototype && v.GetBufferName() == this.bufferName;
			}

			// Token: 0x0400E423 RID: 58403
			public GPUInstancerPrefab prefabInstance;

			// Token: 0x0400E424 RID: 58404
			public string bufferName;
		}

		// Token: 0x0200274C RID: 10060
		[CompilerGenerated]
		public class Class897<T>
		{
			// Token: 0x06011C0E RID: 72718 RVA: 0x00238C35 File Offset: 0x00236E35
			public bool method_0(GInterface118 v)
			{
				return v is GClass1275<T> && ((GClass1275<T>)v).prototype == this.prototype && ((GClass1275<T>)v).bufferName == this.bufferName;
			}

			// Token: 0x0400E425 RID: 58405
			public GPUInstancerPrefabPrototype prototype;

			// Token: 0x0400E426 RID: 58406
			public string bufferName;
		}

		// Token: 0x0200274D RID: 10061
		[CompilerGenerated]
		public class Class898
		{
			// Token: 0x06011C10 RID: 72720 RVA: 0x00238C77 File Offset: 0x00236E77
			public bool method_0(RegisteredPrefabsData d)
			{
				return d.prefabPrototype == this.prefabPrototype;
			}

			// Token: 0x0400E427 RID: 58407
			public GPUInstancerPrefabPrototype prefabPrototype;
		}

		// Token: 0x0200274E RID: 10062
		[CompilerGenerated]
		public class Class899
		{
			// Token: 0x06011C12 RID: 72722 RVA: 0x00238C92 File Offset: 0x00236E92
			public bool method_0(RegisteredPrefabsData d)
			{
				return d.prefabPrototype == this.prefabPrototype;
			}

			// Token: 0x0400E428 RID: 58408
			public GPUInstancerPrefabPrototype prefabPrototype;
		}

		// Token: 0x0200274F RID: 10063
		[CompilerGenerated]
		public class Class900
		{
			// Token: 0x06011C14 RID: 72724 RVA: 0x00238CAD File Offset: 0x00236EAD
			public bool method_0(RegisteredPrefabsData rpd)
			{
				return rpd.prefabPrototype == this.prefabInstance.prefabPrototype;
			}

			// Token: 0x0400E429 RID: 58409
			public GPUInstancerPrefab prefabInstance;
		}
	}
}
