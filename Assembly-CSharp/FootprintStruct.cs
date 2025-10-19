using System;
using UnityEngine;

// Token: 0x02001169 RID: 4457
public struct FootprintStruct : IDisposable
{
	// Token: 0x06008D65 RID: 36197 RVA: 0x004A2750 File Offset: 0x004A0950
	public static FootprintStruct Create(IAnimator bodyAnimator, IAnimator armsAnimator, ICharacterController characterController, Vector3 position, Quaternion rotation, Vector3 animatedPosition, Quaternion animatedRotation, Vector2 lookRotation, Vector2 previousLookRotation)
	{
		return new FootprintStruct
		{
			bodyAnimator = GStruct256.Create(bodyAnimator),
			armsAnimator = GStruct256.Create(armsAnimator),
			characterController = CharacterStruct.Create(characterController),
			position = position,
			rotation = rotation,
			animatedRotation = animatedRotation,
			animatedPosition = animatedPosition,
			lookRotation = lookRotation,
			previousLookRotation = previousLookRotation
		};
	}

	// Token: 0x06008D66 RID: 36198 RVA: 0x001D6D0B File Offset: 0x001D4F0B
	public void Dispose()
	{
		this.bodyAnimator.Dispose();
		this.armsAnimator.Dispose();
	}

	// Token: 0x04007478 RID: 29816
	public ulong frameIndex;

	// Token: 0x04007479 RID: 29817
	public GStruct256 bodyAnimator;

	// Token: 0x0400747A RID: 29818
	public GStruct256 armsAnimator;

	// Token: 0x0400747B RID: 29819
	public CharacterStruct characterController;

	// Token: 0x0400747C RID: 29820
	public Vector3 position;

	// Token: 0x0400747D RID: 29821
	public Quaternion rotation;

	// Token: 0x0400747E RID: 29822
	public Vector3 animatedPosition;

	// Token: 0x0400747F RID: 29823
	public Quaternion animatedRotation;

	// Token: 0x04007480 RID: 29824
	public Vector2 lookRotation;

	// Token: 0x04007481 RID: 29825
	public Vector2 previousLookRotation;
}
