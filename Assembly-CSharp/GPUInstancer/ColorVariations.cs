using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C2F RID: 3119
	public class ColorVariations : MonoBehaviour
	{
		// Token: 0x0600609B RID: 24731 RVA: 0x004025A4 File Offset: 0x004007A4
		public void Start()
		{
			this.list_0 = new List<GPUInstancerPrefab>();
			if (this.prefabManager != null && this.prefabManager.isActiveAndEnabled)
			{
				GClass1257.DefinePrototypeVariationBuffer<Vector4>(this.prefabManager, this.prefab.prefabPrototype, this.string_0);
			}
			for (int i = 0; i < this.instances; i++)
			{
				GPUInstancerPrefab gpuinstancerPrefab = UnityEngine.Object.Instantiate<GPUInstancerPrefab>(this.prefab);
				gpuinstancerPrefab.transform.localPosition = UnityEngine.Random.insideUnitSphere * 20f;
				gpuinstancerPrefab.transform.SetParent(base.transform);
				this.list_0.Add(gpuinstancerPrefab);
				gpuinstancerPrefab.AddVariation<Vector4>(this.string_0, UnityEngine.Random.ColorHSV());
			}
			if (this.prefabManager != null && this.prefabManager.isActiveAndEnabled)
			{
				GClass1257.RegisterPrefabInstanceList(this.prefabManager, this.list_0);
				GClass1257.InitializeGPUInstancer(this.prefabManager, true);
			}
		}

		// Token: 0x0600609C RID: 24732 RVA: 0x001B8773 File Offset: 0x001B6973
		public void Update()
		{
			GClass1257.UpdateVariation<Vector4>(this.prefabManager, this.list_0[UnityEngine.Random.Range(0, this.list_0.Count)], this.string_0, UnityEngine.Random.ColorHSV());
		}

		// Token: 0x0400551B RID: 21787
		public GPUInstancerPrefab prefab;

		// Token: 0x0400551C RID: 21788
		public GPUInstancerPrefabManager prefabManager;

		// Token: 0x0400551D RID: 21789
		public int instances = 1000;

		// Token: 0x0400551E RID: 21790
		private string string_0 = "colorBuffer";

		// Token: 0x0400551F RID: 21791
		private List<GPUInstancerPrefab> list_0;
	}
}
