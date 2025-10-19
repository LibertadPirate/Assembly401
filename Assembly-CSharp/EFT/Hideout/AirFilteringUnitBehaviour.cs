using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013E8 RID: 5096
	public class AirFilteringUnitBehaviour : GClass2447, IHideoutConsumer, GInterface229, GInterface252, GInterface248, GInterface253
	{
		// Token: 0x14000275 RID: 629
		// (add) Token: 0x0600A3E3 RID: 41955 RVA: 0x004ED000 File Offset: 0x004EB200
		// (remove) Token: 0x0600A3E4 RID: 41956 RVA: 0x004ED038 File Offset: 0x004EB238
		public event Action<Item, int> OnConsumableItemChanged
		{
			[CompilerGenerated]
			add
			{
				Action<Item, int> action = this.action_0;
				Action<Item, int> action2;
				do
				{
					action2 = action;
					Action<Item, int> value2 = (Action<Item, int>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item, int>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item, int> action = this.action_0;
				Action<Item, int> action2;
				do
				{
					action2 = action;
					Action<Item, int> value2 = (Action<Item, int>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item, int>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1700185D RID: 6237
		// (get) Token: 0x0600A3E5 RID: 41957 RVA: 0x004ED070 File Offset: 0x004EB270
		public GClass2418 ResourceConsumer
		{
			get
			{
				GClass2418 result;
				if ((result = this.Gclass2418_0) == null)
				{
					result = (this.Gclass2418_0 = new GClass2418());
				}
				return result;
			}
		}

		// Token: 0x1700185E RID: 6238
		// (get) Token: 0x0600A3E6 RID: 41958 RVA: 0x001E4CBF File Offset: 0x001E2EBF
		public bool Changeable
		{
			get
			{
				return !base.Data.Template.TakeFromSlotLocked;
			}
		}

		// Token: 0x1700185F RID: 6239
		// (get) Token: 0x0600A3E7 RID: 41959 RVA: 0x001E4CD4 File Offset: 0x001E2ED4
		public BarterItemItemClass[] UsingItems
		{
			get
			{
				return this.ResourceConsumer.UsingItems;
			}
		}

		// Token: 0x17001860 RID: 6240
		// (get) Token: 0x0600A3E8 RID: 41960 RVA: 0x001E4CE1 File Offset: 0x001E2EE1
		public float Consumption
		{
			get
			{
				return this.ResourceConsumer.ResultConsumption;
			}
		}

		// Token: 0x17001861 RID: 6241
		// (get) Token: 0x0600A3E9 RID: 41961 RVA: 0x001E4CEE File Offset: 0x001E2EEE
		public float ConsumptionReduction
		{
			get
			{
				return this.ResourceConsumer.ConsumptionReduction;
			}
		}

		// Token: 0x0600A3EA RID: 41962 RVA: 0x004ED098 File Offset: 0x004EB298
		public override void Init(AreaData area, GClass2204 profileInfo, InventoryController inventoryController, ISession session)
		{
			base.Init(area, profileInfo, inventoryController, session);
			this.method_13();
			BarterItemItemClass[] array = new BarterItemItemClass[base.Slots.NumberOfSlots];
			for (int i = 0; i < profileInfo.Slots.Length; i++)
			{
				GClass2426 gclass = profileInfo.Slots[i];
				if (((gclass != null) ? gclass.Items : null) != null && gclass.Items.Length != 0)
				{
					Dictionary<string, Item> items = Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(gclass.Items, false, null).Items;
					try
					{
						array[i] = (items.FirstOrDefault<KeyValuePair<string, Item>>().Value as BarterItemItemClass);
					}
					catch (IndexOutOfRangeException message)
					{
						Debug.LogError(message);
					}
				}
			}
			this.ResourceConsumer.StateChanged += this.method_11;
			this.ResourceConsumer.SetItems(array);
			this.ResourceConsumer.OnItemResourceEnded += this.method_12;
			this.method_11();
		}

		// Token: 0x0600A3EB RID: 41963 RVA: 0x001E4CFB File Offset: 0x001E2EFB
		public void EnergyGenerationChanged(bool isOn)
		{
			this.ResourceConsumer.IsOn = isOn;
		}

		// Token: 0x0600A3EC RID: 41964 RVA: 0x001E4D09 File Offset: 0x001E2F09
		public void method_11()
		{
			base.Data.SetProductionState(this.ResourceConsumer.IsWorking);
		}

		// Token: 0x0600A3ED RID: 41965 RVA: 0x004ED184 File Offset: 0x004EB384
		public void method_12(Item item, int index)
		{
			BarterItemItemClass[] array = new BarterItemItemClass[this.UsingItems.Length];
			Array.Copy(this.UsingItems, array, array.Length);
			array[index] = null;
			this.ResourceConsumer.SetItems(array);
			Action<Item, int> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(null, index);
		}

		// Token: 0x0600A3EE RID: 41966 RVA: 0x004ED1D0 File Offset: 0x004EB3D0
		public void method_13()
		{
			List<HideoutControllerClass> data = base.Data.CurrentStage.FuelSupply.Data;
			HideoutControllerClass hideoutControllerClass = (data != null) ? data.FirstOrDefault<HideoutControllerClass>() : null;
			if (hideoutControllerClass == null)
			{
				HideoutClass.Class404.Instance.LogWarn("No consumption data for air filtering! Unit level " + base.Data.CurrentStage.Level.ToString(), Array.Empty<object>());
				return;
			}
			HideoutClass.Class404.Instance.LogInfo("Consumption for air filter: {0}", new object[]
			{
				hideoutControllerClass.AmountPerSecond
			});
			this.ResourceConsumer.Consumption = hideoutControllerClass.AmountPerSecond;
		}

		// Token: 0x0600A3EF RID: 41967 RVA: 0x001E4D21 File Offset: 0x001E2F21
		public override void LevelUpdatedHandler()
		{
			base.LevelUpdatedHandler();
			this.method_13();
			this.method_14();
		}

		// Token: 0x0600A3F0 RID: 41968 RVA: 0x001E4D35 File Offset: 0x001E2F35
		public void method_14()
		{
			this.ResourceConsumer.UpdateSlotsData(base.Slots);
		}

		// Token: 0x0600A3F1 RID: 41969 RVA: 0x001E4D48 File Offset: 0x001E2F48
		public void InstallConsumableItems(BarterItemItemClass[] installedSupplies)
		{
			this.ResourceConsumer.SetItems(installedSupplies);
			base.PlaySound(EAreaActivityType.ItemInstall);
		}

		// Token: 0x0600A3F2 RID: 41970 RVA: 0x004ED268 File Offset: 0x004EB468
		public void Start(float profileDecayTime)
		{
			if (this.UsingItems != null && this.Gclass2418_0.IsOn)
			{
				float num = profileDecayTime * this.Consumption;
				foreach (BarterItemItemClass barterItemItemClass in this.UsingItems)
				{
					ResourceComponent resourceComponent = (barterItemItemClass != null) ? barterItemItemClass.GetItemComponent<ResourceComponent>() : null;
					if (resourceComponent != null && resourceComponent.Value >= Mathf.Epsilon)
					{
						float num2 = Mathf.Min(num, resourceComponent.Value);
						resourceComponent.Value -= num2;
						num -= num2;
						if (num < Mathf.Epsilon)
						{
							break;
						}
					}
				}
				return;
			}
		}

		// Token: 0x0600A3F3 RID: 41971 RVA: 0x001E4D5E File Offset: 0x001E2F5E
		public void Update(float deltaTime)
		{
			this.ResourceConsumer.Work(deltaTime);
		}

		// Token: 0x04008505 RID: 34053
		[CompilerGenerated]
		private Action<Item, int> action_0;

		// Token: 0x04008506 RID: 34054
		[NonSerialized]
		public GClass2418 Gclass2418_0;
	}
}
