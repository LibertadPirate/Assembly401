using System;
using UnityEngine;

// Token: 0x02000857 RID: 2135
public class BaseLightSystem : ComponentSystem<BaseLight, BaseLightSystem>
{
	// Token: 0x17000A7D RID: 2685
	// (get) Token: 0x06004506 RID: 17670 RVA: 0x001A598E File Offset: 0x001A3B8E
	public override bool HasUpdate
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000A7E RID: 2686
	// (get) Token: 0x06004507 RID: 17671 RVA: 0x001A5991 File Offset: 0x001A3B91
	public override bool HasLateUpdate
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004508 RID: 17672 RVA: 0x001A5994 File Offset: 0x001A3B94
	public override void UpdateComponent(BaseLight component)
	{
		component.ManualUpdate(Time.deltaTime);
	}

	// Token: 0x06004509 RID: 17673 RVA: 0x001A59A1 File Offset: 0x001A3BA1
	public override void LateUpdateComponent(BaseLight component)
	{
		throw new NotImplementedException();
	}
}
