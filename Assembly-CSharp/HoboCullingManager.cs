using System;
using UnityEngine;

// Token: 0x02000955 RID: 2389
public class HoboCullingManager : ComponentSystem<DisablerCullingObjectBase, HoboCullingManager>
{
	// Token: 0x17000B68 RID: 2920
	// (get) Token: 0x06004DB2 RID: 19890 RVA: 0x001ABC0A File Offset: 0x001A9E0A
	public override bool HasUpdate
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000B69 RID: 2921
	// (get) Token: 0x06004DB3 RID: 19891 RVA: 0x001ABC0D File Offset: 0x001A9E0D
	public override bool HasLateUpdate
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004DB4 RID: 19892 RVA: 0x001ABC10 File Offset: 0x001A9E10
	public override void UpdateComponent(DisablerCullingObjectBase component)
	{
		component.ManualUpdate(Time.deltaTime);
	}

	// Token: 0x06004DB5 RID: 19893 RVA: 0x001ABC1D File Offset: 0x001A9E1D
	public override void LateUpdateComponent(DisablerCullingObjectBase component)
	{
		throw new NotImplementedException();
	}
}
