using System;
using UnityEngine;

// Token: 0x02001E13 RID: 7699
public class DynamicInteractionClass
{
	// Token: 0x0600EC59 RID: 60505 RVA: 0x002162AA File Offset: 0x002144AA
	public DynamicInteractionClass(string id, string key, Action callback, Sprite icon = null)
	{
		this.Id = id;
		this.Key = key;
		this.Icon = icon;
		this.Action_0 = callback;
	}

	// Token: 0x0600EC5A RID: 60506 RVA: 0x002162CF File Offset: 0x002144CF
	public void Execute()
	{
		Action action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0400B3B9 RID: 46009
	public readonly string Id;

	// Token: 0x0400B3BA RID: 46010
	public readonly string Key;

	// Token: 0x0400B3BB RID: 46011
	public readonly Sprite Icon;

	// Token: 0x0400B3BC RID: 46012
	[NonSerialized]
	public Action Action_0;
}
