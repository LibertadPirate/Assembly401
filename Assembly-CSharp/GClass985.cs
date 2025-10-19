using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200091D RID: 2333
public abstract class GClass985
{
	// Token: 0x06004B8C RID: 19340 RVA: 0x003AE178 File Offset: 0x003AC378
	public static List<RainCondensator> CreateRainCondensators(GameObject prefab, bool enabled = false, bool cleanOld = true)
	{
		if (cleanOld)
		{
			RainCondensator[] componentsInChildren = prefab.GetComponentsInChildren<RainCondensator>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(componentsInChildren[i], true);
			}
		}
		List<RainCondensator> list = new List<RainCondensator>();
		LODGroup[] componentsInChildren2 = prefab.GetComponentsInChildren<LODGroup>(true);
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			Renderer[] renderers = componentsInChildren2[j].GetLODs()[0].renderers;
			for (int k = 0; k < renderers.Length; k++)
			{
				if (renderers[k] != null && renderers[k].transform.parent.GetComponent<Shell>() == null)
				{
					RainCondensator orAddComponent = renderers[k].gameObject.GetOrAddComponent<RainCondensator>();
					orAddComponent.enabled = enabled;
					list.Add(orAddComponent);
				}
			}
		}
		Renderer[] componentsInChildren3 = prefab.GetComponentsInChildren<Renderer>(true);
		for (int l = 0; l < componentsInChildren3.Length; l++)
		{
			if (componentsInChildren3[l].name.Contains("LOD0") && !(componentsInChildren3[l].transform.parent.GetComponent<Shell>() != null))
			{
				RainCondensator orAddComponent2 = componentsInChildren3[l].gameObject.GetOrAddComponent<RainCondensator>();
				orAddComponent2.enabled = enabled;
				if (!list.Contains(orAddComponent2))
				{
					list.Add(orAddComponent2);
				}
			}
		}
		return list;
	}

	// Token: 0x06004B8D RID: 19341 RVA: 0x003AE2B4 File Offset: 0x003AC4B4
	public static void SetEnabled(this IEnumerable<RainCondensator> rainCondensators, bool enabled)
	{
		foreach (RainCondensator rainCondensator in rainCondensators)
		{
			rainCondensator.enabled = enabled;
		}
	}
}
