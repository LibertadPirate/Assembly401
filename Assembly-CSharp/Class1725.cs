using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.InputSystem;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020012BC RID: 4796
public class Class1725 : GInterface231
{
	// Token: 0x1400024B RID: 587
	// (add) Token: 0x06009A75 RID: 39541 RVA: 0x004CBA9C File Offset: 0x004C9C9C
	// (remove) Token: 0x06009A76 RID: 39542 RVA: 0x004CBAD4 File Offset: 0x004C9CD4
	public event Action<int, bool> OnMakeBindAction
	{
		[CompilerGenerated]
		add
		{
			Action<int, bool> action = this.action_0;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, bool> action = this.action_0;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400024C RID: 588
	// (add) Token: 0x06009A77 RID: 39543 RVA: 0x004CBB0C File Offset: 0x004C9D0C
	// (remove) Token: 0x06009A78 RID: 39544 RVA: 0x004CBB44 File Offset: 0x004C9D44
	public event Action<bool> OnMumbleStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_1;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_1;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400024D RID: 589
	// (add) Token: 0x06009A79 RID: 39545 RVA: 0x004CBB7C File Offset: 0x004C9D7C
	// (remove) Token: 0x06009A7A RID: 39546 RVA: 0x004CBBB4 File Offset: 0x004C9DB4
	public event Action<bool> OnMumbleDropdownStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_2;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_2;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400024E RID: 590
	// (add) Token: 0x06009A7B RID: 39547 RVA: 0x004CBBEC File Offset: 0x004C9DEC
	// (remove) Token: 0x06009A7C RID: 39548 RVA: 0x004CBC24 File Offset: 0x004C9E24
	public event Action OnQuickMumble
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06009A7D RID: 39549 RVA: 0x004CBC5C File Offset: 0x004C9E5C
	public Class1725(Player player)
	{
		this.Player_0 = player;
		this.List_0 = new List<Action>
		{
			new Action(this.method_6),
			new Action(this.method_7),
			new Action(this.method_8),
			new Action(this.method_9),
			new Action(this.method_10),
			new Action(this.method_11),
			new Action(this.method_12),
			new Action(this.method_13),
			new Action(this.method_14),
			new Action(this.method_15),
			new Action(this.method_16)
		};
	}

	// Token: 0x06009A7E RID: 39550 RVA: 0x004CBD54 File Offset: 0x004C9F54
	public bool method_0(int selectedIndex)
	{
		if (selectedIndex == this.Int_0 && Time.time - this.Float_0 < 0.4f)
		{
			this.Int_0 = -1;
			this.Float_0 = 0f;
			return true;
		}
		if (!(this.Player_0.HandsController.Item is MedKitItemClass))
		{
			this.Int_0 = -1;
			this.Float_0 = 0f;
			return false;
		}
		this.Int_0 = selectedIndex;
		this.Float_0 = Time.time;
		return false;
	}

	// Token: 0x06009A7F RID: 39551 RVA: 0x004CBDD0 File Offset: 0x004C9FD0
	public void method_1()
	{
		GInterface203 ginterface = this.Player_0.HandsController as GInterface203;
		if (ginterface == null)
		{
			return;
		}
		ginterface.ClearQueue();
	}

	// Token: 0x06009A80 RID: 39552 RVA: 0x004CBDF8 File Offset: 0x004C9FF8
	public void method_2(int index, bool fast = false)
	{
		this.method_1();
		bool flag;
		if (!(flag = this.method_0(index)) && this.method_3())
		{
			return;
		}
		if (!flag && this.Player_0.HandsController is Player.MedsController)
		{
			return;
		}
		if (this.Player_0.HandsController.InCanNotBeInterruptedOperation())
		{
			return;
		}
		this.Player_0.FastSlotSelection = fast;
		if (index < 0 || index > this.List_0.Count - 1)
		{
			index = Mathf.Clamp(index, 0, this.List_0.Count - 1);
		}
		this.List_0.ElementAt(index)();
	}

	// Token: 0x06009A81 RID: 39553 RVA: 0x004CBE94 File Offset: 0x004CA094
	public InputNode.ETranslateResult TranslateCommand(ECommand command)
	{
		if (command != ECommand.PressThrowGrenade)
		{
			switch (command)
			{
			case ECommand.SelectKnife:
				this.method_2(0, false);
				break;
			case ECommand.SelectFirstPrimaryWeapon:
				this.method_2(2, false);
				break;
			case ECommand.SelectSecondPrimaryWeapon:
				this.method_2(3, false);
				break;
			case ECommand.SelectSecondaryWeapon:
				this.method_2(1, false);
				break;
			case ECommand.QuickSelectSecondaryWeapon:
				this.method_2(1, true);
				break;
			case ECommand.SelectFastSlot4:
				this.method_2(4, false);
				break;
			case ECommand.SelectFastSlot5:
				this.method_2(5, false);
				break;
			case ECommand.SelectFastSlot6:
				this.method_2(6, false);
				break;
			case ECommand.SelectFastSlot7:
				this.method_2(7, false);
				break;
			case ECommand.SelectFastSlot8:
				this.method_2(8, false);
				break;
			case ECommand.SelectFastSlot9:
				this.method_2(9, false);
				break;
			case ECommand.SelectFastSlot0:
				this.method_2(10, false);
				break;
			case ECommand.QuickKnifeKick:
				this.method_4();
				break;
			case ECommand.MumbleEnd:
			{
				Action<bool> action = this.action_1;
				if (action != null)
				{
					action(false);
				}
				break;
			}
			case ECommand.MumbleToggle:
			{
				Action<bool> action2 = this.action_1;
				if (action2 != null)
				{
					action2(true);
				}
				break;
			}
			case ECommand.ToggleMumbleDropdown:
			{
				Action<bool> action3 = this.action_2;
				if (action3 != null)
				{
					action3(true);
				}
				break;
			}
			case ECommand.MumbleDropdownHide:
			{
				Action<bool> action4 = this.action_2;
				if (action4 != null)
				{
					action4(false);
				}
				break;
			}
			case ECommand.QuickMumbleStart:
			{
				Action action5 = this.action_3;
				if (action5 != null)
				{
					action5();
				}
				break;
			}
			case ECommand.DropBackpack:
				this.Player_0.DropBackpack();
				break;
			case ECommand.F1:
			case ECommand.F2:
			case ECommand.F3:
			case ECommand.F4:
			case ECommand.F5:
			case ECommand.F6:
			case ECommand.F7:
			case ECommand.F8:
			case ECommand.F9:
			case ECommand.F10:
			case ECommand.F11:
			case ECommand.F12:
			{
				Action<int, bool> action6 = this.action_0;
				if (action6 != null)
				{
					action6((int)command, false);
				}
				break;
			}
			case ECommand.DoubleF1:
			case ECommand.DoubleF2:
			case ECommand.DoubleF3:
			case ECommand.DoubleF4:
			case ECommand.DoubleF5:
			case ECommand.DoubleF6:
			case ECommand.DoubleF7:
			case ECommand.DoubleF8:
			case ECommand.DoubleF9:
			case ECommand.DoubleF10:
			case ECommand.DoubleF11:
			case ECommand.DoubleF12:
			{
				ECommand arg;
				if (command.TryGetAssociatedCommand(out arg))
				{
					Action<int, bool> action7 = this.action_0;
					if (action7 != null)
					{
						action7((int)arg, true);
					}
				}
				break;
			}
			case ECommand.ToggleTalk:
			{
				IPlayerVoipController voipController = this.Player_0.VoipController;
				if (voipController != null)
				{
					voipController.ToggleTalk();
				}
				break;
			}
			case ECommand.StopTalk:
			{
				IPlayerVoipController voipController2 = this.Player_0.VoipController;
				if (voipController2 != null)
				{
					voipController2.StopTalk();
				}
				break;
			}
			case ECommand.ToggleVoip:
				this.method_5();
				break;
			}
		}
		else
		{
			this.vmethod_1();
		}
		return InputNode.ETranslateResult.Ignore;
	}

	// Token: 0x06009A82 RID: 39554 RVA: 0x001DE866 File Offset: 0x001DCA66
	public void TranslateAxes(ref float[] axes)
	{
	}

	// Token: 0x06009A83 RID: 39555 RVA: 0x001DE868 File Offset: 0x001DCA68
	public virtual void vmethod_0()
	{
		this.Player_0.PointOfView = ((this.Player_0.PointOfView == EPointOfView.FirstPerson) ? EPointOfView.ThirdPerson : EPointOfView.FirstPerson);
	}

	// Token: 0x06009A84 RID: 39556 RVA: 0x004CC1C4 File Offset: 0x004CA3C4
	public virtual void vmethod_1()
	{
		if (!this.Player_0.StateIsSuitableForHandInput)
		{
			return;
		}
		if (this.method_3() || this.Player_0.InventoryController.IsChangingWeapon || (this.Player_0.IsInBufferZone && !this.Player_0.CanManipulateWithHandsInBufferZone) || this.Player_0.MovementContext.StationaryWeapon != null || this.Player_0.MovementContext.IsAnimatorInteractionOn)
		{
			return;
		}
		if (this.Player_0.HandsController.InCanNotBeInterruptedOperation())
		{
			return;
		}
		if (this.Player_0.HandsController is GInterface207)
		{
			return;
		}
		this.List_1.Clear();
		this.Player_0.InventoryController.GetReachableItemsOfTypeNonAlloc<ThrowWeapItemClass>(this.List_1, new Predicate<ThrowWeapItemClass>(this.method_17));
		int count = this.List_1.Count;
		if (count < 1)
		{
			return;
		}
		ThrowWeapItemClass throwWeapItemClass = this.Player_0.InventoryController.Inventory.Equipment.TopPriorityGrenade;
		if (throwWeapItemClass != null)
		{
			this.Player_0.SetItemInHands(throwWeapItemClass, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_11));
			this.List_1.Clear();
			return;
		}
		if (count > 1)
		{
			int num = 3;
			do
			{
				throwWeapItemClass = this.List_1[UnityEngine.Random.Range(0, count)];
				num--;
				if (!(throwWeapItemClass.TemplateId == this.Nullable_0))
				{
					break;
				}
			}
			while (num > 0);
			this.Nullable_0 = new MongoID?(throwWeapItemClass.TemplateId);
		}
		else
		{
			throwWeapItemClass = this.List_1.First<ThrowWeapItemClass>();
			this.Nullable_0 = null;
		}
		this.Player_0.SetItemInHands(throwWeapItemClass, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_12));
		this.List_1.Clear();
	}

	// Token: 0x06009A85 RID: 39557 RVA: 0x004CC3BC File Offset: 0x004CA5BC
	public bool method_3()
	{
		Item item = this.Player_0.HandsController.Item;
		return !(item is GClass3365) && !(item is MedKitItemClass) && (item.CurrentAddress == null || this.Player_0.OnHisWayToOperateStationaryWeapon || !item.CheckAction(null).Succeeded);
	}

	// Token: 0x06009A86 RID: 39558 RVA: 0x004CC41C File Offset: 0x004CA61C
	public void method_4()
	{
		if (!this.Player_0.StateIsSuitableForHandInput || this.Player_0.IsInBufferZone)
		{
			return;
		}
		if (this.method_3() || this.Player_0.MovementContext.StationaryWeapon != null)
		{
			return;
		}
		if (this.Player_0.HandsController.InCanNotBeInterruptedOperation())
		{
			return;
		}
		if (this.Player_0.HandsController is GInterface206 || this.Player_0.HandsController.Item.GetItemComponent<KnifeComponent>() != null)
		{
			return;
		}
		Item containedItem = this.Player_0.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Scabbard).ContainedItem;
		KnifeComponent knifeComponent = (containedItem != null) ? containedItem.GetItemComponent<KnifeComponent>() : null;
		if (knifeComponent == null)
		{
			return;
		}
		if (!this.Player_0.Physical.CanMeleeHit)
		{
			return;
		}
		this.Player_0.SetInHandsForQuickUse(knifeComponent, new Callback<GInterface207>(Class1725.Class1727.class1727_0.method_13));
	}

	// Token: 0x06009A87 RID: 39559 RVA: 0x004CC520 File Offset: 0x004CA720
	public void method_5()
	{
		if (!GClass1072.IsVoipFirstMessageShown)
		{
			return;
		}
		if (this.Player_0.VoipController != null)
		{
			if (this.Player_0.VoipController.Status.Value != EVoipControllerStatus.Banned)
			{
				SharedGameSettingsClass.GClass2390<SoundSettingsControllerClass, GClass1072> sound = Singleton<SharedGameSettingsClass>.Instance.Sound;
				sound.Settings.VoipEnabled.Value = !sound.Settings.VoipEnabled;
				sound.Save().HandleExceptions();
				return;
			}
		}
	}

	// Token: 0x06009A88 RID: 39560 RVA: 0x001DE886 File Offset: 0x001DCA86
	[CompilerGenerated]
	public void method_6()
	{
		this.Player_0.SetSlotItem(EquipmentSlot.Scabbard, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_0));
	}

	// Token: 0x06009A89 RID: 39561 RVA: 0x001DE8B3 File Offset: 0x001DCAB3
	[CompilerGenerated]
	public void method_7()
	{
		this.Player_0.SetSlotItem(EquipmentSlot.Holster, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_1));
	}

	// Token: 0x06009A8A RID: 39562 RVA: 0x001DE8E0 File Offset: 0x001DCAE0
	[CompilerGenerated]
	public void method_8()
	{
		this.Player_0.SetSlotItem(EquipmentSlot.FirstPrimaryWeapon, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_2));
	}

	// Token: 0x06009A8B RID: 39563 RVA: 0x001DE90D File Offset: 0x001DCB0D
	[CompilerGenerated]
	public void method_9()
	{
		this.Player_0.SetSlotItem(EquipmentSlot.SecondPrimaryWeapon, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_3));
	}

	// Token: 0x06009A8C RID: 39564 RVA: 0x001DE93A File Offset: 0x001DCB3A
	[CompilerGenerated]
	public void method_10()
	{
		this.Player_0.SetQuickSlotItem(EBoundItem.Item4, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_4));
	}

	// Token: 0x06009A8D RID: 39565 RVA: 0x001DE967 File Offset: 0x001DCB67
	[CompilerGenerated]
	public void method_11()
	{
		this.Player_0.SetQuickSlotItem(EBoundItem.Item5, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_5));
	}

	// Token: 0x06009A8E RID: 39566 RVA: 0x001DE994 File Offset: 0x001DCB94
	[CompilerGenerated]
	public void method_12()
	{
		this.Player_0.SetQuickSlotItem(EBoundItem.Item6, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_6));
	}

	// Token: 0x06009A8F RID: 39567 RVA: 0x001DE9C1 File Offset: 0x001DCBC1
	[CompilerGenerated]
	public void method_13()
	{
		this.Player_0.SetQuickSlotItem(EBoundItem.Item7, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_7));
	}

	// Token: 0x06009A90 RID: 39568 RVA: 0x001DE9EE File Offset: 0x001DCBEE
	[CompilerGenerated]
	public void method_14()
	{
		this.Player_0.SetQuickSlotItem(EBoundItem.Item8, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_8));
	}

	// Token: 0x06009A91 RID: 39569 RVA: 0x001DEA1C File Offset: 0x001DCC1C
	[CompilerGenerated]
	public void method_15()
	{
		this.Player_0.SetQuickSlotItem(EBoundItem.Item9, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_9));
	}

	// Token: 0x06009A92 RID: 39570 RVA: 0x001DEA4A File Offset: 0x001DCC4A
	[CompilerGenerated]
	public void method_16()
	{
		this.Player_0.SetQuickSlotItem(EBoundItem.Item10, new Callback<IHandsController>(Class1725.Class1727.class1727_0.method_10));
	}

	// Token: 0x06009A93 RID: 39571 RVA: 0x001DEA78 File Offset: 0x001DCC78
	[CompilerGenerated]
	public bool method_17(ThrowWeapItemClass x)
	{
		return this.Player_0.InventoryController.Examined(x);
	}

	// Token: 0x04007DA1 RID: 32161
	[CompilerGenerated]
	private Action<int, bool> action_0;

	// Token: 0x04007DA2 RID: 32162
	[CompilerGenerated]
	private Action<bool> action_1;

	// Token: 0x04007DA3 RID: 32163
	[CompilerGenerated]
	private Action<bool> action_2;

	// Token: 0x04007DA4 RID: 32164
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x04007DA5 RID: 32165
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04007DA6 RID: 32166
	[NonSerialized]
	public List<Action> List_0;

	// Token: 0x04007DA7 RID: 32167
	[NonSerialized]
	public float Float_0;

	// Token: 0x04007DA8 RID: 32168
	[NonSerialized]
	public const float Float_1 = 0.4f;

	// Token: 0x04007DA9 RID: 32169
	[NonSerialized]
	public int Int_0;

	// Token: 0x04007DAA RID: 32170
	[NonSerialized]
	public List<ThrowWeapItemClass> List_1 = new List<ThrowWeapItemClass>(10);

	// Token: 0x04007DAB RID: 32171
	[NonSerialized]
	public MongoID? Nullable_0;

	// Token: 0x02002C53 RID: 11347
	[CompilerGenerated]
	[Serializable]
	public class Class1727
	{
		// Token: 0x0601305E RID: 77918 RVA: 0x00246B96 File Offset: 0x00244D96
		public void method_0(Result<IHandsController> result)
		{
		}

		// Token: 0x0601305F RID: 77919 RVA: 0x00246B98 File Offset: 0x00244D98
		public void method_1(Result<IHandsController> result)
		{
		}

		// Token: 0x06013060 RID: 77920 RVA: 0x00246B9A File Offset: 0x00244D9A
		public void method_2(Result<IHandsController> result)
		{
		}

		// Token: 0x06013061 RID: 77921 RVA: 0x00246B9C File Offset: 0x00244D9C
		public void method_3(Result<IHandsController> result)
		{
		}

		// Token: 0x06013062 RID: 77922 RVA: 0x00246B9E File Offset: 0x00244D9E
		public void method_4(Result<IHandsController> result)
		{
		}

		// Token: 0x06013063 RID: 77923 RVA: 0x00246BA0 File Offset: 0x00244DA0
		public void method_5(Result<IHandsController> result)
		{
		}

		// Token: 0x06013064 RID: 77924 RVA: 0x00246BA2 File Offset: 0x00244DA2
		public void method_6(Result<IHandsController> result)
		{
		}

		// Token: 0x06013065 RID: 77925 RVA: 0x00246BA4 File Offset: 0x00244DA4
		public void method_7(Result<IHandsController> result)
		{
		}

		// Token: 0x06013066 RID: 77926 RVA: 0x00246BA6 File Offset: 0x00244DA6
		public void method_8(Result<IHandsController> result)
		{
		}

		// Token: 0x06013067 RID: 77927 RVA: 0x00246BA8 File Offset: 0x00244DA8
		public void method_9(Result<IHandsController> result)
		{
		}

		// Token: 0x06013068 RID: 77928 RVA: 0x00246BAA File Offset: 0x00244DAA
		public void method_10(Result<IHandsController> result)
		{
		}

		// Token: 0x06013069 RID: 77929 RVA: 0x00246BAC File Offset: 0x00244DAC
		public void method_11(Result<IHandsController> result)
		{
		}

		// Token: 0x0601306A RID: 77930 RVA: 0x00246BAE File Offset: 0x00244DAE
		public void method_12(Result<IHandsController> result)
		{
		}

		// Token: 0x0601306B RID: 77931 RVA: 0x00246BB0 File Offset: 0x00244DB0
		public void method_13(Result<GInterface207> result)
		{
		}

		// Token: 0x0400F9CC RID: 63948
		public static readonly Class1725.Class1727 class1727_0 = new Class1725.Class1727();

		// Token: 0x0400F9CD RID: 63949
		public static Callback<IHandsController> callback_0;

		// Token: 0x0400F9CE RID: 63950
		public static Callback<IHandsController> callback_1;

		// Token: 0x0400F9CF RID: 63951
		public static Callback<IHandsController> callback_2;

		// Token: 0x0400F9D0 RID: 63952
		public static Callback<IHandsController> callback_3;

		// Token: 0x0400F9D1 RID: 63953
		public static Callback<IHandsController> callback_4;

		// Token: 0x0400F9D2 RID: 63954
		public static Callback<IHandsController> callback_5;

		// Token: 0x0400F9D3 RID: 63955
		public static Callback<IHandsController> callback_6;

		// Token: 0x0400F9D4 RID: 63956
		public static Callback<IHandsController> callback_7;

		// Token: 0x0400F9D5 RID: 63957
		public static Callback<IHandsController> callback_8;

		// Token: 0x0400F9D6 RID: 63958
		public static Callback<IHandsController> callback_9;

		// Token: 0x0400F9D7 RID: 63959
		public static Callback<IHandsController> callback_10;

		// Token: 0x0400F9D8 RID: 63960
		public static Callback<IHandsController> callback_11;

		// Token: 0x0400F9D9 RID: 63961
		public static Callback<IHandsController> callback_12;

		// Token: 0x0400F9DA RID: 63962
		public static Callback<GInterface207> callback_13;
	}
}
