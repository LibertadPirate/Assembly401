using System;
using Comfort.Common;

// Token: 0x02001582 RID: 5506
public class GClass2616 : GClass2613
{
	// Token: 0x0600AE8C RID: 44684 RVA: 0x001EC2A2 File Offset: 0x001EA4A2
	public GClass2616(uint[] keys = null) : base(keys)
	{
	}

	// Token: 0x17001AA5 RID: 6821
	// (get) Token: 0x0600AE8D RID: 44685 RVA: 0x001EC2AB File Offset: 0x001EA4AB
	public override string Name
	{
		get
		{
			return "frameWithoutFixedUpdates";
		}
	}

	// Token: 0x0600AE8E RID: 44686 RVA: 0x001EC2B2 File Offset: 0x001EA4B2
	public override uint GetCurrentValue()
	{
		if (!Singleton<GClass1357>.Instantiated)
		{
			return 0U;
		}
		return (uint)Singleton<GClass1357>.Instance.CurrentFrameWithoutFixedUpdates;
	}
}
