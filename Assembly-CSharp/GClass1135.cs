using System;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;

// Token: 0x02000AD1 RID: 2769
public class GClass1135 : GClass1128
{
	// Token: 0x0600590C RID: 22796 RVA: 0x001B3923 File Offset: 0x001B1B23
	public GClass1135(uint propagationDepth, SpatialAudioSystem audioSystem) : base(audioSystem)
	{
	}

	// Token: 0x0600590D RID: 22797 RVA: 0x001B392C File Offset: 0x001B1B2C
	public GClass1135(AudioOcclusionSettings occlusionSettings, SpatialAudioSystem system) : base(system)
	{
	}

	// Token: 0x0600590E RID: 22798 RVA: 0x001B3935 File Offset: 0x001B1B35
	public override float GetScore()
	{
		return 0f;
	}
}
