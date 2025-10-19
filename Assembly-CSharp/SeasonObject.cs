using System;
using UnityEngine;

// Token: 0x020007CC RID: 1996
public class SeasonObject : MonoBehaviour
{
	// Token: 0x06004212 RID: 16914 RVA: 0x001A3815 File Offset: 0x001A1A15
	public void Awake()
	{
		MonoBehaviourSingleton<SeasonObjectsRegistry>.Instance.Add(base.gameObject);
	}

	// Token: 0x06004213 RID: 16915 RVA: 0x001A3827 File Offset: 0x001A1A27
	public void OnDisable()
	{
		SeasonObjectsRegistry instance = MonoBehaviourSingleton<SeasonObjectsRegistry>.Instance;
		if (instance == null)
		{
			return;
		}
		instance.Remove(base.gameObject, false);
	}
}
