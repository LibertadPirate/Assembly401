using System;
using System.Collections.Generic;

namespace EFT.InputSystem
{
	// Token: 0x02001384 RID: 4996
	public abstract class InputNode : InputNodeAbstract
	{
		// Token: 0x06009FC9 RID: 40905 RVA: 0x004DFBC0 File Offset: 0x004DDDC0
		public void RecacheChildren()
		{
			this._children.Clear();
			for (int i = 0; i < base.transform.childCount; i++)
			{
				InputNode component = base.transform.GetChild(i).GetComponent<InputNode>();
				if (!(component == null))
				{
					this._children.Add(component);
					component.RecacheChildren();
				}
			}
		}

		// Token: 0x06009FCA RID: 40906 RVA: 0x001E2450 File Offset: 0x001E0650
		public void Add(InputNode inputNode)
		{
			if (this._children.Contains(inputNode))
			{
				return;
			}
			this._children.Add(inputNode);
		}

		// Token: 0x06009FCB RID: 40907 RVA: 0x001E246D File Offset: 0x001E066D
		public void Remove(InputNode inputNode)
		{
			if (!this._children.Contains(inputNode))
			{
				return;
			}
			this._children.Remove(inputNode);
		}

		// Token: 0x06009FCC RID: 40908 RVA: 0x004DFC1C File Offset: 0x004DDE1C
		public override void TranslateInput(List<ECommand> commands, ref float[] axes, ref ECursorResult shouldLockCursor)
		{
			base.TranslateInput(commands, ref axes, ref shouldLockCursor);
			int i = 0;
			while (i < commands.Count)
			{
				InputNode.ETranslateResult etranslateResult = this.TranslateCommand(commands[i]);
				if (etranslateResult == InputNode.ETranslateResult.Block)
				{
					commands.RemoveAt(i);
				}
				else
				{
					if (etranslateResult == InputNode.ETranslateResult.BlockAll)
					{
						commands.Clear();
						IL_43:
						if (axes != null)
						{
							this.TranslateAxes(ref axes);
						}
						ECursorResult ecursorResult = this.ShouldLockCursor();
						if (shouldLockCursor < ecursorResult)
						{
							shouldLockCursor = ecursorResult;
						}
						return;
					}
					i++;
				}
			}
			goto IL_43;
		}

		// Token: 0x06009FCD RID: 40909 RVA: 0x001E248B File Offset: 0x001E068B
		public static InputNode.ETranslateResult GetDefaultBlockResult(ECommand command)
		{
			if (!InputNode.hashSet_0.Contains(command))
			{
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x06009FCE RID: 40910
		public abstract InputNode.ETranslateResult TranslateCommand(ECommand command);

		// Token: 0x06009FCF RID: 40911
		public abstract void TranslateAxes(ref float[] axes);

		// Token: 0x06009FD0 RID: 40912
		public abstract ECursorResult ShouldLockCursor();

		// Token: 0x06009FD1 RID: 40913 RVA: 0x001E249D File Offset: 0x001E069D
		public InputNode()
		{
		}

		// Token: 0x040082A9 RID: 33449
		private static readonly HashSet<ECommand> hashSet_0 = new HashSet<ECommand>
		{
			ECommand.MakeScreenshot,
			ECommand.ShowConsole,
			ECommand.ToggleInventory,
			ECommand.ToggleTalk,
			ECommand.StopTalk
		};

		// Token: 0x02002D23 RID: 11555
		public enum ETranslateResult
		{
			// Token: 0x0400FC98 RID: 64664
			Ignore,
			// Token: 0x0400FC99 RID: 64665
			Block,
			// Token: 0x0400FC9A RID: 64666
			BlockAll
		}
	}
}
