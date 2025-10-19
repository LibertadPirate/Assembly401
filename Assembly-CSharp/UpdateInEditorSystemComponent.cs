using System;
using UnityEngine;

// Token: 0x020006CE RID: 1742
[ExecuteInEditMode]
public abstract class UpdateInEditorSystemComponent<T> : BaseSystemComponent<T> where T : BaseSystemComponent<T>, GInterface31
{
	// Token: 0x060039D1 RID: 14801 RVA: 0x0019DAB9 File Offset: 0x0019BCB9
	public virtual void OnDestroy()
	{
	}

	// Token: 0x060039D2 RID: 14802
	public abstract void ManualUpdate(float deltaTime);

	// Token: 0x060039D3 RID: 14803 RVA: 0x0019DABB File Offset: 0x0019BCBB
	public UpdateInEditorSystemComponent()
	{
	}
}
