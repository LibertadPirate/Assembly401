using System;
using UnityEngine;

// Token: 0x02000839 RID: 2105
public class PrimitiveBillboard : MonoBehaviour
{
	// Token: 0x0600445A RID: 17498 RVA: 0x001A51BF File Offset: 0x001A33BF
	public void Update()
	{
		if (CameraClass.Instance.Camera != null)
		{
			base.transform.forward = -CameraClass.Instance.Camera.transform.forward;
		}
	}
}
