using System;
using System.Runtime.CompilerServices;

namespace EFT.UI.Screens
{
	// Token: 0x02001FC7 RID: 8135
	public abstract class BaseScreen<TController, TScreen, TType> : UIScreen where TController : UserInterfaceClass<TType>.GClass3860<TController, TScreen> where TScreen : BaseScreen<TController, TScreen, TType> where TType : struct, Enum
	{
		// Token: 0x170029DE RID: 10718
		// (get) Token: 0x0600FACC RID: 64204 RVA: 0x00221619 File Offset: 0x0021F819
		// (set) Token: 0x0600FACD RID: 64205 RVA: 0x00221621 File Offset: 0x0021F821
		public bool Destroyed { get; set; }

		// Token: 0x0600FACE RID: 64206
		public abstract void Show(TController controller);

		// Token: 0x0600FACF RID: 64207 RVA: 0x0022162A File Offset: 0x0021F82A
		public void method_2(TController controller)
		{
			this.ScreenController = controller;
		}

		// Token: 0x0600FAD0 RID: 64208 RVA: 0x00221633 File Offset: 0x0021F833
		public override void Close()
		{
			base.Close();
			this.ScreenController = default(TController);
		}

		// Token: 0x0600FAD1 RID: 64209 RVA: 0x00221647 File Offset: 0x0021F847
		public override void OnDestroy()
		{
			this.Destroyed = true;
			base.OnDestroy();
		}

		// Token: 0x0600FAD2 RID: 64210 RVA: 0x00221656 File Offset: 0x0021F856
		public BaseScreen()
		{
		}

		// Token: 0x0400C0B4 RID: 49332
		protected TController ScreenController;

		// Token: 0x0400C0B5 RID: 49333
		[CompilerGenerated]
		private bool bool_0;
	}
}
