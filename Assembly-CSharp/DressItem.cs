using System;
using UnityEngine;

// Token: 0x02000793 RID: 1939
public class DressItem : MonoBehaviour
{
	// Token: 0x06004044 RID: 16452 RVA: 0x001A27E0 File Offset: 0x001A09E0
	public void EnableLoot(bool on)
	{
		this.LootPrefab.SetActive(on);
		this.DressPrefab.SetActive(!on);
	}

	// Token: 0x0400346A RID: 13418
	public GameObject LootPrefab;

	// Token: 0x0400346B RID: 13419
	public GameObject DressPrefab;
}
