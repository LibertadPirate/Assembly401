using System;
using Koenigz.PerfectCulling;
using UnityEngine;

// Token: 0x02000BCF RID: 3023
public class GClass1230 : GInterface115
{
	// Token: 0x17000D7E RID: 3454
	// (get) Token: 0x06005E3E RID: 24126 RVA: 0x001B6FCF File Offset: 0x001B51CF
	public static string DefaultActiveSamplingProviderName
	{
		get
		{
			return "DefaultActiveSamplingProvider";
		}
	}

	// Token: 0x17000D7F RID: 3455
	// (get) Token: 0x06005E3F RID: 24127 RVA: 0x001B6FD6 File Offset: 0x001B51D6
	public string Name
	{
		get
		{
			return GClass1230.DefaultActiveSamplingProviderName;
		}
	}

	// Token: 0x06005E40 RID: 24128 RVA: 0x001B6FDD File Offset: 0x001B51DD
	public void InitializeSamplingProvider()
	{
		this.PerfectCullingExcludeVolume_0 = UnityEngine.Object.FindObjectsOfType<PerfectCullingExcludeVolume>();
	}

	// Token: 0x06005E41 RID: 24129 RVA: 0x003F88BC File Offset: 0x003F6ABC
	public bool IsSamplingPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
	{
		PerfectCullingExcludeVolume[] perfectCullingExcludeVolume_ = this.PerfectCullingExcludeVolume_0;
		for (int i = 0; i < perfectCullingExcludeVolume_.Length; i++)
		{
			if (perfectCullingExcludeVolume_[i].IsPositionActive(bakingBehaviour, pos))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400535D RID: 21341
	[NonSerialized]
	public PerfectCullingExcludeVolume[] PerfectCullingExcludeVolume_0;
}
