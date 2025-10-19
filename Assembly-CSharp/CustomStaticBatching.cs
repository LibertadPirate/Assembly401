using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000776 RID: 1910
public class CustomStaticBatching : MonoBehaviour
{
	// Token: 0x06003F93 RID: 16275 RVA: 0x0036A7E8 File Offset: 0x003689E8
	public void Start()
	{
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		LinkedList<GameObject> linkedList = new LinkedList<GameObject>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.enabled && renderer.sharedMaterial != null)
			{
				GameObject gameObject = renderer.gameObject;
				if (gameObject.isStatic)
				{
					linkedList.AddLast(gameObject);
				}
			}
		}
		GameObject[] array = new GameObject[linkedList.Count];
		linkedList.CopyTo(array, 0);
		StaticBatchingUtility.Combine(array, base.gameObject);
	}
}
