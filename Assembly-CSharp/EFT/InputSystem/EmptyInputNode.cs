using System;

namespace EFT.InputSystem
{
	// Token: 0x02001372 RID: 4978
	public class EmptyInputNode : InputNode
	{
		// Token: 0x06009F5B RID: 40795 RVA: 0x001E1F7D File Offset: 0x001E017D
		public void AddChildNode(InputNode node)
		{
			if (!this._children.Contains(node))
			{
				this._children.Add(node);
			}
		}

		// Token: 0x06009F5C RID: 40796 RVA: 0x001E1F99 File Offset: 0x001E0199
		public void RemoveChildNode(InputNode node)
		{
			this._children.Remove(node);
		}

		// Token: 0x06009F5D RID: 40797 RVA: 0x001E1FA8 File Offset: 0x001E01A8
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x06009F5E RID: 40798 RVA: 0x001E1FAB File Offset: 0x001E01AB
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x06009F5F RID: 40799 RVA: 0x001E1FAE File Offset: 0x001E01AE
		public override void TranslateAxes(ref float[] axes)
		{
		}
	}
}
