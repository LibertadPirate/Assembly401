using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InputSystem;
using UnityEngine;

namespace EFT.UI.Gestures
{
	// Token: 0x0200206D RID: 8301
	public class GesturesDropdownPanel : UIInputNode
	{
		// Token: 0x06010247 RID: 66119 RVA: 0x00615D94 File Offset: 0x00613F94
		public void method_0()
		{
			foreach (EPhraseTrigger trigger in new EPhraseTrigger[]
			{
				EPhraseTrigger.OnWeaponReload,
				EPhraseTrigger.OnWeaponJammed,
				EPhraseTrigger.Hit,
				EPhraseTrigger.OnGrenade,
				EPhraseTrigger.OnBeingHurt,
				EPhraseTrigger.OnFight,
				EPhraseTrigger.OnEnemyDown,
				EPhraseTrigger.OnEnemyShot
			})
			{
				this.method_1(trigger);
			}
		}

		// Token: 0x06010248 RID: 66120 RVA: 0x002278C6 File Offset: 0x00225AC6
		public void Start()
		{
			this.method_0();
		}

		// Token: 0x17002AAD RID: 10925
		// (get) Token: 0x06010249 RID: 66121 RVA: 0x002278CE File Offset: 0x00225ACE
		public bool DropdownPanelActive
		{
			get
			{
				return this._dropdownObject.activeSelf;
			}
		}

		// Token: 0x0601024A RID: 66122 RVA: 0x00615DD0 File Offset: 0x00613FD0
		public void AddCommand(EPhraseTrigger trigger)
		{
			if (!this.sortedDictionary_0.ContainsKey(EPhraseTrigger.PhraseNone))
			{
				GesturesQuickPanelItem gesturesQuickPanelItem = this.method_1(trigger);
				gesturesQuickPanelItem.Show(EPhraseTrigger.PhraseNone);
				this.sortedDictionary_0.Add(EPhraseTrigger.PhraseNone, gesturesQuickPanelItem);
			}
			GesturesQuickPanelItem gesturesQuickPanelItem2 = this.method_1(trigger);
			gesturesQuickPanelItem2.Show(trigger);
			gesturesQuickPanelItem2.Deselect();
			this.sortedDictionary_0.Add(trigger, gesturesQuickPanelItem2);
			this.method_2();
		}

		// Token: 0x0601024B RID: 66123 RVA: 0x00615E30 File Offset: 0x00614030
		public GesturesQuickPanelItem method_1(EPhraseTrigger trigger)
		{
			GesturesQuickPanelItem gesturesQuickPanelItem;
			if (!this.sortedDictionary_1.TryGetValue(trigger, out gesturesQuickPanelItem))
			{
				gesturesQuickPanelItem = UnityEngine.Object.Instantiate<GesturesQuickPanelItem>(this._quickTemplate, this._container);
				this.sortedDictionary_1[trigger] = gesturesQuickPanelItem;
			}
			return gesturesQuickPanelItem;
		}

		// Token: 0x0601024C RID: 66124 RVA: 0x00615E70 File Offset: 0x00614070
		public void RemoveCommand(EPhraseTrigger trigger)
		{
			this.sortedDictionary_0[trigger].Close();
			this.sortedDictionary_0.Remove(trigger);
			if (this.sortedDictionary_0.Count == 1 && this.sortedDictionary_0.ContainsKey(EPhraseTrigger.PhraseNone))
			{
				this.RemoveCommand(EPhraseTrigger.PhraseNone);
			}
			this.method_2();
		}

		// Token: 0x0601024D RID: 66125 RVA: 0x00615EC4 File Offset: 0x006140C4
		public void ShowDropdown()
		{
			this._dropdownObject.SetActive(true);
			if (this.sortedDictionary_0.Count > 0)
			{
				foreach (KeyValuePair<EPhraseTrigger, GesturesQuickPanelItem> keyValuePair in this.sortedDictionary_0)
				{
					keyValuePair.Value.Deselect();
				}
				this.int_0 = 0;
				this.sortedDictionary_0.ElementAt(this.int_0).Value.Select();
				this.ephraseTrigger_0 = this.sortedDictionary_0.ElementAt(this.int_0).Key;
				return;
			}
			this.ephraseTrigger_0 = EPhraseTrigger.PhraseNone;
		}

		// Token: 0x0601024E RID: 66126 RVA: 0x00615F88 File Offset: 0x00614188
		public void method_2()
		{
			foreach (GesturesQuickPanelItem gesturesQuickPanelItem in this.sortedDictionary_0.Values)
			{
				gesturesQuickPanelItem.transform.SetAsLastSibling();
			}
		}

		// Token: 0x0601024F RID: 66127 RVA: 0x002278DB File Offset: 0x00225ADB
		public void CloseDropdown()
		{
			this._dropdownObject.SetActive(false);
		}

		// Token: 0x06010250 RID: 66128 RVA: 0x00615FE4 File Offset: 0x006141E4
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (this._dropdownObject.activeSelf && this.sortedDictionary_0.Count > 0)
			{
				if (command.IsCommand(ECommand.ScrollPrevious))
				{
					if (this.sortedDictionary_0.ContainsKey(this.ephraseTrigger_0))
					{
						this.sortedDictionary_0[this.ephraseTrigger_0].Deselect();
					}
					this.int_0++;
					if (this.int_0 >= this.sortedDictionary_0.Count)
					{
						this.int_0 = 0;
					}
					this.sortedDictionary_0.ElementAt(this.int_0).Value.Select();
					this.ephraseTrigger_0 = this.sortedDictionary_0.ElementAt(this.int_0).Key;
					return InputNode.ETranslateResult.Block;
				}
				if (command.IsCommand(ECommand.ScrollNext))
				{
					if (this.sortedDictionary_0.ContainsKey(this.ephraseTrigger_0))
					{
						this.sortedDictionary_0[this.ephraseTrigger_0].Deselect();
					}
					this.int_0--;
					if (this.int_0 < 0)
					{
						this.int_0 = this.sortedDictionary_0.Count - 1;
					}
					this.sortedDictionary_0.ElementAt(this.int_0).Value.Select();
					this.ephraseTrigger_0 = this.sortedDictionary_0.ElementAt(this.int_0).Key;
					return InputNode.ETranslateResult.Block;
				}
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x06010251 RID: 66129 RVA: 0x002278E9 File Offset: 0x00225AE9
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x06010252 RID: 66130 RVA: 0x002278EB File Offset: 0x00225AEB
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0400C66C RID: 50796
		[SerializeField]
		private GesturesQuickPanelItem _quickTemplate;

		// Token: 0x0400C66D RID: 50797
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400C66E RID: 50798
		[SerializeField]
		private GameObject _dropdownObject;

		// Token: 0x0400C66F RID: 50799
		private readonly SortedDictionary<EPhraseTrigger, GesturesQuickPanelItem> sortedDictionary_0 = new SortedDictionary<EPhraseTrigger, GesturesQuickPanelItem>();

		// Token: 0x0400C670 RID: 50800
		private readonly SortedDictionary<EPhraseTrigger, GesturesQuickPanelItem> sortedDictionary_1 = new SortedDictionary<EPhraseTrigger, GesturesQuickPanelItem>();

		// Token: 0x0400C671 RID: 50801
		internal EPhraseTrigger ephraseTrigger_0;

		// Token: 0x0400C672 RID: 50802
		private int int_0;
	}
}
