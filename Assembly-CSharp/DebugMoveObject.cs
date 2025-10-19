using System;
using UnityEngine;

// Token: 0x020001F2 RID: 498
public class DebugMoveObject : MonoBehaviour
{
	// Token: 0x06000BB7 RID: 2999 RVA: 0x0017D6DE File Offset: 0x0017B8DE
	public void Update()
	{
		base.transform.position = base.transform.position + Vector3.one * 0.01f;
	}
}
