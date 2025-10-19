using System;
using UnityEngine;

// Token: 0x020008A0 RID: 2208
public class RotateObject : MonoBehaviour
{
	// Token: 0x060047D7 RID: 18391 RVA: 0x001A7A82 File Offset: 0x001A5C82
	public void Start()
	{
	}

	// Token: 0x060047D8 RID: 18392 RVA: 0x001A7A84 File Offset: 0x001A5C84
	public void Update()
	{
		base.transform.Rotate(Vector3.up * Time.deltaTime * 15f, Space.World);
	}
}
