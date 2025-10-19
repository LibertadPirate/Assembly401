using System;
using UnityEngine;

// Token: 0x020008B6 RID: 2230
[ExecuteInEditMode]
public class AlarmRotateLight : MonoBehaviour
{
	// Token: 0x0600489B RID: 18587 RVA: 0x001A8222 File Offset: 0x001A6422
	public void Update()
	{
		base.transform.Rotate(0f, 0f, Time.deltaTime * this.speed * 40f);
	}

	// Token: 0x04003E18 RID: 15896
	public float speed = 6f;
}
