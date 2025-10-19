using System;
using UnityEngine;

// Token: 0x020006D8 RID: 1752
public class Rotate : MonoBehaviour
{
	// Token: 0x06003A10 RID: 14864 RVA: 0x0019DE42 File Offset: 0x0019C042
	public void Update()
	{
		base.transform.Rotate(Vector3.up, this.Speed * Time.deltaTime);
	}

	// Token: 0x04002E71 RID: 11889
	public float Speed = 10f;
}
