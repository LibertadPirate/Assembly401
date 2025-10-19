using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.SessionEnd
{
	// Token: 0x02001FB3 RID: 8115
	public class SessionResultKillList : EftScreen<SessionResultKillList.GClass3910, SessionResultKillList>
	{
		// Token: 0x0600FA62 RID: 64098 RVA: 0x002210C6 File Offset: 0x0021F2C6
		public void Awake()
		{
			this._nextButton.OnClick.AddListener(new UnityAction(this.method_3));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_4));
		}

		// Token: 0x0600FA63 RID: 64099 RVA: 0x00221100 File Offset: 0x0021F300
		public override void Show(SessionResultKillList.GClass3910 controller)
		{
			this.Show(controller.Victims, controller.Tags);
		}

		// Token: 0x0600FA64 RID: 64100 RVA: 0x005F915C File Offset: 0x005F735C
		public void Show(GClass1630<GClass2201> victims, DogtagComponent[] tags)
		{
			SessionResultKillList.Class3249 @class = new SessionResultKillList.Class3249();
			@class.tags = tags;
			this.ShowGameObject(false);
			this._noKillsObject.SetActive(victims.Count <= 0);
			@class.index = 1;
			this.UI.AddDisposable<GClass3823<GClass2201, KillListVictim>>(new GClass3823<GClass2201, KillListVictim>(victims, this._victimTemplate, this._container, new Action<GClass2201, KillListVictim>(@class.method_0)));
		}

		// Token: 0x0600FA65 RID: 64101 RVA: 0x00221114 File Offset: 0x0021F314
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!command.IsCommand(ECommand.Escape))
			{
				return InputNode.GetDefaultBlockResult(command);
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
			this.ScreenController.CloseScreen();
			return InputNode.ETranslateResult.BlockAll;
		}

		// Token: 0x0600FA67 RID: 64103 RVA: 0x00221147 File Offset: 0x0021F347
		[CompilerGenerated]
		public void method_3()
		{
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0600FA68 RID: 64104 RVA: 0x00221154 File Offset: 0x0021F354
		[CompilerGenerated]
		public void method_4()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0400C04E RID: 49230
		[SerializeField]
		private KillListVictim _victimTemplate;

		// Token: 0x0400C04F RID: 49231
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400C050 RID: 49232
		[SerializeField]
		private GameObject _noKillsObject;

		// Token: 0x0400C051 RID: 49233
		[SerializeField]
		private DefaultUIButton _nextButton;

		// Token: 0x0400C052 RID: 49234
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x020036DF RID: 14047
		public class GClass3910 : GClass3900<SessionResultKillList.GClass3910, SessionResultKillList>
		{
			// Token: 0x170034AC RID: 13484
			// (get) Token: 0x060152E5 RID: 86757 RVA: 0x0025E28C File Offset: 0x0025C48C
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.KillList;
				}
			}

			// Token: 0x170034AD RID: 13485
			// (get) Token: 0x060152E6 RID: 86758 RVA: 0x0025E290 File Offset: 0x0025C490
			public override bool MainEnvironment
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170034AE RID: 13486
			// (get) Token: 0x060152E7 RID: 86759 RVA: 0x0025E293 File Offset: 0x0025C493
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170034AF RID: 13487
			// (get) Token: 0x060152E8 RID: 86760 RVA: 0x0025E296 File Offset: 0x0025C496
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170034B0 RID: 13488
			// (get) Token: 0x060152E9 RID: 86761 RVA: 0x0025E299 File Offset: 0x0025C499
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x060152EA RID: 86762 RVA: 0x0025E29C File Offset: 0x0025C49C
			public GClass3910(GClass1630<GClass2201> victims, DogtagComponent[] tags)
			{
				this.Victims = victims;
				this.Tags = tags;
			}

			// Token: 0x04011EC1 RID: 73409
			public readonly GClass1630<GClass2201> Victims;

			// Token: 0x04011EC2 RID: 73410
			public readonly DogtagComponent[] Tags;
		}

		// Token: 0x020036E0 RID: 14048
		[CompilerGenerated]
		[Serializable]
		public class Class3248
		{
			// Token: 0x060152ED RID: 86765 RVA: 0x0025E2C6 File Offset: 0x0025C4C6
			public string method_0(DogtagComponent x)
			{
				return x.ProfileId;
			}

			// Token: 0x04011EC3 RID: 73411
			public static readonly SessionResultKillList.Class3248 class3248_0 = new SessionResultKillList.Class3248();

			// Token: 0x04011EC4 RID: 73412
			public static Func<DogtagComponent, string> func_0;
		}

		// Token: 0x020036E1 RID: 14049
		[CompilerGenerated]
		public class Class3249
		{
			// Token: 0x060152EF RID: 86767 RVA: 0x0070D730 File Offset: 0x0070B930
			public void method_0(GClass2201 victim, KillListVictim view)
			{
				bool knownName = this.tags.Select(new Func<DogtagComponent, string>(SessionResultKillList.Class3248.class3248_0.method_0)).Contains(victim.ProfileId);
				view.Show(victim, knownName, this.index);
				int num = this.index;
				this.index = num + 1;
			}

			// Token: 0x04011EC5 RID: 73413
			public DogtagComponent[] tags;

			// Token: 0x04011EC6 RID: 73414
			public int index;
		}
	}
}
