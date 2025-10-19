using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.InputSystem
{
	// Token: 0x02001383 RID: 4995
	public class InputManager : MonoBehaviour
	{
		// Token: 0x17001788 RID: 6024
		// (get) Token: 0x06009FB6 RID: 40886 RVA: 0x001E2326 File Offset: 0x001E0526
		// (set) Token: 0x06009FB7 RID: 40887 RVA: 0x001E232E File Offset: 0x001E052E
		public GDelegate77 TranslateDelegate { get; set; }

		// Token: 0x06009FB8 RID: 40888 RVA: 0x001E2337 File Offset: 0x001E0537
		public static InputManager Create(KeyGroup[] keyGroups, AxisGroup[] settingsAxisGroups, float doubleClickTime, bool deliverInputOnUpdates)
		{
			return InputManager.smethod_0(new GameObject("___Input"), keyGroups, settingsAxisGroups, doubleClickTime, deliverInputOnUpdates);
		}

		// Token: 0x06009FB9 RID: 40889 RVA: 0x001E234C File Offset: 0x001E054C
		public static InputManager smethod_0(GameObject gameObject, KeyGroup[] keyGroups, AxisGroup[] settingsAxisGroups, float doubleClickTime, bool deliverInputOnUpdates)
		{
			InputManager inputManager = gameObject.AddComponent<InputManager>();
			inputManager.method_0(keyGroups, settingsAxisGroups, doubleClickTime);
			inputManager.DeliverInputOnUpdates = deliverInputOnUpdates;
			return inputManager;
		}

		// Token: 0x06009FBA RID: 40890 RVA: 0x001E2365 File Offset: 0x001E0565
		public static void UpdateBindings(KeyGroup[] keyGroups, AxisGroup[] settingsAxisGroups, float doubleClickTimeout)
		{
			InputBindingsDataClass inputBindingsDataClass = InputManager.inputBindingsDataClass;
			if (inputBindingsDataClass == null)
			{
				return;
			}
			inputBindingsDataClass.UpdateBindings(keyGroups, settingsAxisGroups, doubleClickTimeout);
		}

		// Token: 0x06009FBB RID: 40891 RVA: 0x004DF280 File Offset: 0x004DD480
		public void method_0(KeyGroup[] keyGroups, AxisGroup[] settingsAxisGroups, float doubleClickTime)
		{
			InputManager.inputBindingsDataClass = new InputBindingsDataClass();
			InputBindingsDataClass inputBindingsDataClass = InputManager.inputBindingsDataClass;
			KeyBindingClass[] array = new KeyBindingClass[116];
			array[0] = new DeleteNoteDescriptorClass(EGameKey.Shoot, ECommand.ToggleShooting, ECommand.EndShooting, -1);
			array[1] = new DeleteNoteDescriptorClass(EGameKey.Aim, ECommand.ToggleAlternativeShooting, ECommand.EndAlternativeShooting, -1)
			{
				OnSetKeys = new Action<KeyBindingClass, IEnumerable<KeyBindingClass>>(InputManager.smethod_1)
			};
			array[2] = new DeleteNoteDescriptorClass(EGameKey.HighThrow, ECommand.TryHighThrow, ECommand.FinishHighThrow, -1)
			{
				OnSetKeys = new Action<KeyBindingClass, IEnumerable<KeyBindingClass>>(InputManager.smethod_1)
			};
			array[3] = new DeleteNoteDescriptorClass(EGameKey.LowThrow, ECommand.TryLowThrow, ECommand.FinishLowThrow, -1)
			{
				OnSetKeys = new Action<KeyBindingClass, IEnumerable<KeyBindingClass>>(InputManager.smethod_1)
			};
			array[4] = new KeyBindingClass(EGameKey.ChangeAimScope, ECommand.ChangeScope, -1);
			array[5] = new KeyBindingClass(EGameKey.ChangeAimScopeMagnification, ECommand.ChangeScopeMagnification, -1);
			array[6] = new KeyBindingClass(EGameKey.ScopeZoomIn, ECommand.ScopeZoomIn, -1);
			array[7] = new KeyBindingClass(EGameKey.ScopeZoomOut, ECommand.ScopeZoomOut, -1);
			array[8] = new KeyBindingClass(EGameKey.Next, ECommand.ScrollNext, -1);
			array[9] = new KeyBindingClass(EGameKey.NextWalkPose, ECommand.NextWalkPose, -1);
			array[10] = new KeyBindingClass(EGameKey.NextMagazine, ECommand.NextMagazine, -1);
			array[11] = new KeyBindingClass(EGameKey.Previous, ECommand.ScrollPrevious, -1);
			array[12] = new KeyBindingClass(EGameKey.PreviousWalkPose, ECommand.PreviousWalkPose, -1);
			array[13] = new KeyBindingClass(EGameKey.PreviousMagazine, ECommand.PreviousMagazine, -1);
			array[14] = new DeleteNoteDescriptorClass(EGameKey.Interact, ECommand.BeginInteracting, ECommand.EndInteracting, -1);
			array[15] = new KeyBindingClass(EGameKey.ThrowGrenade, ECommand.ThrowGrenade, -1);
			array[16] = new KeyBindingClass(EGameKey.PressThrowGrenade, ECommand.PressThrowGrenade, -1);
			array[17] = new KeyBindingClass(EGameKey.ReloadWeapon, ECommand.ReloadWeapon, -1);
			array[18] = new KeyBindingClass(EGameKey.QuickReloadWeapon, ECommand.QuickReloadWeapon, -1);
			array[19] = new KeyBindingClass(EGameKey.DropBackpack, ECommand.DropBackpack, -1);
			array[20] = new KeyBindingClass(EGameKey.ShootingMode, ECommand.ChangeWeaponMode, -1);
			array[21] = new KeyBindingClass(EGameKey.ForceAutoWeaponMode, ECommand.ForceAutoWeaponMode, -1);
			array[22] = new KeyBindingClass(EGameKey.CheckFireMode, ECommand.CheckFireMode, 10);
			array[23] = new DeleteNoteDescriptorClass(EGameKey.Sprint, ECommand.ToggleSprinting, ECommand.EndSprinting, -2);
			array[24] = new DeleteNoteDescriptorClass(EGameKey.Breath, ECommand.ToggleBreathing, ECommand.EndBreathing, -1);
			array[25] = new KeyBindingClass(EGameKey.ExamineWeapon, ECommand.ExamineWeapon, -1);
			array[26] = new KeyBindingClass(EGameKey.FoldStock, ECommand.FoldStock, 11);
			array[27] = new KeyBindingClass(EGameKey.Tactical, ECommand.ToggleTacticalDevice, -1);
			array[28] = new KeyBindingClass(EGameKey.ReleaseTactical, ECommand.ReleaseTactical, -1)
			{
				OnSetKeys = new Action<KeyBindingClass, IEnumerable<KeyBindingClass>>(InputManager.smethod_2)
			};
			array[29] = new KeyBindingClass(EGameKey.ToggleTacticalInteraction, ECommand.ToggleTacticalInteraction, -1);
			array[30] = new KeyBindingClass(EGameKey.NextTacticalDevice, ECommand.NextTacticalDevice, -1);
			array[31] = new KeyBindingClass(EGameKey.CheckAmmo, ECommand.CheckAmmo, 12);
			array[32] = new KeyBindingClass(EGameKey.CheckChamber, ECommand.CheckChamber, 13);
			array[33] = new KeyBindingClass(EGameKey.ChamberUnload, ECommand.ChamberUnload, 14);
			array[34] = new KeyBindingClass(EGameKey.UnloadMagazine, ECommand.UnloadMagazine, 15);
			array[35] = new DeleteNoteDescriptorClass(EGameKey.Walk, ECommand.ToggleWalk, ECommand.EndWalk, -1);
			array[36] = new KeyBindingClass(EGameKey.ToggleGoggles, ECommand.ToggleGoggles, -1);
			array[37] = new KeyBindingClass(EGameKey.ToggleHeadLight, ECommand.ToggleHeadLight, -1);
			array[38] = new KeyBindingClass(EGameKey.SwitchHeadLight, ECommand.SwitchHeadLight, -1);
			array[39] = new KeyBindingClass(EGameKey.WatchTime, ECommand.DisplayTimer, -1);
			array[40] = new KeyBindingClass(EGameKey.WatchTimerAndExits, ECommand.DisplayTimerAndExits, -1);
			array[41] = new KeyBindingClass(EGameKey.Inventory, ECommand.ToggleInventory, -1);
			array[42] = new KeyBindingClass(EGameKey.Knife, ECommand.SelectKnife, -1);
			array[43] = new KeyBindingClass(EGameKey.QuickKnife, ECommand.QuickKnifeKick, -1);
			array[44] = new KeyBindingClass(EGameKey.Jump, ECommand.Jump, -1);
			array[45] = new DeleteNoteDescriptorClass(EGameKey.Vaulting, ECommand.Vaulting, ECommand.VaultingEnd, -1);
			array[46] = new KeyBindingClass(EGameKey.Nidnod, ECommand.ResetLookDirection, -1);
			array[47] = new KeyBindingClass(EGameKey.PrimaryWeaponFirst, ECommand.SelectFirstPrimaryWeapon, -1);
			array[48] = new KeyBindingClass(EGameKey.PrimaryWeaponSecond, ECommand.SelectSecondPrimaryWeapon, -1);
			array[49] = new KeyBindingClass(EGameKey.SecondaryWeapon, ECommand.SelectSecondaryWeapon, -1);
			array[50] = new KeyBindingClass(EGameKey.QuickSecondaryWeapon, ECommand.QuickSelectSecondaryWeapon, -1);
			array[51] = new KeyBindingClass(EGameKey.ChangePointOfView, ECommand.ChangePointOfView, -1);
			array[52] = new KeyBindingClass(EGameKey.Escape, ECommand.Escape, -1);
			int num = 53;
			DeleteNoteDescriptorClass deleteNoteDescriptorClass = new DeleteNoteDescriptorClass(EGameKey.Duck, ECommand.ToggleDuck, ECommand.RestorePose, -1);
			deleteNoteDescriptorClass.OnSetKeys = new Action<KeyBindingClass, IEnumerable<KeyBindingClass>>(InputManager.Class1883.class1883_0.method_0);
			array[num] = deleteNoteDescriptorClass;
			array[54] = new KeyBindingClass(EGameKey.Prone, ECommand.ToggleProne, -1);
			array[55] = new KeyBindingClass(EGameKey.Slot4, ECommand.SelectFastSlot4, -1);
			array[56] = new KeyBindingClass(EGameKey.Slot5, ECommand.SelectFastSlot5, -1);
			array[57] = new KeyBindingClass(EGameKey.Slot6, ECommand.SelectFastSlot6, -1);
			array[58] = new KeyBindingClass(EGameKey.Slot7, ECommand.SelectFastSlot7, -1);
			array[59] = new KeyBindingClass(EGameKey.Slot8, ECommand.SelectFastSlot8, -1);
			array[60] = new KeyBindingClass(EGameKey.Slot9, ECommand.SelectFastSlot9, -1);
			array[61] = new KeyBindingClass(EGameKey.Slot0, ECommand.SelectFastSlot0, -1);
			array[62] = new KeyBindingClass(EGameKey.PressSlot4, ECommand.PressSlot4, -1);
			array[63] = new KeyBindingClass(EGameKey.PressSlot5, ECommand.PressSlot5, -1);
			array[64] = new KeyBindingClass(EGameKey.PressSlot6, ECommand.PressSlot6, -1);
			array[65] = new KeyBindingClass(EGameKey.PressSlot7, ECommand.PressSlot7, -1);
			array[66] = new KeyBindingClass(EGameKey.PressSlot8, ECommand.PressSlot8, -1);
			array[67] = new KeyBindingClass(EGameKey.PressSlot9, ECommand.PressSlot9, -1);
			array[68] = new KeyBindingClass(EGameKey.PressSlot0, ECommand.PressSlot0, -1);
			array[69] = new DeleteNoteDescriptorClass(EGameKey.LeanLockLeft, ECommand.ToggleLeanLeft, ECommand.EndLeanLeft, -1);
			array[70] = new DeleteNoteDescriptorClass(EGameKey.LeanLockRight, ECommand.ToggleLeanRight, ECommand.EndLeanRight, -1);
			array[71] = new DeleteNoteDescriptorClass(EGameKey.BlindShootAbove, ECommand.ToggleBlindAbove, ECommand.BlindShootEnd, 99);
			array[72] = new DeleteNoteDescriptorClass(EGameKey.BlindShootRight, ECommand.ToggleBlindRight, ECommand.BlindShootEnd, 99);
			array[73] = new DeleteNoteDescriptorClass(EGameKey.StepLeft, ECommand.ToggleStepLeft, ECommand.ReturnFromLeftStep, -1);
			array[74] = new DeleteNoteDescriptorClass(EGameKey.StepRight, ECommand.ToggleStepRight, ECommand.ReturnFromRightStep, -1);
			array[75] = new DeleteNoteDescriptorClass(EGameKey.Mumble, ECommand.MumbleToggle, ECommand.MumbleEnd, -1);
			array[76] = new DeleteNoteDescriptorClass(EGameKey.MumbleDropdown, ECommand.ToggleMumbleDropdown, ECommand.MumbleDropdownHide, -1);
			array[77] = new KeyBindingClass(EGameKey.MumbleQuick, ECommand.QuickMumbleStart, -1);
			array[78] = new KeyBindingClass(EGameKey.F1, ECommand.F1, -1);
			array[79] = new KeyBindingClass(EGameKey.F2, ECommand.F2, -1);
			array[80] = new KeyBindingClass(EGameKey.F3, ECommand.F3, -1);
			array[81] = new KeyBindingClass(EGameKey.F4, ECommand.F4, -1);
			array[82] = new KeyBindingClass(EGameKey.F5, ECommand.F5, -1);
			array[83] = new KeyBindingClass(EGameKey.F6, ECommand.F6, -1);
			array[84] = new KeyBindingClass(EGameKey.F7, ECommand.F7, -1);
			array[85] = new KeyBindingClass(EGameKey.F8, ECommand.F8, -1);
			array[86] = new KeyBindingClass(EGameKey.F9, ECommand.F9, -1);
			array[87] = new KeyBindingClass(EGameKey.F10, ECommand.F10, -1);
			array[88] = new KeyBindingClass(EGameKey.F11, ECommand.F11, -1);
			array[89] = new KeyBindingClass(EGameKey.F12, ECommand.F12, -1);
			array[90] = new KeyBindingClass(EGameKey.DoubleF1, ECommand.DoubleF1, -1);
			array[91] = new KeyBindingClass(EGameKey.DoubleF2, ECommand.DoubleF2, -1);
			array[92] = new KeyBindingClass(EGameKey.DoubleF3, ECommand.DoubleF3, -1);
			array[93] = new KeyBindingClass(EGameKey.DoubleF4, ECommand.DoubleF4, -1);
			array[94] = new KeyBindingClass(EGameKey.DoubleF5, ECommand.DoubleF5, -1);
			array[95] = new KeyBindingClass(EGameKey.DoubleF6, ECommand.DoubleF6, -1);
			array[96] = new KeyBindingClass(EGameKey.DoubleF7, ECommand.DoubleF7, -1);
			array[97] = new KeyBindingClass(EGameKey.DoubleF8, ECommand.DoubleF8, -1);
			array[98] = new KeyBindingClass(EGameKey.DoubleF9, ECommand.DoubleF9, -1);
			array[99] = new KeyBindingClass(EGameKey.DoubleF10, ECommand.DoubleF10, -1);
			array[100] = new KeyBindingClass(EGameKey.DoubleF11, ECommand.DoubleF11, -1);
			array[101] = new KeyBindingClass(EGameKey.DoubleF12, ECommand.DoubleF12, -1);
			array[102] = new KeyBindingClass(EGameKey.OpticCalibrationSwitchUp, ECommand.OpticCalibrationSwitchUp, -1);
			array[103] = new KeyBindingClass(EGameKey.OpticCalibrationSwitchDown, ECommand.OpticCalibrationSwitchDown, -1);
			array[104] = new KeyBindingClass(EGameKey.MakeScreenshot, ECommand.MakeScreenshot, -1);
			array[105] = new KeyBindingClass(EGameKey.Enter, ECommand.Enter, -1);
			array[106] = new KeyBindingClass(EGameKey.ToggleInfo, ECommand.ToggleInfo, -1);
			array[107] = new KeyBindingClass(EGameKey.Console, ECommand.ShowConsole, -1);
			array[108] = new KeyBindingClass(EGameKey.ThrowItem, ECommand.ThrowItem, -1);
			array[109] = new KeyBindingClass(EGameKey.LeftStance, ECommand.LeftStanceToggle, -1);
			array[110] = new KeyBindingClass(EGameKey.ToggleVoip, ECommand.ToggleVoip, -1);
			array[111] = new DeleteNoteDescriptorClass(EGameKey.PushToTalk, ECommand.ToggleTalk, ECommand.StopTalk, -1);
			array[112] = new KeyBindingClass(EGameKey.WeaponMounting, ECommand.WeaponMounting, -1);
			array[113] = new KeyBindingClass(EGameKey.ToggleBipods, ECommand.ToggleBipods, -1);
			array[114] = new DeleteNoteDescriptorClass(EGameKey.TogglePinMode, ECommand.TogglePinMode, ECommand.ExitPinLockMode, -1);
			array[115] = new DeleteNoteDescriptorClass(EGameKey.ToggleLockMode, ECommand.ToggleLockMode, ECommand.ExitPinLockMode, -1);
			inputBindingsDataClass.SetCombinations(doubleClickTime, array);
			InputManager.inputBindingsDataClass.SetAxis(new GClass2409[]
			{
				new GClass2409(EAxis.MoveX),
				new GClass2409(EAxis.MoveY),
				new GClass2409(EAxis.LookX, EGameKey.Nidnod),
				new GClass2409(EAxis.LookY, EGameKey.Nidnod),
				new GClass2409(EAxis.TurnX),
				new GClass2409(EAxis.TurnY),
				new GClass2409(EAxis.LeanX)
			});
			InputManager.UpdateBindings(keyGroups, settingsAxisGroups, doubleClickTime);
		}

		// Token: 0x06009FBC RID: 40892 RVA: 0x004DFA24 File Offset: 0x004DDC24
		public void Awake()
		{
			if (InputManager.gameObject_0 != null)
			{
				Debug.LogError("InputManager already exists at " + InputManager.gameObject_0.transform.GetFullPath(true) + ", are you sure you want another one?");
				base.gameObject.SetActive(false);
				return;
			}
			InputManager.gameObject_0 = base.gameObject;
			this.bool_0 = true;
			this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3565>(new Action<GClass3565>(this.method_4));
		}

		// Token: 0x06009FBD RID: 40893 RVA: 0x004DFAA0 File Offset: 0x004DDCA0
		public void Start()
		{
			foreach (EAxis eaxis in GClass866<EAxis>.Values)
			{
				this.float_0[(int)eaxis] = 0f;
			}
			Action<bool> cursorVisibilityChanged = this.CursorVisibilityChanged;
			if (cursorVisibilityChanged == null)
			{
				return;
			}
			cursorVisibilityChanged(true);
		}

		// Token: 0x06009FBE RID: 40894 RVA: 0x004DFB04 File Offset: 0x004DDD04
		public void Update()
		{
			InputManager.inputBindingsDataClass.UpdateInput(this.list_0, this.float_0, Time.deltaTime);
			bool flag = this.ecursorResult_0 != ECursorResult.LockCursor | this.bool_2;
			if (Cursor.visible != flag)
			{
				Action<bool> cursorVisibilityChanged = this.CursorVisibilityChanged;
				if (cursorVisibilityChanged != null)
				{
					cursorVisibilityChanged(flag);
				}
			}
			if (this.SuperSmooth)
			{
				this.method_3(this.list_1, this.float_0);
			}
			this.bool_1 = true;
			if (this.DeliverInputOnUpdates)
			{
				this.method_2();
			}
		}

		// Token: 0x06009FBF RID: 40895 RVA: 0x001E2379 File Offset: 0x001E0579
		public void FixedUpdate()
		{
			if (this.DeliverInputOnUpdates)
			{
				return;
			}
			this.method_2();
		}

		// Token: 0x06009FC0 RID: 40896 RVA: 0x001E238A File Offset: 0x001E058A
		public void method_1(GClass3565 calledEvent)
		{
			this.bool_2 = calledEvent.Show;
		}

		// Token: 0x06009FC1 RID: 40897 RVA: 0x001E2398 File Offset: 0x001E0598
		public void method_2()
		{
			if (!this.bool_1)
			{
				this.list_0.Clear();
			}
			this.bool_1 = false;
			this.method_3(this.list_0, this.float_0);
		}

		// Token: 0x06009FC2 RID: 40898 RVA: 0x004DFB8C File Offset: 0x004DDD8C
		public void method_3(List<ECommand> commandsList, float[] axesList)
		{
			this.ecursorResult_0 = ECursorResult.Ignore;
			if (this.TranslateDelegate == null)
			{
				return;
			}
			float[] array = axesList;
			this.TranslateDelegate(commandsList, ref array, ref this.ecursorResult_0);
		}

		// Token: 0x06009FC3 RID: 40899 RVA: 0x001E23C6 File Offset: 0x001E05C6
		public void OnDestroy()
		{
			this.action_0();
			if (this.bool_0)
			{
				InputManager.gameObject_0 = null;
			}
		}

		// Token: 0x06009FC6 RID: 40902 RVA: 0x001E242D File Offset: 0x001E062D
		[CompilerGenerated]
		public static void smethod_1(KeyBindingClass combination, IEnumerable<KeyBindingClass> allCombinations)
		{
			combination.IsImportant = (combination.Type == EPressType.Continuous);
		}

		// Token: 0x06009FC7 RID: 40903 RVA: 0x001E243E File Offset: 0x001E063E
		[CompilerGenerated]
		public static void smethod_2(KeyBindingClass combination, IEnumerable<KeyBindingClass> allCombinations)
		{
			combination.IsImportant = true;
		}

		// Token: 0x06009FC8 RID: 40904 RVA: 0x001E2447 File Offset: 0x001E0647
		[CompilerGenerated]
		public void method_4(GClass3565 raisedEvent)
		{
			this.method_1(raisedEvent);
		}

		// Token: 0x0400829A RID: 33434
		public static readonly EKeyPress[,] UpdateInputMatrix = new EKeyPress[,]
		{
			{
				EKeyPress.None,
				EKeyPress.Up,
				EKeyPress.Up,
				EKeyPress.None
			},
			{
				EKeyPress.Down,
				EKeyPress.Hold,
				EKeyPress.Hold,
				EKeyPress.Down
			}
		};

		// Token: 0x0400829B RID: 33435
		[SerializeField]
		public bool SuperSmooth;

		// Token: 0x0400829C RID: 33436
		[SerializeField]
		public bool DeliverInputOnUpdates;

		// Token: 0x0400829D RID: 33437
		public Action<bool> CursorVisibilityChanged;

		// Token: 0x0400829E RID: 33438
		private static GameObject gameObject_0;

		// Token: 0x0400829F RID: 33439
		private bool bool_0;

		// Token: 0x040082A0 RID: 33440
		private static InputBindingsDataClass inputBindingsDataClass;

		// Token: 0x040082A1 RID: 33441
		private bool bool_1;

		// Token: 0x040082A2 RID: 33442
		private readonly List<ECommand> list_0 = new List<ECommand>(256);

		// Token: 0x040082A3 RID: 33443
		private readonly List<ECommand> list_1 = new List<ECommand>();

		// Token: 0x040082A4 RID: 33444
		private readonly float[] float_0 = new float[GClass866<EAxis>.Count];

		// Token: 0x040082A5 RID: 33445
		[CompilerGenerated]
		private GDelegate77 gdelegate77_0;

		// Token: 0x040082A6 RID: 33446
		private ECursorResult ecursorResult_0;

		// Token: 0x040082A7 RID: 33447
		private bool bool_2;

		// Token: 0x040082A8 RID: 33448
		private Action action_0;

		// Token: 0x02002D21 RID: 11553
		[CompilerGenerated]
		[Serializable]
		public class Class1883
		{
			// Token: 0x060132C1 RID: 78529 RVA: 0x006B7068 File Offset: 0x006B5268
			public void method_0(KeyBindingClass current, IEnumerable<KeyBindingClass> allCombinations)
			{
				InputManager.Class1884 @class = new InputManager.Class1884();
				@class.current = current;
				KeyBindingClass[] array = allCombinations.Where(new Func<KeyBindingClass, bool>(@class.method_0)).ToArray<KeyBindingClass>();
				if (array.Length == 0)
				{
					return;
				}
				KeyBindingClass[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].CalculateFullHash = (@class.current.Type == EPressType.Release);
				}
			}

			// Token: 0x0400FC94 RID: 64660
			public static readonly InputManager.Class1883 class1883_0 = new InputManager.Class1883();

			// Token: 0x0400FC95 RID: 64661
			public static Action<KeyBindingClass, IEnumerable<KeyBindingClass>> action_0;
		}

		// Token: 0x02002D22 RID: 11554
		[CompilerGenerated]
		public class Class1884
		{
			// Token: 0x060132C3 RID: 78531 RVA: 0x00248283 File Offset: 0x00246483
			public bool method_0(KeyBindingClass groupCombination)
			{
				return groupCombination != null && groupCombination.KeysHash == this.current.KeysHash;
			}

			// Token: 0x0400FC96 RID: 64662
			public KeyBindingClass current;
		}
	}
}
