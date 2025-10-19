using System;
using UnityEngine;

// Token: 0x0200116C RID: 4460
public struct CharacterStruct
{
	// Token: 0x06008D6E RID: 36206 RVA: 0x001D6D4E File Offset: 0x001D4F4E
	public static CharacterStruct Create(ICharacterController characterController)
	{
		return characterController.GetFootprint();
	}

	// Token: 0x04007487 RID: 29831
	public bool isEnabled;

	// Token: 0x04007488 RID: 29832
	public Vector3 center;

	// Token: 0x04007489 RID: 29833
	public bool detectCollisions;

	// Token: 0x0400748A RID: 29834
	public float height;

	// Token: 0x0400748B RID: 29835
	public float skinWidth;

	// Token: 0x0400748C RID: 29836
	public float radius;

	// Token: 0x0400748D RID: 29837
	public float slopeLimit;

	// Token: 0x0400748E RID: 29838
	public float stepOffset;

	// Token: 0x0400748F RID: 29839
	public float contactOffset;
}
