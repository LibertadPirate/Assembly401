using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000209 RID: 521
public class AIDoorsHolder : MonoBehaviour
{
	// Token: 0x06000C5C RID: 3164 RVA: 0x002993E8 File Offset: 0x002975E8
	public static AIDoorsHolder CreateOfFind(AIVoxelesData parentData)
	{
		AIDoorsHolder aidoorsHolder = UnityEngine.Object.FindObjectOfType<AIDoorsHolder>();
		if (aidoorsHolder == null)
		{
			aidoorsHolder = new GameObject("AIDoorsHolder").AddComponent<AIDoorsHolder>();
		}
		aidoorsHolder.transform.SetParent(parentData.transform);
		aidoorsHolder.transform.SetParent(null);
		return aidoorsHolder;
	}

	// Token: 0x06000C5D RID: 3165 RVA: 0x00299434 File Offset: 0x00297634
	public NavMeshDoorLink TryFindDoor(string portalDoorId)
	{
		AIDoorsHolder.Class144 @class = new AIDoorsHolder.Class144();
		@class.portalDoorId = portalDoorId;
		if (this.DoorsLinks == null)
		{
			return null;
		}
		return this.DoorsLinks.FirstOrDefault(new Func<NavMeshDoorLink, bool>(@class.method_0));
	}

	// Token: 0x04000AD1 RID: 2769
	public List<NavMeshDoorLink> DoorsLinks;

	// Token: 0x02002241 RID: 8769
	[CompilerGenerated]
	public class Class144
	{
		// Token: 0x06010DDD RID: 69085 RVA: 0x0022F65D File Offset: 0x0022D85D
		public bool method_0(NavMeshDoorLink x)
		{
			return x.DoorId == this.portalDoorId;
		}

		// Token: 0x0400D048 RID: 53320
		public string portalDoorId;
	}
}
