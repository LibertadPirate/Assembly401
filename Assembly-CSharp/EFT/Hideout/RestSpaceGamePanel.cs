using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.Hideout
{
	// Token: 0x0200145B RID: 5211
	[UsedImplicitly]
	public class RestSpaceGamePanel : UIElement
	{
		// Token: 0x1700191A RID: 6426
		// (get) Token: 0x0600A6E9 RID: 42729 RVA: 0x001E6D74 File Offset: 0x001E4F74
		public HideoutClass HideoutClass
		{
			get
			{
				return Singleton<HideoutClass>.Instance;
			}
		}

		// Token: 0x0600A6EA RID: 42730 RVA: 0x004F52BC File Offset: 0x004F34BC
		public void Show(InventoryController inventoryController, AreaData areaData, ISession session)
		{
			this.areaData_0 = areaData;
			GClass2447 areaBehaviour = areaData.Template.AreaBehaviour;
			RestSpaceBehaviour restSpaceBehaviour = areaBehaviour as RestSpaceBehaviour;
			if (restSpaceBehaviour == null)
			{
				Debug.LogError("AreaBehaviour should be RestSpaceBehaviour, but it's " + ((areaBehaviour != null) ? areaBehaviour.GetType().Name : null));
				return;
			}
			this.restSpaceBehaviour_0 = restSpaceBehaviour;
			if (this.restSpaceBehaviour_0.Slots.NumberOfSlots == 0)
			{
				this.Close();
				return;
			}
			this.restSpaceBehaviour_0.OnItemInSlotChanged += this.method_3;
			this.restSpaceBehaviour_0.OnGameDiscInserted += this.method_4;
			this.restSpaceBehaviour_0.OnGameDiscRemoved += this.method_5;
			this.restSpaceBehaviour_0.OnEnergyStatusChanged += this.method_6;
			if (this._header && !this._header.activeSelf)
			{
				this._header.SetActive(true);
			}
			this.method_0();
			this.UI.SubscribeEvent(this._playButton.OnClick, new UnityAction(this.method_7));
			this.method_8();
			base.ShowGameObject();
		}

		// Token: 0x0600A6EB RID: 42731 RVA: 0x004F53E0 File Offset: 0x004F35E0
		public void method_0()
		{
			if (this._gameDiscSlotTemplate && this)
			{
				Item currentSelectedItem = null;
				if (this.restSpaceBehaviour_0.UsingItems.Length != 0)
				{
					currentSelectedItem = this.restSpaceBehaviour_0.UsingItems[0];
				}
				this.itemSelectionCell_0 = UnityEngine.Object.Instantiate<ItemSelectionCell>(this._gameDiscSlotTemplate, this._gameDiscSlotContainer);
				this.itemSelectionCell_0.Show(currentSelectedItem, new Func<Item, bool>(this.method_1), new Action<Item>(this.method_2), this.restSpaceBehaviour_0.Slots.Filters);
				this.item_0 = currentSelectedItem;
				this.UI.AddDisposable(new Action(this.method_9));
				this.restSpaceBehaviour_0.SetSelectionCell(this.itemSelectionCell_0);
				return;
			}
		}

		// Token: 0x0600A6EC RID: 42732 RVA: 0x004F54A4 File Offset: 0x004F36A4
		public bool method_1(Item item)
		{
			if (item == null)
			{
				return true;
			}
			if (!this.restSpaceBehaviour_0.CanAcceptGameDisc(item))
			{
				return false;
			}
			if (this.item_0 == null)
			{
				return true;
			}
			if (!this.HideoutClass.TakeItemsFromAreaSlot(this.areaData_0.Template.Type, 0, this.item_0.TemplateId, null))
			{
				Debug.LogError("[RestSpace] Failed to take existing disc from slot: " + this.item_0.LocalizedName());
				this.itemSelectionCell_0.SetItem(this.item_0);
				return false;
			}
			return true;
		}

		// Token: 0x0600A6ED RID: 42733 RVA: 0x004F5528 File Offset: 0x004F3728
		public void method_2(Item selectedGameDisc)
		{
			if (selectedGameDisc != null)
			{
				this.HideoutClass.PutItemInAreaSlot(this.areaData_0.Template.Type, 0, selectedGameDisc, 1);
			}
			this.item_0 = selectedGameDisc;
			Item[] installedSupplies = new Item[]
			{
				this.item_0
			};
			this.restSpaceBehaviour_0.InstallConsumableItems(installedSupplies);
		}

		// Token: 0x0600A6EE RID: 42734 RVA: 0x004F557C File Offset: 0x004F377C
		public void method_3(Item gameDisc, int index)
		{
			if (index != 0)
			{
				Debug.LogError(string.Format("Unexpected index for game disc: {0}", index));
				return;
			}
			this.item_0 = gameDisc;
			if (this.itemSelectionCell_0)
			{
				this.itemSelectionCell_0.SetItem(gameDisc);
			}
			this.method_8();
		}

		// Token: 0x0600A6EF RID: 42735 RVA: 0x001E6D7B File Offset: 0x001E4F7B
		public void method_4(Item gameDisc)
		{
			this.method_8();
			this.restSpaceBehaviour_0.PlaySound(EAreaActivityType.ItemInstall);
		}

		// Token: 0x0600A6F0 RID: 42736 RVA: 0x001E6D90 File Offset: 0x001E4F90
		public void method_5(Item gameDisc)
		{
			this.method_8();
			this.restSpaceBehaviour_0.PlaySound(EAreaActivityType.Disabled);
		}

		// Token: 0x0600A6F1 RID: 42737 RVA: 0x001E6DA5 File Offset: 0x001E4FA5
		public void method_6(bool isEnergyOn)
		{
			this.method_8();
			Debug.Log(string.Format("[RestSpaceGamePanel] Energy status changed: {0}", isEnergyOn));
		}

		// Token: 0x0600A6F2 RID: 42738 RVA: 0x004F55C8 File Offset: 0x004F37C8
		public void method_7()
		{
			if (this.restSpaceBehaviour_0.CanPlayGame)
			{
				Debug.Log("Play button clicked - starting game");
				this.restSpaceBehaviour_0.StartGame();
				return;
			}
			Debug.LogWarning((!this.restSpaceBehaviour_0.HasGameDiscInserted) ? "Cannot play - no game disc inserted" : "Cannot play - generator is not working");
		}

		// Token: 0x0600A6F3 RID: 42739 RVA: 0x004F5618 File Offset: 0x004F3818
		public void method_8()
		{
			bool hasGameDiscInserted = this.restSpaceBehaviour_0.HasGameDiscInserted;
			bool canPlayGame = this.restSpaceBehaviour_0.CanPlayGame;
			EnergyControllerClass energyController = this.HideoutClass.EnergyController;
			bool flag = energyController != null && energyController.IsEnergyGenerationOn;
			if (this._playButton)
			{
				this._playButton.Interactable = canPlayGame;
				if (!flag)
				{
					this._playButton.SetDisabledTooltip("RestSpace/NoFuel".Localized(null), false);
					return;
				}
				if (!hasGameDiscInserted)
				{
					this._playButton.SetDisabledTooltip("RestSpace/NoDisc".Localized(null), false);
					return;
				}
				this._playButton.SetDisabledTooltip(null);
			}
		}

		// Token: 0x0600A6F4 RID: 42740 RVA: 0x004F56B0 File Offset: 0x004F38B0
		public override void Close()
		{
			if (this.restSpaceBehaviour_0 != null)
			{
				this.restSpaceBehaviour_0.OnItemInSlotChanged -= this.method_3;
				this.restSpaceBehaviour_0.OnGameDiscInserted -= this.method_4;
				this.restSpaceBehaviour_0.OnGameDiscRemoved -= this.method_5;
				this.restSpaceBehaviour_0.OnEnergyStatusChanged -= this.method_6;
			}
			base.Close();
		}

		// Token: 0x0600A6F6 RID: 42742 RVA: 0x001E6DCA File Offset: 0x001E4FCA
		[CompilerGenerated]
		public void method_9()
		{
			this.itemSelectionCell_0.Close();
			UnityEngine.Object.Destroy(this.itemSelectionCell_0.gameObject);
		}

		// Token: 0x04008704 RID: 34564
		[SerializeField]
		private GameObject _header;

		// Token: 0x04008705 RID: 34565
		[SerializeField]
		private Transform _gameDiscSlotContainer;

		// Token: 0x04008706 RID: 34566
		[SerializeField]
		private ItemSelectionCell _gameDiscSlotTemplate;

		// Token: 0x04008707 RID: 34567
		[SerializeField]
		private DefaultUIButton _playButton;

		// Token: 0x04008708 RID: 34568
		private RestSpaceBehaviour restSpaceBehaviour_0;

		// Token: 0x04008709 RID: 34569
		private ItemSelectionCell itemSelectionCell_0;

		// Token: 0x0400870A RID: 34570
		private Item item_0;

		// Token: 0x0400870B RID: 34571
		private AreaData areaData_0;
	}
}
