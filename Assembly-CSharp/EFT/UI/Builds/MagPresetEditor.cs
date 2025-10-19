using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Builds
{
	// Token: 0x020020C7 RID: 8391
	[UsedImplicitly]
	public class MagPresetEditor : UIElement
	{
		// Token: 0x17002B64 RID: 11108
		// (get) Token: 0x0601066F RID: 67183 RVA: 0x0022A8C6 File Offset: 0x00228AC6
		public IBindableEvent OnPresetUpdate
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x17002B65 RID: 11109
		// (get) Token: 0x06010670 RID: 67184 RVA: 0x0022A8CE File Offset: 0x00228ACE
		public GInterface152<string> OnCaliberSelected
		{
			get
			{
				return this.gclass1626_0;
			}
		}

		// Token: 0x17002B66 RID: 11110
		// (get) Token: 0x06010671 RID: 67185 RVA: 0x0022A8D6 File Offset: 0x00228AD6
		public MagazineBuildPresetClass Preset
		{
			get
			{
				return this.magazineBuildPresetClass;
			}
		}

		// Token: 0x17002B67 RID: 11111
		// (get) Token: 0x06010672 RID: 67186 RVA: 0x0022A8DE File Offset: 0x00228ADE
		public string PresetName
		{
			get
			{
				return this._presetNameInput.text;
			}
		}

		// Token: 0x06010673 RID: 67187 RVA: 0x0062A38C File Offset: 0x0062858C
		public void Show(MagazineBuildClass storage)
		{
			this.magazineBuildClass = storage;
			this.ienumerable_0 = this.magazineBuildClass.GetAvailableCalibers();
			this.UI.AddDisposable<CompositeDisposableClass>(this.compositeDisposableClass);
			this.UI.SubscribeEvent<string>(this._presetNameInput.onValueChanged, new UnityAction<string>(this.method_4));
			this._caliberSelector.Show(this.ienumerable_0.Select(new Func<string, string>(MagPresetEditor.smethod_0)), null);
			this.UI.SubscribeEvent<int>(this._caliberSelector.OnValueChanged, new Action<int>(this.method_6));
			AmmoPresetView[] ammoViews = this._ammoViews;
			for (int i = 0; i < ammoViews.Length; i++)
			{
				MagPresetEditor.Class3498 @class = new MagPresetEditor.Class3498();
				@class.magPresetEditor_0 = this;
				@class.ammoView = ammoViews[i];
				this.UI.SubscribeEvent<MagazineBuildPresetClass.GClass2578>(@class.ammoView.OnItemSelected, new Action<MagazineBuildPresetClass.GClass2578>(@class.method_0));
				this.UI.SubscribeEvent(@class.ammoView.OnMoveUp, new Action(@class.method_1));
				this.UI.SubscribeEvent(@class.ammoView.OnMoveDown, new Action(@class.method_2));
				this.UI.SubscribeEvent<MagazineBuildPresetClass.GClass2578>(@class.ammoView.OnCountChanged, new Action<MagazineBuildPresetClass.GClass2578>(this.method_14));
			}
			base.ShowGameObject();
		}

		// Token: 0x06010674 RID: 67188 RVA: 0x0062A4EC File Offset: 0x006286EC
		public void SetPreset(MagazineBuildPresetClass preset)
		{
			this.compositeDisposableClass.Dispose();
			this.magazineBuildPresetClass = preset.Clone(null);
			this.method_12();
			this._caliberSelector.SetLabelText(MagPresetEditor.smethod_0(this.magazineBuildPresetClass.Caliber));
			this.magazineBuildPresetClass.OnCaliberChanged += this.method_11;
			this.magazineBuildPresetClass.OnItemChanged += this.method_10;
			this.magazineBuildPresetClass.OnNameChanged += this.method_12;
			this.magazineBuildPresetClass.OnCompositionChanged += this.method_8;
			this.compositeDisposableClass.AddDisposable(new Action(this.method_15));
			this.method_8();
			this.method_5();
		}

		// Token: 0x06010675 RID: 67189 RVA: 0x0022A8EB File Offset: 0x00228AEB
		public void SetFilters(ItemFilter[] filters)
		{
			this.itemFilter_0 = filters;
		}

		// Token: 0x06010676 RID: 67190 RVA: 0x0022A8F4 File Offset: 0x00228AF4
		public void method_0()
		{
			this.method_5();
		}

		// Token: 0x06010677 RID: 67191 RVA: 0x0062A5BC File Offset: 0x006287BC
		public void method_1(AmmoPresetView view)
		{
			int num = this._ammoViews.IndexOf(view);
			if (num == 5 - this.magazineBuildPresetClass.TopCount - 1)
			{
				MagazineBuildPresetClass magazineBuildPresetClass = this.magazineBuildPresetClass;
				int num2 = magazineBuildPresetClass.TopCount + 1;
				magazineBuildPresetClass.TopCount = num2;
				return;
			}
			if (num == this.magazineBuildPresetClass.BottomCount - 1)
			{
				MagazineBuildPresetClass magazineBuildPresetClass2 = this.magazineBuildPresetClass;
				int num2 = magazineBuildPresetClass2.BottomCount - 1;
				magazineBuildPresetClass2.BottomCount = num2;
				return;
			}
			if (num < 4)
			{
				this.method_3(num, num + 1);
			}
		}

		// Token: 0x06010678 RID: 67192 RVA: 0x0062A634 File Offset: 0x00628834
		public void method_2(AmmoPresetView view)
		{
			int num = this._ammoViews.IndexOf(view);
			if (num == 5 - this.magazineBuildPresetClass.TopCount)
			{
				MagazineBuildPresetClass magazineBuildPresetClass = this.magazineBuildPresetClass;
				int num2 = magazineBuildPresetClass.TopCount - 1;
				magazineBuildPresetClass.TopCount = num2;
				return;
			}
			if (num == this.magazineBuildPresetClass.BottomCount)
			{
				MagazineBuildPresetClass magazineBuildPresetClass2 = this.magazineBuildPresetClass;
				int num2 = magazineBuildPresetClass2.BottomCount + 1;
				magazineBuildPresetClass2.BottomCount = num2;
				return;
			}
			if (num > 0)
			{
				this.method_3(num, num - 1);
			}
		}

		// Token: 0x06010679 RID: 67193 RVA: 0x0062A6A8 File Offset: 0x006288A8
		public void method_3(int index1, int index2)
		{
			MagazineBuildPresetClass.GClass2578 gclass = this.magazineBuildPresetClass.Items[index1];
			MagazineBuildPresetClass.GClass2578 gclass2 = this.magazineBuildPresetClass.Items[index2];
			if (gclass != null)
			{
				this.magazineBuildPresetClass.SetItem(this.magazineBuildClass.GetAmmoTemplate(gclass.TemplateId), gclass.Count, index2);
			}
			else
			{
				this.magazineBuildPresetClass.RemoveItem(index2);
			}
			if (gclass2 != null)
			{
				this.magazineBuildPresetClass.SetItem(this.magazineBuildClass.GetAmmoTemplate(gclass2.TemplateId), gclass2.Count, index1);
				return;
			}
			this.magazineBuildPresetClass.RemoveItem(index1);
		}

		// Token: 0x0601067A RID: 67194 RVA: 0x0022A8FC File Offset: 0x00228AFC
		public void method_4(string newName)
		{
			if (newName == this.magazineBuildPresetClass.Name)
			{
				return;
			}
			this.magazineBuildPresetClass.SetName(newName, false);
			this.method_5();
		}

		// Token: 0x0601067B RID: 67195 RVA: 0x0022A926 File Offset: 0x00228B26
		public void method_5()
		{
			this.bindableEvent_0.Invoke();
		}

		// Token: 0x0601067C RID: 67196 RVA: 0x0062A740 File Offset: 0x00628940
		public void method_6(int caliberIndex)
		{
			string text = (caliberIndex >= 0) ? this.ienumerable_0.ElementAt(caliberIndex) : null;
			this.method_11();
			if (this.magazineBuildPresetClass.Caliber != text)
			{
				this.gclass1626_0.Invoke(text);
			}
		}

		// Token: 0x0601067D RID: 67197 RVA: 0x0022A933 File Offset: 0x00228B33
		public void SetNewCaliber(string caliber)
		{
			if (this.magazineBuildPresetClass.Caliber == caliber)
			{
				return;
			}
			this.magazineBuildPresetClass.TopCount = 1;
			this.magazineBuildPresetClass.BottomCount = 1;
			this.magazineBuildPresetClass.SetCaliber(caliber);
			this.method_9();
		}

		// Token: 0x0601067E RID: 67198 RVA: 0x0062A788 File Offset: 0x00628988
		public void method_7(AmmoPresetView view, MagazineBuildPresetClass.GClass2578 presetItem)
		{
			int index = this._ammoViews.IndexOf(view);
			if (presetItem == null)
			{
				this.magazineBuildPresetClass.RemoveItem(index);
				this.method_9();
				return;
			}
			AmmoTemplate ammoTemplate = this.magazineBuildClass.GetAmmoTemplate(presetItem.TemplateId);
			string caliber = ammoTemplate.Caliber;
			this.magazineBuildPresetClass.SetCaliber(caliber);
			this.magazineBuildPresetClass.SetItem(ammoTemplate, presetItem.Count, index);
			this.method_9();
		}

		// Token: 0x0601067F RID: 67199 RVA: 0x0062A7F8 File Offset: 0x006289F8
		public void method_8()
		{
			this.method_16(0, this.magazineBuildPresetClass.BottomCount, this._bottomGroup);
			this.method_16(this.magazineBuildPresetClass.BottomCount, this.magazineBuildPresetClass.Items.Count - this.magazineBuildPresetClass.TopCount, this._loopGroup);
			this.method_16(this.magazineBuildPresetClass.Items.Count - this.magazineBuildPresetClass.TopCount, this.magazineBuildPresetClass.Items.Count, this._topGroup);
			this.method_9();
			this.method_5();
		}

		// Token: 0x06010680 RID: 67200 RVA: 0x0062A894 File Offset: 0x00628A94
		public void method_9()
		{
			bool flag = this.magazineBuildPresetClass.Loop.All(new Func<MagazineBuildPresetClass.GClass2578, bool>(MagPresetEditor.Class3497.class3497_0.method_0));
			this._loopGroup.Blocker.SetActive(flag);
			this._loopTooltip.SetMessageText(flag ? "UI/MagPreset/EmptyLoop" : "UI/MagPreset/LoopAmmo", false);
		}

		// Token: 0x06010681 RID: 67201 RVA: 0x0022A973 File Offset: 0x00228B73
		public void method_10(int itemIndex)
		{
			this._ammoViews[itemIndex].Show(this.magazineBuildPresetClass, itemIndex, this.magazineBuildClass, this.method_13());
			this.method_5();
		}

		// Token: 0x06010682 RID: 67202 RVA: 0x0022A99B File Offset: 0x00228B9B
		public void method_11()
		{
			this._caliberSelector.SetLabelText(MagPresetEditor.smethod_0(this.magazineBuildPresetClass.Caliber));
		}

		// Token: 0x06010683 RID: 67203 RVA: 0x0062A900 File Offset: 0x00628B00
		public void method_12()
		{
			if (this._presetNameInput.text != this.magazineBuildPresetClass.Name)
			{
				this._presetNameInput.text = this.magazineBuildPresetClass.Name;
			}
			this._presetNameCanvasGroup.alpha = ((this._presetNameInput.text == this.magazineBuildClass.GetDefaultPresetName()) ? 0.25f : 1f);
		}

		// Token: 0x06010684 RID: 67204 RVA: 0x0022A9B8 File Offset: 0x00228BB8
		public IEnumerable<Item> method_13()
		{
			MagPresetEditor.Class3499 @class = new MagPresetEditor.Class3499(-2);
			@class.magPresetEditor_0 = this;
			return @class;
		}

		// Token: 0x06010685 RID: 67205 RVA: 0x0022A9C8 File Offset: 0x00228BC8
		public static string smethod_0(string caliber)
		{
			if (!caliber.IsNullOrEmpty())
			{
				return MagazineBuildClass.GetCaliberName(caliber);
			}
			return "MagPreset/CaliberNotSelected".Localized(null);
		}

		// Token: 0x06010686 RID: 67206 RVA: 0x0022A9E4 File Offset: 0x00228BE4
		public override void Close()
		{
			base.Close();
			this.magazineBuildPresetClass = null;
		}

		// Token: 0x06010688 RID: 67208 RVA: 0x0022AA1C File Offset: 0x00228C1C
		[CompilerGenerated]
		public void method_14(MagazineBuildPresetClass.GClass2578 presetItem)
		{
			this.method_0();
		}

		// Token: 0x06010689 RID: 67209 RVA: 0x0062A974 File Offset: 0x00628B74
		[CompilerGenerated]
		public void method_15()
		{
			this.magazineBuildPresetClass.OnCaliberChanged -= this.method_11;
			this.magazineBuildPresetClass.OnItemChanged -= this.method_10;
			this.magazineBuildPresetClass.OnNameChanged -= this.method_12;
			this.magazineBuildPresetClass.OnCompositionChanged -= this.method_8;
		}

		// Token: 0x0601068A RID: 67210 RVA: 0x0062A9E0 File Offset: 0x00628BE0
		[CompilerGenerated]
		public void method_16(int fromIndex, int toIndex, MagPresetsWindow.CompositionGroup group)
		{
			bool flag = fromIndex < toIndex;
			group.View.SetActive(flag);
			group.Blocker.SetActive(!flag);
			for (int i = fromIndex; i < toIndex; i++)
			{
				AmmoPresetView ammoPresetView = this._ammoViews[i];
				ammoPresetView.transform.SetParent(group.Container);
				ammoPresetView.transform.SetAsFirstSibling();
				ammoPresetView.Show(this.magazineBuildPresetClass, i, this.magazineBuildClass, this.method_13());
			}
		}

		// Token: 0x0400CA25 RID: 51749
		private const string string_0 = "MagPreset/CaliberNotSelected";

		// Token: 0x0400CA26 RID: 51750
		private const string string_1 = "UI/MagPreset/EmptyLoop";

		// Token: 0x0400CA27 RID: 51751
		private const string string_2 = "UI/MagPreset/LoopAmmo";

		// Token: 0x0400CA28 RID: 51752
		private readonly BindableEvent bindableEvent_0 = new BindableEvent();

		// Token: 0x0400CA29 RID: 51753
		private readonly OnEventClass<string> gclass1626_0 = new OnEventClass<string>();

		// Token: 0x0400CA2A RID: 51754
		[SerializeField]
		private TMP_InputField _presetNameInput;

		// Token: 0x0400CA2B RID: 51755
		[SerializeField]
		private CanvasGroup _presetNameCanvasGroup;

		// Token: 0x0400CA2C RID: 51756
		[SerializeField]
		private BaseDropDownBox _caliberSelector;

		// Token: 0x0400CA2D RID: 51757
		[SerializeField]
		private HoverTooltipArea _loopTooltip;

		// Token: 0x0400CA2E RID: 51758
		[SerializeField]
		private AmmoPresetView[] _ammoViews;

		// Token: 0x0400CA2F RID: 51759
		[SerializeField]
		private MagPresetsWindow.CompositionGroup _topGroup;

		// Token: 0x0400CA30 RID: 51760
		[SerializeField]
		private MagPresetsWindow.CompositionGroup _loopGroup;

		// Token: 0x0400CA31 RID: 51761
		[SerializeField]
		private MagPresetsWindow.CompositionGroup _bottomGroup;

		// Token: 0x0400CA32 RID: 51762
		private MagazineBuildClass magazineBuildClass;

		// Token: 0x0400CA33 RID: 51763
		private MagazineBuildPresetClass magazineBuildPresetClass;

		// Token: 0x0400CA34 RID: 51764
		private ItemFilter[] itemFilter_0;

		// Token: 0x0400CA35 RID: 51765
		private IEnumerable<string> ienumerable_0;

		// Token: 0x0400CA36 RID: 51766
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0200383C RID: 14396
		[CompilerGenerated]
		[Serializable]
		public class Class3497
		{
			// Token: 0x06015741 RID: 87873 RVA: 0x00261764 File Offset: 0x0025F964
			public bool method_0(MagazineBuildPresetClass.GClass2578 item)
			{
				return item == null;
			}

			// Token: 0x0401234E RID: 74574
			public static readonly MagPresetEditor.Class3497 class3497_0 = new MagPresetEditor.Class3497();

			// Token: 0x0401234F RID: 74575
			public static Func<MagazineBuildPresetClass.GClass2578, bool> func_0;
		}

		// Token: 0x0200383D RID: 14397
		[CompilerGenerated]
		public class Class3498
		{
			// Token: 0x06015743 RID: 87875 RVA: 0x00261772 File Offset: 0x0025F972
			public void method_0(MagazineBuildPresetClass.GClass2578 presetItem)
			{
				this.magPresetEditor_0.method_7(this.ammoView, presetItem);
			}

			// Token: 0x06015744 RID: 87876 RVA: 0x00261786 File Offset: 0x0025F986
			public void method_1()
			{
				this.magPresetEditor_0.method_1(this.ammoView);
			}

			// Token: 0x06015745 RID: 87877 RVA: 0x00261799 File Offset: 0x0025F999
			public void method_2()
			{
				this.magPresetEditor_0.method_2(this.ammoView);
			}

			// Token: 0x04012350 RID: 74576
			public AmmoPresetView ammoView;

			// Token: 0x04012351 RID: 74577
			public MagPresetEditor magPresetEditor_0;
		}
	}
}
