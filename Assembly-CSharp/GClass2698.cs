using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Models;

// Token: 0x0200162C RID: 5676
public class GClass2698 : GInterface289
{
	// Token: 0x140002DE RID: 734
	// (add) Token: 0x0600B3F0 RID: 46064 RVA: 0x0051DA38 File Offset: 0x0051BC38
	// (remove) Token: 0x0600B3F1 RID: 46065 RVA: 0x0051DA70 File Offset: 0x0051BC70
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

	// Token: 0x0600B3F2 RID: 46066 RVA: 0x001EF113 File Offset: 0x001ED313
	public GClass2698(GClass2688 mainInfoPageView, IVaultingModelDebug model)
	{
		this.Gclass2688_0 = mainInfoPageView;
		this.IvaultingModelDebug_0 = model;
		this.method_0();
	}

	// Token: 0x0600B3F3 RID: 46067 RVA: 0x0051DAA8 File Offset: 0x0051BCA8
	public ~GClass2698()
	{
		this.method_1();
	}

	// Token: 0x0600B3F4 RID: 46068 RVA: 0x001EF12F File Offset: 0x001ED32F
	public void SetAsCurrent()
	{
		this.Gclass2688_0.SetAsCurrent();
	}

	// Token: 0x0600B3F5 RID: 46069 RVA: 0x001EF13C File Offset: 0x001ED33C
	public void method_0()
	{
		this.Gclass2688_0.OnClickBackButton += this.method_3;
		this.Gclass2688_0.OnNeedUpdateData += this.method_2;
	}

	// Token: 0x0600B3F6 RID: 46070 RVA: 0x001EF16C File Offset: 0x001ED36C
	public void method_1()
	{
		this.Gclass2688_0.OnClickBackButton -= this.method_4;
		this.Gclass2688_0.OnNeedUpdateData -= this.method_2;
	}

	// Token: 0x0600B3F7 RID: 46071 RVA: 0x0051DAD4 File Offset: 0x0051BCD4
	public void method_2()
	{
		GStruct318 model = new GStruct318
		{
			AverageHeight = new float?(this.IvaultingModelDebug_0.ObstacleCalculatorModelDebug.MainObstacleHeight),
			AverageLength = new float?(this.IvaultingModelDebug_0.ObstacleCalculatorModelDebug.MainObstacleLength),
			AverageDistance = new float?(this.IvaultingModelDebug_0.ObstacleCalculatorModelDebug.DistanceToMainObstacle)
		};
		GStruct317 model2 = new GStruct317
		{
			Motion = this.IvaultingModelDebug_0.VaultingStateModelDebug.CurrentMotion,
			VerticalOffset = new float?(this.IvaultingModelDebug_0.VaultingStateModelDebug.VerticalOffset)
		};
		this.Gclass2688_0.UpdateSurfaceParameters(model);
		this.Gclass2688_0.UpdateMotionParameters(model2);
	}

	// Token: 0x0600B3F8 RID: 46072 RVA: 0x001EF19C File Offset: 0x001ED39C
	[CompilerGenerated]
	public void method_3()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600B3F9 RID: 46073 RVA: 0x001EF1AE File Offset: 0x001ED3AE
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

	// Token: 0x040090C4 RID: 37060
	[NonSerialized]
	public GClass2688 Gclass2688_0;

	// Token: 0x040090C5 RID: 37061
	[NonSerialized]
	public IVaultingModelDebug IvaultingModelDebug_0;

	// Token: 0x040090C6 RID: 37062
	[CompilerGenerated]
	private Action action_0;
}
