using System;
using UnityEngine;

// Token: 0x020005F9 RID: 1529
[CreateAssetMenu]
public class AnimatorPose : ScriptableObject
{
	// Token: 0x04002764 RID: 10084
	public Vector3 Position;

	// Token: 0x04002765 RID: 10085
	public Vector3 Rotation;

	// Token: 0x04002766 RID: 10086
	public Vector3 CameraRotation;

	// Token: 0x04002767 RID: 10087
	public Vector3 CameraPosition;

	// Token: 0x04002768 RID: 10088
	public AnimationCurve Blend;
}
