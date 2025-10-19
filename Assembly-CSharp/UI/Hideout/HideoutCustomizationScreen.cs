using System;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI.Hideout
{
	// Token: 0x020009DA RID: 2522
	public class HideoutCustomizationScreen : UIScreen
	{
		// Token: 0x06005290 RID: 21136 RVA: 0x003D532C File Offset: 0x003D352C
		public void Init(GClass2421 customizationController)
		{
			this.gclass2421_0 = customizationController;
			this._wallButton.Init(new HideoutCustomizationScreen.Class3063(this, EHideoutCustomizationType.Wall));
			this._floorButton.Init(new HideoutCustomizationScreen.Class3063(this, EHideoutCustomizationType.Floor));
			this._ceilingButton.Init(new HideoutCustomizationScreen.Class3063(this, EHideoutCustomizationType.Ceiling));
			this._shootingRangeTargetsButton.Init(new HideoutCustomizationScreen.Class3063(this, EHideoutCustomizationType.ShootingRangeMark));
			this._postersButton.Init(new HideoutCustomizationScreen.Class3063(this, EHideoutCustomizationType.PosterSlot));
			this._itemsButton.Init(new HideoutCustomizationScreen.Class3063(this, EHideoutCustomizationType.StatuetteSlot));
		}

		// Token: 0x06005291 RID: 21137 RVA: 0x003D53AC File Offset: 0x003D35AC
		public void Show(Action closeAction = null)
		{
			this.action_0 = closeAction;
			this.gclass2421_0.TestOffersConditions();
			this.gclass2421_0.LoadAllBundles(new Action(this.method_3)).HandleExceptions();
			this._closeButton.onClick.AddListener(new UnityAction(this.Close));
			this.UI.AddDisposable(new Action(this._closeButton.onClick.RemoveAllListeners));
			this.ShowGameObject(false);
			HideoutCustomizationItemModelSpawnPoint spawnPoint = this.gclass2421_0.GetSpawnPoint("Wall");
			if (spawnPoint != null)
			{
				this.method_5(spawnPoint);
			}
		}

		// Token: 0x06005292 RID: 21138 RVA: 0x003D5450 File Offset: 0x003D3650
		public void method_2(EHideoutCustomizationType customizationType)
		{
			this._simpleOptionPanel.Close();
			this._optionWithSlotsPanel.Close();
			if (customizationType <= EHideoutCustomizationType.ShootingRangeMark)
			{
				this._simpleOptionPanel.Show(customizationType, this.gclass2421_0.GetSelectedCustomizationItemId(customizationType).Value, this.gclass2421_0.GetGlobalOffers(customizationType), this.gclass2421_0.Icons, this.gclass2421_0.AvailableCustomizations, new Action<HideoutCustomizationOffer>(this.method_4));
				return;
			}
			if (customizationType - EHideoutCustomizationType.PosterSlot > 1)
			{
				throw new ArgumentOutOfRangeException("customizationType", customizationType, null);
			}
			this._optionWithSlotsPanel.Show(customizationType, this.gclass2421_0, new Action<HideoutCustomizationOffer>(this.method_4));
		}

		// Token: 0x06005293 RID: 21139 RVA: 0x003D54FC File Offset: 0x003D36FC
		public void method_3()
		{
			this.gclass3808_0 = new GClass3808(new Tab[]
			{
				this._wallButton,
				this._floorButton,
				this._ceilingButton,
				this._shootingRangeTargetsButton,
				this._postersButton,
				this._itemsButton
			}, this._wallButton, false);
			this.gclass3808_0.Show(this._wallButton, true);
		}

		// Token: 0x06005294 RID: 21140 RVA: 0x003D556C File Offset: 0x003D376C
		public void method_4(HideoutCustomizationOffer offer)
		{
			HideoutCustomizationSlotOffer hideoutCustomizationSlotOffer = offer as HideoutCustomizationSlotOffer;
			string id = (hideoutCustomizationSlotOffer != null) ? hideoutCustomizationSlotOffer.SlotId : offer.Type.ToString();
			HideoutCustomizationItemModelSpawnPoint spawnPoint = this.gclass2421_0.GetSpawnPoint(id);
			if (spawnPoint != null)
			{
				this.method_5(spawnPoint);
			}
			this.gclass2421_0.InstallCustomization(offer);
		}

		// Token: 0x06005295 RID: 21141 RVA: 0x001AF0F8 File Offset: 0x001AD2F8
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command == ECommand.Escape)
			{
				this.Close();
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x06005296 RID: 21142 RVA: 0x003D55C8 File Offset: 0x003D37C8
		public void method_5(HideoutCustomizationItemModelSpawnPoint customizationItemModelSpawnPoint)
		{
			if (this.hideoutCustomizationItemModelSpawnPoint_0)
			{
				this.hideoutCustomizationItemModelSpawnPoint_0.FocusCamera(false);
			}
			this.hideoutCustomizationItemModelSpawnPoint_0 = (customizationItemModelSpawnPoint ? customizationItemModelSpawnPoint : null);
			if (this.hideoutCustomizationItemModelSpawnPoint_0)
			{
				this.hideoutCustomizationItemModelSpawnPoint_0.FocusCamera(true);
			}
		}

		// Token: 0x06005297 RID: 21143 RVA: 0x003D561C File Offset: 0x003D381C
		public override void Close()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this._simpleOptionPanel.Close();
			this._optionWithSlotsPanel.Close();
			this.gclass3808_0.Close();
			this.gclass2421_0.Clear().HandleExceptions();
			this.method_5(null);
			base.Close();
		}

		// Token: 0x040048FF RID: 18687
		private const string string_0 = "Wall";

		// Token: 0x04004900 RID: 18688
		[SerializeField]
		private Tab _wallButton;

		// Token: 0x04004901 RID: 18689
		[SerializeField]
		private Tab _floorButton;

		// Token: 0x04004902 RID: 18690
		[SerializeField]
		private Tab _ceilingButton;

		// Token: 0x04004903 RID: 18691
		[SerializeField]
		private Tab _lightButton;

		// Token: 0x04004904 RID: 18692
		[SerializeField]
		private Tab _shootingRangeTargetsButton;

		// Token: 0x04004905 RID: 18693
		[SerializeField]
		private Tab _postersButton;

		// Token: 0x04004906 RID: 18694
		[SerializeField]
		private Tab _itemsButton;

		// Token: 0x04004907 RID: 18695
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04004908 RID: 18696
		[SerializeField]
		private HideoutCustomizationOptionsWithSlotsPanel _optionWithSlotsPanel;

		// Token: 0x04004909 RID: 18697
		[SerializeField]
		private HideoutCustomizationSimpleOptionsPanel _simpleOptionPanel;

		// Token: 0x0400490A RID: 18698
		private GClass2421 gclass2421_0;

		// Token: 0x0400490B RID: 18699
		private HideoutCustomizationItemModelSpawnPoint hideoutCustomizationItemModelSpawnPoint_0;

		// Token: 0x0400490C RID: 18700
		private GClass3808 gclass3808_0;

		// Token: 0x0400490D RID: 18701
		private Action action_0;

		// Token: 0x0200262D RID: 9773
		public class Class3063 : GClass3799
		{
			// Token: 0x060118DF RID: 71903 RVA: 0x00236AAA File Offset: 0x00234CAA
			public Class3063(HideoutCustomizationScreen screen, EHideoutCustomizationType customizationType)
			{
				this.HideoutCustomizationScreen_0 = screen;
				this.EhideoutCustomizationType_0 = customizationType;
			}

			// Token: 0x060118E0 RID: 71904 RVA: 0x00236AC0 File Offset: 0x00234CC0
			public override void Show()
			{
				this.HideoutCustomizationScreen_0.method_2(this.EhideoutCustomizationType_0);
			}

			// Token: 0x0400DF9A RID: 57242
			[NonSerialized]
			public HideoutCustomizationScreen HideoutCustomizationScreen_0;

			// Token: 0x0400DF9B RID: 57243
			[NonSerialized]
			public EHideoutCustomizationType EhideoutCustomizationType_0;
		}
	}
}
