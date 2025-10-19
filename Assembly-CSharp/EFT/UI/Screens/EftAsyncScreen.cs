using System;
using System.Threading.Tasks;

namespace EFT.UI.Screens
{
	// Token: 0x02001FBA RID: 8122
	public abstract class EftAsyncScreen<TController, TScreen> : EftScreen<TController, TScreen> where TController : GClass3920<TController, TScreen> where TScreen : EftAsyncScreen<TController, TScreen>
	{
		// Token: 0x0600FA82 RID: 64130 RVA: 0x0022131D File Offset: 0x0021F51D
		public override void Show(TController controller)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600FA83 RID: 64131
		public abstract Task ShowAsync(TController controller);

		// Token: 0x0600FA84 RID: 64132 RVA: 0x00221324 File Offset: 0x0021F524
		public EftAsyncScreen()
		{
		}
	}
}
