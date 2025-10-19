using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F66 RID: 8038
	public abstract class DialogWindow<TContext> : Window<TContext> where TContext : GClass3834, new()
	{
		// Token: 0x17002983 RID: 10627
		// (get) Token: 0x0600F7C5 RID: 63429 RVA: 0x0021F2A7 File Offset: 0x0021D4A7
		public virtual bool CloseOnAccept
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002984 RID: 10628
		// (get) Token: 0x0600F7C6 RID: 63430 RVA: 0x0021F2AA File Offset: 0x0021D4AA
		public override bool ShowOnTop
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002985 RID: 10629
		// (get) Token: 0x0600F7C7 RID: 63431 RVA: 0x0021F2AD File Offset: 0x0021D4AD
		public DefaultUIButton AcceptButton
		{
			get
			{
				return this._acceptButton;
			}
		}

		// Token: 0x17002986 RID: 10630
		// (get) Token: 0x0600F7C8 RID: 63432 RVA: 0x0021F2B5 File Offset: 0x0021D4B5
		public virtual bool ShowInCenter
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600F7C9 RID: 63433 RVA: 0x005EDFAC File Offset: 0x005EC1AC
		public TContext Show(string title, bool showCloseButton)
		{
			DialogWindow<TContext>.Class3158 @class = new DialogWindow<TContext>.Class3158();
			@class.dialogWindow_0 = this;
			@class.windowContext = base.Show();
			@class.windowContext.OnCloseSilent += this.CloseSilent;
			@class.windowContext.OnAccept += this.Accept;
			@class.windowContext.OnDecline += this.Decline;
			this.UI.AddDisposable(new Action(@class.method_0));
			if (!string.IsNullOrEmpty(title))
			{
				base.Caption.text = title;
			}
			if (base.CloseButton != null)
			{
				base.CloseButton.gameObject.SetActive(showCloseButton);
			}
			if (this._cancelButton != null)
			{
				this._cancelButton.gameObject.SetActive(showCloseButton);
			}
			if (this._acceptButton != null)
			{
				if (showCloseButton)
				{
					this._acceptButton.SetHeaderText(this.string_1, this.int_1);
				}
				else
				{
					this._acceptButton.SetHeaderText("OK", 24);
				}
			}
			if (this.ShowInCenter)
			{
				base.WindowTransform.SetInCenter();
				this.WaitOneFrame(new Action(@class.method_1));
			}
			return base.WindowContext;
		}

		// Token: 0x0600F7CA RID: 63434 RVA: 0x005EE0FC File Offset: 0x005EC2FC
		public override void Awake()
		{
			base.Awake();
			if (this._acceptButton != null)
			{
				this.string_1 = this._acceptButton.HeaderText;
				this.int_1 = this._acceptButton.HeaderSize;
				this._acceptButton.OnClick.AddListener(new UnityAction(this.Accept));
			}
			if (this._cancelButton != null)
			{
				this._cancelButton.OnClick.AddListener(new UnityAction(this.Decline));
			}
		}

		// Token: 0x0600F7CB RID: 63435 RVA: 0x0021F2B8 File Offset: 0x0021D4B8
		public virtual void Update()
		{
			if (!this.bool_0 || this._acceptButton == null)
			{
				return;
			}
			if (Input.GetKeyDown(KeyCode.Y))
			{
				this.Accept();
				return;
			}
			if (Input.GetKeyDown(KeyCode.N))
			{
				this.Decline();
			}
		}

		// Token: 0x0600F7CC RID: 63436 RVA: 0x0021F2F0 File Offset: 0x0021D4F0
		public virtual void SetAcceptActive(bool value)
		{
			if (this._acceptButton == null)
			{
				return;
			}
			this.bool_0 = value;
			this._acceptButton.Interactable = this.bool_0;
		}

		// Token: 0x0600F7CD RID: 63437 RVA: 0x005EE188 File Offset: 0x005EC388
		public virtual void Accept()
		{
			if (this.CloseOnAccept)
			{
				this.Close(ECloseState.Accept);
				return;
			}
			base.WindowContext.OnAccept -= this.Accept;
			base.WindowContext.Accept();
			base.WindowContext.OnAccept += this.Accept;
		}

		// Token: 0x0600F7CE RID: 63438 RVA: 0x0021F319 File Offset: 0x0021D519
		public virtual void Decline()
		{
			this.Close(ECloseState.Decline);
		}

		// Token: 0x0600F7CF RID: 63439 RVA: 0x0021F322 File Offset: 0x0021D522
		public void CloseSilent()
		{
			this.Close(ECloseState.Silent);
		}

		// Token: 0x0600F7D0 RID: 63440 RVA: 0x005EE1F0 File Offset: 0x005EC3F0
		public void Close(ECloseState state)
		{
			if (!this.Open)
			{
				return;
			}
			TContext windowContext = base.WindowContext;
			this.Open = false;
			this.Close();
			switch (state)
			{
			case ECloseState.Accept:
				windowContext.AcceptAndClose();
				return;
			case ECloseState.Decline:
				windowContext.Decline();
				return;
			case ECloseState.Silent:
				windowContext.CloseSilent();
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600F7D1 RID: 63441 RVA: 0x0021F32B File Offset: 0x0021D52B
		public override void Close()
		{
			if (this.Open)
			{
				this.Decline();
				return;
			}
			base.Close();
		}

		// Token: 0x0600F7D2 RID: 63442 RVA: 0x0021F342 File Offset: 0x0021D542
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command == ECommand.Escape)
			{
				this.Decline();
				return InputNode.ETranslateResult.Block;
			}
			if (command != ECommand.Enter)
			{
				return InputNode.GetDefaultBlockResult(command);
			}
			this.Accept();
			return InputNode.ETranslateResult.Block;
		}

		// Token: 0x0600F7D3 RID: 63443 RVA: 0x0021F364 File Offset: 0x0021D564
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600F7D4 RID: 63444 RVA: 0x0021F366 File Offset: 0x0021D566
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600F7D5 RID: 63445 RVA: 0x0021F369 File Offset: 0x0021D569
		public DialogWindow()
		{
		}

		// Token: 0x0400BDDA RID: 48602
		private const int int_0 = 24;

		// Token: 0x0400BDDB RID: 48603
		private const string string_0 = "OK";

		// Token: 0x0400BDDC RID: 48604
		[SerializeField]
		protected DefaultUIButton _acceptButton;

		// Token: 0x0400BDDD RID: 48605
		[SerializeField]
		private DefaultUIButton _cancelButton;

		// Token: 0x0400BDDE RID: 48606
		private string string_1;

		// Token: 0x0400BDDF RID: 48607
		private int int_1;

		// Token: 0x0400BDE0 RID: 48608
		private bool bool_0 = true;

		// Token: 0x0200366D RID: 13933
		[CompilerGenerated]
		public class Class3158
		{
			// Token: 0x06015143 RID: 86339 RVA: 0x0070A8A8 File Offset: 0x00708AA8
			public void method_0()
			{
				this.windowContext.OnCloseSilent -= this.dialogWindow_0.CloseSilent;
				this.windowContext.OnAccept -= this.dialogWindow_0.Accept;
				this.windowContext.OnDecline -= this.dialogWindow_0.Decline;
			}

			// Token: 0x06015144 RID: 86340 RVA: 0x0025D071 File Offset: 0x0025B271
			public void method_1()
			{
				this.dialogWindow_0.WindowTransform.SetInCenter();
			}

			// Token: 0x04011D50 RID: 73040
			public T windowContext;

			// Token: 0x04011D51 RID: 73041
			public DialogWindow<T> dialogWindow_0;
		}
	}
}
