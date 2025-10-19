using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InputSystem;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F61 RID: 8033
	public abstract class BaseMessageWindow : DialogWindow<GClass3834>
	{
		// Token: 0x1700297D RID: 10621
		// (set) Token: 0x0600F7A8 RID: 63400 RVA: 0x0021F152 File Offset: 0x0021D352
		public TextAlignmentOptions MessageAlignment
		{
			set
			{
				this._message.alignment = value;
			}
		}

		// Token: 0x0600F7A9 RID: 63401 RVA: 0x005EDC90 File Offset: 0x005EBE90
		public GClass3834 Show(string title, string message, bool canShowCloseButton, float time = 0f)
		{
			GClass3834 result = base.Show(title, canShowCloseButton);
			this.string_2 = message;
			if (this._message != null)
			{
				this._message.text = this.string_2;
			}
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
			}
			if (time > 0f)
			{
				this.coroutine_0 = base.StartCoroutine(this.method_2(EFTDateTimeClass.Now.AddSeconds((double)time), new Action(this.Decline)));
			}
			return result;
		}

		// Token: 0x0600F7AA RID: 63402 RVA: 0x005EDD18 File Offset: 0x005EBF18
		public Task AnimateText(Color color)
		{
			BaseMessageWindow.Struct1170 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.baseMessageWindow_0 = this;
			@struct.color = color;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BaseMessageWindow.Struct1170>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F7AB RID: 63403 RVA: 0x0021F160 File Offset: 0x0021D360
		public IEnumerator method_2(DateTime endTime, [CanBeNull] Action onFinished)
		{
			BaseMessageWindow.Class3157 @class = new BaseMessageWindow.Class3157(0);
			@class.baseMessageWindow_0 = this;
			@class.endTime = endTime;
			@class.onFinished = onFinished;
			return @class;
		}

		// Token: 0x0600F7AC RID: 63404 RVA: 0x0021F17D File Offset: 0x0021D37D
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command == ECommand.ThrowItem)
			{
				return InputNode.ETranslateResult.Block;
			}
			return base.TranslateCommand(command);
		}

		// Token: 0x0600F7AD RID: 63405 RVA: 0x0021F18D File Offset: 0x0021D38D
		public BaseMessageWindow()
		{
		}

		// Token: 0x0400BDC8 RID: 48584
		private const float float_0 = 0.15f;

		// Token: 0x0400BDC9 RID: 48585
		private const int int_2 = 8;

		// Token: 0x0400BDCA RID: 48586
		[SerializeField]
		private TextMeshProUGUI _message;

		// Token: 0x0400BDCB RID: 48587
		private Coroutine coroutine_0;

		// Token: 0x0400BDCC RID: 48588
		private string string_2;
	}
}
