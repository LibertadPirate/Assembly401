using System;
using UnityEngine;

// Token: 0x0200154C RID: 5452
public abstract class GClass2598
{
	// Token: 0x0600AD06 RID: 44294 RVA: 0x00505A54 File Offset: 0x00503C54
	public static Matrix4x4 LookAtImpostor(this Camera camera)
	{
		Transform transform = camera.transform;
		Vector3 position = transform.position;
		Vector3 forward = transform.forward;
		return GClass2598.LookAtImpostor(position, forward);
	}

	// Token: 0x0600AD07 RID: 44295 RVA: 0x00505A7C File Offset: 0x00503C7C
	public static Matrix4x4 LookAtImpostor(in Vector3 position, Vector3 forward)
	{
		forward.y = 0f;
		Vector3 to = position + forward;
		return Matrix4x4.LookAt(position, to, Vector3.up);
	}
}
