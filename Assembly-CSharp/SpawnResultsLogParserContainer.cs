using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000848 RID: 2120
public class SpawnResultsLogParserContainer : MonoBehaviour
{
	// Token: 0x0600449A RID: 17562 RVA: 0x0037D9E8 File Offset: 0x0037BBE8
	public void Clear()
	{
		foreach (SpawnResultDebug spawnResultDebug in this._elements)
		{
			UnityEngine.Object.DestroyImmediate(spawnResultDebug.gameObject);
		}
		this._elements.Clear();
	}

	// Token: 0x0600449B RID: 17563 RVA: 0x0037DA4C File Offset: 0x0037BC4C
	public void AddData(LocalGameLoggerClass.GClass1886 data)
	{
		SpawnResultDebug spawnResultDebug = new GameObject(string.Format("ProfileId:{0} PlayerId:{1}", data.ProfileId, data.PlayerId)).AddComponent<SpawnResultDebug>();
		this._elements.Add(spawnResultDebug);
		spawnResultDebug.Init(data);
		spawnResultDebug.transform.SetParent(base.transform);
	}

	// Token: 0x0400383C RID: 14396
	public List<SpawnResultDebug> _elements = new List<SpawnResultDebug>();
}
