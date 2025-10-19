using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.InputSystem;
using EFT.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x02001417 RID: 5143
	public class AreasPanel : UIInputNode, IPointerExitHandler, IEventSystemHandler, IPointerEnterHandler
	{
		// Token: 0x0600A538 RID: 42296 RVA: 0x004F0BF0 File Offset: 0x004EEDF0
		public void Awake()
		{
			this._leftButton.onClick.AddListener(new UnityAction(this.method_6));
			this._rightButton.onClick.AddListener(new UnityAction(this.method_7));
			LayoutElement component = this._leftButton.gameObject.GetComponent<LayoutElement>();
			this.vector2_0 = new Vector2(component.preferredWidth, component.preferredHeight);
		}

		// Token: 0x0600A539 RID: 42297 RVA: 0x004F0C60 File Offset: 0x004EEE60
		public void Show(AreaData[] areas, Action<AreaPanel> onSelected)
		{
			AreasPanel.Struct665 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.areasPanel_0 = this;
			@struct.areas = areas;
			@struct.onSelected = onSelected;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<AreasPanel.Struct665>(ref @struct);
		}

		// Token: 0x0600A53A RID: 42298 RVA: 0x004F0CA8 File Offset: 0x004EEEA8
		public void method_0(int direction)
		{
			AreaPanel areaPanel = this.areaPanel_0;
			int num = 0;
			for (;;)
			{
				num++;
				if (num > this.gclass3823_0.Count)
				{
					break;
				}
				int num2 = this.gclass3823_0.IndexOf(areaPanel) + direction;
				if (num2 > this.areaData_0.Length - 1)
				{
					num2 = 0;
				}
				else if (num2 < 0)
				{
					num2 = this.areaData_0.Length - 1;
				}
				areaPanel = this.gclass3823_0.ViewAt(num2);
				if (areaPanel.Data.DisplayInterface)
				{
					goto IL_67;
				}
			}
			return;
			IL_67:
			if (this.areaPanel_0 == areaPanel)
			{
				return;
			}
			this.action_0(areaPanel);
		}

		// Token: 0x0600A53B RID: 42299 RVA: 0x001E5B21 File Offset: 0x001E3D21
		public void SelectArea(AreaData area)
		{
			if (Array.IndexOf<AreaData>(this.areaData_0, area) < 0)
			{
				return;
			}
			this.areaPanel_0 = this.gclass3823_0[area];
			this.method_2(this.areaPanel_0).HandleExceptions();
		}

		// Token: 0x0600A53C RID: 42300 RVA: 0x001E5B56 File Offset: 0x001E3D56
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (this.bool_0)
			{
				return InputNode.GetDefaultBlockResult(command);
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600A53D RID: 42301 RVA: 0x004F0D38 File Offset: 0x004EEF38
		public void SetSelectedStatus(bool status)
		{
			if (!status)
			{
				this.areaPanel_0 = null;
			}
			this.bool_2 = status;
			Vector2 endValue = this.vector2_0;
			if (!this.bool_2)
			{
				endValue.x = 0f;
			}
			this._leftButton.gameObject.GetComponent<LayoutElement>().DOPreferredSize(endValue, 0.5f, false);
			this._rightButton.gameObject.GetComponent<LayoutElement>().DOPreferredSize(endValue, 0.5f, false);
		}

		// Token: 0x0600A53E RID: 42302 RVA: 0x004F0DAC File Offset: 0x004EEFAC
		public void method_1(Vector2 scrollPosition)
		{
			if (this.bool_1)
			{
				return;
			}
			float x = scrollPosition.x;
			float normalizedPosition = this.method_3(x);
			if (normalizedPosition.Equals(x))
			{
				return;
			}
			this.bool_1 = true;
			this.method_4(normalizedPosition);
		}

		// Token: 0x0600A53F RID: 42303 RVA: 0x001E5B68 File Offset: 0x001E3D68
		public void OnStartDrag()
		{
			this._scrollView.DOKill(false);
		}

		// Token: 0x0600A540 RID: 42304 RVA: 0x001E5B77 File Offset: 0x001E3D77
		public void OnPointerEnter(PointerEventData data)
		{
			this.bool_0 = true;
		}

		// Token: 0x0600A541 RID: 42305 RVA: 0x001E5B80 File Offset: 0x001E3D80
		public void OnPointerExit(PointerEventData data)
		{
			this.bool_0 = false;
		}

		// Token: 0x0600A542 RID: 42306 RVA: 0x001E5B89 File Offset: 0x001E3D89
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600A543 RID: 42307 RVA: 0x001E5B8B File Offset: 0x001E3D8B
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600A544 RID: 42308 RVA: 0x004F0DEC File Offset: 0x004EEFEC
		public Task method_2(AreaPanel panel)
		{
			AreasPanel.Struct664 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.areasPanel_0 = this;
			@struct.panel = panel;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AreasPanel.Struct664>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A545 RID: 42309 RVA: 0x004F0E38 File Offset: 0x004EF038
		public float method_3(float normalizedPosition)
		{
			float width = this._areaPanelsContainer.rect.width;
			float num = (((RectTransform)base.transform).rect.width - 240f) / 2f / width;
			return Mathf.Clamp(normalizedPosition, num, 1f - num);
		}

		// Token: 0x0600A546 RID: 42310 RVA: 0x004F0E90 File Offset: 0x004EF090
		public void method_4(float normalizedPosition)
		{
			normalizedPosition = this.method_3(normalizedPosition);
			if (normalizedPosition <= 1f && normalizedPosition >= 0f)
			{
				float width = this._areaPanelsContainer.rect.width;
				float duration = (float)Math.Sqrt((double)(Math.Abs(normalizedPosition - this._scrollView.horizontalNormalizedPosition) * width / 200f)) * 0.5f;
				this._scrollView.DOKill(false);
				this._scrollView.ResetDrag();
				Tweener tweener = this._scrollView.DOHorizontalNormalizedPos(normalizedPosition, duration, false);
				tweener.onComplete = new TweenCallback(this.method_8);
				tweener.onKill = new TweenCallback(this.method_9);
				return;
			}
			this.bool_1 = false;
		}

		// Token: 0x0600A547 RID: 42311 RVA: 0x004F0F4C File Offset: 0x004EF14C
		public void method_5()
		{
			GClass3823<AreaData, AreaPanel> gclass = this.gclass3823_0;
			if (gclass != null)
			{
				gclass.OrderBy<AreaData>(new Func<AreaData, AreaData>(AreasPanel.Class1974.class1974_0.method_0), AreasPanel.Class1973.Instance);
			}
			if (this.areaPanel_0 != null)
			{
				this.method_2(this.areaPanel_0).HandleExceptions();
			}
		}

		// Token: 0x0600A549 RID: 42313 RVA: 0x001E5B9D File Offset: 0x001E3D9D
		[CompilerGenerated]
		public void method_6()
		{
			this.method_0(-1);
		}

		// Token: 0x0600A54A RID: 42314 RVA: 0x001E5BA6 File Offset: 0x001E3DA6
		[CompilerGenerated]
		public void method_7()
		{
			this.method_0(1);
		}

		// Token: 0x0600A54B RID: 42315 RVA: 0x001E5BAF File Offset: 0x001E3DAF
		[CompilerGenerated]
		public void method_8()
		{
			this.bool_1 = false;
		}

		// Token: 0x0600A54C RID: 42316 RVA: 0x001E5BB8 File Offset: 0x001E3DB8
		[CompilerGenerated]
		public void method_9()
		{
			this.bool_1 = false;
		}

		// Token: 0x040085BE RID: 34238
		private const float float_0 = 200f;

		// Token: 0x040085BF RID: 34239
		private const float float_1 = 0.5f;

		// Token: 0x040085C0 RID: 34240
		private const float float_2 = 120f;

		// Token: 0x040085C1 RID: 34241
		private const float float_3 = 0.3f;

		// Token: 0x040085C2 RID: 34242
		[SerializeField]
		private AreaPanel _areaPanelTemplate;

		// Token: 0x040085C3 RID: 34243
		[SerializeField]
		private RectTransform _areaPanelsContainer;

		// Token: 0x040085C4 RID: 34244
		[SerializeField]
		private AreasScrollRect _scrollView;

		// Token: 0x040085C5 RID: 34245
		[SerializeField]
		private Button _leftButton;

		// Token: 0x040085C6 RID: 34246
		[SerializeField]
		private Button _rightButton;

		// Token: 0x040085C7 RID: 34247
		private AreaData[] areaData_0;

		// Token: 0x040085C8 RID: 34248
		private GClass3823<AreaData, AreaPanel> gclass3823_0;

		// Token: 0x040085C9 RID: 34249
		private Action<AreaPanel> action_0;

		// Token: 0x040085CA RID: 34250
		private AreaPanel areaPanel_0;

		// Token: 0x040085CB RID: 34251
		private bool bool_0;

		// Token: 0x040085CC RID: 34252
		private bool bool_1;

		// Token: 0x040085CD RID: 34253
		private bool bool_2 = true;

		// Token: 0x040085CE RID: 34254
		private Vector2 vector2_0;

		// Token: 0x02002DD3 RID: 11731
		public class Class1973 : IComparer<AreaData>
		{
			// Token: 0x060134CF RID: 79055 RVA: 0x006BE638 File Offset: 0x006BC838
			public int Compare(AreaData x, AreaData y)
			{
				if (x == null || y == null)
				{
					return -1;
				}
				int num = AreasPanel.Class1973.Dictionary_0[x.Status];
				int num2 = AreasPanel.Class1973.Dictionary_0[y.Status];
				if (num != num2)
				{
					return num - num2;
				}
				return string.CompareOrdinal(x.Template.Name, y.Template.Name);
			}

			// Token: 0x0400FF35 RID: 65333
			[NonSerialized]
			public static Dictionary<EAreaStatus, int> Dictionary_0 = new Dictionary<EAreaStatus, int>
			{
				{
					EAreaStatus.NotSet,
					0
				},
				{
					EAreaStatus.ReadyToConstruct,
					1
				},
				{
					EAreaStatus.ReadyToUpgrade,
					2
				},
				{
					EAreaStatus.ReadyToInstallConstruct,
					3
				},
				{
					EAreaStatus.ReadyToInstallUpgrade,
					4
				},
				{
					EAreaStatus.Constructing,
					5
				},
				{
					EAreaStatus.Upgrading,
					6
				},
				{
					EAreaStatus.LockedToConstruct,
					7
				},
				{
					EAreaStatus.LockedToUpgrade,
					8
				},
				{
					EAreaStatus.NoFutureUpgrades,
					9
				},
				{
					EAreaStatus.AutoUpgrading,
					10
				}
			};

			// Token: 0x0400FF36 RID: 65334
			public static readonly AreasPanel.Class1973 Instance = new AreasPanel.Class1973();
		}

		// Token: 0x02002DD4 RID: 11732
		[CompilerGenerated]
		[Serializable]
		public class Class1974
		{
			// Token: 0x060134D4 RID: 79060 RVA: 0x002499A2 File Offset: 0x00247BA2
			public AreaData method_0(AreaData x)
			{
				return x;
			}

			// Token: 0x0400FF37 RID: 65335
			public static readonly AreasPanel.Class1974 class1974_0 = new AreasPanel.Class1974();

			// Token: 0x0400FF38 RID: 65336
			public static Func<AreaData, AreaData> func_0;
		}

		// Token: 0x02002DD5 RID: 11733
		[CompilerGenerated]
		public class Class1975
		{
			// Token: 0x060134D6 RID: 79062 RVA: 0x002499AD File Offset: 0x00247BAD
			public void method_0(AreaData item, AreaPanel view)
			{
				view.Show(item, this.onSelected);
				this.areasPanel_0.UI.AddDisposable(item.StatusUpdated.Bind(new Action(this.areasPanel_0.method_5)));
			}

			// Token: 0x060134D7 RID: 79063 RVA: 0x002499E8 File Offset: 0x00247BE8
			public void method_1()
			{
				this.areasPanel_0._scrollView.onValueChanged.RemoveListener(new UnityAction<Vector2>(this.areasPanel_0.method_1));
			}

			// Token: 0x060134D8 RID: 79064 RVA: 0x00249A10 File Offset: 0x00247C10
			public void method_2()
			{
				this.areasPanel_0._scrollView.OnStartDrag.RemoveListener(new UnityAction(this.areasPanel_0.OnStartDrag));
			}

			// Token: 0x0400FF39 RID: 65337
			public Action<AreaPanel> onSelected;

			// Token: 0x0400FF3A RID: 65338
			public AreasPanel areasPanel_0;
		}
	}
}
