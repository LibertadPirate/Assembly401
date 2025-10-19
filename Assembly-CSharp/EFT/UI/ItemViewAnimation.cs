using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.UI.DragAndDrop;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DA7 RID: 7591
	public class ItemViewAnimation : SerializedMonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600E873 RID: 59507 RVA: 0x00213109 File Offset: 0x00211309
		public void Init(Color backgroundColor)
		{
			this.color_0 = backgroundColor;
		}

		// Token: 0x0600E874 RID: 59508 RVA: 0x00213112 File Offset: 0x00211312
		public void SetSearchedState(bool searched)
		{
			this.bool_0 = searched;
			this.method_5();
		}

		// Token: 0x0600E875 RID: 59509 RVA: 0x00213121 File Offset: 0x00211321
		public void SetBlinkingState(bool blinking)
		{
			if (blinking)
			{
				this.method_2();
				return;
			}
			this.method_3();
		}

		// Token: 0x0600E876 RID: 59510 RVA: 0x00213133 File Offset: 0x00211333
		public void SetDragState(bool beingDragged)
		{
			this.bool_2 = beingDragged;
			this.method_6();
			this.method_5();
		}

		// Token: 0x0600E877 RID: 59511 RVA: 0x00213148 File Offset: 0x00211348
		public void SetExaminedState(bool examined)
		{
			this.bool_1 = examined;
			this.method_6();
			this.method_5();
		}

		// Token: 0x0600E878 RID: 59512 RVA: 0x0021315D File Offset: 0x0021135D
		public void StartExamination(float duration)
		{
			this.method_8(true);
			if (this.itemViewExamineComponent_0 != null)
			{
				this.itemViewExamineComponent_0.Show(duration);
			}
		}

		// Token: 0x0600E879 RID: 59513 RVA: 0x00213180 File Offset: 0x00211380
		public void StopExamination()
		{
			this.method_8(false);
		}

		// Token: 0x0600E87A RID: 59514 RVA: 0x00213189 File Offset: 0x00211389
		public void method_0()
		{
			this.bool_4 = true;
			this.method_9().HandleExceptions();
		}

		// Token: 0x0600E87B RID: 59515 RVA: 0x0021319D File Offset: 0x0021139D
		public void method_1()
		{
			this.bool_4 = false;
			this._colorPanel.DOKill(false);
		}

		// Token: 0x0600E87C RID: 59516 RVA: 0x002131B3 File Offset: 0x002113B3
		public void method_2()
		{
			this.bool_3 = true;
			this.method_10().HandleExceptions();
		}

		// Token: 0x0600E87D RID: 59517 RVA: 0x002131C7 File Offset: 0x002113C7
		public void method_3()
		{
			this.bool_3 = false;
			this._mainImage.DOKill(false);
			this.method_5();
		}

		// Token: 0x0600E87E RID: 59518 RVA: 0x002131E3 File Offset: 0x002113E3
		public void StartSearch()
		{
			this._mainImage.color = this._mainImage.color.SetAlpha(0.85f);
		}

		// Token: 0x0600E87F RID: 59519 RVA: 0x00213205 File Offset: 0x00211405
		public void method_4()
		{
			this.method_5();
		}

		// Token: 0x0600E880 RID: 59520 RVA: 0x0021320D File Offset: 0x0021140D
		public void StartLoading(float oneAmmoDuration, int ammoTotal, int startCount = 0)
		{
			this.method_7(true);
			this.method_2();
			this.method_0();
			if (this.itemViewLoadAmmoComponent_0 != null)
			{
				this.itemViewLoadAmmoComponent_0.Show(oneAmmoDuration, ammoTotal, startCount);
			}
		}

		// Token: 0x0600E881 RID: 59521 RVA: 0x0021323E File Offset: 0x0021143E
		public void StopLoading()
		{
			this.method_7(false);
			this.method_3();
			this.method_1();
		}

		// Token: 0x0600E882 RID: 59522 RVA: 0x00213253 File Offset: 0x00211453
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.itemViewLoadAmmoComponent_0 != null)
			{
				this.itemViewLoadAmmoComponent_0.SetStopButtonStatus(true);
			}
		}

		// Token: 0x0600E883 RID: 59523 RVA: 0x0021326F File Offset: 0x0021146F
		public void OnPointerExit(PointerEventData eventData)
		{
			if (this.itemViewLoadAmmoComponent_0 != null)
			{
				this.itemViewLoadAmmoComponent_0.SetStopButtonStatus(false);
			}
		}

		// Token: 0x0600E884 RID: 59524 RVA: 0x005B3214 File Offset: 0x005B1414
		public void Stop()
		{
			this.StopLoading();
			this.StopExamination();
			this.method_3();
			this.method_1();
			this.method_4();
			this.bool_0 = false;
			this.bool_1 = false;
			this.bool_2 = false;
			this.bool_3 = false;
			this.bool_4 = false;
		}

		// Token: 0x0600E885 RID: 59525 RVA: 0x005B3264 File Offset: 0x005B1464
		public void method_5()
		{
			if (this.bool_3)
			{
				return;
			}
			if (this.bool_2 || this.bool_0)
			{
				this._mainImage.color = this._mainImage.color.SetAlpha(0.85f);
				return;
			}
			if (!this.bool_1)
			{
				this._mainImage.color = this._mainImage.color.SetAlpha(0.7f);
				return;
			}
			this._mainImage.color = this._mainImage.color.SetAlpha(1f);
		}

		// Token: 0x0600E886 RID: 59526 RVA: 0x0021328B File Offset: 0x0021148B
		public void method_6()
		{
			if (this._notExaminedPanel != null)
			{
				this._notExaminedPanel.gameObject.SetActive(!this.bool_2 && !this.bool_1);
			}
		}

		// Token: 0x0600E887 RID: 59527 RVA: 0x005B32F4 File Offset: 0x005B14F4
		public void method_7(bool loading)
		{
			if (this._loadAmmoComponentTemplate == null)
			{
				return;
			}
			if (!loading)
			{
				if (this.itemViewLoadAmmoComponent_0 != null)
				{
					this.itemViewLoadAmmoComponent_0.Destroy();
					this.itemViewLoadAmmoComponent_0 = null;
				}
				return;
			}
			if (this.itemViewLoadAmmoComponent_0 == null)
			{
				this.itemViewLoadAmmoComponent_0 = UnityEngine.Object.Instantiate<ItemViewLoadAmmoComponent>(this._loadAmmoComponentTemplate, this._itemView);
			}
		}

		// Token: 0x0600E888 RID: 59528 RVA: 0x005B335C File Offset: 0x005B155C
		public void method_8(bool examining)
		{
			if (this._examineComponentTemplate == null)
			{
				return;
			}
			if (!examining)
			{
				if (this.itemViewExamineComponent_0 != null)
				{
					this.itemViewExamineComponent_0.Destroy();
					this.itemViewExamineComponent_0 = null;
				}
				return;
			}
			if (this.itemViewExamineComponent_0 == null)
			{
				this.itemViewExamineComponent_0 = UnityEngine.Object.Instantiate<ItemViewExamineComponent>(this._examineComponentTemplate, this._itemView);
			}
		}

		// Token: 0x0600E88A RID: 59530 RVA: 0x005B33C4 File Offset: 0x005B15C4
		[CompilerGenerated]
		public Task method_9()
		{
			ItemViewAnimation.Struct1008 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemViewAnimation_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemViewAnimation.Struct1008>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E88B RID: 59531 RVA: 0x005B3408 File Offset: 0x005B1608
		[CompilerGenerated]
		public Task method_10()
		{
			ItemViewAnimation.Struct1009 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemViewAnimation_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemViewAnimation.Struct1009>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400B01B RID: 45083
		private const float float_0 = 1f;

		// Token: 0x0400B01C RID: 45084
		[SerializeField]
		private Transform _itemView;

		// Token: 0x0400B01D RID: 45085
		[SerializeField]
		private Image _mainImage;

		// Token: 0x0400B01E RID: 45086
		[SerializeField]
		private Image _colorPanel;

		// Token: 0x0400B01F RID: 45087
		[SerializeField]
		private GameObject _notExaminedPanel;

		// Token: 0x0400B020 RID: 45088
		[SerializeField]
		private ItemViewExamineComponent _examineComponentTemplate;

		// Token: 0x0400B021 RID: 45089
		[SerializeField]
		private ItemViewLoadAmmoComponent _loadAmmoComponentTemplate;

		// Token: 0x0400B022 RID: 45090
		private bool bool_0;

		// Token: 0x0400B023 RID: 45091
		private bool bool_1;

		// Token: 0x0400B024 RID: 45092
		private bool bool_2;

		// Token: 0x0400B025 RID: 45093
		private bool bool_3;

		// Token: 0x0400B026 RID: 45094
		private bool bool_4;

		// Token: 0x0400B027 RID: 45095
		private ItemViewExamineComponent itemViewExamineComponent_0;

		// Token: 0x0400B028 RID: 45096
		private ItemViewLoadAmmoComponent itemViewLoadAmmoComponent_0;

		// Token: 0x0400B029 RID: 45097
		private Color color_0;
	}
}
