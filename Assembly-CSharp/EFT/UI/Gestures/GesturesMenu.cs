using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.Binding;
using EFT.InputSystem;
using UI.BattleUI.Gestures;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Gestures
{
	// Token: 0x0200206F RID: 8303
	public class GesturesMenu : UIInputNode
	{
		// Token: 0x17002AAE RID: 10926
		// (get) Token: 0x0601025C RID: 66140 RVA: 0x00227936 File Offset: 0x00225B36
		// (set) Token: 0x0601025D RID: 66141 RVA: 0x0022793E File Offset: 0x00225B3E
		public GClass3937 Binds { get; set; }

		// Token: 0x17002AAF RID: 10927
		// (get) Token: 0x0601025E RID: 66142 RVA: 0x00227947 File Offset: 0x00225B47
		// (set) Token: 0x0601025F RID: 66143 RVA: 0x0022794F File Offset: 0x00225B4F
		public bool IsShowing { get; set; }

		// Token: 0x17002AB0 RID: 10928
		// (get) Token: 0x06010260 RID: 66144 RVA: 0x00227958 File Offset: 0x00225B58
		// (set) Token: 0x06010261 RID: 66145 RVA: 0x00227960 File Offset: 0x00225B60
		public bool HideOnlySituationalGroups { get; set; }

		// Token: 0x06010262 RID: 66146 RVA: 0x00227969 File Offset: 0x00225B69
		public void Awake()
		{
			this._commonGroupTemplate.gameObject.SetActive(false);
			this._situationalGroupTemplate.gameObject.SetActive(false);
			this._gestureItemTemplate.gameObject.SetActive(false);
		}

		// Token: 0x06010263 RID: 66147 RVA: 0x00616390 File Offset: 0x00614590
		public void Init(GClass3936 gesturesStorage, HashSet<EPhraseTrigger> availablePhrases, EPlayerSide side)
		{
			this.gclass3936_0 = gesturesStorage;
			this.hashSet_1 = availablePhrases;
			this.eplayerSide_0 = side;
			this.Binds = this.gclass3936_0.GetCommands();
			if (this.list_1.IsNullOrEmpty<GesturesAudioItem>())
			{
				this.InitPhraseGroups();
			}
			if (this._gestureItems.IsNullOrEmpty<GesturesMenuItem>())
			{
				this.method_5();
			}
		}

		// Token: 0x06010264 RID: 66148 RVA: 0x006163EC File Offset: 0x006145EC
		public void Show()
		{
			this.ShowGameObject(false);
			this.IsShowing = true;
			Color defaultAudioColor = this._colorMap["textAudioDefault"];
			Color selectedAudioColor = this._colorMap["textAudioSelected"];
			foreach (GesturesAudioItem gesturesAudioItem in this.list_1)
			{
				if (this.HideOnlySituationalGroups && gesturesAudioItem.HasOnlySituational)
				{
					gesturesAudioItem.Close();
				}
				else
				{
					gesturesAudioItem.Show(this._defaultSubItemBack, this._selectedSubItemBack, defaultAudioColor, selectedAudioColor, this.Binds, this.hashSet_1);
				}
			}
			foreach (GesturesMenuItem gesturesMenuItem in this._gestureItems)
			{
				gesturesMenuItem.Show(this._defaultGestureBack, this._selectedGestureBack, this.Binds);
			}
			this._gesturesBindPanel.Show(this.Binds, this._colorMap, this.hashSet_1);
			this.UI.AddDisposable(this._gesturesBindPanel.OnItemSelected.Subscribe(new Action<int>(this.method_6)));
			this.UI.AddDisposable(this._gesturesContextMenu.OnMenuClosed.Subscribe(new Action(this.method_3)));
			this.OnShow.Invoke();
		}

		// Token: 0x06010265 RID: 66149 RVA: 0x0061656C File Offset: 0x0061476C
		public void SetPhraseActive(EPhraseTrigger phrase, bool active)
		{
			foreach (GesturesAudioItem gesturesAudioItem in this.list_1)
			{
				foreach (GesturesAudioSubItem gesturesAudioSubItem in gesturesAudioItem.AudioSubItems)
				{
					if (gesturesAudioSubItem.PhraseTrigger == phrase)
					{
						gesturesAudioSubItem.gameObject.SetActive(active);
						return;
					}
				}
			}
		}

		// Token: 0x06010266 RID: 66150 RVA: 0x0022799E File Offset: 0x00225B9E
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command != ECommand.MumbleToggle)
			{
				if (command != ECommand.MumbleEnd)
				{
					if (command != ECommand.Escape)
					{
						return InputNode.GetDefaultBlockResult(command);
					}
					Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
					this.Close();
					return InputNode.GetDefaultBlockResult(command);
				}
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x06010267 RID: 66151 RVA: 0x002279D2 File Offset: 0x00225BD2
		public override void TranslateAxes(ref float[] axes)
		{
			axes = null;
		}

		// Token: 0x06010268 RID: 66152 RVA: 0x002279D7 File Offset: 0x00225BD7
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x06010269 RID: 66153 RVA: 0x00616608 File Offset: 0x00614808
		public void CloseWithSelected()
		{
			GestureBaseItem gestureBaseItem = this.list_2.FirstOrDefault(new Func<GestureBaseItem, bool>(GesturesMenu.Class3395.class3395_0.method_0));
			int? num;
			if (gestureBaseItem == null)
			{
				GesturesBindItem gesturesBindItem = this._gesturesBindPanel.Items.FirstOrDefault(new Func<GesturesBindItem, bool>(GesturesMenu.Class3395.class3395_0.method_1));
				num = ((gesturesBindItem != null) ? new int?(gesturesBindItem.ItemIndex) : null);
			}
			else
			{
				num = new int?(gestureBaseItem.ItemIndex);
			}
			int? num2 = num;
			if (num2 != null)
			{
				this.OnItemSelected.Invoke(new ValueTuple<int, bool>(num2.Value, false));
			}
			this.Close();
		}

		// Token: 0x0601026A RID: 66154 RVA: 0x006166C0 File Offset: 0x006148C0
		public override void Close()
		{
			if (this.list_1 != null)
			{
				foreach (GesturesAudioItem gesturesAudioItem in this.list_1)
				{
					gesturesAudioItem.Close();
				}
			}
			if (this._gestureItems != null)
			{
				foreach (GesturesMenuItem gesturesMenuItem in this._gestureItems)
				{
					gesturesMenuItem.Close();
				}
			}
			this._gesturesBindPanel.Close();
			this._gesturesContextMenu.Close();
			this.OnClose.Invoke();
			this.IsShowing = false;
			base.Close();
		}

		// Token: 0x0601026B RID: 66155 RVA: 0x00616790 File Offset: 0x00614990
		public virtual void CreateGesture(EInteraction gesture)
		{
			GesturesMenuItem gesturesMenuItem = UnityEngine.Object.Instantiate<GesturesMenuItem>(this._gestureItemTemplate, this._gestureContainer.transform);
			this._gestureContainer.SetChild(gesturesMenuItem.transform);
			gesturesMenuItem.gameObject.name = gesture.ToString();
			gesturesMenuItem.Gesture = gesture;
			Sprite icon;
			if (EFTHardSettings.Instance.StaticIcons.GestureSprites.TryGetValue(gesture, out icon))
			{
				gesturesMenuItem.Icon = icon;
			}
			gesturesMenuItem.gameObject.SetActive(true);
			this._gestureItems.Add(gesturesMenuItem);
			this.list_2.Add(gesturesMenuItem);
			gesturesMenuItem.OnPointerClicked.Subscribe(new Action<GestureBaseItem.GStruct449>(this.method_7));
		}

		// Token: 0x0601026C RID: 66156 RVA: 0x00616840 File Offset: 0x00614A40
		public GesturesAudioItem CreatePhraseGroup(string localizationKey, GesturesAudioItem groupTemplate, params EPhraseTrigger[] phrases)
		{
			GesturesAudioItem gesturesAudioItem = UnityEngine.Object.Instantiate<GesturesAudioItem>(groupTemplate, this._audioContainer);
			gesturesAudioItem.gameObject.name = localizationKey;
			gesturesAudioItem.LocalizationKey = localizationKey;
			foreach (EPhraseTrigger phrase in phrases)
			{
				GesturesMenu.Class3396 @class = new GesturesMenu.Class3396();
				@class.gesturesMenu_0 = this;
				@class.isSituational = GesturesQuickPanel.IsSituationalPhrase(phrase);
				GestureBaseItem gestureBaseItem = gesturesAudioItem.CreateNewPhrase(phrase, @class.isSituational);
				gestureBaseItem.OnPointerClicked.Subscribe(new Action<GestureBaseItem.GStruct449>(@class.method_0));
				this.list_2.Add(gestureBaseItem);
			}
			gesturesAudioItem.gameObject.SetActive(true);
			this.list_1.Add(gesturesAudioItem);
			return gesturesAudioItem;
		}

		// Token: 0x0601026D RID: 66157 RVA: 0x006168F0 File Offset: 0x00614AF0
		public void method_0(GestureBaseItem.GStruct449 click, bool isSituational)
		{
			switch (click.Button)
			{
			case PointerEventData.InputButton.Left:
				this.OnItemSelected.Invoke(new ValueTuple<int, bool>(click.ItemIndex, false));
				return;
			case PointerEventData.InputButton.Right:
				if (!isSituational)
				{
					this.method_1(click.ItemIndex, click.Position);
					return;
				}
				return;
			case PointerEventData.InputButton.Middle:
				this.OnItemSelected.Invoke(new ValueTuple<int, bool>(click.ItemIndex, true));
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0601026E RID: 66158 RVA: 0x00616964 File Offset: 0x00614B64
		public void method_1(int index, Vector2 pos)
		{
			GesturesMenu.Class3397 @class = new GesturesMenu.Class3397();
			@class.gesturesMenu_0 = this;
			@class.index = index;
			this.method_2();
			this._gesturesContextMenu.Show<ECommand>(pos, new GClass3778(new Action<ECommand>(@class.method_0)), this.Binds.GetCommandNames(), null);
		}

		// Token: 0x0601026F RID: 66159 RVA: 0x006169B4 File Offset: 0x00614BB4
		public void method_2()
		{
			this.gesturesAudioItem_0 = this.list_1.FirstOrDefault(new Func<GesturesAudioItem, bool>(GesturesMenu.Class3395.class3395_0.method_2));
			if (this.gesturesAudioItem_0 != null)
			{
				this.gesturesAudioItem_0.GroupIsAlwaysOpen = true;
			}
		}

		// Token: 0x06010270 RID: 66160 RVA: 0x002279DA File Offset: 0x00225BDA
		public void method_3()
		{
			if (this.gesturesAudioItem_0 != null)
			{
				this.gesturesAudioItem_0.GroupIsAlwaysOpen = false;
				this.gesturesAudioItem_0.IsOpen = false;
				this.gesturesAudioItem_0 = null;
			}
		}

		// Token: 0x06010271 RID: 66161 RVA: 0x00616A0C File Offset: 0x00614C0C
		public void method_4(ECommand command, int index)
		{
			GesturesMenu.Class3398 @class = new GesturesMenu.Class3398();
			@class.index = index;
			if (this.Binds.ContainsValue(@class.index))
			{
				ECommand key = this.Binds.FirstOrDefault(new Func<KeyValuePair<ECommand, int>, bool>(@class.method_0)).Key;
				this.Binds.Remove(key);
			}
			this.Binds[command] = @class.index;
			this.gclass3936_0.SetChanges(this.Binds);
			GesturesMenu.OnBindUpdated.Invoke(new GesturesMenu.GStruct450(command, @class.index, GClass3937.GetCommandName(@class.index)));
		}

		// Token: 0x06010272 RID: 66162 RVA: 0x00616AAC File Offset: 0x00614CAC
		public void method_5()
		{
			foreach (EInteraction gesture in Singleton<CustomizationSolverClass>.Instance.GetAvailableGestures(this.eplayerSide_0).Select(new Func<GClass3675, EInteraction>(GesturesMenu.Class3395.class3395_0.method_3)).OrderBy(new Func<EInteraction, int>(GesturesMenu.Class3395.class3395_0.method_4)))
			{
				this.CreateGesture(gesture);
			}
		}

		// Token: 0x06010273 RID: 66163 RVA: 0x00616B4C File Offset: 0x00614D4C
		public virtual void InitPhraseGroups()
		{
			this.CreatePhraseGroup("COMMAND", this._commonGroupTemplate, new EPhraseTrigger[]
			{
				EPhraseTrigger.Fire,
				EPhraseTrigger.HoldFire,
				EPhraseTrigger.Suppress,
				EPhraseTrigger.Spreadout,
				EPhraseTrigger.GetInCover,
				EPhraseTrigger.KnifesOnly,
				EPhraseTrigger.Regroup,
				EPhraseTrigger.HoldPosition,
				EPhraseTrigger.Look,
				EPhraseTrigger.Gogogo,
				EPhraseTrigger.GoForward,
				EPhraseTrigger.GetBack,
				EPhraseTrigger.FollowMe,
				EPhraseTrigger.CoverMe,
				EPhraseTrigger.GoLoot,
				EPhraseTrigger.Stop,
				EPhraseTrigger.Silence,
				EPhraseTrigger.OnYourOwn
			});
			this.CreatePhraseGroup("REACTION", this._commonGroupTemplate, new EPhraseTrigger[]
			{
				EPhraseTrigger.OnPosition,
				EPhraseTrigger.OnLoot,
				EPhraseTrigger.GoodWork,
				EPhraseTrigger.Roger,
				EPhraseTrigger.Repeat,
				EPhraseTrigger.Ready,
				EPhraseTrigger.Going,
				EPhraseTrigger.Negative,
				EPhraseTrigger.BadWork,
				EPhraseTrigger.Covering,
				EPhraseTrigger.Clear,
				EPhraseTrigger.DontKnow
			});
			this.CreatePhraseGroup("HEALTH STATUS", this._commonGroupTemplate, new EPhraseTrigger[]
			{
				EPhraseTrigger.Dehydrated,
				EPhraseTrigger.Exhausted,
				EPhraseTrigger.HurtLight,
				EPhraseTrigger.HurtMedium,
				EPhraseTrigger.HurtHeavy,
				EPhraseTrigger.HurtNearDeath,
				EPhraseTrigger.Bleeding,
				EPhraseTrigger.LegBroken,
				EPhraseTrigger.HandBroken
			});
			this.CreatePhraseGroup("CONTACT", this._commonGroupTemplate, new EPhraseTrigger[]
			{
				EPhraseTrigger.RightFlank,
				EPhraseTrigger.InTheFront,
				EPhraseTrigger.OnSix,
				EPhraseTrigger.SniperPhrase,
				EPhraseTrigger.Scav,
				EPhraseTrigger.LeftFlank
			});
			this.CreatePhraseGroup("ENEMY", this._commonGroupTemplate, new EPhraseTrigger[]
			{
				EPhraseTrigger.EnemyHit,
				EPhraseTrigger.KnifeKill,
				EPhraseTrigger.NoisePhrase,
				EPhraseTrigger.LostVisual,
				EPhraseTrigger.ScavDown,
				EPhraseTrigger.EnemyDown
			});
			this.CreatePhraseGroup("HELP", this._commonGroupTemplate, new EPhraseTrigger[]
			{
				EPhraseTrigger.NeedFrag,
				EPhraseTrigger.NeedSniper,
				EPhraseTrigger.NeedAmmo,
				EPhraseTrigger.NeedHelp,
				EPhraseTrigger.NeedWeapon,
				EPhraseTrigger.NeedMedkit
			});
			this.CreatePhraseGroup("TEAM STATUS", this._commonGroupTemplate, new EPhraseTrigger[]
			{
				EPhraseTrigger.Down,
				EPhraseTrigger.Hit,
				EPhraseTrigger.Rat,
				EPhraseTrigger.FriendlyFire
			});
			this.CreatePhraseGroup("MUMBLE", this._situationalGroupTemplate, new EPhraseTrigger[]
			{
				EPhraseTrigger.MumblePhrase
			}).GroupIsAlwaysOpen = true;
			this.CreatePhraseGroup("SITUATIONAL", this._situationalGroupTemplate, new EPhraseTrigger[]
			{
				EPhraseTrigger.LootKey,
				EPhraseTrigger.LootMoney,
				EPhraseTrigger.LootWeapon,
				EPhraseTrigger.LootGeneric,
				EPhraseTrigger.LootBody,
				EPhraseTrigger.LootContainer,
				EPhraseTrigger.LockedDoor,
				EPhraseTrigger.CheckHim,
				EPhraseTrigger.OpenDoor
			});
		}

		// Token: 0x06010276 RID: 66166 RVA: 0x00227A15 File Offset: 0x00225C15
		[CompilerGenerated]
		public void method_6(int item)
		{
			this.OnItemSelected.Invoke(new ValueTuple<int, bool>(item, false));
		}

		// Token: 0x06010277 RID: 66167 RVA: 0x00227A29 File Offset: 0x00225C29
		[CompilerGenerated]
		public void method_7(GestureBaseItem.GStruct449 x)
		{
			this.method_0(x, false);
		}

		// Token: 0x0400C675 RID: 50805
		public static readonly OnEventClass<GesturesMenu.GStruct450> OnBindUpdated = new OnEventClass<GesturesMenu.GStruct450>();

		// Token: 0x0400C676 RID: 50806
		[SerializeField]
		[Space]
		private Transform _audioContainer;

		// Token: 0x0400C677 RID: 50807
		[SerializeField]
		protected GesturesAudioItem _commonGroupTemplate;

		// Token: 0x0400C678 RID: 50808
		[SerializeField]
		protected GesturesAudioItem _situationalGroupTemplate;

		// Token: 0x0400C679 RID: 50809
		private readonly List<GesturesAudioItem> list_1 = new List<GesturesAudioItem>();

		// Token: 0x0400C67A RID: 50810
		[SerializeField]
		[Space]
		protected BaseTransformSolver _gestureContainer;

		// Token: 0x0400C67B RID: 50811
		[SerializeField]
		private GesturesMenuItem _gestureItemTemplate;

		// Token: 0x0400C67C RID: 50812
		protected readonly List<GesturesMenuItem> _gestureItems = new List<GesturesMenuItem>();

		// Token: 0x0400C67D RID: 50813
		[SerializeField]
		[Space]
		private GesturesBindPanel _gesturesBindPanel;

		// Token: 0x0400C67E RID: 50814
		[SerializeField]
		private SimpleContextMenu _gesturesContextMenu;

		// Token: 0x0400C67F RID: 50815
		[SerializeField]
		[Space]
		private Sprite _defaultSubItemBack;

		// Token: 0x0400C680 RID: 50816
		[SerializeField]
		private Sprite _selectedSubItemBack;

		// Token: 0x0400C681 RID: 50817
		[SerializeField]
		private Sprite _defaultGestureBack;

		// Token: 0x0400C682 RID: 50818
		[SerializeField]
		private Sprite _selectedGestureBack;

		// Token: 0x0400C683 RID: 50819
		[SerializeField]
		private ColorMap _colorMap;

		// Token: 0x0400C684 RID: 50820
		[NonSerialized]
		public readonly BindableEvent OnShow = new BindableEvent();

		// Token: 0x0400C685 RID: 50821
		[NonSerialized]
		public readonly BindableEvent OnClose = new BindableEvent();

		// Token: 0x0400C686 RID: 50822
		[TupleElementNames(new string[]
		{
			"actionId",
			"aggressive"
		})]
		[NonSerialized]
		public readonly OnEventClass<ValueTuple<int, bool>> OnItemSelected = new OnEventClass<ValueTuple<int, bool>>();

		// Token: 0x0400C687 RID: 50823
		private readonly List<GestureBaseItem> list_2 = new List<GestureBaseItem>();

		// Token: 0x0400C688 RID: 50824
		private GesturesAudioItem gesturesAudioItem_0;

		// Token: 0x0400C689 RID: 50825
		private GClass3936 gclass3936_0;

		// Token: 0x0400C68A RID: 50826
		private HashSet<EPhraseTrigger> hashSet_1;

		// Token: 0x0400C68B RID: 50827
		private EPlayerSide eplayerSide_0;

		// Token: 0x0400C68C RID: 50828
		[CompilerGenerated]
		private GClass3937 gclass3937_0;

		// Token: 0x0400C68D RID: 50829
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400C68E RID: 50830
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x020037AD RID: 14253
		public readonly struct GStruct450
		{
			// Token: 0x06015595 RID: 87445 RVA: 0x00260396 File Offset: 0x0025E596
			public GStruct450(ECommand command, int index, string caption)
			{
				this.Command = command;
				this.Index = index;
				this.Caption = caption;
			}

			// Token: 0x04012161 RID: 74081
			public readonly ECommand Command;

			// Token: 0x04012162 RID: 74082
			public readonly int Index;

			// Token: 0x04012163 RID: 74083
			public readonly string Caption;
		}

		// Token: 0x020037AE RID: 14254
		[CompilerGenerated]
		[Serializable]
		public class Class3395
		{
			// Token: 0x06015598 RID: 87448 RVA: 0x002603C1 File Offset: 0x0025E5C1
			public bool method_0(GestureBaseItem x)
			{
				return x.IsUnderPointer;
			}

			// Token: 0x06015599 RID: 87449 RVA: 0x002603C9 File Offset: 0x0025E5C9
			public bool method_1(GesturesBindItem x)
			{
				return x.IsUnderPointer;
			}

			// Token: 0x0601559A RID: 87450 RVA: 0x002603D1 File Offset: 0x0025E5D1
			public bool method_2(GesturesAudioItem x)
			{
				return !x.GroupIsAlwaysOpen && x.IsOpen;
			}

			// Token: 0x0601559B RID: 87451 RVA: 0x002603E3 File Offset: 0x0025E5E3
			public EInteraction method_3(GClass3675 gesture)
			{
				return gesture.Interaction;
			}

			// Token: 0x0601559C RID: 87452 RVA: 0x002603EB File Offset: 0x0025E5EB
			public int method_4(EInteraction gesture)
			{
				return (int)gesture;
			}

			// Token: 0x04012164 RID: 74084
			public static readonly GesturesMenu.Class3395 class3395_0 = new GesturesMenu.Class3395();

			// Token: 0x04012165 RID: 74085
			public static Func<GestureBaseItem, bool> func_0;

			// Token: 0x04012166 RID: 74086
			public static Func<GesturesBindItem, bool> func_1;

			// Token: 0x04012167 RID: 74087
			public static Func<GesturesAudioItem, bool> func_2;

			// Token: 0x04012168 RID: 74088
			public static Func<GClass3675, EInteraction> func_3;

			// Token: 0x04012169 RID: 74089
			public static Func<EInteraction, int> func_4;
		}

		// Token: 0x020037AF RID: 14255
		[CompilerGenerated]
		public class Class3396
		{
			// Token: 0x0601559E RID: 87454 RVA: 0x002603F6 File Offset: 0x0025E5F6
			public void method_0(GestureBaseItem.GStruct449 x)
			{
				this.gesturesMenu_0.method_0(x, this.isSituational);
			}

			// Token: 0x0401216A RID: 74090
			public bool isSituational;

			// Token: 0x0401216B RID: 74091
			public GesturesMenu gesturesMenu_0;
		}

		// Token: 0x020037B0 RID: 14256
		[CompilerGenerated]
		public class Class3397
		{
			// Token: 0x060155A0 RID: 87456 RVA: 0x00260412 File Offset: 0x0025E612
			public void method_0(ECommand command)
			{
				this.gesturesMenu_0.method_4(command, this.index);
				this.gesturesMenu_0.method_3();
			}

			// Token: 0x0401216C RID: 74092
			public GesturesMenu gesturesMenu_0;

			// Token: 0x0401216D RID: 74093
			public int index;
		}

		// Token: 0x020037B1 RID: 14257
		[CompilerGenerated]
		public class Class3398
		{
			// Token: 0x060155A2 RID: 87458 RVA: 0x00260439 File Offset: 0x0025E639
			public bool method_0(KeyValuePair<ECommand, int> x)
			{
				return x.Value == this.index;
			}

			// Token: 0x0401216E RID: 74094
			public int index;
		}
	}
}
