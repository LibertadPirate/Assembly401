using System;
using EFT;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling.Client.Audio
{
	// Token: 0x02000E6C RID: 3692
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/ArtilleryShellingSounds", fileName = "ArtilleryShellingSounds")]
	[Serializable]
	public class ArtilleryShellingSoundsSO : ScriptableObject
	{
		// Token: 0x04006350 RID: 25424
		[Header("Shell Whistle")]
		public AudioMultipleClipContainer shellWhistleLoop;

		// Token: 0x04006351 RID: 25425
		public Vector2 whistleVolumeRange = new Vector2(0.25f, 0.4f);

		// Token: 0x04006352 RID: 25426
		public Vector2 whistlePitchRange = new Vector2(0.8f, 0.85f);

		// Token: 0x04006353 RID: 25427
		[Range(0f, 1f)]
		public float shellWhistleDopplerLevel = 0.7f;

		// Token: 0x04006354 RID: 25428
		public AnimationCurve whistleRolloffCurve = new AnimationCurve();

		// Token: 0x04006355 RID: 25429
		[Header("MortarShot")]
		[Space]
		public AudioMultipleClipContainer mortarShots;

		// Token: 0x04006356 RID: 25430
		public Vector2 mortarShotPitchRange = new Vector2(0.85f, 1.15f);
	}
}
