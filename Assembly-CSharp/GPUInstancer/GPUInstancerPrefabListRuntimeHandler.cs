using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C6C RID: 3180
	public class GPUInstancerPrefabListRuntimeHandler : MonoBehaviour
	{
		// Token: 0x06006285 RID: 25221 RVA: 0x00413178 File Offset: 0x00411378
		public void OnEnable()
		{
			if (this.prefabManager == null)
			{
				return;
			}
			if (!this.prefabManager.prototypeList.All(new Func<GPUInstancerPrototype, bool>(GPUInstancerPrefabListRuntimeHandler.Class891.class891_0.method_0)))
			{
				Debug.LogWarning("GPUInstancerPrefabListRuntimeHandler can not run in Threads while Mesh Renderers are enabled on the prefabs. Disabling threading...");
				this.runInThreads = false;
			}
			this.ienumerable_0 = base.gameObject.GetComponentsInChildren<GPUInstancerPrefab>(true);
			if (this.ienumerable_0 != null && this.ienumerable_0.Count<GPUInstancerPrefab>() > 0)
			{
				this.bool_0 = true;
				if (this.runInThreads)
				{
					foreach (GPUInstancerPrefab gpuinstancerPrefab in this.ienumerable_0)
					{
						gpuinstancerPrefab.GetLocalToWorldMatrix(true);
					}
					Thread thread = new Thread(new ParameterizedThreadStart(this.AddPrefabInstancesAsync));
					thread.IsBackground = true;
					this.prefabManager.threadStartQueue.Enqueue(new GPUInstancerManager.GClass1261
					{
						thread = thread,
						parameter = this.ienumerable_0
					});
					return;
				}
				this.AddPrefabInstancesAsync(this.ienumerable_0);
			}
		}

		// Token: 0x06006286 RID: 25222 RVA: 0x004132A4 File Offset: 0x004114A4
		public void OnDisable()
		{
			this.bool_0 = false;
			if (this.prefabManager == null)
			{
				return;
			}
			if (this.ienumerable_0 != null && this.ienumerable_0.Count<GPUInstancerPrefab>() > 0)
			{
				if (this.runInThreads)
				{
					Thread thread = new Thread(new ParameterizedThreadStart(this.RemovePrefabInstancesAsync));
					thread.IsBackground = true;
					this.prefabManager.threadStartQueue.Enqueue(new GPUInstancerManager.GClass1261
					{
						thread = thread,
						parameter = this.ienumerable_0
					});
				}
				else
				{
					this.RemovePrefabInstancesAsync(this.ienumerable_0);
				}
			}
			this.ienumerable_0 = null;
		}

		// Token: 0x06006287 RID: 25223 RVA: 0x0041333C File Offset: 0x0041153C
		public void AddPrefabInstancesAsync(object param)
		{
			try
			{
				this.prefabManager.AddPrefabInstances((IEnumerable<GPUInstancerPrefab>)param, this.runInThreads);
			}
			catch (Exception ex)
			{
				if (this.runInThreads)
				{
					this.prefabManager.threadException = ex;
					this.prefabManager.threadQueue.Enqueue(new Action(this.prefabManager.LogThreadException));
				}
				else
				{
					Debug.LogException(ex);
				}
			}
		}

		// Token: 0x06006288 RID: 25224 RVA: 0x004133B4 File Offset: 0x004115B4
		public void RemovePrefabInstancesAsync(object param)
		{
			try
			{
				this.prefabManager.RemovePrefabInstances((IEnumerable<GPUInstancerPrefab>)param, this.runInThreads);
			}
			catch (Exception ex)
			{
				if (this.runInThreads)
				{
					this.prefabManager.threadException = ex;
					this.prefabManager.threadQueue.Enqueue(new Action(this.prefabManager.LogThreadException));
				}
				else
				{
					Debug.LogException(ex);
				}
			}
		}

		// Token: 0x06006289 RID: 25225 RVA: 0x001B99E6 File Offset: 0x001B7BE6
		public void SetManager(GPUInstancerPrefabManager prefabManager)
		{
			if (this.bool_0)
			{
				this.OnDisable();
			}
			this.prefabManager = prefabManager;
			if (base.isActiveAndEnabled)
			{
				this.OnEnable();
			}
		}

		// Token: 0x040057E4 RID: 22500
		public GPUInstancerPrefabManager prefabManager;

		// Token: 0x040057E5 RID: 22501
		private IEnumerable<GPUInstancerPrefab> ienumerable_0;

		// Token: 0x040057E6 RID: 22502
		private bool bool_0;

		// Token: 0x040057E7 RID: 22503
		public bool runInThreads = true;

		// Token: 0x02002746 RID: 10054
		[CompilerGenerated]
		[Serializable]
		public class Class891
		{
			// Token: 0x06011C00 RID: 72704 RVA: 0x00238B35 File Offset: 0x00236D35
			public bool method_0(GPUInstancerPrototype p)
			{
				return ((GPUInstancerPrefabPrototype)p).meshRenderersDisabled;
			}

			// Token: 0x0400E419 RID: 58393
			public static readonly GPUInstancerPrefabListRuntimeHandler.Class891 class891_0 = new GPUInstancerPrefabListRuntimeHandler.Class891();

			// Token: 0x0400E41A RID: 58394
			public static Func<GPUInstancerPrototype, bool> func_0;
		}
	}
}
