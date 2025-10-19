using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D9A RID: 7578
	public class CaptchaWindow : HandoverSelectItemsWindow
	{
		// Token: 0x170027F3 RID: 10227
		// (get) Token: 0x0600E80D RID: 59405 RVA: 0x00212A61 File Offset: 0x00210C61
		public override int GridWidth
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x170027F4 RID: 10228
		// (get) Token: 0x0600E80E RID: 59406 RVA: 0x00212A64 File Offset: 0x00210C64
		public override int GridHeight
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x170027F5 RID: 10229
		// (get) Token: 0x0600E80F RID: 59407 RVA: 0x00212A67 File Offset: 0x00210C67
		public override bool CanStretchHorizontally
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170027F6 RID: 10230
		// (get) Token: 0x0600E810 RID: 59408 RVA: 0x00212A6A File Offset: 0x00210C6A
		public override bool CloseOnAccept
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600E811 RID: 59409 RVA: 0x00212A6D File Offset: 0x00210C6D
		public GClass3834 Show(string title, string description, ICollection<Item> items, Profile profile, TraderControllerClass controller, Action<List<string>> acceptAction, bool canShowCloseButton)
		{
			GClass3834 result = base.Show(title, description, profile, controller, new GClass3455(EItemViewType.Captcha, this), canShowCloseButton);
			this.action_1 = acceptAction;
			this.SetAcceptActive(false);
			this.UpdateItems(items);
			return result;
		}

		// Token: 0x0600E812 RID: 59410 RVA: 0x00212A9B File Offset: 0x00210C9B
		public override bool IsSelected(Item item)
		{
			return this.ItemsList.Contains(item);
		}

		// Token: 0x0600E813 RID: 59411 RVA: 0x00212AA9 File Offset: 0x00210CA9
		public override bool IsActive(Item item, out string tooltip)
		{
			tooltip = string.Empty;
			return true;
		}

		// Token: 0x0600E814 RID: 59412 RVA: 0x00212AB3 File Offset: 0x00210CB3
		public override void Accept()
		{
			this._loader.SetActive(true);
			this.SetAcceptActive(false);
			Action<List<string>> action = this.action_1;
			if (action != null)
			{
				action(this.list_1);
			}
			base.Accept();
		}

		// Token: 0x0600E815 RID: 59413 RVA: 0x00212AE5 File Offset: 0x00210CE5
		public void InvalidAnswer()
		{
			this._loader.SetActive(false);
			base.AnimateText(Color.red).HandleExceptions();
			this.ClearSelectedList();
		}

		// Token: 0x0600E816 RID: 59414 RVA: 0x005B1DC8 File Offset: 0x005AFFC8
		public Task ValidAnswer()
		{
			CaptchaWindow.Struct1004 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.captchaWindow_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CaptchaWindow.Struct1004>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E817 RID: 59415 RVA: 0x00212B09 File Offset: 0x00210D09
		public override void UpdateItems(IEnumerable<Item> items)
		{
			this._loader.SetActive(false);
			this.list_1.Clear();
			base.UpdateItems(items);
		}

		// Token: 0x0600E818 RID: 59416 RVA: 0x00212B29 File Offset: 0x00210D29
		public override void TrySelectItemToHandover(Item item)
		{
			if (this.ItemsList.Contains(item))
			{
				this.method_4(item);
			}
			else
			{
				this.method_3(item);
			}
			this.SetAcceptActive(this.ItemsList.Count > 0);
		}

		// Token: 0x0600E819 RID: 59417 RVA: 0x00212B5D File Offset: 0x00210D5D
		public override void SetAcceptActive(bool value)
		{
			base.AcceptButton.Interactable = value;
			base.SetAcceptActive(value);
		}

		// Token: 0x0600E81A RID: 59418 RVA: 0x00212B72 File Offset: 0x00210D72
		public void method_3(Item item)
		{
			this.list_1.Add(item.TemplateId);
			this.ItemsList.Add(item);
			base.SelectView(item);
		}

		// Token: 0x0600E81B RID: 59419 RVA: 0x00212B9D File Offset: 0x00210D9D
		public void method_4(Item item)
		{
			this.list_1.Remove(item.TemplateId);
			this.ItemsList.Remove(item);
			base.DeselectView(item);
		}

		// Token: 0x0600E81C RID: 59420 RVA: 0x005B1E0C File Offset: 0x005B000C
		public override void ClearSelectedList()
		{
			for (int i = this.ItemsList.Count - 1; i >= 0; i--)
			{
				this.method_4(this.ItemsList[i]);
			}
			base.ClearSelectedList();
			this.method_5();
		}

		// Token: 0x0600E81D RID: 59421 RVA: 0x00212BCA File Offset: 0x00210DCA
		public void method_5()
		{
			if (this._scroll != null)
			{
				this._scroll.verticalNormalizedPosition = 1f;
				this._scroll.horizontalNormalizedPosition = 0f;
			}
		}

		// Token: 0x0600E81E RID: 59422 RVA: 0x00212BFA File Offset: 0x00210DFA
		public override void Close()
		{
			this.ClearSelectedList();
			base.Close();
		}

		// Token: 0x0400AFB9 RID: 44985
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400AFBA RID: 44986
		[SerializeField]
		private ScrollRect _scroll;

		// Token: 0x0400AFBB RID: 44987
		private readonly List<string> list_1 = new List<string>();

		// Token: 0x0400AFBC RID: 44988
		private Action<List<string>> action_1;
	}
}
