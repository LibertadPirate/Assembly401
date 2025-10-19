using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using GPUInstancer;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000C3F RID: 3135
public abstract class GClass1257
{
	// Token: 0x06006100 RID: 24832 RVA: 0x001B8C10 File Offset: 0x001B6E10
	public static void InitializeGPUInstancer(GPUInstancerManager manager, bool forceNew = true)
	{
		manager.InitializeRuntimeDataAndBuffers(forceNew);
	}

	// Token: 0x06006101 RID: 24833 RVA: 0x001B8C19 File Offset: 0x001B6E19
	public static void SetCamera(GPUInstancerManager manager, Camera camera)
	{
		manager.SetCamera(camera);
	}

	// Token: 0x06006102 RID: 24834 RVA: 0x00404BA4 File Offset: 0x00402DA4
	public static void SetCamera(Camera camera)
	{
		GClass1257.Class874 @class = new GClass1257.Class874();
		@class.camera = camera;
		if (GPUInstancerManager.activeManagerList != null)
		{
			GPUInstancerManager.activeManagerList.ForEach(new Action<GPUInstancerManager>(@class.method_0));
		}
	}

	// Token: 0x06006103 RID: 24835 RVA: 0x001B8C22 File Offset: 0x001B6E22
	public static List<GPUInstancerManager> GetActiveManagers()
	{
		if (GPUInstancerManager.activeManagerList != null)
		{
			return GPUInstancerManager.activeManagerList.ToList<GPUInstancerManager>();
		}
		return null;
	}

	// Token: 0x06006104 RID: 24836 RVA: 0x001B8C37 File Offset: 0x001B6E37
	public static void StartListeningGPUIEvent(GPUInstancerEventType eventType, UnityAction callback)
	{
		GClass1274.StartListening(eventType, callback);
	}

	// Token: 0x06006105 RID: 24837 RVA: 0x001B8C40 File Offset: 0x001B6E40
	public static void StopListeningGPUIEvent(GPUInstancerEventType eventType, UnityAction callback)
	{
		GClass1274.StopListening(eventType, callback);
	}

	// Token: 0x06006106 RID: 24838 RVA: 0x001B8C49 File Offset: 0x001B6E49
	public static void SetGlobalPositionOffset(GPUInstancerManager manager, Vector3 offsetPosition)
	{
		GClass1274.SetGlobalPositionOffset(manager, offsetPosition);
	}

	// Token: 0x06006107 RID: 24839 RVA: 0x001B8C52 File Offset: 0x001B6E52
	public static void RemoveInstancesInsideBounds(GPUInstancerManager manager, Bounds bounds, float offset = 0f, List<GPUInstancerPrototype> prototypeFilter = null)
	{
		manager.RemoveInstancesInsideBounds(bounds, offset, prototypeFilter);
	}

	// Token: 0x06006108 RID: 24840 RVA: 0x001B8C5D File Offset: 0x001B6E5D
	public static void RemoveInstancesInsideCollider(GPUInstancerManager manager, Collider collider, float offset = 0f, List<GPUInstancerPrototype> prototypeFilter = null)
	{
		manager.RemoveInstancesInsideCollider(collider, offset, prototypeFilter);
	}

	// Token: 0x06006109 RID: 24841 RVA: 0x001B8C68 File Offset: 0x001B6E68
	public static ComputeBuffer GetTransformDataBuffer(GPUInstancerManager manager, GPUInstancerPrototype prototype)
	{
		return manager.GetTransformDataBuffer(prototype);
	}

	// Token: 0x0600610A RID: 24842 RVA: 0x001B8C71 File Offset: 0x001B6E71
	public static void SetLODBias(GPUInstancerManager manager, float newLODBias, List<GPUInstancerPrototype> prototypeFilter = null)
	{
		manager.SetLODBias(newLODBias, prototypeFilter);
	}

	// Token: 0x0600610B RID: 24843 RVA: 0x00404BDC File Offset: 0x00402DDC
	public static void ChangeMaterial(GPUInstancerManager manager, GPUInstancerPrototype prototype, Material material, int lodLevel = 0, int rendererIndex = 0, int subMeshIndex = 0)
	{
		GClass1270 runtimeData = manager.GetRuntimeData(prototype, true);
		if (runtimeData == null)
		{
			return;
		}
		GClass1272 gclass = runtimeData.instanceLODs[lodLevel].renderers[rendererIndex];
		GameObject gameObject = new GameObject("ProxyGO");
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshFilter.mesh = gclass.mesh;
		gclass.materials[subMeshIndex] = GClass1262.gpuiSettings.shaderBindings.GetInstancedMaterial(material, null);
		meshRenderer.materials[subMeshIndex] = material;
		meshRenderer.GetPropertyBlock(gclass.mpb);
		if (gclass.shadowMPB != null)
		{
			meshRenderer.GetPropertyBlock(gclass.shadowMPB);
		}
		UnityEngine.Object.Destroy(gameObject);
		GClass1274.SetAppendBuffers<GClass1270>(runtimeData);
	}

	// Token: 0x0600610C RID: 24844 RVA: 0x00404C88 File Offset: 0x00402E88
	public static void ChangeMesh(GPUInstancerManager manager, GPUInstancerPrototype prototype, Mesh mesh, int lodLevel = 0, int rendererIndex = 0, int subMeshIndex = 0)
	{
		GClass1270 runtimeData = manager.GetRuntimeData(prototype, true);
		if (runtimeData == null)
		{
			return;
		}
		GClass1272 gclass = runtimeData.instanceLODs[lodLevel].renderers[rendererIndex];
		if (gclass.mesh.subMeshCount != mesh.subMeshCount)
		{
			Debug.LogError("ChangeMesh method can not be used with a mesh that has different amount of submeshes than the original mesh.");
			return;
		}
		if (gclass.mesh.vertexCount != mesh.vertexCount)
		{
			int argsBufferOffset = gclass.argsBufferOffset;
			for (int i = 0; i < gclass.mesh.subMeshCount; i++)
			{
				runtimeData.args[argsBufferOffset++] = gclass.mesh.GetIndexCount(i);
				runtimeData.args[argsBufferOffset++] = 0U;
				runtimeData.args[argsBufferOffset++] = gclass.mesh.GetIndexStart(i);
				runtimeData.args[argsBufferOffset++] = 0U;
				runtimeData.args[argsBufferOffset++] = 0U;
			}
			runtimeData.argsBuffer.SetData(runtimeData.args);
		}
		gclass.mesh = mesh;
	}

	// Token: 0x0600610D RID: 24845 RVA: 0x00404D7C File Offset: 0x00402F7C
	public static void SetInstanceCount(GPUInstancerManager manager, GPUInstancerPrototype prototype, int instanceCount)
	{
		GClass1270 runtimeData = manager.GetRuntimeData(prototype, true);
		if (runtimeData == null)
		{
			return;
		}
		if (instanceCount > runtimeData.bufferSize)
		{
			Debug.LogError("Instance count can not be higher than the buffer size.");
			return;
		}
		runtimeData.instanceCount = instanceCount;
	}

	// Token: 0x0600610E RID: 24846 RVA: 0x00404DB4 File Offset: 0x00402FB4
	public static Matrix4x4[] GetInstanceDataArray(GPUInstancerManager manager, GPUInstancerPrototype prototype)
	{
		GClass1270 runtimeData = manager.GetRuntimeData(prototype, true);
		if (runtimeData == null)
		{
			return null;
		}
		return runtimeData.instanceDataArray;
	}

	// Token: 0x0600610F RID: 24847 RVA: 0x001B8C7B File Offset: 0x001B6E7B
	public static List<GPUInstancerPrototype> GetPrototypeList(GPUInstancerManager manager)
	{
		return manager.prototypeList.ToList<GPUInstancerPrototype>();
	}

	// Token: 0x06006110 RID: 24848 RVA: 0x001B8C88 File Offset: 0x001B6E88
	public static void RegisterPrefabInstanceList(GPUInstancerPrefabManager manager, IEnumerable<GPUInstancerPrefab> prefabInstanceList)
	{
		manager.RegisterPrefabInstanceList(prefabInstanceList);
	}

	// Token: 0x06006111 RID: 24849 RVA: 0x001B8C91 File Offset: 0x001B6E91
	public static void UnregisterPrefabInstanceList(GPUInstancerPrefabManager manager, IEnumerable<GPUInstancerPrefab> prefabInstanceList)
	{
		manager.UnregisterPrefabInstanceList(prefabInstanceList);
	}

	// Token: 0x06006112 RID: 24850 RVA: 0x001B8C9A File Offset: 0x001B6E9A
	public static void ClearRegisteredPrefabInstances(GPUInstancerPrefabManager manager)
	{
		manager.ClearRegisteredPrefabInstances();
	}

	// Token: 0x06006113 RID: 24851 RVA: 0x001B8CA2 File Offset: 0x001B6EA2
	public static void ClearRegisteredPrefabInstances(GPUInstancerPrefabManager manager, GPUInstancerPrototype prototype)
	{
		manager.ClearRegisteredPrefabInstances(prototype);
	}

	// Token: 0x06006114 RID: 24852 RVA: 0x001B8CAB File Offset: 0x001B6EAB
	public static void AddPrefabInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance)
	{
		manager.AddPrefabInstance(prefabInstance, false);
	}

	// Token: 0x06006115 RID: 24853 RVA: 0x001B8CB5 File Offset: 0x001B6EB5
	public static void RemovePrefabInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance, bool setRenderersEnabled = true)
	{
		manager.RemovePrefabInstance(prefabInstance, setRenderersEnabled);
	}

	// Token: 0x06006116 RID: 24854 RVA: 0x001B8CBF File Offset: 0x001B6EBF
	public static void DisableIntancingForInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance, bool setRenderersEnabled = true)
	{
		manager.DisableIntancingForInstance(prefabInstance, setRenderersEnabled);
	}

	// Token: 0x06006117 RID: 24855 RVA: 0x001B8CC9 File Offset: 0x001B6EC9
	public static void EnableInstancingForInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance, bool setRenderersDisabled = true)
	{
		manager.EnableInstancingForInstance(prefabInstance, setRenderersDisabled);
	}

	// Token: 0x06006118 RID: 24856 RVA: 0x001B8CD3 File Offset: 0x001B6ED3
	public static void UpdateTransformDataForInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance)
	{
		manager.UpdateTransformDataForInstance(prefabInstance);
	}

	// Token: 0x06006119 RID: 24857 RVA: 0x001B8CDC File Offset: 0x001B6EDC
	public static void DefinePrototypeVariationBuffer<T>(GPUInstancerPrefabManager manager, GPUInstancerPrefabPrototype prototype, string bufferName)
	{
		manager.DefinePrototypeVariationBuffer<T>(prototype, bufferName);
	}

	// Token: 0x0600611A RID: 24858 RVA: 0x001B8CE7 File Offset: 0x001B6EE7
	public static void AddVariation<T>(GPUInstancerPrefab prefabInstance, string bufferName, T value)
	{
		prefabInstance.AddVariation<T>(bufferName, value);
	}

	// Token: 0x0600611B RID: 24859 RVA: 0x001B8CF1 File Offset: 0x001B6EF1
	public static void UpdateVariation<T>(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance, string bufferName, T value)
	{
		prefabInstance.AddVariation<T>(bufferName, value);
		manager.UpdateVariationData<T>(prefabInstance, bufferName, value);
	}

	// Token: 0x0600611C RID: 24860 RVA: 0x001B8D04 File Offset: 0x001B6F04
	public static void DefineAndAddVariationFromArray<T>(GPUInstancerPrefabManager manager, GPUInstancerPrefabPrototype prototype, string bufferName, T[] variationArray)
	{
		manager.DefineAndAddVariationFromArray<T>(prototype, bufferName, variationArray);
	}

	// Token: 0x0600611D RID: 24861 RVA: 0x001B8D10 File Offset: 0x001B6F10
	public static void UpdateVariationFromArray<T>(GPUInstancerPrefabManager manager, GPUInstancerPrefabPrototype prototype, string bufferName, T[] variationArray, int arrayStartIndex = 0, int bufferStartIndex = 0, int count = 0)
	{
		manager.UpdateVariationsFromArray<T>(prototype, bufferName, variationArray, arrayStartIndex, bufferStartIndex, count);
	}

	// Token: 0x0600611E RID: 24862 RVA: 0x001B8D22 File Offset: 0x001B6F22
	public static void InitializeWithMatrix4x4Array(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prototype, Matrix4x4[] matrix4x4Array)
	{
		GClass1274.InitializeWithMatrix4x4Array(prefabManager, prototype, matrix4x4Array);
	}

	// Token: 0x0600611F RID: 24863 RVA: 0x001B8D2C File Offset: 0x001B6F2C
	public static void UpdateVisibilityBufferWithMatrix4x4Array(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prototype, Matrix4x4[] matrix4x4Array, int arrayStartIndex = 0, int bufferStartIndex = 0, int count = 0)
	{
		GClass1274.UpdateVisibilityBufferWithMatrix4x4Array(prefabManager, prototype, matrix4x4Array, arrayStartIndex, bufferStartIndex, count);
	}

	// Token: 0x06006120 RID: 24864 RVA: 0x001B8D3B File Offset: 0x001B6F3B
	public static GPUInstancerPrefabPrototype DefineGameObjectAsPrefabPrototypeAtRuntime(GPUInstancerPrefabManager prefabManager, GameObject prototypeGameObject)
	{
		return prefabManager.DefineGameObjectAsPrefabPrototypeAtRuntime(prototypeGameObject);
	}

	// Token: 0x06006121 RID: 24865 RVA: 0x001B8D44 File Offset: 0x001B6F44
	public static GClass1270 InitializeGPUInstancer(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prototype)
	{
		prefabManager.InitializeRuntimeDataAndBuffers(false);
		return prefabManager.InitializeRuntimeDataForPrefabPrototype(prototype, 0);
	}

	// Token: 0x06006122 RID: 24866 RVA: 0x001B8D55 File Offset: 0x001B6F55
	public static void AddInstancesToPrefabPrototypeAtRuntime(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prefabPrototype, IEnumerable<GameObject> instances)
	{
		prefabManager.AddInstancesToPrefabPrototypeAtRuntime(prefabPrototype, instances);
	}

	// Token: 0x06006123 RID: 24867 RVA: 0x001B8D5F File Offset: 0x001B6F5F
	public static void RemovePrototypeAtRuntime(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prefabPrototype)
	{
		prefabManager.RemovePrototypeAtRuntime(prefabPrototype);
	}

	// Token: 0x06006124 RID: 24868 RVA: 0x001B8D68 File Offset: 0x001B6F68
	public static void SetupManagerWithTerrain(GPUInstancerTerrainManager manager, Terrain terrain)
	{
		manager.SetupManagerWithTerrain(terrain, false);
	}

	// Token: 0x06006125 RID: 24869 RVA: 0x001B8D72 File Offset: 0x001B6F72
	public static void UpdateDetailInstances(GPUInstancerDetailManager manager, bool updateMeshes = false)
	{
		GClass1274.UpdateDetailInstanceRuntimeDataList(manager.terrain, manager.runtimeDataList, manager.terrainSettings, updateMeshes, manager.detailLayer);
	}

	// Token: 0x06006126 RID: 24870 RVA: 0x001B8D92 File Offset: 0x001B6F92
	public static void UpdateTerrainNormalMapDetailInstance(GPUInstancerDetailManager manager)
	{
		GClass1274.UpdateTerrainNormalMapDetailInstance(manager.terrain, manager.runtimeDataList);
	}

	// Token: 0x06006127 RID: 24871 RVA: 0x001B8DA5 File Offset: 0x001B6FA5
	public static List<int[,]> GetDetailMapData(GPUInstancerDetailManager manager)
	{
		return manager.GetDetailMapData();
	}

	// Token: 0x06006128 RID: 24872 RVA: 0x001B8DAD File Offset: 0x001B6FAD
	public static int[,] GetDetailLayer(GPUInstancerDetailManager manager, int layerIndex)
	{
		return manager.GetDetailLayer(layerIndex);
	}

	// Token: 0x06006129 RID: 24873 RVA: 0x001B8DB6 File Offset: 0x001B6FB6
	public static void SetDetailMapData(GPUInstancerDetailManager manager, List<int[,]> detailMapData)
	{
		manager.SetDetailMapData(detailMapData);
	}

	// Token: 0x0200272B RID: 10027
	[CompilerGenerated]
	public class Class874
	{
		// Token: 0x06011BA9 RID: 72617 RVA: 0x002387B7 File Offset: 0x002369B7
		public void method_0(GPUInstancerManager m)
		{
			m.SetCamera(this.camera);
		}

		// Token: 0x0400E37E RID: 58238
		public Camera camera;
	}
}
