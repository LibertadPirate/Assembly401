using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020007CD RID: 1997
public class SeasonObjectsRegistry : MonoBehaviourSingleton<SeasonObjectsRegistry>
{
	// Token: 0x06004215 RID: 16917 RVA: 0x001A3847 File Offset: 0x001A1A47
	public void Add(GameObject go)
	{
		this.list_0.Add(go);
		if (!this.bool_0)
		{
			go.SetActive(false);
		}
	}

	// Token: 0x06004216 RID: 16918 RVA: 0x001A3864 File Offset: 0x001A1A64
	public void Remove(GameObject go, bool restore = false)
	{
		this.list_0.Remove(go);
		if (restore && !this.bool_0)
		{
			go.SetActive(true);
		}
	}

	// Token: 0x06004217 RID: 16919 RVA: 0x001A3885 File Offset: 0x001A1A85
	public void Clear(bool restore = false)
	{
		if (restore && !this.bool_0)
		{
			this.SetActiveToObjects(true);
		}
		this.list_0.Clear();
	}

	// Token: 0x06004218 RID: 16920 RVA: 0x00375010 File Offset: 0x00373210
	public void SetActiveToObjects(bool isActive)
	{
		if (this.bool_0 == isActive)
		{
			return;
		}
		for (int i = 0; i < this.list_0.Count; i++)
		{
			this.list_0[i].SetActive(isActive);
		}
		this.bool_0 = isActive;
	}

	// Token: 0x040035D7 RID: 13783
	private readonly List<GameObject> list_0 = new List<GameObject>();

	// Token: 0x040035D8 RID: 13784
	private bool bool_0 = true;
}
