using System;
using EFT.Rendering.Clouds;

// Token: 0x0200130C RID: 4876
public abstract class GClass2382
{
	// Token: 0x06009CB3 RID: 40115 RVA: 0x004D791C File Offset: 0x004D5B1C
	public static void Apply(this GStruct290 record, CloudLayer settings)
	{
		settings.LayerA.OpacityR = record.L1R;
		settings.LayerA.OpacityG = record.L1G;
		settings.LayerA.OpacityB = record.L1B;
		settings.LayerA.OpacityA = record.L1A;
	}
}
