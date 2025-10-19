using System;
using UnityEngine;

namespace Audio.Vehicles.BTR
{
	// Token: 0x02000A59 RID: 2649
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/VehicleMovementSoundContainer", fileName = "VehicleMovementSoundContainer")]
	[Serializable]
	public class VehicleMovementSoundContainer : ScriptableObject
	{
		// Token: 0x04004B4C RID: 19276
		public AudioClip EngineStartClip;

		// Token: 0x04004B4D RID: 19277
		public AudioClip EngineIdleAccelClip;

		// Token: 0x04004B4E RID: 19278
		public AudioClip EngineLowAccelClip;

		// Token: 0x04004B4F RID: 19279
		public AudioClip EngineHighAccelClip;

		// Token: 0x04004B50 RID: 19280
		public AudioClip LowRpmLoopClip;

		// Token: 0x04004B51 RID: 19281
		public AudioClip HighRpmLoopClip;

		// Token: 0x04004B52 RID: 19282
		public AudioClip LowSpeedMovementLoopClip;

		// Token: 0x04004B53 RID: 19283
		public AudioClip HighSpeedMovementLoopClip;

		// Token: 0x04004B54 RID: 19284
		public AudioClip MovementStopBreakClip;

		// Token: 0x04004B55 RID: 19285
		public AudioClip[] SkidClips;

		// Token: 0x04004B56 RID: 19286
		public AudioClip[] SuspensionImpactClips;
	}
}
