using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Communications;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013F3 RID: 5107
	public class GeneratorBehaviour : GClass2447, IHideoutConsumer, GInterface244, GInterface252, IDisposable, GInterface253
	{
		// Token: 0x1700186C RID: 6252
		// (get) Token: 0x0600A434 RID: 42036 RVA: 0x001E4F77 File Offset: 0x001E3177
		// (set) Token: 0x0600A435 RID: 42037 RVA: 0x001E4F7E File Offset: 0x001E317E
		public static bool IsGeneratorInstalled { get; set; }

		// Token: 0x14000277 RID: 631
		// (add) Token: 0x0600A436 RID: 42038 RVA: 0x004EDDDC File Offset: 0x004EBFDC
		// (remove) Token: 0x0600A437 RID: 42039 RVA: 0x004EDE14 File Offset: 0x004EC014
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

		// Token: 0x14000278 RID: 632
		// (add) Token: 0x0600A438 RID: 42040 RVA: 0x004EDE4C File Offset: 0x004EC04C
		// (remove) Token: 0x0600A439 RID: 42041 RVA: 0x004EDE84 File Offset: 0x004EC084
		public event Action<GInterface244, bool> OnWorkingStateChanged
		{
			[CompilerGenerated]
			add
			{
				Action<GInterface244, bool> action = this.action_1;
				Action<GInterface244, bool> action2;
				do
				{
					action2 = action;
					Action<GInterface244, bool> value2 = (Action<GInterface244, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GInterface244, bool>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GInterface244, bool> action = this.action_1;
				Action<GInterface244, bool> action2;
				do
				{
					action2 = action;
					Action<GInterface244, bool> value2 = (Action<GInterface244, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GInterface244, bool>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1700186D RID: 6253
		// (get) Token: 0x0600A43A RID: 42042 RVA: 0x004EDEBC File Offset: 0x004EC0BC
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

		// Token: 0x1700186E RID: 6254
		// (get) Token: 0x0600A43B RID: 42043 RVA: 0x001E4F86 File Offset: 0x001E3186
		public static GClass2448 FuelDetails
		{
			get
			{
				GClass2448 result;
				if ((result = GeneratorBehaviour.Gclass2448_0) == null)
				{
					result = (GeneratorBehaviour.Gclass2448_0 = new GClass2448());
				}
				return result;
			}
		}

		// Token: 0x1700186F RID: 6255
		// (get) Token: 0x0600A43C RID: 42044 RVA: 0x001E4F9C File Offset: 0x001E319C
		public override bool HasError
		{
			get
			{
				return base.Data.CurrentLevel != 0 && !this.IsWorking;
			}
		}

		// Token: 0x17001870 RID: 6256
		// (get) Token: 0x0600A43D RID: 42045 RVA: 0x001E4FB6 File Offset: 0x001E31B6
		public bool Changeable
		{
			get
			{
				return !base.Data.Template.TakeFromSlotLocked;
			}
		}

		// Token: 0x17001871 RID: 6257
		// (get) Token: 0x0600A43E RID: 42046 RVA: 0x001E4FCB File Offset: 0x001E31CB
		public BarterItemItemClass[] UsingItems
		{
			get
			{
				return this.ResourceConsumer.UsingItems;
			}
		}

		// Token: 0x17001872 RID: 6258
		// (get) Token: 0x0600A43F RID: 42047 RVA: 0x001E4FD8 File Offset: 0x001E31D8
		public float Consumption
		{
			get
			{
				return this.ResourceConsumer.ResultConsumption;
			}
		}

		// Token: 0x17001873 RID: 6259
		// (get) Token: 0x0600A440 RID: 42048 RVA: 0x001E4FE5 File Offset: 0x001E31E5
		public float ConsumptionReduction
		{
			get
			{
				return this.ResourceConsumer.ConsumptionReduction;
			}
		}

		// Token: 0x17001874 RID: 6260
		// (get) Token: 0x0600A441 RID: 42049 RVA: 0x001E4FF2 File Offset: 0x001E31F2
		public bool SwitchedOn
		{
			get
			{
				return this.ResourceConsumer.IsOn;
			}
		}

		// Token: 0x17001875 RID: 6261
		// (get) Token: 0x0600A442 RID: 42050 RVA: 0x001E4FFF File Offset: 0x001E31FF
		// (set) Token: 0x0600A443 RID: 42051 RVA: 0x001E5007 File Offset: 0x001E3207
		public bool IsWorking
		{
			get
			{
				return this.Bool_1;
			}
			set
			{
				if (this.Bool_1 == value)
				{
					return;
				}
				this.Bool_1 = value;
				Action<GInterface244, bool> action = this.action_1;
				if (action != null)
				{
					action(this, value);
				}
				this.method_15();
			}
		}

		// Token: 0x0600A444 RID: 42052 RVA: 0x004EDEE4 File Offset: 0x004EC0E4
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
						array[i] = (items.FirstOrDefault<KeyValuePair<string, Item>>().Value as FuelItemClass);
					}
					catch (IndexOutOfRangeException message)
					{
						Debug.LogError(message);
					}
				}
			}
			this.ResourceConsumer.StateChanged += this.method_11;
			this.ResourceConsumer.SetItems(array);
			this.IsWorking = this.ResourceConsumer.IsWorking;
			this.method_11();
			this.BonusController_0.OnBonusChanged += this.method_12;
		}

		// Token: 0x0600A445 RID: 42053 RVA: 0x001E5033 File Offset: 0x001E3233
		public void method_11()
		{
			base.Data.SetProductionState(this.ResourceConsumer.IsWorking);
		}

		// Token: 0x0600A446 RID: 42054 RVA: 0x004EDFE0 File Offset: 0x004EC1E0
		public override void Init(AreaData data)
		{
			base.Init(data);
			this.Gclass2558_0 = new GClass2559(EHideoutNotificationType.FuelIsLow, base.Data.Template, new Action(base.method_3));
			this.Gclass2558_1 = new GClass2559(EHideoutNotificationType.NoFuel, base.Data.Template, new Action(base.method_3));
			this.method_15();
		}

		// Token: 0x0600A447 RID: 42055 RVA: 0x004EE040 File Offset: 0x004EC240
		public override void LevelUpdatedHandler()
		{
			base.LevelUpdatedHandler();
			GeneratorBehaviour.FuelDetails.IsActive = (base.Data.CurrentLevel > 0);
			this.method_14();
			this.method_13();
			if (base.Data.CurrentLevel <= 0 || GeneratorBehaviour.IsGeneratorInstalled)
			{
				return;
			}
			GeneratorBehaviour.IsGeneratorInstalled = true;
			OnEventClass<ELightStatus> onGeneratorInstalledHandler = GeneratorBehaviour.OnGeneratorInstalledHandler;
			if (onGeneratorInstalledHandler == null)
			{
				return;
			}
			onGeneratorInstalledHandler.Invoke(this.SwitchedOn ? ELightStatus.Working : ELightStatus.OutOfFuel);
		}

		// Token: 0x0600A448 RID: 42056 RVA: 0x001E504B File Offset: 0x001E324B
		public void method_12(bool isActive, EBonusType bonusType)
		{
			if (bonusType == EBonusType.FuelConsumption)
			{
				this.method_13();
			}
		}

		// Token: 0x0600A449 RID: 42057 RVA: 0x004EE0B0 File Offset: 0x004EC2B0
		public void method_13()
		{
			List<HideoutControllerClass> data = base.Data.CurrentStage.FuelSupply.Data;
			HideoutControllerClass hideoutControllerClass = (data != null) ? data.FirstOrDefault<HideoutControllerClass>() : null;
			if (hideoutControllerClass == null)
			{
				HideoutClass.Class404.Instance.LogWarn("No consumption data for generator!", Array.Empty<object>());
				return;
			}
			this.ResourceConsumer.Consumption = (float)this.BonusController_0.Calculate(EBonusType.FuelConsumption, (double)hideoutControllerClass.AmountPerSecond);
			HideoutClass.Class404.Instance.LogInfo("Consumption for generator: {0}", new object[]
			{
				this.ResourceConsumer.Consumption
			});
			this.method_15();
		}

		// Token: 0x0600A44A RID: 42058 RVA: 0x001E5058 File Offset: 0x001E3258
		public void method_14()
		{
			this.ResourceConsumer.UpdateSlotsData(base.Slots);
			this.method_15();
		}

		// Token: 0x0600A44B RID: 42059 RVA: 0x001E5071 File Offset: 0x001E3271
		public void InstallConsumableItems(BarterItemItemClass[] installedSupplies)
		{
			if (this.UsingItems == null)
			{
				return;
			}
			this.ResourceConsumer.SetItems(installedSupplies);
			base.PlaySound(EAreaActivityType.ItemInstall);
		}

		// Token: 0x0600A44C RID: 42060 RVA: 0x004EE148 File Offset: 0x004EC348
		public void Start(float profileDecayTime)
		{
			if (this.UsingItems != null && this.ResourceConsumer.IsOn)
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

		// Token: 0x0600A44D RID: 42061 RVA: 0x001E5090 File Offset: 0x001E3290
		public bool Work(float deltaTime)
		{
			this.IsWorking = this.ResourceConsumer.Work(deltaTime);
			if (this.IsWorking)
			{
				this.method_15();
			}
			return this.IsWorking;
		}

		// Token: 0x0600A44E RID: 42062 RVA: 0x001E50B8 File Offset: 0x001E32B8
		public void SetSwitchedStatus(bool isOn)
		{
			this.ResourceConsumer.IsOn = isOn;
			this.method_15();
		}

		// Token: 0x0600A44F RID: 42063 RVA: 0x004EE1D4 File Offset: 0x004EC3D4
		public void method_15()
		{
			GClass2448 fuelDetails = GeneratorBehaviour.FuelDetails;
			if (!this.ResourceConsumer.IsOn)
			{
				fuelDetails.Type = EDetailsType.SwitchedOff;
				return;
			}
			if (this.IsWorking)
			{
				fuelDetails.Type = EDetailsType.Fuel;
				if (this.ResourceConsumer.Consumption < 1E-45f)
				{
					fuelDetails.Percentages = 100;
					fuelDetails.Time = 0;
					return;
				}
				int percentages = fuelDetails.Percentages;
				fuelDetails.Percentages = (int)Math.Ceiling(this.ResourceConsumer.TotalResourceCountLeft / this.ResourceConsumer.TotalResourceCount * 100.0);
				fuelDetails.Time = this.ResourceConsumer.Timer.TimeLeft;
				if (percentages >= 5 && fuelDetails.Percentages < 5)
				{
					this.Gclass2558_0.Show();
				}
				else if (percentages < 5 && fuelDetails.Percentages >= 5)
				{
					this.Gclass2558_0.Hide();
				}
				if (percentages > 0 && fuelDetails.Percentages == 0)
				{
					if (this.Gclass2558_0.Active)
					{
						this.Gclass2558_0.Hide();
					}
					this.Gclass2558_1.Show();
					return;
				}
				if (percentages == 0 && fuelDetails.Percentages > 0)
				{
					this.Gclass2558_1.Hide();
					return;
				}
			}
			else
			{
				fuelDetails.Type = EDetailsType.NoFuel;
			}
		}

		// Token: 0x0600A450 RID: 42064 RVA: 0x001E50CC File Offset: 0x001E32CC
		public void Dispose()
		{
			this.BonusController_0.OnBonusChanged -= this.method_12;
			this.ResourceConsumer.StateChanged -= this.method_11;
		}

		// Token: 0x04008515 RID: 34069
		[NonSerialized]
		public const int Int_0 = 5;

		// Token: 0x04008516 RID: 34070
		public static readonly OnEventClass<ELightStatus> OnGeneratorInstalledHandler = new OnEventClass<ELightStatus>();

		// Token: 0x04008517 RID: 34071
		[CompilerGenerated]
		[NonSerialized]
		public static bool Bool_0;

		// Token: 0x04008518 RID: 34072
		[CompilerGenerated]
		private Action<Item, int> action_0;

		// Token: 0x04008519 RID: 34073
		[CompilerGenerated]
		private Action<GInterface244, bool> action_1;

		// Token: 0x0400851A RID: 34074
		[NonSerialized]
		public GClass2558 Gclass2558_0;

		// Token: 0x0400851B RID: 34075
		[NonSerialized]
		public GClass2558 Gclass2558_1;

		// Token: 0x0400851C RID: 34076
		[NonSerialized]
		public GClass2418 Gclass2418_0;

		// Token: 0x0400851D RID: 34077
		[NonSerialized]
		public static GClass2448 Gclass2448_0;

		// Token: 0x0400851E RID: 34078
		[NonSerialized]
		public bool Bool_1;
	}
}
