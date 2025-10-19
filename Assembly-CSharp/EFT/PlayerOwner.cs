using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012D0 RID: 4816
	public class PlayerOwner : InputNode, GInterface209
	{
		// Token: 0x06009B83 RID: 39811 RVA: 0x001DF371 File Offset: 0x001DD571
		public static T smethod_0<T>(Player player, IInputTree inputTree) where T : PlayerOwner
		{
			T t = player.gameObject.AddComponent<T>();
			t.Player = player;
			t.InputTree = inputTree;
			t.CreateInputTranslators();
			return t;
		}

		// Token: 0x17001712 RID: 5906
		// (get) Token: 0x06009B84 RID: 39812 RVA: 0x001DF3A1 File Offset: 0x001DD5A1
		// (set) Token: 0x06009B85 RID: 39813 RVA: 0x001DF3A9 File Offset: 0x001DD5A9
		public PlayerOwner.EState State { get; set; }

		// Token: 0x17001713 RID: 5907
		// (get) Token: 0x06009B86 RID: 39814 RVA: 0x001DF3B2 File Offset: 0x001DD5B2
		// (set) Token: 0x06009B87 RID: 39815 RVA: 0x001DF3BA File Offset: 0x001DD5BA
		public virtual GInterface231 PlayerInputTranslator { get; set; }

		// Token: 0x17001714 RID: 5908
		// (get) Token: 0x06009B88 RID: 39816 RVA: 0x001DF3C3 File Offset: 0x001DD5C3
		// (set) Token: 0x06009B89 RID: 39817 RVA: 0x001DF3CB File Offset: 0x001DD5CB
		public virtual GInterface232 HandsInputTranslator { get; set; }

		// Token: 0x17001715 RID: 5909
		// (get) Token: 0x06009B8A RID: 39818 RVA: 0x001DF3D4 File Offset: 0x001DD5D4
		// (set) Token: 0x06009B8B RID: 39819 RVA: 0x001DF3DC File Offset: 0x001DD5DC
		public Player Player { get; set; }

		// Token: 0x17001716 RID: 5910
		// (get) Token: 0x06009B8C RID: 39820 RVA: 0x001DF3E5 File Offset: 0x001DD5E5
		// (set) Token: 0x06009B8D RID: 39821 RVA: 0x001DF3ED File Offset: 0x001DD5ED
		public IInputTree InputTree { get; set; }

		// Token: 0x17001717 RID: 5911
		// (get) Token: 0x06009B8E RID: 39822 RVA: 0x001DF3F6 File Offset: 0x001DD5F6
		public virtual bool SetItemInHandsImmediately
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06009B8F RID: 39823 RVA: 0x001DF3F9 File Offset: 0x001DD5F9
		public void OnDestroy()
		{
			this.CleanupOnDestroy();
		}

		// Token: 0x06009B90 RID: 39824 RVA: 0x001DF401 File Offset: 0x001DD601
		public void Mute(bool muted)
		{
			if (muted)
			{
				if (this.InputTree.Contains(this))
				{
					this.InputTree.Remove(this);
					return;
				}
			}
			else if (!this.InputTree.Contains(this))
			{
				this.InputTree.AddWithLowPriority(this);
			}
		}

		// Token: 0x06009B91 RID: 39825 RVA: 0x004D243C File Offset: 0x004D063C
		public virtual void vmethod_0()
		{
			this.Player.HandsChangedEvent += this.method_0;
			this.method_0(this.Player.HandsController);
			if (this.SetItemInHandsImmediately && (!this.Player.IsInBufferZone || this.Player.CanManipulateWithHandsInBufferZone) && this.Player.HandsController is Player.EmptyHandsController)
			{
				this.Player.SetFirstAvailableItem(new Callback<IHandsController>(PlayerOwner.Class1795.class1795_0.method_0));
			}
			this.InputTree.AddWithLowPriority(this);
			this.State = PlayerOwner.EState.Started;
			ControlSettingsClass settings = Singleton<SharedGameSettingsClass>.Instance.Control.Settings;
			this.action_0 = settings.InvertedXAxis.Bind(new Action<bool>(this.method_3));
			this.action_1 = settings.InvertedYAxis.Bind(new Action<bool>(this.method_4));
		}

		// Token: 0x06009B92 RID: 39826 RVA: 0x004D252C File Offset: 0x004D072C
		public virtual void vmethod_1()
		{
			using (GClass4062.BeginSampleWithToken("PlayerOwner:62.Stop", "Stop"))
			{
				if (this.State == PlayerOwner.EState.Started)
				{
					this.InputTree.Remove(this);
					this.State = PlayerOwner.EState.Stopped;
					Action action = this.action_0;
					if (action != null)
					{
						action();
					}
					this.action_0 = null;
					Action action2 = this.action_1;
					if (action2 != null)
					{
						action2();
					}
					this.action_1 = null;
					this.Player.HandsChangedEvent -= this.method_0;
				}
			}
		}

		// Token: 0x06009B93 RID: 39827 RVA: 0x001DF43B File Offset: 0x001DD63B
		public virtual GInterface231 PlayerInputTranslatorFactory(Player player)
		{
			return new Class1725(player);
		}

		// Token: 0x06009B94 RID: 39828 RVA: 0x004D25D0 File Offset: 0x004D07D0
		public virtual void CreateInputTranslators()
		{
			PlayerOwner.Class1796 @class = new PlayerOwner.Class1796();
			@class.playerOwner_0 = this;
			this.class1728_0 = new Class1728(this.Player);
			@class.playerInputTranslator = this.PlayerInputTranslatorFactory(this.Player);
			this.PlayerInputTranslator = @class.playerInputTranslator;
			@class.playerInputTranslator.OnMakeBindAction += this.MakeBindActionHandler;
			@class.playerInputTranslator.OnMumbleStatusChanged += this.MumbleStatusChangedHandler;
			@class.playerInputTranslator.OnMumbleDropdownStatusChanged += this.MumbleDropdownChangedHandler;
			@class.playerInputTranslator.OnQuickMumble += this.QuickMumbleHandler;
			this.OnDestroyCompositeDisposable.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x06009B95 RID: 39829 RVA: 0x001DF443 File Offset: 0x001DD643
		public virtual void QuickMumbleHandler()
		{
		}

		// Token: 0x06009B96 RID: 39830 RVA: 0x001DF445 File Offset: 0x001DD645
		public virtual void MumbleDropdownChangedHandler(bool active)
		{
		}

		// Token: 0x06009B97 RID: 39831 RVA: 0x001DF447 File Offset: 0x001DD647
		public virtual void MakeBindActionHandler(int command, bool aggressive)
		{
		}

		// Token: 0x06009B98 RID: 39832 RVA: 0x001DF449 File Offset: 0x001DD649
		public virtual void MumbleStatusChangedHandler(bool active)
		{
		}

		// Token: 0x06009B99 RID: 39833 RVA: 0x004D2690 File Offset: 0x004D0890
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (PlayerOwner.smethod_1(command))
			{
				return InputNode.ETranslateResult.BlockAll;
			}
			if (PlayerOwner.ignoredCommands.Contains(command))
			{
				return InputNode.ETranslateResult.Ignore;
			}
			InputNode.ETranslateResult etranslateResult = this.class1728_0.TranslateCommand(command);
			if (etranslateResult == InputNode.ETranslateResult.Ignore && this.HandsInputTranslator != null)
			{
				etranslateResult = this.HandsInputTranslator.TranslateCommand(command);
			}
			if (etranslateResult == InputNode.ETranslateResult.Ignore)
			{
				etranslateResult = this.PlayerInputTranslator.TranslateCommand(command);
			}
			return etranslateResult;
		}

		// Token: 0x06009B9A RID: 39834 RVA: 0x001DF44B File Offset: 0x001DD64B
		public override void TranslateAxes(ref float[] axes)
		{
			this.class1728_0.TranslateAxes(ref axes);
			if (this.HandsInputTranslator != null && axes != null)
			{
				this.HandsInputTranslator.TranslateAxes(ref axes);
			}
			this.PlayerInputTranslator.TranslateAxes(ref axes);
		}

		// Token: 0x06009B9B RID: 39835 RVA: 0x001DF47D File Offset: 0x001DD67D
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.LockCursor;
		}

		// Token: 0x06009B9C RID: 39836 RVA: 0x004D26EC File Offset: 0x004D08EC
		public void method_0(IHandsController controller)
		{
			this.ResetHands();
			IFirearmHandsController firearmHandsController = controller as IFirearmHandsController;
			if (firearmHandsController != null)
			{
				this.SetHandsController(firearmHandsController);
				return;
			}
			GInterface198 ginterface = controller as GInterface198;
			if (ginterface != null)
			{
				this.SetHandsController(ginterface);
				return;
			}
			IHandsThrowController handsThrowController = controller as IHandsThrowController;
			if (handsThrowController != null)
			{
				this.SetHandsController(handsThrowController);
				return;
			}
			GInterface203 ginterface2 = controller as GInterface203;
			if (ginterface2 != null)
			{
				this.SetHandsController(ginterface2);
				return;
			}
			IKnifeController knifeController = controller as IKnifeController;
			if (knifeController != null)
			{
				this.SetHandsController(knifeController);
				return;
			}
			GInterface206 ginterface3 = controller as GInterface206;
			if (ginterface3 != null)
			{
				this.SetHandsController(ginterface3);
				return;
			}
			GInterface207 ginterface4 = controller as GInterface207;
			if (ginterface4 != null)
			{
				this.SetHandsController(ginterface4);
				return;
			}
			IOnHandsUseCallback onHandsUseCallback = controller as IOnHandsUseCallback;
			if (onHandsUseCallback != null)
			{
				this.method_1(onHandsUseCallback);
				return;
			}
			GInterface202 ginterface5 = controller as GInterface202;
			if (ginterface5 == null)
			{
				Debug.LogErrorFormat("Input translator for {0} wasn't created", new object[]
				{
					controller
				});
				return;
			}
			this.SetHandsController(ginterface5);
		}

		// Token: 0x06009B9D RID: 39837 RVA: 0x004D27D0 File Offset: 0x004D09D0
		public void method_1(IOnHandsUseCallback quickUseController)
		{
			PlayerOwner.Class1797 @class = new PlayerOwner.Class1797();
			@class.playerOwner_0 = this;
			@class.quickUseController = quickUseController;
			this.HandsInputTranslator = null;
			@class.previousItem = this.PreviousItem;
			@class.quickUseController.SetOnUsedCallback(new Callback<IOnHandsUseCallback>(@class.method_0));
		}

		// Token: 0x06009B9E RID: 39838 RVA: 0x004D281C File Offset: 0x004D0A1C
		public virtual void SetHandsController(IFirearmHandsController controller)
		{
			Class1730 handsInputTranslator = new Class1730(this.Player, controller);
			this.HandsInputTranslator = handsInputTranslator;
			if (this.Player.MovementContext.StationaryWeapon == null || this.Player.MovementContext.StationaryWeapon.Item != controller.Item)
			{
				this.PreviousItem = controller.Item;
			}
		}

		// Token: 0x06009B9F RID: 39839 RVA: 0x004D2880 File Offset: 0x004D0A80
		public virtual void SetHandsController(IHandsThrowController grenadeController)
		{
			PlayerOwner.Class1798 @class = new PlayerOwner.Class1798();
			@class.playerOwner_0 = this;
			@class.grenadeController = grenadeController;
			GInterface232 handsInputTranslator = this.GrenadeInputTranslatorFactory(@class.grenadeController);
			this.HandsInputTranslator = handsInputTranslator;
			@class.previousItem = this.PreviousItem;
			this.PreviousItem = @class.grenadeController.Item;
			@class.grenadeController.SetOnUsedCallback(new Callback<IHandsThrowController>(@class.method_0));
		}

		// Token: 0x06009BA0 RID: 39840 RVA: 0x004D28EC File Offset: 0x004D0AEC
		public virtual void SetHandsController(GInterface202 usableItemController)
		{
			Class1744 handsInputTranslator = new Class1744(usableItemController);
			this.HandsInputTranslator = handsInputTranslator;
			this.PreviousItem = usableItemController.Item;
		}

		// Token: 0x06009BA1 RID: 39841 RVA: 0x001DF480 File Offset: 0x001DD680
		public virtual GInterface232 GrenadeInputTranslatorFactory(IHandsThrowController grenadeController)
		{
			return new Class1742(grenadeController);
		}

		// Token: 0x06009BA2 RID: 39842 RVA: 0x004D2914 File Offset: 0x004D0B14
		public virtual void SetHandsController(IKnifeController knifeController)
		{
			Class1743 handsInputTranslator = new Class1743(knifeController);
			this.HandsInputTranslator = handsInputTranslator;
			this.PreviousItem = knifeController.Knife.Item;
		}

		// Token: 0x06009BA3 RID: 39843 RVA: 0x004D2940 File Offset: 0x004D0B40
		public virtual void SetHandsController(GInterface198 controller)
		{
			Class1745 handsInputTranslator = new Class1745(controller);
			this.HandsInputTranslator = handsInputTranslator;
			this.PreviousItem = controller.Item;
		}

		// Token: 0x06009BA4 RID: 39844 RVA: 0x004D2968 File Offset: 0x004D0B68
		public virtual void SetHandsController(GInterface203 medsController)
		{
			PlayerOwner.Class1799 @class = new PlayerOwner.Class1799();
			@class.playerOwner_0 = this;
			@class.medsController = medsController;
			Class1746 handsInputTranslator = new Class1746(@class.medsController);
			this.HandsInputTranslator = handsInputTranslator;
			@class.previousItem = ((!this.Player.IsInBufferZone || this.Player.CanManipulateWithHandsInBufferZone) ? this.PreviousItem : null);
			@class.medsController.SetOnUsedCallback(new Callback<IOnHandsUseCallback>(@class.method_0));
		}

		// Token: 0x06009BA5 RID: 39845 RVA: 0x004D29DC File Offset: 0x004D0BDC
		public virtual void SetHandsController(GInterface206 grenadeQuickUseController)
		{
			PlayerOwner.Class1800 @class = new PlayerOwner.Class1800();
			@class.playerOwner_0 = this;
			@class.grenadeQuickUseController = grenadeQuickUseController;
			this.HandsInputTranslator = null;
			@class.previousItem = this.PreviousItem;
			@class.grenadeQuickUseController.SetOnUsedCallback(new Callback<GInterface205<ThrowWeapItemClass>>(@class.method_0));
		}

		// Token: 0x06009BA6 RID: 39846 RVA: 0x004D2A28 File Offset: 0x004D0C28
		public virtual void SetHandsController(GInterface207 quickKnifeKickController)
		{
			PlayerOwner.Class1801 @class = new PlayerOwner.Class1801();
			@class.playerOwner_0 = this;
			@class.quickKnifeKickController = quickKnifeKickController;
			this.HandsInputTranslator = null;
			@class.previousItem = this.PreviousItem;
			@class.quickKnifeKickController.SetOnUsedCallback(new Callback<GInterface205<KnifeItemClass>>(@class.method_0));
		}

		// Token: 0x06009BA7 RID: 39847 RVA: 0x004D2A74 File Offset: 0x004D0C74
		public void method_2([CanBeNull] Item previousItem, object controller)
		{
			if (previousItem != null && (this.Player.HandsController == controller || this.Player.HandsController == null) && (!this.Player.IsInBufferZone || this.Player.CanManipulateWithHandsInBufferZone))
			{
				this.Player.SetInHands(previousItem, new Callback<IHandsController>(PlayerOwner.Class1795.class1795_0.method_1));
				return;
			}
			this.Player.SetEmptyHands(new Callback<GInterface198>(PlayerOwner.Class1795.class1795_0.method_2));
		}

		// Token: 0x06009BA8 RID: 39848 RVA: 0x001DF488 File Offset: 0x001DD688
		public virtual void ResetHands()
		{
			this.HandsInputTranslator = null;
		}

		// Token: 0x06009BA9 RID: 39849 RVA: 0x001DF491 File Offset: 0x001DD691
		public static bool smethod_1(ECommand command)
		{
			return false;
		}

		// Token: 0x06009BAA RID: 39850 RVA: 0x004D2B18 File Offset: 0x004D0D18
		[CanBeNull]
		public KeyComponent GetKey(WorldInteractiveObject worldInteractiveObject)
		{
			PlayerOwner.Class1802 @class = new PlayerOwner.Class1802();
			@class.worldInteractiveObject = worldInteractiveObject;
			return this.Player.InventoryController.Inventory.Equipment.GetItemComponentsInChildren(false).FirstOrDefault(new Func<KeyComponent, bool>(@class.method_0));
		}

		// Token: 0x06009BAB RID: 39851 RVA: 0x001DF494 File Offset: 0x001DD694
		public IEnumerable<KeycardComponent> GetAllKeyCards()
		{
			return this.Player.InventoryController.Inventory.Equipment.GetItemComponentsInChildren(false);
		}

		// Token: 0x06009BAC RID: 39852 RVA: 0x001DF4B1 File Offset: 0x001DD6B1
		public virtual void CleanupOnDestroy()
		{
			this.OnDestroyCompositeDisposable.Dispose();
		}

		// Token: 0x06009BAF RID: 39855 RVA: 0x001DF4EC File Offset: 0x001DD6EC
		[CompilerGenerated]
		public void method_3(bool x)
		{
			this.class1728_0.InvertX = x;
		}

		// Token: 0x06009BB0 RID: 39856 RVA: 0x001DF4FA File Offset: 0x001DD6FA
		[CompilerGenerated]
		public void method_4(bool y)
		{
			this.class1728_0.InvertY = y;
		}

		// Token: 0x04007DEE RID: 32238
		private static readonly WaitForSeconds waitForSeconds_0 = new WaitForSeconds(3f);

		// Token: 0x04007DEF RID: 32239
		protected static readonly HashSet<ECommand> ignoredCommands = new HashSet<ECommand>();

		// Token: 0x04007DF0 RID: 32240
		protected readonly CompositeDisposableClass OnDestroyCompositeDisposable = new CompositeDisposableClass();

		// Token: 0x04007DF1 RID: 32241
		[CompilerGenerated]
		private PlayerOwner.EState estate_0;

		// Token: 0x04007DF2 RID: 32242
		private Class1728 class1728_0;

		// Token: 0x04007DF3 RID: 32243
		[CompilerGenerated]
		private GInterface231 ginterface231_0;

		// Token: 0x04007DF4 RID: 32244
		[CompilerGenerated]
		private GInterface232 ginterface232_0;

		// Token: 0x04007DF5 RID: 32245
		[CompilerGenerated]
		private Player player_0;

		// Token: 0x04007DF6 RID: 32246
		[CompilerGenerated]
		private IInputTree iInputTree;

		// Token: 0x04007DF7 RID: 32247
		[CanBeNull]
		public Item PreviousItem;

		// Token: 0x04007DF8 RID: 32248
		private Coroutine coroutine_0;

		// Token: 0x04007DF9 RID: 32249
		private Action action_0;

		// Token: 0x04007DFA RID: 32250
		private Action action_1;

		// Token: 0x02002C97 RID: 11415
		public enum EState
		{
			// Token: 0x0400FAE8 RID: 64232
			None,
			// Token: 0x0400FAE9 RID: 64233
			Started,
			// Token: 0x0400FAEA RID: 64234
			Stopped
		}

		// Token: 0x02002C98 RID: 11416
		[CompilerGenerated]
		[Serializable]
		public class Class1795
		{
			// Token: 0x0601315C RID: 78172 RVA: 0x002475EC File Offset: 0x002457EC
			public void method_0(Result<IHandsController> result)
			{
			}

			// Token: 0x0601315D RID: 78173 RVA: 0x002475EE File Offset: 0x002457EE
			public void method_1(Result<IHandsController> result)
			{
			}

			// Token: 0x0601315E RID: 78174 RVA: 0x002475F0 File Offset: 0x002457F0
			public void method_2(Result<GInterface198> result)
			{
			}

			// Token: 0x0400FAEB RID: 64235
			public static readonly PlayerOwner.Class1795 class1795_0 = new PlayerOwner.Class1795();

			// Token: 0x0400FAEC RID: 64236
			public static Callback<IHandsController> callback_0;

			// Token: 0x0400FAED RID: 64237
			public static Callback<IHandsController> callback_1;

			// Token: 0x0400FAEE RID: 64238
			public static Callback<GInterface198> callback_2;
		}

		// Token: 0x02002C99 RID: 11417
		[CompilerGenerated]
		public class Class1796
		{
			// Token: 0x06013160 RID: 78176 RVA: 0x006B1C90 File Offset: 0x006AFE90
			public void method_0()
			{
				this.playerInputTranslator.OnMakeBindAction -= this.playerOwner_0.MakeBindActionHandler;
				this.playerInputTranslator.OnMumbleStatusChanged -= this.playerOwner_0.MumbleStatusChangedHandler;
				this.playerInputTranslator.OnMumbleDropdownStatusChanged -= this.playerOwner_0.MumbleDropdownChangedHandler;
				this.playerInputTranslator.OnQuickMumble -= this.playerOwner_0.QuickMumbleHandler;
			}

			// Token: 0x0400FAEF RID: 64239
			public GInterface231 playerInputTranslator;

			// Token: 0x0400FAF0 RID: 64240
			public PlayerOwner playerOwner_0;
		}

		// Token: 0x02002C9A RID: 11418
		[CompilerGenerated]
		public class Class1797
		{
			// Token: 0x06013162 RID: 78178 RVA: 0x00247602 File Offset: 0x00245802
			public void method_0(Result<IOnHandsUseCallback> resultController)
			{
				this.playerOwner_0.method_2(this.previousItem, this.quickUseController);
			}

			// Token: 0x0400FAF1 RID: 64241
			public PlayerOwner playerOwner_0;

			// Token: 0x0400FAF2 RID: 64242
			public Item previousItem;

			// Token: 0x0400FAF3 RID: 64243
			public IOnHandsUseCallback quickUseController;
		}

		// Token: 0x02002C9B RID: 11419
		[CompilerGenerated]
		public class Class1798
		{
			// Token: 0x06013164 RID: 78180 RVA: 0x00247623 File Offset: 0x00245823
			public void method_0(Result<IHandsThrowController> resultController)
			{
				this.playerOwner_0.method_2(this.previousItem, this.grenadeController);
			}

			// Token: 0x0400FAF4 RID: 64244
			public PlayerOwner playerOwner_0;

			// Token: 0x0400FAF5 RID: 64245
			public Item previousItem;

			// Token: 0x0400FAF6 RID: 64246
			public IHandsThrowController grenadeController;
		}

		// Token: 0x02002C9C RID: 11420
		[CompilerGenerated]
		public class Class1799
		{
			// Token: 0x06013166 RID: 78182 RVA: 0x00247644 File Offset: 0x00245844
			public void method_0(Result<IOnHandsUseCallback> resultController)
			{
				this.playerOwner_0.method_2(this.previousItem, this.medsController);
			}

			// Token: 0x0400FAF7 RID: 64247
			public PlayerOwner playerOwner_0;

			// Token: 0x0400FAF8 RID: 64248
			public Item previousItem;

			// Token: 0x0400FAF9 RID: 64249
			public GInterface203 medsController;
		}

		// Token: 0x02002C9D RID: 11421
		[CompilerGenerated]
		public class Class1800
		{
			// Token: 0x06013168 RID: 78184 RVA: 0x00247665 File Offset: 0x00245865
			public void method_0(Result<GInterface205<ThrowWeapItemClass>> resultController)
			{
				this.playerOwner_0.method_2(this.previousItem, this.grenadeQuickUseController);
			}

			// Token: 0x0400FAFA RID: 64250
			public PlayerOwner playerOwner_0;

			// Token: 0x0400FAFB RID: 64251
			public Item previousItem;

			// Token: 0x0400FAFC RID: 64252
			public GInterface206 grenadeQuickUseController;
		}

		// Token: 0x02002C9E RID: 11422
		[CompilerGenerated]
		public class Class1801
		{
			// Token: 0x0601316A RID: 78186 RVA: 0x00247686 File Offset: 0x00245886
			public void method_0(Result<GInterface205<KnifeItemClass>> resultController)
			{
				this.playerOwner_0.method_2(this.previousItem, this.quickKnifeKickController);
			}

			// Token: 0x0400FAFD RID: 64253
			public PlayerOwner playerOwner_0;

			// Token: 0x0400FAFE RID: 64254
			public Item previousItem;

			// Token: 0x0400FAFF RID: 64255
			public GInterface207 quickKnifeKickController;
		}

		// Token: 0x02002C9F RID: 11423
		[CompilerGenerated]
		public class Class1802
		{
			// Token: 0x0601316C RID: 78188 RVA: 0x002476A7 File Offset: 0x002458A7
			public bool method_0(KeyComponent x)
			{
				return x.Template.KeyId == this.worldInteractiveObject.KeyId;
			}

			// Token: 0x0400FB00 RID: 64256
			public WorldInteractiveObject worldInteractiveObject;
		}
	}
}
