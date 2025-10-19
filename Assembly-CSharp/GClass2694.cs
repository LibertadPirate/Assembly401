using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Models;

// Token: 0x02001626 RID: 5670
public class GClass2694 : GInterface288
{
	// Token: 0x140002D8 RID: 728
	// (add) Token: 0x0600B3C6 RID: 46022 RVA: 0x0051D110 File Offset: 0x0051B310
	// (remove) Token: 0x0600B3C7 RID: 46023 RVA: 0x0051D148 File Offset: 0x0051B348
	public event Action OnParametersChanged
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

	// Token: 0x140002D9 RID: 729
	// (add) Token: 0x0600B3C8 RID: 46024 RVA: 0x0051D180 File Offset: 0x0051B380
	// (remove) Token: 0x0600B3C9 RID: 46025 RVA: 0x0051D1B8 File Offset: 0x0051B3B8
	public event Action OnClickBackButton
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

	// Token: 0x0600B3CA RID: 46026 RVA: 0x001EEF81 File Offset: 0x001ED181
	public GClass2694(IObstacleCalculatorModelDebug model, GInterface286 view)
	{
		this.IobstacleCalculatorModelDebug_0 = model;
		this.Ginterface286_0 = view;
		this.method_0();
		this.method_3();
	}

	// Token: 0x0600B3CB RID: 46027 RVA: 0x0051D1F0 File Offset: 0x0051B3F0
	public ~GClass2694()
	{
		this.method_1();
	}

	// Token: 0x0600B3CC RID: 46028 RVA: 0x001EEFA3 File Offset: 0x001ED1A3
	public void method_0()
	{
		this.Ginterface286_0.OnClickSubmitButton += this.method_2;
		this.Ginterface286_0.OnClickBackButton += this.method_4;
	}

	// Token: 0x0600B3CD RID: 46029 RVA: 0x001EEFD3 File Offset: 0x001ED1D3
	public void method_1()
	{
		this.Ginterface286_0.OnClickSubmitButton -= this.method_2;
		this.Ginterface286_0.OnClickBackButton -= this.method_5;
	}

	// Token: 0x0600B3CE RID: 46030 RVA: 0x0051D21C File Offset: 0x0051B41C
	public void method_2()
	{
		GStruct313 gstruct;
		if (this.Ginterface286_0.TryUpdateGridOptions(out gstruct))
		{
			this.IobstacleCalculatorModelDebug_0.MaxHeightOffset = gstruct.MaxHeightOffset;
			this.IobstacleCalculatorModelDebug_0.SlopedAreaThreshold = gstruct.SlopedThreshold;
			this.IobstacleCalculatorModelDebug_0.RectangleAreaThreshold = gstruct.RectangleThreshold;
		}
	}

	// Token: 0x0600B3CF RID: 46031 RVA: 0x0051D270 File Offset: 0x0051B470
	public void method_3()
	{
		GStruct313 parameters = new GStruct313
		{
			MaxHeightOffset = this.IobstacleCalculatorModelDebug_0.MaxHeightOffset,
			SlopedThreshold = this.IobstacleCalculatorModelDebug_0.SlopedAreaThreshold,
			RectangleThreshold = this.IobstacleCalculatorModelDebug_0.RectangleAreaThreshold
		};
		this.Ginterface286_0.SetParameters(parameters);
	}

	// Token: 0x0600B3D0 RID: 46032 RVA: 0x001EF003 File Offset: 0x001ED203
	public void SetAsCurrent()
	{
		this.Ginterface286_0.SetAsCurrent();
	}

	// Token: 0x0600B3D1 RID: 46033 RVA: 0x001EF010 File Offset: 0x001ED210
	[CompilerGenerated]
	public void method_4()
	{
		Action action = this.action_1;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600B3D2 RID: 46034 RVA: 0x001EF022 File Offset: 0x001ED222
	[CompilerGenerated]
	public void method_5()
	{
		Action action = this.action_1;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x040090AD RID: 37037
	[NonSerialized]
	public IObstacleCalculatorModelDebug IobstacleCalculatorModelDebug_0;

	// Token: 0x040090AE RID: 37038
	[NonSerialized]
	public GInterface286 Ginterface286_0;

	// Token: 0x040090AF RID: 37039
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040090B0 RID: 37040
	[CompilerGenerated]
	private Action action_1;
}
