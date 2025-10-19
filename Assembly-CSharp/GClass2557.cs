using System;
using Diz.Binding;

// Token: 0x02001504 RID: 5380
public abstract class GClass2557 : NotificationAbstractClass
{
	// Token: 0x0600AAF9 RID: 43769 RVA: 0x001E9CEF File Offset: 0x001E7EEF
	public GClass2557(Action onClick)
	{
		this.method_0(onClick);
	}

	// Token: 0x0600AAFA RID: 43770 RVA: 0x001E9D09 File Offset: 0x001E7F09
	public void method_0(Action onClick)
	{
		this.Action_0 = onClick;
	}

	// Token: 0x0600AAFB RID: 43771 RVA: 0x001E9D12 File Offset: 0x001E7F12
	public virtual void OnClick()
	{
		Action action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x040089C0 RID: 35264
	[NonSerialized]
	public Action Action_0;

	// Token: 0x040089C1 RID: 35265
	[NonSerialized]
	public BindableEvent OnRemove = new BindableEvent();
}
