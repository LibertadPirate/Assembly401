using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C71 RID: 3185
	public class GPUInstancerPrefabRuntimeHandler : MonoBehaviour
	{
		// Token: 0x060062CA RID: 25290 RVA: 0x00415A30 File Offset: 0x00413C30
		public void Awake()
		{
			this.gpuiPrefab = base.GetComponent<GPUInstancerPrefab>();
			if (GPUInstancerPrefabRuntimeHandler.dictionary_0 == null)
			{
				GPUInstancerPrefabRuntimeHandler.dictionary_0 = new Dictionary<GPUInstancerPrefabPrototype, GPUInstancerPrefabManager>();
				GPUInstancerPrefabManager[] array = UnityEngine.Object.FindObjectsOfType<GPUInstancerPrefabManager>();
				if (array != null && array.Length != 0)
				{
					foreach (GPUInstancerPrefabManager gpuinstancerPrefabManager in array)
					{
						foreach (GPUInstancerPrototype gpuinstancerPrototype in gpuinstancerPrefabManager.prototypeList)
						{
							GPUInstancerPrefabPrototype key = (GPUInstancerPrefabPrototype)gpuinstancerPrototype;
							if (!GPUInstancerPrefabRuntimeHandler.dictionary_0.ContainsKey(key))
							{
								GPUInstancerPrefabRuntimeHandler.dictionary_0.Add(key, gpuinstancerPrefabManager);
							}
						}
					}
				}
			}
		}

		// Token: 0x060062CB RID: 25291 RVA: 0x00415AE0 File Offset: 0x00413CE0
		public void Start()
		{
			if (this.gpuiPrefab.state == PrefabInstancingState.None)
			{
				if (this.gpuinstancerPrefabManager_0 == null)
				{
					this.gpuinstancerPrefabManager_0 = this.method_0();
				}
				if (this.gpuinstancerPrefabManager_0 != null)
				{
					if (!this.gpuinstancerPrefabManager_0.isInitialized)
					{
						this.gpuinstancerPrefabManager_0.InitializeRuntimeDataAndBuffers(true);
					}
					this.gpuinstancerPrefabManager_0.AddPrefabInstance(this.gpuiPrefab, true);
				}
			}
		}

		// Token: 0x060062CC RID: 25292 RVA: 0x00415B50 File Offset: 0x00413D50
		public void OnDisable()
		{
			if (this.gpuiPrefab.state == PrefabInstancingState.Instanced)
			{
				if (this.gpuinstancerPrefabManager_0 == null)
				{
					this.gpuinstancerPrefabManager_0 = this.method_0();
				}
				if (this.gpuinstancerPrefabManager_0 != null)
				{
					this.gpuinstancerPrefabManager_0.RemovePrefabInstance(this.gpuiPrefab, false);
				}
			}
		}

		// Token: 0x060062CD RID: 25293 RVA: 0x00415BA8 File Offset: 0x00413DA8
		public GPUInstancerPrefabManager method_0()
		{
			GPUInstancerPrefabManager gpuinstancerPrefabManager = null;
			if (GPUInstancerManager.activeManagerList != null)
			{
				if (!GPUInstancerPrefabRuntimeHandler.dictionary_0.TryGetValue(this.gpuiPrefab.prefabPrototype, out gpuinstancerPrefabManager))
				{
					gpuinstancerPrefabManager = (GPUInstancerPrefabManager)GPUInstancerManager.activeManagerList.Find(new Predicate<GPUInstancerManager>(this.method_1));
					if (gpuinstancerPrefabManager == null)
					{
						string str = "Can not find GPUI Prefab Manager for prototype: ";
						GPUInstancerPrefabPrototype prefabPrototype = this.gpuiPrefab.prefabPrototype;
						Debug.LogWarning(str + ((prefabPrototype != null) ? prefabPrototype.ToString() : null));
						return null;
					}
					GPUInstancerPrefabRuntimeHandler.dictionary_0.Add(this.gpuiPrefab.prefabPrototype, gpuinstancerPrefabManager);
				}
				if (gpuinstancerPrefabManager == null)
				{
					gpuinstancerPrefabManager = (GPUInstancerPrefabManager)GPUInstancerManager.activeManagerList.Find(new Predicate<GPUInstancerManager>(this.method_2));
					if (gpuinstancerPrefabManager == null)
					{
						return null;
					}
					GPUInstancerPrefabRuntimeHandler.dictionary_0[this.gpuiPrefab.prefabPrototype] = gpuinstancerPrefabManager;
				}
			}
			return gpuinstancerPrefabManager;
		}

		// Token: 0x060062CF RID: 25295 RVA: 0x001B9BC6 File Offset: 0x001B7DC6
		[CompilerGenerated]
		public bool method_1(GPUInstancerManager manager)
		{
			return manager.prototypeList.Contains(this.gpuiPrefab.prefabPrototype);
		}

		// Token: 0x060062D0 RID: 25296 RVA: 0x001B9BDE File Offset: 0x001B7DDE
		[CompilerGenerated]
		public bool method_2(GPUInstancerManager manager)
		{
			return manager.prototypeList.Contains(this.gpuiPrefab.prefabPrototype);
		}

		// Token: 0x040057FC RID: 22524
		[HideInInspector]
		public GPUInstancerPrefab gpuiPrefab;

		// Token: 0x040057FD RID: 22525
		private GPUInstancerPrefabManager gpuinstancerPrefabManager_0;

		// Token: 0x040057FE RID: 22526
		private static Dictionary<GPUInstancerPrefabPrototype, GPUInstancerPrefabManager> dictionary_0;
	}
}
