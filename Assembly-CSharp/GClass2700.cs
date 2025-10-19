using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Models;

// Token: 0x0200162E RID: 5678
public class GClass2700 : GInterface289
{
	// Token: 0x140002E5 RID: 741
	// (add) Token: 0x0600B411 RID: 46097 RVA: 0x0051DF90 File Offset: 0x0051C190
	// (remove) Token: 0x0600B412 RID: 46098 RVA: 0x0051DFC8 File Offset: 0x0051C1C8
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

	// Token: 0x140002E6 RID: 742
	// (add) Token: 0x0600B413 RID: 46099 RVA: 0x0051E000 File Offset: 0x0051C200
	// (remove) Token: 0x0600B414 RID: 46100 RVA: 0x0051E038 File Offset: 0x0051C238
	public event Action OnVaultingRestrictionsUpdated
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600B415 RID: 46101 RVA: 0x001EF24E File Offset: 0x001ED44E
	public GClass2700(IVaultingRestrictionsModelDebug model, GClass2689 view)
	{
		this.IvaultingRestrictionsModelDebug_0 = model;
		this.Gclass2689_0 = view;
		this.method_2();
		this.method_0();
	}

	// Token: 0x0600B416 RID: 46102 RVA: 0x0051E070 File Offset: 0x0051C270
	public ~GClass2700()
	{
		this.method_1();
	}

	// Token: 0x0600B417 RID: 46103 RVA: 0x001EF270 File Offset: 0x001ED470
	public void method_0()
	{
		this.Gclass2689_0.OnClickSubmitButton += this.method_3;
		this.Gclass2689_0.OnClickBackButton += this.method_4;
	}

	// Token: 0x0600B418 RID: 46104 RVA: 0x001EF2A0 File Offset: 0x001ED4A0
	public void method_1()
	{
		this.Gclass2689_0.OnClickSubmitButton -= this.method_3;
		this.Gclass2689_0.OnClickBackButton -= this.method_5;
	}

	// Token: 0x0600B419 RID: 46105 RVA: 0x0051E09C File Offset: 0x0051C29C
	public void method_2()
	{
		GStruct315 initialRestrictions = new GStruct315
		{
			MinDisatantToVault = this.IvaultingRestrictionsModelDebug_0.MinDistantToVault,
			MinVaultHeight = this.IvaultingRestrictionsModelDebug_0.MinVaultHeight,
			MaxVaultHeight = this.IvaultingRestrictionsModelDebug_0.MaxVaultHeight,
			MinVaultLength = this.IvaultingRestrictionsModelDebug_0.MinVaultLength,
			MaxVaultLength = this.IvaultingRestrictionsModelDebug_0.MaxVaultLength,
			MinClimbHeight = this.IvaultingRestrictionsModelDebug_0.MinClimbHeight,
			MaxClimbHeight = this.IvaultingRestrictionsModelDebug_0.MaxClimbHeight,
			MinClimbLength = this.IvaultingRestrictionsModelDebug_0.MinClimbLength,
			MaxClimbLength = this.IvaultingRestrictionsModelDebug_0.MaxClimbLength
		};
		this.Gclass2689_0.SetInitialRestrictions(initialRestrictions);
	}

	// Token: 0x0600B41A RID: 46106 RVA: 0x0051E164 File Offset: 0x0051C364
	public void method_3()
	{
		GStruct315 gstruct;
		if (this.Gclass2689_0.TryUpdateVaultingRestrictions(out gstruct))
		{
			this.IvaultingRestrictionsModelDebug_0.MinDistantToVault = gstruct.MinDisatantToVault;
			this.IvaultingRestrictionsModelDebug_0.MinVaultHeight = gstruct.MinVaultHeight;
			this.IvaultingRestrictionsModelDebug_0.MaxVaultHeight = gstruct.MaxVaultHeight;
			this.IvaultingRestrictionsModelDebug_0.MinVaultLength = gstruct.MinVaultLength;
			this.IvaultingRestrictionsModelDebug_0.MaxVaultLength = gstruct.MaxVaultLength;
			this.IvaultingRestrictionsModelDebug_0.MinClimbHeight = gstruct.MinClimbHeight;
			this.IvaultingRestrictionsModelDebug_0.MaxClimbHeight = gstruct.MaxClimbHeight;
			this.IvaultingRestrictionsModelDebug_0.MinClimbLength = gstruct.MinClimbLength;
			this.IvaultingRestrictionsModelDebug_0.MaxClimbLength = gstruct.MaxClimbLength;
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x0600B41B RID: 46107 RVA: 0x001EF2D0 File Offset: 0x001ED4D0
	public void SetAsCurrent()
	{
		this.Gclass2689_0.SetAsCurrent();
	}

	// Token: 0x0600B41C RID: 46108 RVA: 0x001EF2DD File Offset: 0x001ED4DD
	[CompilerGenerated]
	public void method_4()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600B41D RID: 46109 RVA: 0x001EF2EF File Offset: 0x001ED4EF
	[CompilerGenerated]
	public void method_5()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x040090CE RID: 37070
	[NonSerialized]
	public IVaultingRestrictionsModelDebug IvaultingRestrictionsModelDebug_0;

	// Token: 0x040090CF RID: 37071
	[NonSerialized]
	public GClass2689 Gclass2689_0;

	// Token: 0x040090D0 RID: 37072
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040090D1 RID: 37073
	[CompilerGenerated]
	private Action action_1;
}
