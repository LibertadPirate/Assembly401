using System;
using Comfort.Common;
using EFT.UI;

namespace EFT.InputSystem
{
	// Token: 0x0200138B RID: 5003
	public class UIInputRoot : InputNode
	{
		// Token: 0x0600A002 RID: 40962 RVA: 0x004E0DBC File Offset: 0x004DEFBC
		public void method_0(InputNode node)
		{
			this._children.Add(node);
			ItemUiContext instance = ItemUiContext.Instance;
			if (instance != null)
			{
				this._children.Remove(instance);
				this._children.Add(instance);
			}
			if (!MonoBehaviourSingleton<PreloaderUI>.Instantiated)
			{
				return;
			}
			ConsoleScreen console = MonoBehaviourSingleton<PreloaderUI>.Instance.Console;
			if (console != null)
			{
				this._children.Remove(console);
				this._children.Add(console);
			}
		}

		// Token: 0x0600A003 RID: 40963 RVA: 0x001E26AB File Offset: 0x001E08AB
		public void method_1(InputNode node)
		{
			this._children.Remove(node);
		}

		// Token: 0x0600A004 RID: 40964 RVA: 0x001E26BA File Offset: 0x001E08BA
		public override ECursorResult ShouldLockCursor()
		{
			if (!Singleton<AbstractGame>.Instantiated)
			{
				return ECursorResult.Ignore;
			}
			return ECursorResult.LockCursor;
		}

		// Token: 0x0600A005 RID: 40965 RVA: 0x001E26C6 File Offset: 0x001E08C6
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600A006 RID: 40966 RVA: 0x001E26C8 File Offset: 0x001E08C8
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.ETranslateResult.Ignore;
		}
	}
}
