using System;
using System.Threading.Tasks;
using EFT.UI.Screens;

// Token: 0x02001FB9 RID: 8121
public abstract class GClass3920<T, U> : CurrentScreenSingletonClass.GClass3861<T, U> where T : GClass3920<T, U> where U : EftAsyncScreen<T, U>
{
	// Token: 0x0600FA80 RID: 64128 RVA: 0x002212F7 File Offset: 0x0021F4F7
	public override Task DisplayScreen()
	{
		base.method_0();
		return this.Gparam_0.ShowAsync((T)((object)this));
	}

	// Token: 0x0600FA81 RID: 64129 RVA: 0x00221315 File Offset: 0x0021F515
	public GClass3920()
	{
	}
}
