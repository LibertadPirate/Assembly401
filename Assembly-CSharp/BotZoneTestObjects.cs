using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000225 RID: 549
public class BotZoneTestObjects : MonoBehaviour
{
	// Token: 0x17000360 RID: 864
	// (get) Token: 0x06000D45 RID: 3397 RVA: 0x0017E639 File Offset: 0x0017C839
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x06000D46 RID: 3398 RVA: 0x0029CD90 File Offset: 0x0029AF90
	public bool RebuildFromZone(BotZone zone)
	{
		List<AICorePoint> list = new List<AICorePoint>();
		List<Transform> list2 = this.method_0(zone.transform, false);
		list2.Remove(base.transform);
		foreach (Transform transform in list2)
		{
			transform.transform.SetParent(base.transform, true);
		}
		foreach (Transform transform2 in list2)
		{
			AICorePoint item = transform2.gameObject.AddComponent<AICorePoint>();
			list.Add(item);
		}
		this.TestObjects = list.ToArray();
		return list2.Count > 0;
	}

	// Token: 0x06000D47 RID: 3399 RVA: 0x0017E646 File Offset: 0x0017C846
	public void OnDrawGizmos()
	{
	}

	// Token: 0x06000D48 RID: 3400 RVA: 0x0017E648 File Offset: 0x0017C848
	public List<Transform> method_0(Transform tr1, bool onlyActive)
	{
		return GClass855.GetChildsName(tr1, "Test", onlyActive);
	}

	// Token: 0x04000B7D RID: 2941
	public AICorePoint[] TestObjects;
}
