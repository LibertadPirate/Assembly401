using System;
using Audio.AmbientSubsystem;
using UnityEngine;

namespace Audio.SpatialSystem
{
	// Token: 0x02000AB0 RID: 2736
	public interface ISpatialAudioRoom : ISpatialRoom
	{
		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06005872 RID: 22642
		EAudioRoomTypeMask Type { get; }

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06005873 RID: 22643
		string Name { get; }

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06005874 RID: 22644
		BoxCollider[] Colliders { get; }

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06005875 RID: 22645
		bool IsOutdoor { get; }

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06005876 RID: 22646
		bool IsIsolated { get; }

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06005877 RID: 22647
		float RoomSize { get; }

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06005878 RID: 22648
		RoomAmbientData RoomAmbientData { get; }

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06005879 RID: 22649
		Bounds Bounds { get; }

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x0600587A RID: 22650
		bool IsValid { get; }

		// Token: 0x0600587B RID: 22651
		bool CheckIsolationRelation(ISpatialAudioRoom roomToCheck);

		// Token: 0x0600587C RID: 22652
		void PlayRoomToneSound();

		// Token: 0x0600587D RID: 22653
		void StopRoomToneSound();
	}
}
