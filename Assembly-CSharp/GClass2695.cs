using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Controllers;
using EFT.Vaulting.Models;

// Token: 0x02001628 RID: 5672
public class GClass2695 : GInterface289
{
	// Token: 0x140002DC RID: 732
	// (add) Token: 0x0600B3D8 RID: 46040 RVA: 0x0051D2CC File Offset: 0x0051B4CC
	// (remove) Token: 0x0600B3D9 RID: 46041 RVA: 0x0051D304 File Offset: 0x0051B504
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

	// Token: 0x140002DD RID: 733
	// (add) Token: 0x0600B3DA RID: 46042 RVA: 0x0051D33C File Offset: 0x0051B53C
	// (remove) Token: 0x0600B3DB RID: 46043 RVA: 0x0051D374 File Offset: 0x0051B574
	public event Action OnGridModelUpdated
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

	// Token: 0x0600B3DC RID: 46044 RVA: 0x001EF034 File Offset: 0x001ED234
	public GClass2695(GClass2687 gridOptionsPageView, IGridSettingsModelDebug gridModel, GridPointsController coreGridController)
	{
		this.IgridSettingsModelDebug_0 = gridModel;
		this.Gclass2687_0 = gridOptionsPageView;
		this.GridPointsController_0 = coreGridController;
		this.method_0();
		this.method_2();
	}

	// Token: 0x0600B3DD RID: 46045 RVA: 0x0051D3AC File Offset: 0x0051B5AC
	public ~GClass2695()
	{
		this.method_1();
	}

	// Token: 0x0600B3DE RID: 46046 RVA: 0x0051D3D8 File Offset: 0x0051B5D8
	public void method_0()
	{
		this.OnGridModelUpdated += this.GridPointsController_0.UpdateGridParameters;
		this.Gclass2687_0.OnClickSubmitButton += this.method_3;
		this.Gclass2687_0.OnClickBackButton += this.method_4;
	}

	// Token: 0x0600B3DF RID: 46047 RVA: 0x0051D42C File Offset: 0x0051B62C
	public void method_1()
	{
		this.OnGridModelUpdated -= this.GridPointsController_0.UpdateGridParameters;
		this.Gclass2687_0.OnClickSubmitButton -= this.method_3;
		this.Gclass2687_0.OnClickBackButton -= this.method_5;
	}

	// Token: 0x0600B3E0 RID: 46048 RVA: 0x001EF05D File Offset: 0x001ED25D
	public void SetAsCurrent()
	{
		this.Gclass2687_0.SetAsCurrent();
	}

	// Token: 0x0600B3E1 RID: 46049 RVA: 0x0051D480 File Offset: 0x0051B680
	public void method_2()
	{
		GStruct314 initialParameters = new GStruct314
		{
			GridSizeX = this.IgridSettingsModelDebug_0.GridSizeX,
			GridSizeY = this.IgridSettingsModelDebug_0.GridSizeY,
			GridSizeZ = this.IgridSettingsModelDebug_0.GridSizeZ,
			SteppingLengthX = this.IgridSettingsModelDebug_0.SteppingLengthX,
			SteppingLengthY = this.IgridSettingsModelDebug_0.SteppingLengthY,
			SteppingLengthZ = this.IgridSettingsModelDebug_0.SteppingLengthZ,
			GridOffsetX = this.IgridSettingsModelDebug_0.GridOffsetX,
			GridOffsetY = this.IgridSettingsModelDebug_0.GridOffsetY,
			GridOffsetZ = this.IgridSettingsModelDebug_0.GridOffsetZ,
			OffsetFactor = this.IgridSettingsModelDebug_0.OffsetFactor
		};
		this.Gclass2687_0.SetInitialParameters(initialParameters);
	}

	// Token: 0x0600B3E2 RID: 46050 RVA: 0x0051D558 File Offset: 0x0051B758
	public void method_3()
	{
		GStruct314 gstruct;
		if (this.Gclass2687_0.TryUpdateGridOptions(out gstruct))
		{
			this.IgridSettingsModelDebug_0.GridSizeX = gstruct.GridSizeX;
			this.IgridSettingsModelDebug_0.GridSizeY = gstruct.GridSizeY;
			this.IgridSettingsModelDebug_0.GridSizeZ = gstruct.GridSizeZ;
			this.IgridSettingsModelDebug_0.SteppingLengthX = gstruct.SteppingLengthX;
			this.IgridSettingsModelDebug_0.SteppingLengthY = gstruct.SteppingLengthY;
			this.IgridSettingsModelDebug_0.SteppingLengthZ = gstruct.SteppingLengthZ;
			this.IgridSettingsModelDebug_0.GridOffsetX = gstruct.GridOffsetX;
			this.IgridSettingsModelDebug_0.GridOffsetY = gstruct.GridOffsetY;
			this.IgridSettingsModelDebug_0.GridOffsetZ = gstruct.GridOffsetZ;
			this.IgridSettingsModelDebug_0.OffsetFactor = gstruct.OffsetFactor;
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x0600B3E3 RID: 46051 RVA: 0x001EF06A File Offset: 0x001ED26A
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

	// Token: 0x0600B3E4 RID: 46052 RVA: 0x001EF07C File Offset: 0x001ED27C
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

	// Token: 0x040090B1 RID: 37041
	[NonSerialized]
	public IGridSettingsModelDebug IgridSettingsModelDebug_0;

	// Token: 0x040090B2 RID: 37042
	[NonSerialized]
	public GClass2687 Gclass2687_0;

	// Token: 0x040090B3 RID: 37043
	[NonSerialized]
	public GridPointsController GridPointsController_0;

	// Token: 0x040090B4 RID: 37044
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040090B5 RID: 37045
	[CompilerGenerated]
	private Action action_1;
}
