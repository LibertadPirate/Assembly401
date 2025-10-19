using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C73 RID: 3187
	[ExecuteInEditMode]
	public class GPUInstancerTreeManager : GPUInstancerTerrainManager
	{
		// Token: 0x060062D3 RID: 25299 RVA: 0x001B9C0E File Offset: 0x001B7E0E
		public override void Awake()
		{
			base.Awake();
			if (GPUInstancerTreeManager.computeShader_0 == null)
			{
				GPUInstancerTreeManager.computeShader_0 = Resources.Load<ComputeShader>(GClass1262.TREE_INSTANTIATION_RESOURCE_PATH);
			}
		}

		// Token: 0x060062D4 RID: 25300 RVA: 0x001B9C32 File Offset: 0x001B7E32
		public override void ClearInstancingData()
		{
			base.ClearInstancingData();
			if (base.terrain != null && base.terrain.treeDistance == 0f)
			{
				base.terrain.treeDistance = this.terrainSettings.maxTreeDistance;
			}
		}

		// Token: 0x060062D5 RID: 25301 RVA: 0x00415C84 File Offset: 0x00413E84
		public override void GeneratePrototypes(bool forceNew = false)
		{
			base.GeneratePrototypes(forceNew);
			if (this.terrainSettings != null && base.terrain != null && base.terrain.terrainData != null)
			{
				GClass1274.SetTreeInstancePrototypes(base.gameObject, this.prototypeList, base.terrain.terrainData.treePrototypes, this.terrainSettings, forceNew);
			}
		}

		// Token: 0x060062D6 RID: 25302 RVA: 0x00415CF0 File Offset: 0x00413EF0
		public override void InitializeRuntimeDataAndBuffers(bool forceNew = true)
		{
			base.InitializeRuntimeDataAndBuffers(forceNew);
			if (!forceNew && this.isInitialized)
			{
				return;
			}
			if (this.terrainSettings == null)
			{
				return;
			}
			if (this.prototypeList != null && this.prototypeList.Count > 0)
			{
				GClass1274.AddTreeInstanceRuntimeDataToList(this.runtimeDataList, this.prototypeList, this.terrainSettings);
			}
			base.StartCoroutine(this.ReplaceUnityTrees());
			this.isInitialized = true;
		}

		// Token: 0x060062D7 RID: 25303 RVA: 0x00415D60 File Offset: 0x00413F60
		public override void DeletePrototype(GPUInstancerPrototype prototype, bool removeSO = true)
		{
			if (this.terrainSettings != null && base.terrain != null && base.terrain.terrainData != null)
			{
				int num = this.prototypeList.IndexOf(prototype);
				List<TreePrototype> list = new List<TreePrototype>(base.terrain.terrainData.treePrototypes);
				List<TreeInstance> list2 = new List<TreeInstance>();
				for (int i = 0; i < base.terrain.terrainData.treeInstances.Length; i++)
				{
					TreeInstance treeInstance = base.terrain.terrainData.treeInstances[i];
					if (treeInstance.prototypeIndex < num)
					{
						list2.Add(treeInstance);
					}
					else if (treeInstance.prototypeIndex > num)
					{
						treeInstance.prototypeIndex--;
						list2.Add(treeInstance);
					}
				}
				if (list.Count > num)
				{
					list.RemoveAt(num);
				}
				base.terrain.terrainData.treeInstances = list2.ToArray();
				base.terrain.terrainData.treePrototypes = list.ToArray();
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

		// Token: 0x060062D8 RID: 25304 RVA: 0x001B9C70 File Offset: 0x001B7E70
		public IEnumerator ReplaceUnityTrees()
		{
			GPUInstancerTreeManager.Class901 @class = new GPUInstancerTreeManager.Class901(0);
			@class.gpuinstancerTreeManager_0 = this;
			return @class;
		}

		// Token: 0x04005804 RID: 22532
		private static ComputeShader computeShader_0;

		// Token: 0x04005805 RID: 22533
		public bool initializeWithCoroutine = true;
	}
}
