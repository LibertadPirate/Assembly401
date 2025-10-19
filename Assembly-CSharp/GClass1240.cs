using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000BFC RID: 3068
public abstract class GClass1240
{
	// Token: 0x06005F0C RID: 24332 RVA: 0x003FBD04 File Offset: 0x003F9F04
	public static Bounds GetLODGroupBounds(this LODGroup lodGroup, bool includeInactive = true)
	{
		Bounds result = default(Bounds);
		MeshRenderer[] componentsInChildren = lodGroup.GetComponentsInChildren<MeshRenderer>(includeInactive);
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			result = componentsInChildren[0].bounds;
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				if (meshRenderer != null)
				{
					result.Encapsulate(meshRenderer.bounds);
				}
			}
			return result;
		}
		return result;
	}

	// Token: 0x06005F0D RID: 24333 RVA: 0x003FBD64 File Offset: 0x003F9F64
	public static HashSet<Renderer> GetAllRenderers(this LODGroup group)
	{
		HashSet<Renderer> hashSet = new HashSet<Renderer>();
		LOD[] lods = group.GetLODs();
		for (int i = 0; i < lods.Length; i++)
		{
			foreach (Renderer renderer in lods[i].renderers)
			{
				if (!(renderer == null) && renderer.enabled && renderer.gameObject.activeInHierarchy)
				{
					hashSet.Add(renderer);
				}
			}
		}
		return hashSet;
	}
}
