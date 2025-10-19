using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C2E RID: 3118
	public class AddRuntimeCreatedGameObjects : MonoBehaviour
	{
		// Token: 0x06006096 RID: 24726 RVA: 0x00402480 File Offset: 0x00400680
		public void Start()
		{
			this.gameObject_0 = GameObject.CreatePrimitive(PrimitiveType.Quad);
			this.SetMaterial();
			this.list_0 = new List<GameObject>();
			this.list_0.Add(this.gameObject_0);
			for (int i = 0; i < 1000; i++)
			{
				this.list_0.Add(UnityEngine.Object.Instantiate<GameObject>(this.gameObject_0, UnityEngine.Random.insideUnitSphere * 20f, Quaternion.identity));
			}
			this.gpuinstancerPrefabPrototype_0 = GClass1257.DefineGameObjectAsPrefabPrototypeAtRuntime(this.prefabManager, this.gameObject_0);
			this.gpuinstancerPrefabPrototype_0.enableRuntimeModifications = true;
			this.gpuinstancerPrefabPrototype_0.autoUpdateTransformData = true;
			GClass1257.AddInstancesToPrefabPrototypeAtRuntime(this.prefabManager, this.gpuinstancerPrefabPrototype_0, this.list_0);
			base.StartCoroutine(this.method_0());
		}

		// Token: 0x06006097 RID: 24727 RVA: 0x001B8744 File Offset: 0x001B6944
		public IEnumerator method_0()
		{
			AddRuntimeCreatedGameObjects.Class868 @class = new AddRuntimeCreatedGameObjects.Class868(0);
			@class.addRuntimeCreatedGameObjects_0 = this;
			return @class;
		}

		// Token: 0x06006098 RID: 24728 RVA: 0x00402548 File Offset: 0x00400748
		public void ClearInstances()
		{
			foreach (GameObject obj in this.list_0)
			{
				UnityEngine.Object.Destroy(obj);
			}
			this.list_0.Clear();
		}

		// Token: 0x06006099 RID: 24729 RVA: 0x001B8753 File Offset: 0x001B6953
		public void SetMaterial()
		{
			this.gameObject_0.GetComponent<MeshRenderer>().sharedMaterial = this.material;
		}

		// Token: 0x04005516 RID: 21782
		public GPUInstancerPrefabManager prefabManager;

		// Token: 0x04005517 RID: 21783
		public Material material;

		// Token: 0x04005518 RID: 21784
		private List<GameObject> list_0;

		// Token: 0x04005519 RID: 21785
		private GPUInstancerPrefabPrototype gpuinstancerPrefabPrototype_0;

		// Token: 0x0400551A RID: 21786
		private GameObject gameObject_0;
	}
}
