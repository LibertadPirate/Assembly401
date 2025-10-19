using System;
using EFT.InputSystem;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Gestures
{
	// Token: 0x02002065 RID: 8293
	public abstract class GestureBaseItem : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x17002A9B RID: 10907
		// (get) Token: 0x060101F8 RID: 66040 RVA: 0x002273DB File Offset: 0x002255DB
		// (set) Token: 0x060101F9 RID: 66041 RVA: 0x002273E3 File Offset: 0x002255E3
		public bool IsUnderPointer
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				if (this.bool_0 == value)
				{
					return;
				}
				this.bool_0 = value;
				this.UnderPointerChanged(this.bool_0);
			}
		}

		// Token: 0x17002A9C RID: 10908
		// (get) Token: 0x060101FA RID: 66042
		public abstract int ItemIndex { get; }

		// Token: 0x060101FB RID: 66043 RVA: 0x00227402 File Offset: 0x00225602
		public void OnDisable()
		{
			this.IsUnderPointer = false;
		}

		// Token: 0x060101FC RID: 66044 RVA: 0x0022740B File Offset: 0x0022560B
		public void ShowInternal(ECommand command, int index, string caption)
		{
			this.UI.Dispose();
			this.UI.AddDisposable(GesturesMenu.OnBindUpdated.Bind(new Action<GesturesMenu.GStruct450>(this.BindUpdatedHandler), new GesturesMenu.GStruct450(command, index, caption)));
			base.ShowGameObject();
		}

		// Token: 0x060101FD RID: 66045
		public abstract void BindUpdatedHandler(GesturesMenu.GStruct450 bind);

		// Token: 0x060101FE RID: 66046
		public abstract void UnderPointerChanged(bool isUnderPointer);

		// Token: 0x060101FF RID: 66047 RVA: 0x00227448 File Offset: 0x00225648
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this.IsUnderPointer = true;
		}

		// Token: 0x06010200 RID: 66048 RVA: 0x00227451 File Offset: 0x00225651
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.IsUnderPointer = false;
		}

		// Token: 0x06010201 RID: 66049 RVA: 0x00615430 File Offset: 0x00613630
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			this.OnPointerClicked.Invoke(new GestureBaseItem.GStruct449
			{
				ItemIndex = this.ItemIndex,
				Position = eventData.position,
				Button = eventData.button
			});
		}

		// Token: 0x06010202 RID: 66050 RVA: 0x0022745A File Offset: 0x0022565A
		public GestureBaseItem()
		{
		}

		// Token: 0x0400C638 RID: 50744
		[NonSerialized]
		public readonly OnEventClass<GestureBaseItem.GStruct449> OnPointerClicked = new OnEventClass<GestureBaseItem.GStruct449>();

		// Token: 0x0400C639 RID: 50745
		private bool bool_0;

		// Token: 0x020037AB RID: 14251
		public struct GStruct449
		{
			// Token: 0x0401215C RID: 74076
			public int ItemIndex;

			// Token: 0x0401215D RID: 74077
			public Vector2 Position;

			// Token: 0x0401215E RID: 74078
			public PointerEventData.InputButton Button;
		}
	}
}
