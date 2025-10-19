using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C6A RID: 3178
	public class GPUInstancerPrefab : MonoBehaviour
	{
		// Token: 0x06006280 RID: 25216 RVA: 0x00413124 File Offset: 0x00411324
		public void AddVariation<T>(string bufferName, T value)
		{
			if (this.variationDataList == null)
			{
				this.variationDataList = new Dictionary<string, object>();
			}
			if (this.variationDataList.ContainsKey(bufferName))
			{
				this.variationDataList[bufferName] = value;
				return;
			}
			this.variationDataList.Add(bufferName, value);
		}

		// Token: 0x06006281 RID: 25217 RVA: 0x001B997A File Offset: 0x001B7B7A
		public Transform GetInstanceTransform(bool forceNew = false)
		{
			if (!this.bool_0 || forceNew)
			{
				this.transform_0 = base.transform;
				this.transform_0.hasChanged = false;
				this.bool_0 = true;
			}
			return this.transform_0;
		}

		// Token: 0x06006282 RID: 25218 RVA: 0x001B99AE File Offset: 0x001B7BAE
		public Matrix4x4 GetLocalToWorldMatrix(bool forceNew = false)
		{
			if (!this.bool_1 || forceNew)
			{
				this.matrix4x4_0 = this.GetInstanceTransform(forceNew).localToWorldMatrix;
				this.bool_1 = true;
			}
			return this.matrix4x4_0;
		}

		// Token: 0x06006283 RID: 25219 RVA: 0x001B99DC File Offset: 0x001B7BDC
		public virtual void SetupPrefabInstance(GClass1270 runtimeData, bool forceNew = false)
		{
		}

		// Token: 0x040057D8 RID: 22488
		[HideInInspector]
		public GPUInstancerPrefabPrototype prefabPrototype;

		// Token: 0x040057D9 RID: 22489
		[HideInInspector]
		public int gpuInstancerID;

		// Token: 0x040057DA RID: 22490
		[HideInInspector]
		public PrefabInstancingState state;

		// Token: 0x040057DB RID: 22491
		public Dictionary<string, object> variationDataList;

		// Token: 0x040057DC RID: 22492
		private bool bool_0;

		// Token: 0x040057DD RID: 22493
		private Transform transform_0;

		// Token: 0x040057DE RID: 22494
		private bool bool_1;

		// Token: 0x040057DF RID: 22495
		private Matrix4x4 matrix4x4_0;
	}
}
