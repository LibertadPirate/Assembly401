using System;
using GPUInstancer;
using UnityEngine;

// Token: 0x02000C6F RID: 3183
public interface GInterface118
{
	// Token: 0x060062B8 RID: 25272
	void InitializeBufferAndArray(int count, bool setDefaults = true);

	// Token: 0x060062B9 RID: 25273
	void SetInstanceData(GPUInstancerPrefab prefabInstance);

	// Token: 0x060062BA RID: 25274
	void SetBufferData(int managedBufferStartIndex, int computeBufferStartIndex, int count);

	// Token: 0x060062BB RID: 25275
	void SetVariation(MaterialPropertyBlock mpb);

	// Token: 0x060062BC RID: 25276
	void SetNewBufferSize(int newCount);

	// Token: 0x060062BD RID: 25277
	GPUInstancerPrefabPrototype GetPrototype();

	// Token: 0x060062BE RID: 25278
	string GetBufferName();

	// Token: 0x060062BF RID: 25279
	void ReleaseBuffer();
}
