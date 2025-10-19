using System;
using Diz.Binding;

// Token: 0x02001DEE RID: 7662
public abstract class GClass3748
{
	// Token: 0x17002829 RID: 10281
	// (get) Token: 0x0600EAC5 RID: 60101 RVA: 0x00214DA1 File Offset: 0x00212FA1
	public GInterface152<bool> OnSelect
	{
		get
		{
			return this.Gclass1626_0;
		}
	}

	// Token: 0x1700282A RID: 10282
	// (get) Token: 0x0600EAC6 RID: 60102 RVA: 0x00214DA9 File Offset: 0x00212FA9
	public IBindableEvent OnRemove
	{
		get
		{
			return this.BindableEvent_0;
		}
	}

	// Token: 0x1700282B RID: 10283
	// (get) Token: 0x0600EAC7 RID: 60103 RVA: 0x00214DB1 File Offset: 0x00212FB1
	public IBindableEvent OnEdit
	{
		get
		{
			return this.BindableEvent_1;
		}
	}

	// Token: 0x1700282C RID: 10284
	// (get) Token: 0x0600EAC8 RID: 60104 RVA: 0x00214DB9 File Offset: 0x00212FB9
	public IBindableEvent OnUpdateVisuals
	{
		get
		{
			return this.BindableEvent_2;
		}
	}

	// Token: 0x1700282D RID: 10285
	// (get) Token: 0x0600EAC9 RID: 60105 RVA: 0x00214DC1 File Offset: 0x00212FC1
	// (set) Token: 0x0600EACA RID: 60106 RVA: 0x00214DC9 File Offset: 0x00212FC9
	public bool Selected
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			if (this.Bool_0 == value)
			{
				return;
			}
			this.Bool_0 = value;
			this.Gclass1626_0.Invoke(this.Bool_0);
		}
	}

	// Token: 0x0600EACB RID: 60107 RVA: 0x00214DED File Offset: 0x00212FED
	public void SetSelectSilently(bool value)
	{
		if (this.Bool_0 == value)
		{
			return;
		}
		this.Bool_0 = value;
		this.BindableEvent_2.Invoke();
	}

	// Token: 0x0600EACC RID: 60108 RVA: 0x00214E0B File Offset: 0x0021300B
	public void Edit()
	{
		this.BindableEvent_1.Invoke();
	}

	// Token: 0x0600EACD RID: 60109 RVA: 0x00214E18 File Offset: 0x00213018
	public void Delete()
	{
		this.BindableEvent_0.Invoke();
	}

	// Token: 0x0600EACE RID: 60110 RVA: 0x00214E25 File Offset: 0x00213025
	public GClass3748()
	{
	}

	// Token: 0x0400B273 RID: 45683
	[NonSerialized]
	public OnEventClass<bool> Gclass1626_0 = new OnEventClass<bool>();

	// Token: 0x0400B274 RID: 45684
	[NonSerialized]
	public BindableEvent BindableEvent_0 = new BindableEvent();

	// Token: 0x0400B275 RID: 45685
	[NonSerialized]
	public BindableEvent BindableEvent_1 = new BindableEvent();

	// Token: 0x0400B276 RID: 45686
	[NonSerialized]
	public BindableEvent BindableEvent_2 = new BindableEvent();

	// Token: 0x0400B277 RID: 45687
	[NonSerialized]
	public bool Bool_0;
}
