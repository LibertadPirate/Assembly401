using System;
using UnityEngine;

// Token: 0x0200066C RID: 1644
public class StaticLoot : MonoBehaviour, GInterface30
{
	// Token: 0x17000920 RID: 2336
	// (get) Token: 0x0600370E RID: 14094 RVA: 0x0019B5D5 File Offset: 0x001997D5
	public string Id
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x04002BA9 RID: 11177
	[SerializeField]
	private string _id;
}
