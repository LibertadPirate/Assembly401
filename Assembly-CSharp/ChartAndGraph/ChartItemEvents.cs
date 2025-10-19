using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace ChartAndGraph
{
	// Token: 0x02000EE2 RID: 3810
	public class ChartItemEvents : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, Interface6
	{
		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x060075C0 RID: 30144 RVA: 0x001C6D6B File Offset: 0x001C4F6B
		// (set) Token: 0x060075C1 RID: 30145 RVA: 0x001C6D73 File Offset: 0x001C4F73
		public IInternalUse Parent
		{
			get
			{
				return this.iinternalUse_0;
			}
			set
			{
				this.iinternalUse_0 = value;
			}
		}

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x060075C2 RID: 30146 RVA: 0x001C6D7C File Offset: 0x001C4F7C
		// (set) Token: 0x060075C3 RID: 30147 RVA: 0x001C6D84 File Offset: 0x001C4F84
		public object UserData
		{
			get
			{
				return this.object_0;
			}
			set
			{
				this.object_0 = value;
			}
		}

		// Token: 0x060075C4 RID: 30148 RVA: 0x001C6D8D File Offset: 0x001C4F8D
		public void OnMouseEnter()
		{
			if (!this.bool_0)
			{
				this._textBlend.Grow();
			}
			if (this.iinternalUse_0 != null)
			{
				this.iinternalUse_0.InternalItemHovered(this.object_0);
			}
			this.bool_0 = true;
		}

		// Token: 0x060075C5 RID: 30149 RVA: 0x001C6DC2 File Offset: 0x001C4FC2
		public void OnMouseExit()
		{
			if (this.bool_0)
			{
				this._textBlend.Shrink();
			}
			if (this.iinternalUse_0 != null)
			{
				this.iinternalUse_0.InternalItemLeave(this.object_0);
			}
			this.bool_0 = false;
		}

		// Token: 0x060075C6 RID: 30150 RVA: 0x001C6DF7 File Offset: 0x001C4FF7
		public void OnMouseDown()
		{
			if (!this.bool_1)
			{
				this._textBlend.Grow();
			}
			if (this.iinternalUse_0 != null)
			{
				this.iinternalUse_0.InternalItemSelected(this.object_0);
			}
			this.bool_1 = true;
		}

		// Token: 0x060075C7 RID: 30151 RVA: 0x001C6E2C File Offset: 0x001C502C
		public void OnMouseUp()
		{
			this.bool_1 = false;
		}

		// Token: 0x060075C8 RID: 30152 RVA: 0x001C6E35 File Offset: 0x001C5035
		public void OnPointerEnter([CanBeNull] PointerEventData eventData)
		{
			this.OnMouseEnter();
		}

		// Token: 0x060075C9 RID: 30153 RVA: 0x001C6E3D File Offset: 0x001C503D
		public void OnPointerExit([CanBeNull] PointerEventData eventData)
		{
			this.OnMouseExit();
		}

		// Token: 0x060075CA RID: 30154 RVA: 0x001C6E45 File Offset: 0x001C5045
		public void OnPointerDown([CanBeNull] PointerEventData eventData)
		{
			this.OnMouseDown();
		}

		// Token: 0x060075CB RID: 30155 RVA: 0x001C6E4D File Offset: 0x001C504D
		public void OnPointerUp([CanBeNull] PointerEventData eventData)
		{
			this.OnMouseUp();
		}

		// Token: 0x040064D7 RID: 25815
		[SerializeField]
		private ChartItemTextBlend _textBlend;

		// Token: 0x040064D8 RID: 25816
		private bool bool_0;

		// Token: 0x040064D9 RID: 25817
		private bool bool_1;

		// Token: 0x040064DA RID: 25818
		private IInternalUse iinternalUse_0;

		// Token: 0x040064DB RID: 25819
		private object object_0;

		// Token: 0x02002874 RID: 10356
		[Serializable]
		public class Event : UnityEvent<GameObject>
		{
		}
	}
}
