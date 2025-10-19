using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Models;

// Token: 0x02001625 RID: 5669
public class GClass2693
{
	// Token: 0x140002D7 RID: 727
	// (add) Token: 0x0600B3B9 RID: 46009 RVA: 0x0051CDF0 File Offset: 0x0051AFF0
	// (remove) Token: 0x0600B3BA RID: 46010 RVA: 0x0051CE28 File Offset: 0x0051B028
	public event Action OnClickBackButton
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600B3BB RID: 46011 RVA: 0x001EEF1C File Offset: 0x001ED11C
	public GClass2693(IAutomaticVaultingModelDebug model, GInterface285 view)
	{
		this.IautomaticVaultingModelDebug_0 = model;
		this.Ginterface285_0 = view;
		this.method_0();
		this.method_2();
	}

	// Token: 0x0600B3BC RID: 46012 RVA: 0x0051CE60 File Offset: 0x0051B060
	public ~GClass2693()
	{
		this.method_1();
	}

	// Token: 0x0600B3BD RID: 46013 RVA: 0x0051CE8C File Offset: 0x0051B08C
	public void method_0()
	{
		this.Ginterface285_0.OnClickBackButton += this.method_7;
		this.Ginterface285_0.OnClickSublitButton += this.method_6;
		this.Ginterface285_0.OnClickAutomaticVaultToggle += this.method_4;
		this.Ginterface285_0.OnClickAutomaticClimbToggle += this.method_5;
	}

	// Token: 0x0600B3BE RID: 46014 RVA: 0x0051CEF8 File Offset: 0x0051B0F8
	public void method_1()
	{
		this.Ginterface285_0.OnClickBackButton -= this.method_7;
		this.Ginterface285_0.OnClickSublitButton -= this.method_6;
		this.Ginterface285_0.OnClickAutomaticVaultToggle -= this.method_4;
		this.Ginterface285_0.OnClickAutomaticClimbToggle -= this.method_5;
	}

	// Token: 0x0600B3BF RID: 46015 RVA: 0x0051CF64 File Offset: 0x0051B164
	public void method_2()
	{
		GStruct312 parameters = new GStruct312
		{
			MinVaultHeight = this.IautomaticVaultingModelDebug_0.MinVaultHeight,
			MaxVaultHeight = this.IautomaticVaultingModelDebug_0.MaxVaultHeight,
			MinVaultLength = this.IautomaticVaultingModelDebug_0.MinVaultLength,
			MaxVaultLength = this.IautomaticVaultingModelDebug_0.MaxVaultLength,
			MinClimbHeight = this.IautomaticVaultingModelDebug_0.MinClimbHeight,
			MaxClimbHeight = this.IautomaticVaultingModelDebug_0.MaxClimbHeight,
			MinClimbLength = this.IautomaticVaultingModelDebug_0.MinClimbLength,
			MaxClimbLength = this.IautomaticVaultingModelDebug_0.MaxClimbLength,
			IsEnableAutoVault = this.IautomaticVaultingModelDebug_0.IsEnableAutoVault,
			IsEnableAutoClimb = this.IautomaticVaultingModelDebug_0.IsEnableAutoClimb
		};
		this.Ginterface285_0.SetParameters(parameters);
	}

	// Token: 0x0600B3C0 RID: 46016 RVA: 0x0051D03C File Offset: 0x0051B23C
	public void method_3()
	{
		GStruct312 gstruct;
		if (this.Ginterface285_0.TryUpdateGridOptions(out gstruct))
		{
			this.IautomaticVaultingModelDebug_0.MinVaultHeight = gstruct.MinVaultHeight;
			this.IautomaticVaultingModelDebug_0.MaxVaultHeight = gstruct.MaxVaultHeight;
			this.IautomaticVaultingModelDebug_0.MinVaultLength = gstruct.MinVaultLength;
			this.IautomaticVaultingModelDebug_0.MaxVaultLength = gstruct.MaxVaultLength;
			this.IautomaticVaultingModelDebug_0.MinClimbHeight = gstruct.MinClimbHeight;
			this.IautomaticVaultingModelDebug_0.MaxClimbHeight = gstruct.MaxClimbHeight;
			this.IautomaticVaultingModelDebug_0.MinClimbLength = gstruct.MinClimbLength;
			this.IautomaticVaultingModelDebug_0.MaxClimbLength = gstruct.MaxClimbLength;
			this.IautomaticVaultingModelDebug_0.IsEnableAutoVault = gstruct.IsEnableAutoVault;
			this.IautomaticVaultingModelDebug_0.IsEnableAutoClimb = gstruct.IsEnableAutoClimb;
		}
	}

	// Token: 0x0600B3C1 RID: 46017 RVA: 0x001EEF3E File Offset: 0x001ED13E
	public void method_4(bool value)
	{
		this.IautomaticVaultingModelDebug_0.IsEnableAutoVault = value;
	}

	// Token: 0x0600B3C2 RID: 46018 RVA: 0x001EEF4C File Offset: 0x001ED14C
	public void method_5(bool value)
	{
		this.IautomaticVaultingModelDebug_0.IsEnableAutoClimb = value;
	}

	// Token: 0x0600B3C3 RID: 46019 RVA: 0x001EEF5A File Offset: 0x001ED15A
	public void method_6()
	{
		this.method_3();
	}

	// Token: 0x0600B3C4 RID: 46020 RVA: 0x001EEF62 File Offset: 0x001ED162
	public void method_7()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600B3C5 RID: 46021 RVA: 0x001EEF74 File Offset: 0x001ED174
	public void SetAsCurrent()
	{
		this.Ginterface285_0.SetAsCurrent();
	}

	// Token: 0x040090AA RID: 37034
	[NonSerialized]
	public IAutomaticVaultingModelDebug IautomaticVaultingModelDebug_0;

	// Token: 0x040090AB RID: 37035
	[NonSerialized]
	public GInterface285 Ginterface285_0;

	// Token: 0x040090AC RID: 37036
	[CompilerGenerated]
	private Action action_0;
}
