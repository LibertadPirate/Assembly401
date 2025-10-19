using System;
using Audio.SpatialSystem;

// Token: 0x02000A71 RID: 2673
public abstract class GClass1118
{
	// Token: 0x060055E8 RID: 21992 RVA: 0x001B17D9 File Offset: 0x001AF9D9
	public static bool Contains(this EAudioRoomTypeMask mask, EAudioRoomTypeMask target)
	{
		return (mask & target) > EAudioRoomTypeMask.None;
	}

	// Token: 0x060055E9 RID: 21993 RVA: 0x001B17E1 File Offset: 0x001AF9E1
	public static bool IsOutdoor(this EAudioRoomTypeMask mask)
	{
		return mask.Contains(EAudioRoomTypeMask.Outdoor);
	}

	// Token: 0x060055EA RID: 21994 RVA: 0x001B17EB File Offset: 0x001AF9EB
	public static bool IsIndoor(this EAudioRoomTypeMask mask)
	{
		return mask.Contains(EAudioRoomTypeMask.Indoor);
	}

	// Token: 0x060055EB RID: 21995 RVA: 0x001B17F8 File Offset: 0x001AF9F8
	public static bool Is(this EAudioRoomTypeMask mask, EAudioRoomTypeMask target)
	{
		return (mask & target) == target;
	}
}
