using System;

namespace Audio.SpatialSystem
{
	// Token: 0x02000A83 RID: 2691
	[Flags]
	public enum EAudioRoomTypeMask
	{
		// Token: 0x04004C04 RID: 19460
		None = 0,
		// Token: 0x04004C05 RID: 19461
		OutdoorGeneric = 1,
		// Token: 0x04004C06 RID: 19462
		OutdoorVehicle = 2,
		// Token: 0x04004C07 RID: 19463
		IndoorGeneric = 4,
		// Token: 0x04004C08 RID: 19464
		IndoorIsolated = 8,
		// Token: 0x04004C09 RID: 19465
		IndoorVehicle = 16,
		// Token: 0x04004C0A RID: 19466
		IndoorStairs = 32,
		// Token: 0x04004C0B RID: 19467
		OutdoorCommon = 64,
		// Token: 0x04004C0C RID: 19468
		IndoorBasement = 128,
		// Token: 0x04004C0D RID: 19469
		IndoorTransparent = 256,
		// Token: 0x04004C0E RID: 19470
		IndoorMetalThin = 512,
		// Token: 0x04004C0F RID: 19471
		IndoorWoodThick = 1024,
		// Token: 0x04004C10 RID: 19472
		IndoorBrick = 2048,
		// Token: 0x04004C11 RID: 19473
		IndoorConcrete = 4096,
		// Token: 0x04004C12 RID: 19474
		IndoorPlasterBoard = 8192,
		// Token: 0x04004C13 RID: 19475
		IndoorWoodThin = 16384,
		// Token: 0x04004C14 RID: 19476
		IndoorFabric = 32768,
		// Token: 0x04004C15 RID: 19477
		IndoorMetalThick = 65536,
		// Token: 0x04004C16 RID: 19478
		Outdoor = 67,
		// Token: 0x04004C17 RID: 19479
		Indoor = 131004,
		// Token: 0x04004C18 RID: 19480
		Isolated = 136
	}
}
