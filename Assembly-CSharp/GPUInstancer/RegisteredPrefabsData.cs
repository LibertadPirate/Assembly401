using System;
using System.Collections.Generic;

namespace GPUInstancer
{
	// Token: 0x02000C6E RID: 3182
	[Serializable]
	public class RegisteredPrefabsData
	{
		// Token: 0x060062B7 RID: 25271 RVA: 0x001B9B16 File Offset: 0x001B7D16
		public RegisteredPrefabsData(GPUInstancerPrefabPrototype prefabPrototype)
		{
			this.prefabPrototype = prefabPrototype;
			this.registeredPrefabs = new List<GPUInstancerPrefab>();
		}

		// Token: 0x040057F5 RID: 22517
		public GPUInstancerPrefabPrototype prefabPrototype;

		// Token: 0x040057F6 RID: 22518
		public List<GPUInstancerPrefab> registeredPrefabs;
	}
}
