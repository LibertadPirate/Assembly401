using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI.Gestures
{
	// Token: 0x02002071 RID: 8305
	public class GesturesQuickPanel : UIElement
	{
		// Token: 0x17002AB3 RID: 10931
		// (get) Token: 0x0601027F RID: 66175 RVA: 0x00227A80 File Offset: 0x00225C80
		public GesturesDropdownPanel DropdownPanel
		{
			get
			{
				return this._dropdownPanel;
			}
		}

		// Token: 0x17002AB4 RID: 10932
		// (get) Token: 0x06010280 RID: 66176 RVA: 0x00227A88 File Offset: 0x00225C88
		public GesturesMenu GesturesMenu
		{
			get
			{
				return this._gesturesMenu;
			}
		}

		// Token: 0x17002AB5 RID: 10933
		// (get) Token: 0x06010281 RID: 66177 RVA: 0x00616E18 File Offset: 0x00615018
		public EPhraseTrigger EPhraseTrigger_0
		{
			get
			{
				return this.dictionary_0.OrderBy(new Func<KeyValuePair<EPhraseTrigger, int>, int>(GesturesQuickPanel.Class3400.class3400_0.method_0)).ThenBy(new Func<KeyValuePair<EPhraseTrigger, int>, string>(GesturesQuickPanel.Class3400.class3400_0.method_1)).LastOrDefault<KeyValuePair<EPhraseTrigger, int>>().Key;
			}
		}

		// Token: 0x17002AB6 RID: 10934
		// (get) Token: 0x06010282 RID: 66178 RVA: 0x00227A90 File Offset: 0x00225C90
		public bool DropdownPanelActive
		{
			get
			{
				return this._dropdownPanel.DropdownPanelActive;
			}
		}

		// Token: 0x06010283 RID: 66179 RVA: 0x00616E80 File Offset: 0x00615080
		public void Show(GamePlayerOwner owner)
		{
			GesturesQuickPanel.Class3401 @class = new GesturesQuickPanel.Class3401();
			@class.gesturesQuickPanel_0 = this;
			@class.owner = owner;
			this.method_9();
			base.ShowGameObject();
			this.player_0 = @class.owner.Player;
			EPlayerSide side = this.player_0.Profile.Info.Side;
			GClass3936 gesturesStorage = new GClass3936(true, side);
			this.hashSet_0 = new HashSet<EPhraseTrigger>(this.player_0.Speaker.PhrasesBanks.Keys);
			this._gesturesMenu.Init(gesturesStorage, this.hashSet_0, side);
			this.UI.AddDisposable(this._gesturesMenu.OnShow.Subscribe(new Action(this.method_11)));
			this.UI.AddDisposable(this._gesturesMenu.OnClose.Subscribe(new Action(this.method_12)));
			this.UI.AddDisposable(this._gesturesMenu.OnItemSelected.Subscribe(new Action<ValueTuple<int, bool>>(@class.method_0)));
			this.ihealthController_0 = this.player_0.HealthController;
			this.player_0.HealthController.HealthChangedEvent += this.method_2;
			this.player_0.HealthController.EffectStartedEvent += this.method_3;
			this.player_0.HealthController.EffectResidualEvent += this.method_3;
			this.method_10();
			this.UI.BindEvent(this.player_0.OnExitTriggerVisited, new Action(this.method_6));
			this.player_0.PhraseSituation += this.method_0;
			this.player_0.PossibleInteractionsChanged += this.method_1;
			this.method_1();
			ControlSettingsClass settings = Singleton<SharedGameSettingsClass>.Instance.Control.Settings;
			this.Hotkey.text = settings.GetKeyName(EGameKey.MumbleQuick);
			this.DropdownHotkey.text = settings.GetKeyName(EGameKey.MumbleDropdown);
			this.UI.AddDisposable(this._gesturesMenu.OnItemSelected.Subscribe(new Action<ValueTuple<int, bool>>(@class.method_1)));
		}

		// Token: 0x06010284 RID: 66180 RVA: 0x006170A4 File Offset: 0x006152A4
		public void method_0(EPhraseTrigger ePhraseTrigger, int delay)
		{
			GesturesQuickPanel.Class3399 @class = null;
			foreach (GesturesQuickPanel.Class3399 class2 in this.list_0)
			{
				if (class2.Phrase == ePhraseTrigger)
				{
					@class = class2;
					break;
				}
			}
			if (@class != null)
			{
				@class.Expires = Time.time + (float)delay;
			}
			else
			{
				this.list_0.Add(new GesturesQuickPanel.Class3399
				{
					Phrase = ePhraseTrigger,
					Expires = Time.time + (float)delay
				});
			}
			this.list_0.Sort(new Comparison<GesturesQuickPanel.Class3399>(GesturesQuickPanel.Class3400.class3400_0.method_2));
			this.method_7(ePhraseTrigger, true);
		}

		// Token: 0x06010285 RID: 66181 RVA: 0x00227A9D File Offset: 0x00225C9D
		public static bool IsSituationalPhrase(EPhraseTrigger phrase)
		{
			return phrase != EPhraseTrigger.NeedAmmo && GesturesQuickPanel.PhrasePriorities.ContainsKey(phrase);
		}

		// Token: 0x06010286 RID: 66182 RVA: 0x00227AB1 File Offset: 0x00225CB1
		public bool IsPhraseAvailable(EPhraseTrigger phrase)
		{
			return !GesturesQuickPanel.IsSituationalPhrase(phrase) || this.dictionary_0.ContainsKey(phrase);
		}

		// Token: 0x06010287 RID: 66183 RVA: 0x0061716C File Offset: 0x0061536C
		public void Update()
		{
			for (int i = this.list_0.Count - 1; i > -1; i--)
			{
				if (this.list_0[i].Expires < Time.time)
				{
					this.method_7(this.list_0[i].Phrase, false);
					this.list_0.RemoveAt(i);
				}
			}
		}

		// Token: 0x06010288 RID: 66184 RVA: 0x006171D0 File Offset: 0x006153D0
		public void ToggleBindPanel(Player player)
		{
			if (this._gesturesMenu.IsShowing)
			{
				this.CloseBindPanel();
				return;
			}
			this._gesturesMenu.Show();
			this._gesturesVoipPanel.Show(player.VoipController);
			this.method_10();
			this.method_6();
			this.method_1();
		}

		// Token: 0x06010289 RID: 66185 RVA: 0x00227AC9 File Offset: 0x00225CC9
		public void CloseBindPanel()
		{
			this._gesturesMenu.CloseWithSelected();
			this._gesturesVoipPanel.Close();
		}

		// Token: 0x0601028A RID: 66186 RVA: 0x00617220 File Offset: 0x00615420
		public EPhraseTrigger ActivateCommand()
		{
			EPhraseTrigger ephraseTrigger = this.EPhraseTrigger_0;
			if (this.dictionary_0.ContainsKey(ephraseTrigger) && !this.bool_0)
			{
				this.ephraseTrigger_0 = ephraseTrigger;
				Dictionary<EPhraseTrigger, int> dictionary = this.dictionary_0;
				EPhraseTrigger key = ephraseTrigger;
				dictionary[key] -= 10;
				return ephraseTrigger;
			}
			return EPhraseTrigger.PhraseNone;
		}

		// Token: 0x0601028B RID: 66187 RVA: 0x00617270 File Offset: 0x00615470
		public void method_1()
		{
			LootItem lootItem = this.player_0.InteractableObject as LootItem;
			bool flag = lootItem != null && lootItem.ItemOwner.RootItem.GetItemComponent<KeyComponent>() != null;
			bool flag2 = lootItem != null && lootItem.ItemOwner.RootItem is MoneyItemClass;
			bool flag3 = lootItem != null && (lootItem.ItemOwner.RootItem is Weapon || lootItem.ItemOwner.RootItem.GetItemComponent<KnifeComponent>() != null);
			this.method_7(EPhraseTrigger.LootKey, flag);
			this.method_7(EPhraseTrigger.LootMoney, flag2);
			this.method_7(EPhraseTrigger.LootWeapon, flag3);
			this.method_7(EPhraseTrigger.LootGeneric, lootItem != null && !flag && !flag2 && !flag3);
			Corpse x = this.player_0.InteractableObject as Corpse;
			this.method_7(EPhraseTrigger.LootBody, x != null);
			this.method_7(EPhraseTrigger.CheckHim, x != null);
			this.method_7(EPhraseTrigger.LootContainer, this.player_0.InteractableObject as LootableContainer != null);
			Door door = this.player_0.InteractableObject as Door;
			this.method_7(EPhraseTrigger.OpenDoor, door != null);
			this.method_7(EPhraseTrigger.LockedDoor, door != null && (door.DoorState == EDoorState.Locked || door.DoorState == EDoorState.Shut));
			this.method_7(EPhraseTrigger.Cooperation, this.player_0.InteractablePlayer != null);
		}

		// Token: 0x0601028C RID: 66188 RVA: 0x006173F4 File Offset: 0x006155F4
		public void method_2(EBodyPart bodyPart = EBodyPart.Chest, float diff = 0f, DamageInfoStruct damageStats = default(DamageInfoStruct))
		{
			float num = 100f * this.ihealthController_0.GetBodyPartHealth(EBodyPart.Common, false).Normalized;
			this.method_7(EPhraseTrigger.HurtNearDeath, num >= 0f && num <= 15f);
			this.method_7(EPhraseTrigger.HurtHeavy, num > 15f && num <= 40f);
			this.method_7(EPhraseTrigger.HurtMedium, num > 40f && num <= 70f);
			this.method_7(EPhraseTrigger.HurtLight, num > 70f && num < 90f);
		}

		// Token: 0x0601028D RID: 66189 RVA: 0x00617494 File Offset: 0x00615694
		public void method_3(IEffect effect = null)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			if (effect != null)
			{
				if (!(effect is GInterface341))
				{
					if (!(effect is GInterface342))
					{
						if (!(effect is GInterface343))
						{
							if (effect is GInterface344)
							{
								flag4 = true;
							}
						}
						else
						{
							flag3 = true;
						}
					}
					else
					{
						flag2 = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
				flag2 = true;
				flag3 = true;
				flag4 = true;
			}
			if (flag)
			{
				this.method_7(EPhraseTrigger.Bleeding, this.method_4<GInterface341>());
			}
			if (flag2)
			{
				this.method_7(EPhraseTrigger.LegBroken, this.method_5<GInterface342>(new EBodyPart[]
				{
					EBodyPart.LeftLeg,
					EBodyPart.RightLeg
				}));
				this.method_7(EPhraseTrigger.HandBroken, this.method_5<GInterface342>(new EBodyPart[]
				{
					EBodyPart.LeftArm,
					EBodyPart.RightArm
				}));
			}
			if (flag3)
			{
				this.method_7(EPhraseTrigger.Dehydrated, this.method_4<GInterface343>());
			}
			if (flag4)
			{
				this.method_7(EPhraseTrigger.Exhausted, this.method_4<GInterface344>());
			}
		}

		// Token: 0x0601028E RID: 66190 RVA: 0x00227AE1 File Offset: 0x00225CE1
		public bool method_4<T>() where T : class, IEffect
		{
			return this.ihealthController_0.FindActiveEffect<T>(EBodyPart.Common) != null;
		}

		// Token: 0x0601028F RID: 66191 RVA: 0x00227AF7 File Offset: 0x00225CF7
		public bool method_5<T>(params EBodyPart[] bodyParts) where T : class, IEffect
		{
			if (bodyParts.Length == 0)
			{
				return this.ihealthController_0.FindActiveEffect<T>(EBodyPart.Common) != null;
			}
			return bodyParts.Any(new Func<EBodyPart, bool>(this.method_13<T>));
		}

		// Token: 0x06010290 RID: 66192 RVA: 0x00227B24 File Offset: 0x00225D24
		public void method_6()
		{
			this.method_7(EPhraseTrigger.ExitLocated, this.player_0.ExitTriggerZone);
		}

		// Token: 0x06010291 RID: 66193 RVA: 0x00227B39 File Offset: 0x00225D39
		public void method_7(EPhraseTrigger phrase, bool active)
		{
			active &= this.hashSet_0.Contains(phrase);
			if (active)
			{
				this.AddQuickCommand(phrase);
			}
			else
			{
				this.RemoveQuickCommand(phrase);
			}
			this._gesturesMenu.SetPhraseActive(phrase, active);
		}

		// Token: 0x06010292 RID: 66194 RVA: 0x00617554 File Offset: 0x00615754
		public void AddQuickCommand(EPhraseTrigger trigger)
		{
			if (!GesturesQuickPanel.PhrasePriorities.ContainsKey(trigger))
			{
				return;
			}
			if (this.dictionary_0.ContainsKey(trigger))
			{
				if (trigger != EPhraseTrigger.HurtLight && trigger != EPhraseTrigger.HurtMedium && trigger != EPhraseTrigger.HurtHeavy && trigger != EPhraseTrigger.HurtNearDeath)
				{
					this.dictionary_0[trigger] = GesturesQuickPanel.PhrasePriorities[trigger];
				}
				return;
			}
			this._dropdownPanel.AddCommand(trigger);
			this.dictionary_0.Add(trigger, GesturesQuickPanel.PhrasePriorities[trigger]);
			this._quickCommandObject.SetActive(true);
			this.method_8();
		}

		// Token: 0x06010293 RID: 66195 RVA: 0x006175E0 File Offset: 0x006157E0
		public void RemoveQuickCommand(EPhraseTrigger trigger)
		{
			if (!GesturesQuickPanel.PhrasePriorities.ContainsKey(trigger))
			{
				return;
			}
			if (!this.dictionary_0.ContainsKey(trigger))
			{
				return;
			}
			this.dictionary_0.Remove(trigger);
			this._dropdownPanel.RemoveCommand(trigger);
			if (this.dictionary_0.Count <= 0)
			{
				this._quickCommandObject.SetActive(false);
				this.CloseDropdown(null);
				return;
			}
			this.method_8();
		}

		// Token: 0x06010294 RID: 66196 RVA: 0x00227B6D File Offset: 0x00225D6D
		public void ShowDropdown()
		{
			this._actionPanel.HideGameObject();
			this._dropdownPanel.ShowDropdown();
		}

		// Token: 0x06010295 RID: 66197 RVA: 0x0061764C File Offset: 0x0061584C
		public void CloseDropdown(Action<EPhraseTrigger> onPhraseSelected)
		{
			this._actionPanel.ShowGameObject(true);
			this._dropdownPanel.CloseDropdown();
			if (this.dictionary_0.ContainsKey(this._dropdownPanel.ephraseTrigger_0) && onPhraseSelected != null)
			{
				onPhraseSelected(this._dropdownPanel.ephraseTrigger_0);
			}
		}

		// Token: 0x06010296 RID: 66198 RVA: 0x0061769C File Offset: 0x0061589C
		public Task TryNotifyPhrasePlayed(EPhraseTrigger trigger, float time)
		{
			GesturesQuickPanel.Struct1232 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gesturesQuickPanel_0 = this;
			@struct.trigger = trigger;
			@struct.time = time;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GesturesQuickPanel.Struct1232>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010297 RID: 66199 RVA: 0x006176F0 File Offset: 0x006158F0
		public void method_8()
		{
			EPhraseTrigger ephraseTrigger = this.EPhraseTrigger_0;
			if (ephraseTrigger != EPhraseTrigger.None)
			{
				this._textField.text = ephraseTrigger.LocalizedShort(EStringCase.Upper);
			}
		}

		// Token: 0x06010298 RID: 66200 RVA: 0x0061771C File Offset: 0x0061591C
		public void method_9()
		{
			if (this.player_0 == null)
			{
				return;
			}
			this.player_0.PossibleInteractionsChanged -= this.method_1;
			this.player_0.PhraseSituation -= this.method_0;
			this.player_0.HealthController.HealthChangedEvent -= this.method_2;
			this.player_0.HealthController.EffectStartedEvent -= this.method_3;
			this.player_0.HealthController.EffectRemovedEvent -= this.method_3;
			this.player_0 = null;
		}

		// Token: 0x06010299 RID: 66201 RVA: 0x00227B85 File Offset: 0x00225D85
		public void OnDestroy()
		{
			TaskCompletionSource<bool> taskCompletionSource = this.taskCompletionSource_0;
			if (taskCompletionSource == null)
			{
				return;
			}
			taskCompletionSource.TrySetResult(false);
		}

		// Token: 0x0601029A RID: 66202 RVA: 0x00227B99 File Offset: 0x00225D99
		public override void Close()
		{
			this.method_9();
			this._gesturesMenu.Close();
			this._gesturesVoipPanel.Close();
			TaskCompletionSource<bool> taskCompletionSource = this.taskCompletionSource_0;
			if (taskCompletionSource != null)
			{
				taskCompletionSource.TrySetResult(true);
			}
			base.Close();
		}

		// Token: 0x0601029B RID: 66203 RVA: 0x006177C4 File Offset: 0x006159C4
		public void method_10()
		{
			this.method_2(EBodyPart.Chest, 0f, default(DamageInfoStruct));
			this.method_3(null);
		}

		// Token: 0x0601029C RID: 66204 RVA: 0x00227BD0 File Offset: 0x00225DD0
		public void method_11()
		{
			UIEventSystem.Instance.Enable();
			CameraClass.Instance.Blur(true, 0.35f);
			this._actionPanel.HideGameObject();
		}

		// Token: 0x0601029D RID: 66205 RVA: 0x00227BF7 File Offset: 0x00225DF7
		public void method_12()
		{
			this._actionPanel.ShowGameObject(true);
			CameraClass.Instance.Blur(false, 0.5f);
			UIEventSystem.Instance.Disable();
			this._gesturesVoipPanel.Close();
		}

		// Token: 0x060102A0 RID: 66208 RVA: 0x00227C4F File Offset: 0x00225E4F
		[CompilerGenerated]
		public bool method_13<T>(EBodyPart bp) where T : class, IEffect
		{
			return this.ihealthController_0.FindActiveEffect<T>(bp) != null;
		}

		// Token: 0x0400C698 RID: 50840
		[SerializeField]
		private ActionPanel _actionPanel;

		// Token: 0x0400C699 RID: 50841
		[SerializeField]
		private CustomTextMeshProUGUI _textField;

		// Token: 0x0400C69A RID: 50842
		[SerializeField]
		private GameObject _quickCommandObject;

		// Token: 0x0400C69B RID: 50843
		[SerializeField]
		private GesturesMenu _gesturesMenu;

		// Token: 0x0400C69C RID: 50844
		[SerializeField]
		private GesturesVoipPanel _gesturesVoipPanel;

		// Token: 0x0400C69D RID: 50845
		[SerializeField]
		private GesturesDropdownPanel _dropdownPanel;

		// Token: 0x0400C69E RID: 50846
		[SerializeField]
		private Animation _animation;

		// Token: 0x0400C69F RID: 50847
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C6A0 RID: 50848
		[SerializeField]
		private CustomTextMeshProUGUI Hotkey;

		// Token: 0x0400C6A1 RID: 50849
		[SerializeField]
		private CustomTextMeshProUGUI DropdownHotkey;

		// Token: 0x0400C6A2 RID: 50850
		private EPhraseTrigger ephraseTrigger_0 = EPhraseTrigger.PhraseNone;

		// Token: 0x0400C6A3 RID: 50851
		public static readonly Dictionary<EPhraseTrigger, int> PhrasePriorities = new Dictionary<EPhraseTrigger, int>
		{
			{
				EPhraseTrigger.OnEnemyGrenade,
				100
			},
			{
				EPhraseTrigger.OnGrenade,
				95
			},
			{
				EPhraseTrigger.OnFriendlyDown,
				95
			},
			{
				EPhraseTrigger.OnWeaponReload,
				95
			},
			{
				EPhraseTrigger.NeedAmmo,
				95
			},
			{
				EPhraseTrigger.ExitLocated,
				77
			},
			{
				EPhraseTrigger.LootKey,
				70
			},
			{
				EPhraseTrigger.LockedDoor,
				70
			},
			{
				EPhraseTrigger.LootBody,
				70
			},
			{
				EPhraseTrigger.LootContainer,
				70
			},
			{
				EPhraseTrigger.LootGeneric,
				70
			},
			{
				EPhraseTrigger.LootMoney,
				70
			},
			{
				EPhraseTrigger.LootWeapon,
				70
			},
			{
				EPhraseTrigger.Cooperation,
				87
			},
			{
				EPhraseTrigger.LootNothing,
				70
			},
			{
				EPhraseTrigger.WeaponBroken,
				88
			},
			{
				EPhraseTrigger.OnWeaponJammed,
				86
			},
			{
				EPhraseTrigger.HandBroken,
				80
			},
			{
				EPhraseTrigger.LegBroken,
				80
			},
			{
				EPhraseTrigger.Dehydrated,
				70
			},
			{
				EPhraseTrigger.Exhausted,
				70
			},
			{
				EPhraseTrigger.Bleeding,
				85
			},
			{
				EPhraseTrigger.HurtLight,
				90
			},
			{
				EPhraseTrigger.HurtMedium,
				90
			},
			{
				EPhraseTrigger.HurtHeavy,
				90
			},
			{
				EPhraseTrigger.HurtNearDeath,
				90
			},
			{
				EPhraseTrigger.OpenDoor,
				75
			},
			{
				EPhraseTrigger.CheckHim,
				75
			}
		};

		// Token: 0x0400C6A4 RID: 50852
		private readonly Dictionary<EPhraseTrigger, int> dictionary_0 = new Dictionary<EPhraseTrigger, int>();

		// Token: 0x0400C6A5 RID: 50853
		private IHealthController ihealthController_0;

		// Token: 0x0400C6A6 RID: 50854
		private Player player_0;

		// Token: 0x0400C6A7 RID: 50855
		private readonly List<GesturesQuickPanel.Class3399> list_0 = new List<GesturesQuickPanel.Class3399>();

		// Token: 0x0400C6A8 RID: 50856
		private HashSet<EPhraseTrigger> hashSet_0;

		// Token: 0x0400C6A9 RID: 50857
		private TaskCompletionSource<bool> taskCompletionSource_0;

		// Token: 0x0400C6AA RID: 50858
		private bool bool_0;

		// Token: 0x020037B2 RID: 14258
		public class Class3399
		{
			// Token: 0x0401216F RID: 74095
			public EPhraseTrigger Phrase;

			// Token: 0x04012170 RID: 74096
			public float Expires;
		}

		// Token: 0x020037B3 RID: 14259
		[CompilerGenerated]
		[Serializable]
		public class Class3400
		{
			// Token: 0x060155A6 RID: 87462 RVA: 0x00260466 File Offset: 0x0025E666
			public int method_0(KeyValuePair<EPhraseTrigger, int> x)
			{
				return x.Value;
			}

			// Token: 0x060155A7 RID: 87463 RVA: 0x0026046F File Offset: 0x0025E66F
			public string method_1(KeyValuePair<EPhraseTrigger, int> x)
			{
				return GClass866<EPhraseTrigger>.GetName(x.Key);
			}

			// Token: 0x060155A8 RID: 87464 RVA: 0x0026047D File Offset: 0x0025E67D
			public int method_2(GesturesQuickPanel.Class3399 p1, GesturesQuickPanel.Class3399 p2)
			{
				return p1.Expires.CompareTo(p2.Expires);
			}

			// Token: 0x04012171 RID: 74097
			public static readonly GesturesQuickPanel.Class3400 class3400_0 = new GesturesQuickPanel.Class3400();

			// Token: 0x04012172 RID: 74098
			public static Func<KeyValuePair<EPhraseTrigger, int>, int> func_0;

			// Token: 0x04012173 RID: 74099
			public static Func<KeyValuePair<EPhraseTrigger, int>, string> func_1;

			// Token: 0x04012174 RID: 74100
			public static Comparison<GesturesQuickPanel.Class3399> comparison_0;
		}

		// Token: 0x020037B4 RID: 14260
		[CompilerGenerated]
		public class Class3401
		{
			// Token: 0x060155AA RID: 87466 RVA: 0x00260498 File Offset: 0x0025E698
			public void method_0([TupleElementNames(new string[]
			{
				"actionId",
				"aggressive"
			})] ValueTuple<int, bool> x)
			{
				this.gesturesQuickPanel_0._gesturesMenu.Close();
			}

			// Token: 0x060155AB RID: 87467 RVA: 0x002604AA File Offset: 0x0025E6AA
			public void method_1([TupleElementNames(new string[]
			{
				"actionId",
				"aggressive"
			})] ValueTuple<int, bool> x)
			{
				if (this.owner != null)
				{
					this.owner.PlayPhraseOrGesture(x.Item1, x.Item2);
				}
			}

			// Token: 0x04012175 RID: 74101
			public GesturesQuickPanel gesturesQuickPanel_0;

			// Token: 0x04012176 RID: 74102
			public GamePlayerOwner owner;
		}

		// Token: 0x020037B5 RID: 14261
		[CompilerGenerated]
		public class Class3402
		{
			// Token: 0x060155AD RID: 87469 RVA: 0x00713584 File Offset: 0x00711784
			public bool? method_0(Task _)
			{
				TaskCompletionSource<bool> taskCompletionSource_ = this.gesturesQuickPanel_0.taskCompletionSource_0;
				if (taskCompletionSource_ == null)
				{
					return null;
				}
				return new bool?(taskCompletionSource_.TrySetResult(true));
			}

			// Token: 0x060155AE RID: 87470 RVA: 0x002604D9 File Offset: 0x0025E6D9
			public bool method_1(GesturesQuickPanel.Class3399 x)
			{
				return x.Phrase == this.trigger;
			}

			// Token: 0x060155AF RID: 87471 RVA: 0x002604E9 File Offset: 0x0025E6E9
			public bool method_2(GesturesQuickPanel.Class3399 x)
			{
				return x.Phrase == this.trigger;
			}

			// Token: 0x04012177 RID: 74103
			public GesturesQuickPanel gesturesQuickPanel_0;

			// Token: 0x04012178 RID: 74104
			public EPhraseTrigger trigger;
		}
	}
}
