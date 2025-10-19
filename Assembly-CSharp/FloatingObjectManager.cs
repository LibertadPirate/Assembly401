using System;
using UnityEngine;

// Token: 0x0200095F RID: 2399
public class FloatingObjectManager : ComponentSystem<FloatingObject, FloatingObjectManager>
{
	// Token: 0x17000B81 RID: 2945
	// (get) Token: 0x06004E13 RID: 19987 RVA: 0x001AC0EA File Offset: 0x001AA2EA
	public override bool HasUpdate
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000B82 RID: 2946
	// (get) Token: 0x06004E14 RID: 19988 RVA: 0x001AC0ED File Offset: 0x001AA2ED
	public override bool HasLateUpdate
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004E15 RID: 19989 RVA: 0x001AC0F0 File Offset: 0x001AA2F0
	public override void UpdateComponent(FloatingObject component)
	{
		component.ManualUpdate(Time.deltaTime);
	}

	// Token: 0x06004E16 RID: 19990 RVA: 0x001AC0FD File Offset: 0x001AA2FD
	public override void LateUpdateComponent(FloatingObject component)
	{
		throw new NotImplementedException();
	}
}
