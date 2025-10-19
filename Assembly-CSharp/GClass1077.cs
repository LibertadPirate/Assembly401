using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;

// Token: 0x0200133D RID: 4925
public class GClass1077 : GClass1071<ControlSettingsClass>
{
	// Token: 0x06009E05 RID: 40453 RVA: 0x001E0FFE File Offset: 0x001DF1FE
	public override ControlSettingsClass SettingsGroupFactory()
	{
		return new ControlSettingsClass();
	}

	// Token: 0x06009E06 RID: 40454 RVA: 0x004DBD20 File Offset: 0x004D9F20
	public override void CreateBindings()
	{
		base.method_0<List<AxisGroup>>(this.Gparam_0.UserAxisBindings, new Action<List<AxisGroup>>(this.method_4));
		base.method_0<List<KeyGroup>>(this.Gparam_0.UserKeyBindings, new Action<List<KeyGroup>>(this.method_5));
		base.method_0<float>(this.Gparam_0.DoubleClickTimeout, new Action<float>(this.method_6));
	}

	// Token: 0x06009E07 RID: 40455 RVA: 0x001E1005 File Offset: 0x001DF205
	public void method_3()
	{
		InputManager.UpdateBindings(this.Gparam_0.GetAllKeyBindings(), this.Gparam_0.UserAxisBindings.ToArray(), this.Gparam_0.DoubleClickTimeout);
	}

	// Token: 0x06009E09 RID: 40457 RVA: 0x001E103F File Offset: 0x001DF23F
	[CompilerGenerated]
	public void method_4(List<AxisGroup> x)
	{
		this.method_3();
	}

	// Token: 0x06009E0A RID: 40458 RVA: 0x001E1047 File Offset: 0x001DF247
	[CompilerGenerated]
	public void method_5(List<KeyGroup> x)
	{
		this.method_3();
	}

	// Token: 0x06009E0B RID: 40459 RVA: 0x001E104F File Offset: 0x001DF24F
	[CompilerGenerated]
	public void method_6(float x)
	{
		this.method_3();
	}
}
