using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F4A RID: 8010
	[RequireComponent(typeof(Graphic))]
	[RequireComponent(typeof(RectTransform))]
	public class UIDragComponent : UIBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler
	{
		// Token: 0x0600F719 RID: 63257 RVA: 0x0021E979 File Offset: 0x0021CB79
		public void Init(RectTransform target, bool putOnTop)
		{
			this._target = target;
			this._putOnTop = putOnTop;
			this.method_0();
		}

		// Token: 0x0600F71A RID: 63258 RVA: 0x0021E98F File Offset: 0x0021CB8F
		public override void Awake()
		{
			base.Awake();
			this.method_0();
		}

		// Token: 0x0600F71B RID: 63259 RVA: 0x0021E99D File Offset: 0x0021CB9D
		public override void OnEnable()
		{
			base.OnEnable();
			GClass3825.OnResolutionChanged += this.method_0;
			this.method_0();
		}

		// Token: 0x0600F71C RID: 63260 RVA: 0x0021E9BC File Offset: 0x0021CBBC
		public override void OnDisable()
		{
			base.OnDisable();
			GClass3825.OnResolutionChanged -= this.method_0;
		}

		// Token: 0x0600F71D RID: 63261 RVA: 0x005EC860 File Offset: 0x005EAA60
		public void method_0()
		{
			if (!this.method_1(false))
			{
				return;
			}
			this._target.CorrectPositionResolution(default(MarginsStruct));
		}

		// Token: 0x0600F71E RID: 63262 RVA: 0x0021E9D5 File Offset: 0x0021CBD5
		public bool method_1(bool showError = false)
		{
			if (this._target != null)
			{
				return true;
			}
			if (showError)
			{
				Debug.LogError("UIDragComponent: Target Transform is empty on " + base.gameObject.name);
			}
			return false;
		}

		// Token: 0x0600F71F RID: 63263 RVA: 0x005EC88C File Offset: 0x005EAA8C
		public void OnDrag(PointerEventData eventData)
		{
			if (!this.method_1(false))
			{
				return;
			}
			this._target.position = eventData.position - this.vector2_0;
			this._target.CorrectPositionResolution(default(MarginsStruct));
		}

		// Token: 0x0600F720 RID: 63264 RVA: 0x005EC8D8 File Offset: 0x005EAAD8
		public void OnBeginDrag(PointerEventData eventData)
		{
			if (!this.method_1(true))
			{
				return;
			}
			this.vector2_0 = eventData.position - this._target.position;
			if (this._putOnTop)
			{
				this._target.SetAsLastSibling();
			}
			ExecuteEvents.ExecuteHierarchy<IBeginDragHandler>(base.transform.parent.gameObject, eventData, ExecuteEvents.beginDragHandler);
		}

		// Token: 0x0400BD51 RID: 48465
		[SerializeField]
		private RectTransform _target;

		// Token: 0x0400BD52 RID: 48466
		[SerializeField]
		private bool _putOnTop;

		// Token: 0x0400BD53 RID: 48467
		private Vector2 vector2_0;
	}
}
