using System;

namespace EFT
{
	// Token: 0x02001163 RID: 4451
	[Flags]
	public enum EDamageType
	{
		// Token: 0x04007415 RID: 29717
		Undefined = 1,
		// Token: 0x04007416 RID: 29718
		Fall = 2,
		// Token: 0x04007417 RID: 29719
		Explosion = 4,
		// Token: 0x04007418 RID: 29720
		Barbed = 8,
		// Token: 0x04007419 RID: 29721
		Flame = 16,
		// Token: 0x0400741A RID: 29722
		GrenadeFragment = 32,
		// Token: 0x0400741B RID: 29723
		Impact = 64,
		// Token: 0x0400741C RID: 29724
		Existence = 128,
		// Token: 0x0400741D RID: 29725
		Medicine = 256,
		// Token: 0x0400741E RID: 29726
		Bullet = 512,
		// Token: 0x0400741F RID: 29727
		Melee = 1024,
		// Token: 0x04007420 RID: 29728
		Landmine = 2048,
		// Token: 0x04007421 RID: 29729
		Sniper = 4096,
		// Token: 0x04007422 RID: 29730
		Blunt = 8192,
		// Token: 0x04007423 RID: 29731
		LightBleeding = 16384,
		// Token: 0x04007424 RID: 29732
		HeavyBleeding = 32768,
		// Token: 0x04007425 RID: 29733
		Dehydration = 65536,
		// Token: 0x04007426 RID: 29734
		Exhaustion = 131072,
		// Token: 0x04007427 RID: 29735
		RadExposure = 262144,
		// Token: 0x04007428 RID: 29736
		Stimulator = 524288,
		// Token: 0x04007429 RID: 29737
		Poison = 1048576,
		// Token: 0x0400742A RID: 29738
		LethalToxin = 2097152,
		// Token: 0x0400742B RID: 29739
		Btr = 4194304,
		// Token: 0x0400742C RID: 29740
		Artillery = 8388608,
		// Token: 0x0400742D RID: 29741
		HotGases = 16777216,
		// Token: 0x0400742E RID: 29742
		ThermobaricExplosion = 33554432,
		// Token: 0x0400742F RID: 29743
		Environment = 67108864
	}
}
