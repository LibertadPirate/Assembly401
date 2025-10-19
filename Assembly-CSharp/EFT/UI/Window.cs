using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F71 RID: 8049
	public abstract class Window<TContext> : UIInputNode, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler, IBeginDragHandler where TContext : GClass3829, new()
	{
		// Token: 0x1700298E RID: 10638
		// (get) Token: 0x0600F83F RID: 63551 RVA: 0x0021F7D4 File Offset: 0x0021D9D4
		// (set) Token: 0x0600F840 RID: 63552 RVA: 0x0021F7DC File Offset: 0x0021D9DC
		public TContext WindowContext { get; set; }

		// Token: 0x1700298F RID: 10639
		// (get) Token: 0x0600F841 RID: 63553 RVA: 0x0021F7E5 File Offset: 0x0021D9E5
		public virtual bool DragEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002990 RID: 10640
		// (get) Token: 0x0600F842 RID: 63554 RVA: 0x0021F7E8 File Offset: 0x0021D9E8
		public virtual bool ClickPutsOnTop
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002991 RID: 10641
		// (get) Token: 0x0600F843 RID: 63555 RVA: 0x0021F7EB File Offset: 0x0021D9EB
		public virtual bool ShowOnTop
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002992 RID: 10642
		// (get) Token: 0x0600F844 RID: 63556 RVA: 0x0021F7EE File Offset: 0x0021D9EE
		public TextMeshProUGUI Caption
		{
			get
			{
				return this._caption;
			}
		}

		// Token: 0x17002993 RID: 10643
		// (get) Token: 0x0600F845 RID: 63557 RVA: 0x0021F7F6 File Offset: 0x0021D9F6
		public RectTransform WindowTransform
		{
			get
			{
				return this._windowTransform;
			}
		}

		// Token: 0x17002994 RID: 10644
		// (get) Token: 0x0600F846 RID: 63558 RVA: 0x0021F7FE File Offset: 0x0021D9FE
		public Button CloseButton
		{
			get
			{
				return this._closeButton;
			}
		}

		// Token: 0x0600F847 RID: 63559 RVA: 0x005EFD74 File Offset: 0x005EDF74
		public virtual void Awake()
		{
			if (this.DragEnabled)
			{
				this._captionPanel.AddComponent<UIDragComponent>().Init(this._windowTransform, this.ClickPutsOnTop);
			}
			if (this._closeButton != null)
			{
				this._closeButton.onClick.AddListener(new UnityAction(this.method_1));
			}
		}

		// Token: 0x0600F848 RID: 63560 RVA: 0x005EFDD0 File Offset: 0x005EDFD0
		public TContext Show()
		{
			Window<TContext>.Class3166 @class = new Window<TContext>.Class3166();
			@class.window_0 = this;
			this.UI.Dispose();
			this.Open = true;
			@class.windowContext = this.CreateContext();
			TContext windowContext = this.WindowContext;
			this.WindowContext = @class.windowContext;
			TContext tcontext = windowContext;
			if (tcontext != null)
			{
				tcontext.Close();
			}
			@class.windowContext.OnClose += this.Close;
			this.UI.AddDisposable(new Action(@class.method_0));
			this.ShowGameObject(false);
			base.CorrectPosition(default(MarginsStruct));
			if (this.ShowOnTop)
			{
				base.transform.SetAsLastSibling();
			}
			return this.WindowContext;
		}

		// Token: 0x0600F849 RID: 63561 RVA: 0x0021F806 File Offset: 0x0021DA06
		public virtual Task<bool> CloseInterruption()
		{
			return Task.FromResult<bool>(true);
		}

		// Token: 0x0600F84A RID: 63562 RVA: 0x0021F80E File Offset: 0x0021DA0E
		public virtual TContext CreateContext()
		{
			return Activator.CreateInstance<TContext>();
		}

		// Token: 0x0600F84B RID: 63563 RVA: 0x0021F815 File Offset: 0x0021DA15
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!command.IsCommand(ECommand.Escape))
			{
				return InputNode.ETranslateResult.Ignore;
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
			this.method_0().HandleExceptions();
			return InputNode.ETranslateResult.Block;
		}

		// Token: 0x0600F84C RID: 63564 RVA: 0x0021F83B File Offset: 0x0021DA3B
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600F84D RID: 63565 RVA: 0x0021F83D File Offset: 0x0021DA3D
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600F84E RID: 63566 RVA: 0x005EFE90 File Offset: 0x005EE090
		public Task method_0()
		{
			Window<TContext>.Struct1173 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.window_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Window<TContext>.Struct1173>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F84F RID: 63567 RVA: 0x005EFED4 File Offset: 0x005EE0D4
		public override void Close()
		{
			TContext windowContext = this.WindowContext;
			this.WindowContext = default(TContext);
			base.Close();
			if (EventSystem.current != null)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
			if (!this.Open)
			{
				return;
			}
			this.Open = false;
			TContext tcontext = windowContext;
			if (tcontext == null)
			{
				return;
			}
			tcontext.Close();
		}

		// Token: 0x0600F850 RID: 63568 RVA: 0x0021F840 File Offset: 0x0021DA40
		public void OnPointerClick(PointerEventData eventData)
		{
			if (!this.ClickPutsOnTop)
			{
				return;
			}
			base.transform.SetAsLastSibling();
			this.WindowContext.SetSelected();
		}

		// Token: 0x0600F851 RID: 63569 RVA: 0x0021F866 File Offset: 0x0021DA66
		public void OnBeginDrag(PointerEventData eventData)
		{
			this.OnPointerClick(eventData);
		}

		// Token: 0x0600F852 RID: 63570 RVA: 0x0021F86F File Offset: 0x0021DA6F
		public void OnPointerDown(PointerEventData eventData)
		{
			this.PointerDownHandler();
		}

		// Token: 0x0600F853 RID: 63571 RVA: 0x0021F877 File Offset: 0x0021DA77
		public virtual void PointerDownHandler()
		{
		}

		// Token: 0x0600F854 RID: 63572 RVA: 0x0021F879 File Offset: 0x0021DA79
		public void OnPointerUp(PointerEventData eventData)
		{
			this.PointerUpHandler();
		}

		// Token: 0x0600F855 RID: 63573 RVA: 0x0021F881 File Offset: 0x0021DA81
		public virtual void PointerUpHandler()
		{
		}

		// Token: 0x0600F856 RID: 63574 RVA: 0x0021F883 File Offset: 0x0021DA83
		public Window()
		{
		}

		// Token: 0x0600F857 RID: 63575 RVA: 0x0021F88B File Offset: 0x0021DA8B
		[CompilerGenerated]
		public void method_1()
		{
			this.method_0().HandleExceptions();
		}

		// Token: 0x0400BE3F RID: 48703
		[SerializeField]
		private RectTransform _windowTransform;

		// Token: 0x0400BE40 RID: 48704
		[SerializeField]
		private GameObject _captionPanel;

		// Token: 0x0400BE41 RID: 48705
		[SerializeField]
		private TextMeshProUGUI _caption;

		// Token: 0x0400BE42 RID: 48706
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400BE43 RID: 48707
		[CompilerGenerated]
		private TContext gparam_0;

		// Token: 0x0400BE44 RID: 48708
		protected bool Open;

		// Token: 0x0400BE45 RID: 48709
		private Task<bool> task_0;

		// Token: 0x02003677 RID: 13943
		[CompilerGenerated]
		public class Class3166
		{
			// Token: 0x06015165 RID: 86373 RVA: 0x0025D1F0 File Offset: 0x0025B3F0
			public void method_0()
			{
				this.windowContext.OnClose -= this.window_0.Close;
			}

			// Token: 0x04011D6F RID: 73071
			public T windowContext;

			// Token: 0x04011D70 RID: 73072
			public Window<T> window_0;
		}
	}
}
