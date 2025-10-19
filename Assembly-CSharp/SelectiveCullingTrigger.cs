using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000958 RID: 2392
[ExecuteInEditMode]
public class SelectiveCullingTrigger : DisablerCullingObject
{
	// Token: 0x17000B6B RID: 2923
	// (get) Token: 0x06004DC3 RID: 19907 RVA: 0x001ABCD1 File Offset: 0x001A9ED1
	public override bool HasEntered
	{
		get
		{
			return base.HasEntered || this.list_0.Count > 0;
		}
	}

	// Token: 0x17000B6C RID: 2924
	// (get) Token: 0x06004DC4 RID: 19908 RVA: 0x001ABCEB File Offset: 0x001A9EEB
	public bool HasEnteredSelfOnly
	{
		get
		{
			return base.HasEntered;
		}
	}

	// Token: 0x06004DC5 RID: 19909 RVA: 0x003B686C File Offset: 0x003B4A6C
	public override void NullClean()
	{
		base.NullClean();
		for (int i = this._childs.Count - 1; i >= 0; i--)
		{
			if (this._childs[i] == null)
			{
				this._childs.RemoveAt(i);
			}
		}
	}

	// Token: 0x06004DC6 RID: 19910 RVA: 0x001ABCF3 File Offset: 0x001A9EF3
	public void OnParentEnter(SelectiveCullingTrigger parent)
	{
		if (!this.list_0.Contains(parent))
		{
			this.list_0.Add(parent);
			base.UpdateComponentsStatusOnUpdate();
		}
	}

	// Token: 0x06004DC7 RID: 19911 RVA: 0x001ABD15 File Offset: 0x001A9F15
	public void OnParentExit(SelectiveCullingTrigger parent)
	{
		if (this.list_0.Contains(parent))
		{
			this.list_0.Remove(parent);
			base.UpdateComponentsStatusOnUpdate();
		}
	}

	// Token: 0x06004DC8 RID: 19912 RVA: 0x003B68B8 File Offset: 0x003B4AB8
	public override void UpdateComponentsStatusOnUpdate()
	{
		base.UpdateComponentsStatusOnUpdate();
		foreach (SelectiveCullingTrigger selectiveCullingTrigger in this._childs)
		{
			if (this.HasEnteredSelfOnly)
			{
				selectiveCullingTrigger.OnParentEnter(this);
			}
			else
			{
				selectiveCullingTrigger.OnParentExit(this);
			}
		}
	}

	// Token: 0x040044E2 RID: 17634
	[SerializeField]
	private Color _childGizmosColor = new Color(1f, 0f, 0f, 0.16f);

	// Token: 0x040044E3 RID: 17635
	[SerializeField]
	private List<SelectiveCullingTrigger> _childs = new List<SelectiveCullingTrigger>();

	// Token: 0x040044E4 RID: 17636
	private List<SelectiveCullingTrigger> list_0 = new List<SelectiveCullingTrigger>();
}
