using System;
using EFT;
using UnityEngine;

// Token: 0x0200064B RID: 1611
[ExecuteInEditMode]
public class PlayerSpiritBonesCreator : MonoBehaviour
{
	// Token: 0x04002AF9 RID: 11001
	public GameObject PlayerSuperior;

	// Token: 0x04002AFA RID: 11002
	public PlayerSpirit PlayerSpirit;

	// Token: 0x04002AFB RID: 11003
	public string PlayerSpiritPath;

	// Token: 0x04002AFC RID: 11004
	[SerializeField]
	private Animator _playerAnimator;

	// Token: 0x04002AFD RID: 11005
	public PlayerSpiritBonesCreator.PoseConfig[] PoseConfigs;

	// Token: 0x020023EE RID: 9198
	[Serializable]
	public class PoseConfig
	{
		// Token: 0x0400D603 RID: 54787
		public bool Collect = true;

		// Token: 0x0400D604 RID: 54788
		public PlayerSpiritBones.PoseType PoseType;

		// Token: 0x0400D605 RID: 54789
		public string AnimatorStateName;

		// Token: 0x0400D606 RID: 54790
		public bool ProneFlag;

		// Token: 0x0400D607 RID: 54791
		[Range(0f, 1f)]
		public float LevelParam = 1f;

		// Token: 0x0400D608 RID: 54792
		[Range(-5f, 5f)]
		public float TiltParam;

		// Token: 0x0400D609 RID: 54793
		[Range(-1f, 1f)]
		public int StepParam;
	}
}
