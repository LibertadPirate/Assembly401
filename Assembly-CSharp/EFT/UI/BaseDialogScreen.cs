using System;
using System.Collections.Generic;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EE4 RID: 7908
	public abstract class BaseDialogScreen<TController, TScreen> : EftScreen<TController, TScreen> where TController : CurrentScreenSingletonClass.GClass3861<TController, TScreen> where TScreen : BaseDialogScreen<TController, TScreen>
	{
		// Token: 0x17002909 RID: 10505
		// (get) Token: 0x0600F359 RID: 62297 RVA: 0x0021B9E4 File Offset: 0x00219BE4
		public virtual bool CanHandleInput
		{
			get
			{
				GClass3620 currentDialog = this.dialogController.CurrentDialog;
				return currentDialog == null || !currentDialog.IsBlocked;
			}
		}

		// Token: 0x1700290A RID: 10506
		// (get) Token: 0x0600F35A RID: 62298 RVA: 0x0021B9FF File Offset: 0x00219BFF
		public virtual bool CanSkipAnimation
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600F35B RID: 62299 RVA: 0x0021BA02 File Offset: 0x00219C02
		public void Update()
		{
			this.method_3();
		}

		// Token: 0x0600F35C RID: 62300 RVA: 0x005DF540 File Offset: 0x005DD740
		public void method_3()
		{
			foreach (KeyValuePair<KeyCode, int> keyValuePair in this.dictionary_0)
			{
				KeyCode keyCode;
				int num;
				keyValuePair.Deconstruct(out keyCode, out num);
				KeyCode key = keyCode;
				int index = num;
				if (Input.GetKeyDown(key))
				{
					if (!this.CanHandleInput)
					{
						return;
					}
					GClass3619 gclass = this.dialogController;
					if (gclass != null && gclass.ExecuteLineByIndex(index))
					{
						return;
					}
				}
			}
			if (Input.GetKeyDown(KeyCode.Space) && this.CanSkipAnimation)
			{
				GClass3619 gclass2 = this.dialogController;
				if (gclass2 == null)
				{
					return;
				}
				gclass2.TrySkipAnimation();
			}
		}

		// Token: 0x0600F35D RID: 62301 RVA: 0x0021BA0A File Offset: 0x00219C0A
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600F35E RID: 62302 RVA: 0x0021BA0D File Offset: 0x00219C0D
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600F35F RID: 62303 RVA: 0x0021BA0F File Offset: 0x00219C0F
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!command.IsCommand(ECommand.ResetLookDirection) && !command.IsCommand(ECommand.DisplayTimer) && !command.IsCommand(ECommand.DisplayTimerAndExits))
			{
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600F360 RID: 62304 RVA: 0x005DF5E8 File Offset: 0x005DD7E8
		public BaseDialogScreen()
		{
		}

		// Token: 0x0400BA3C RID: 47676
		private readonly Dictionary<KeyCode, int> dictionary_0 = new Dictionary<KeyCode, int>
		{
			{
				KeyCode.Alpha1,
				0
			},
			{
				KeyCode.Alpha2,
				1
			},
			{
				KeyCode.Alpha3,
				2
			},
			{
				KeyCode.Alpha4,
				3
			},
			{
				KeyCode.Alpha5,
				4
			},
			{
				KeyCode.Alpha6,
				5
			},
			{
				KeyCode.Alpha7,
				6
			},
			{
				KeyCode.Alpha8,
				7
			},
			{
				KeyCode.Alpha9,
				8
			}
		};

		// Token: 0x0400BA3D RID: 47677
		protected GClass3619 dialogController;
	}
}
