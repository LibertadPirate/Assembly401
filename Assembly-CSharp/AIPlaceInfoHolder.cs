using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000211 RID: 529
public class AIPlaceInfoHolder : MonoBehaviour
{
	// Token: 0x06000CAC RID: 3244 RVA: 0x0017E04E File Offset: 0x0017C24E
	public void AddPlace(AIPlaceInfo aiPlaceInfo)
	{
		this.Places.Add(aiPlaceInfo);
		aiPlaceInfo.transform.SetParent(base.transform);
	}

	// Token: 0x06000CAD RID: 3245 RVA: 0x0029A18C File Offset: 0x0029838C
	public AIPlaceInfo FindPlace(string searchName)
	{
		AIPlaceInfoHolder.Class146 @class = new AIPlaceInfoHolder.Class146();
		@class.searchName = searchName;
		return this.Places.FirstOrDefault(new Func<AIPlaceInfo, bool>(@class.method_0));
	}

	// Token: 0x04000B0C RID: 2828
	public List<AIPlaceInfo> Places;

	// Token: 0x02002243 RID: 8771
	[CompilerGenerated]
	public class Class146
	{
		// Token: 0x06010DE1 RID: 69089 RVA: 0x0022F695 File Offset: 0x0022D895
		public bool method_0(AIPlaceInfo x)
		{
			return x.name == this.searchName;
		}

		// Token: 0x0400D04A RID: 53322
		public string searchName;
	}
}
