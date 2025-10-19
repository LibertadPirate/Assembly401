using System;
using UnityEngine;

// Token: 0x020008CC RID: 2252
public class AlwaysUp : MonoBehaviour
{
	// Token: 0x06004900 RID: 18688 RVA: 0x001A868E File Offset: 0x001A688E
	public void Update()
	{
		base.transform.LookAt(base.transform.position + base.transform.parent.forward, Vector3.up);
	}
}
