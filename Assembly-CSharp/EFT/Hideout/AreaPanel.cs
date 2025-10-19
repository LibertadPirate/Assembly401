using System;
using System.Runtime.CompilerServices;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.Hideout
{
	// Token: 0x02001432 RID: 5170
	public class AreaPanel : ButtonFeedback
	{
		// Token: 0x170018C2 RID: 6338
		// (get) Token: 0x0600A610 RID: 42512 RVA: 0x001E62E0 File Offset: 0x001E44E0
		// (set) Token: 0x0600A611 RID: 42513 RVA: 0x001E62E8 File Offset: 0x001E44E8
		public AreaData Data { get; set; }

		// Token: 0x170018C3 RID: 6339
		// (get) Token: 0x0600A612 RID: 42514 RVA: 0x001E62F1 File Offset: 0x001E44F1
		// (set) Token: 0x0600A613 RID: 42515 RVA: 0x001E62F9 File Offset: 0x001E44F9
		public AreaIcon AreaIconCreated { get; set; }

		// Token: 0x170018C4 RID: 6340
		// (get) Token: 0x0600A614 RID: 42516 RVA: 0x001E6302 File Offset: 0x001E4502
		public AreaIcon AreaIcon
		{
			get
			{
				return this._areaIcon;
			}
		}

		// Token: 0x170018C5 RID: 6341
		// (get) Token: 0x0600A615 RID: 42517 RVA: 0x001E630A File Offset: 0x001E450A
		public TextMeshProUGUI AreaName
		{
			get
			{
				return this._areaName;
			}
		}

		// Token: 0x170018C6 RID: 6342
		// (get) Token: 0x0600A616 RID: 42518 RVA: 0x001E6312 File Offset: 0x001E4512
		public RectTransform Container
		{
			get
			{
				return this._iconImageContainer;
			}
		}

		// Token: 0x170018C7 RID: 6343
		// (get) Token: 0x0600A617 RID: 42519 RVA: 0x004F426C File Offset: 0x004F246C
		public ValueTuple<string, string, bool> ValueTuple_0
		{
			get
			{
				switch (this.Data.Status)
				{
				case EAreaStatus.NotSet:
				case EAreaStatus.LockedToUpgrade:
				case EAreaStatus.NoFutureUpgrades:
				case EAreaStatus.AutoUpgrading:
					return new ValueTuple<string, string, bool>(string.Empty, string.Empty, false);
				case EAreaStatus.LockedToConstruct:
				case EAreaStatus.ReadyToConstruct:
				case EAreaStatus.ReadyToInstallConstruct:
				case EAreaStatus.ReadyToUpgrade:
				case EAreaStatus.ReadyToInstallUpgrade:
					return new ValueTuple<string, string, bool>(this.Data.Status.ToString().Localized(null), string.Empty, true);
				case EAreaStatus.Constructing:
				case EAreaStatus.Upgrading:
				{
					this.int_0++;
					if (this.int_0 > 4)
					{
						this.int_0 = 1;
					}
					string item = this.Data.Status.ToString().Localized(null) + " (" + this.Data.TimeLeftFormatted + ")";
					string text = string.Empty;
					switch (this.int_0)
					{
					case 1:
						text = ".  ";
						break;
					case 2:
						text += ".. ";
						break;
					case 3:
						text += "...";
						break;
					case 4:
						text += "....";
						break;
					}
					return new ValueTuple<string, string, bool>(item, text, true);
				}
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		// Token: 0x0600A618 RID: 42520 RVA: 0x004F43B4 File Offset: 0x004F25B4
		public void Show(AreaData data, Action<AreaPanel> onSelected = null)
		{
			this.Init(data, onSelected);
			if (this.AreaIconCreated == null)
			{
				this.AreaIconCreated = UnityEngine.Object.Instantiate<AreaIcon>(this._areaIcon, this.Container);
			}
			this.AreaIconCreated.Show(this.Data);
			this.UI.AddDisposable(new Action(this.method_1));
		}

		// Token: 0x0600A619 RID: 42521 RVA: 0x004F4418 File Offset: 0x004F2618
		public virtual void Init(AreaData data, Action<AreaPanel> onSelected)
		{
			this.Data = data;
			this.action_0 = onSelected;
			base.ShowGameObject();
			this.bool_0 = true;
			this.SetInfo();
			this.UI.AddDisposable(this.Data.LevelUpdated.Subscribe(new Action<bool>(this.method_2)));
			this.UI.AddDisposable(this.Data.StatusUpdated.Subscribe(new Action(this.SetInfo)));
			this.UI.AddDisposable(LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.SetInfo)));
		}

		// Token: 0x0600A61A RID: 42522 RVA: 0x004F44B8 File Offset: 0x004F26B8
		public virtual void SetInfo()
		{
			AreaPanel.Struct688 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.areaPanel_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<AreaPanel.Struct688>(ref @struct);
		}

		// Token: 0x0600A61B RID: 42523 RVA: 0x001E631A File Offset: 0x001E451A
		public override void OnPointerClick(PointerEventData eventData)
		{
			base.OnPointerClick(eventData);
			Action<AreaPanel> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x0600A61C RID: 42524 RVA: 0x001E6334 File Offset: 0x001E4534
		public override void PointerEnterHandler()
		{
			base.PointerEnterHandler();
			AreaData data = this.Data;
			if (data == null)
			{
				return;
			}
			data.Hover(true);
		}

		// Token: 0x0600A61D RID: 42525 RVA: 0x001E634D File Offset: 0x001E454D
		public override void PointerExitHandler()
		{
			base.PointerExitHandler();
			AreaData data = this.Data;
			if (data == null)
			{
				return;
			}
			data.Hover(false);
		}

		// Token: 0x0600A61E RID: 42526 RVA: 0x001E6366 File Offset: 0x001E4566
		public override void Close()
		{
			this.bool_0 = false;
			this._areaIcon.Close();
			base.Close();
		}

		// Token: 0x0600A620 RID: 42528 RVA: 0x001E6388 File Offset: 0x001E4588
		[CompilerGenerated]
		public void method_1()
		{
			this.AreaIconCreated.Close();
			UnityEngine.Object.Destroy(this.AreaIconCreated.gameObject);
			this.AreaIconCreated = null;
		}

		// Token: 0x0600A621 RID: 42529 RVA: 0x001E63AC File Offset: 0x001E45AC
		[CompilerGenerated]
		public void method_2(bool silent)
		{
			this.SetInfo();
		}

		// Token: 0x04008674 RID: 34420
		private const float float_0 = 0.5f;

		// Token: 0x04008675 RID: 34421
		[SerializeField]
		private AreaIcon _areaIcon;

		// Token: 0x04008676 RID: 34422
		[SerializeField]
		private RectTransform _iconImageContainer;

		// Token: 0x04008677 RID: 34423
		[SerializeField]
		private TextMeshProUGUI _areaName;

		// Token: 0x04008678 RID: 34424
		[SerializeField]
		private GameObject _statusObject;

		// Token: 0x04008679 RID: 34425
		[SerializeField]
		private TextMeshProUGUI _areaStatus;

		// Token: 0x0400867A RID: 34426
		[SerializeField]
		private TextMeshProUGUI _progressTextField;

		// Token: 0x0400867B RID: 34427
		private int int_0;

		// Token: 0x0400867C RID: 34428
		private Action<AreaPanel> action_0;

		// Token: 0x0400867D RID: 34429
		[CompilerGenerated]
		private AreaData areaData_0;

		// Token: 0x0400867E RID: 34430
		[CompilerGenerated]
		private AreaIcon areaIcon_0;

		// Token: 0x0400867F RID: 34431
		private bool bool_0;
	}
}
