using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001DBF RID: 7615
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[UsedImplicitly]
	public class ToggleEFT : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
	{
		// Token: 0x1700280B RID: 10251
		// (get) Token: 0x0600E958 RID: 59736 RVA: 0x00213D53 File Offset: 0x00211F53
		public GInterface152<bool> OnStateChange
		{
			get
			{
				return this.gclass1626_0;
			}
		}

		// Token: 0x1700280C RID: 10252
		// (get) Token: 0x0600E959 RID: 59737 RVA: 0x005B69C0 File Offset: 0x005B4BC0
		public Dictionary<ToggleEFT.EToggleInternalState, List<GameObject>> Dictionary_0
		{
			get
			{
				if (this.dictionary_0 == null)
				{
					this.dictionary_0 = new Dictionary<ToggleEFT.EToggleInternalState, List<GameObject>>
					{
						{
							ToggleEFT.EToggleInternalState.Disabled,
							this._disabledStateObjects
						},
						{
							ToggleEFT.EToggleInternalState.On,
							this._onStateObjects
						},
						{
							ToggleEFT.EToggleInternalState.OnHover,
							this._onHoverStateObjects
						},
						{
							ToggleEFT.EToggleInternalState.OnPressed,
							this._onPressedStateObjects
						},
						{
							ToggleEFT.EToggleInternalState.Off,
							this._offStateObjects
						},
						{
							ToggleEFT.EToggleInternalState.OffHover,
							this._offHoverStateObjects
						},
						{
							ToggleEFT.EToggleInternalState.OffPressed,
							this._offPressedStateObjects
						}
					};
				}
				return this.dictionary_0;
			}
		}

		// Token: 0x1700280D RID: 10253
		// (get) Token: 0x0600E95A RID: 59738 RVA: 0x00213D5B File Offset: 0x00211F5B
		public bool IsOn
		{
			get
			{
				return this.bool_1;
			}
		}

		// Token: 0x1700280E RID: 10254
		// (set) Token: 0x0600E95B RID: 59739 RVA: 0x005B6A44 File Offset: 0x005B4C44
		public ToggleEFT.EToggleInternalState EToggleInternalState_0
		{
			set
			{
				foreach (KeyValuePair<ToggleEFT.EToggleInternalState, List<GameObject>> keyValuePair in this.Dictionary_0)
				{
					ToggleEFT.EToggleInternalState etoggleInternalState;
					List<GameObject> list;
					keyValuePair.Deconstruct(out etoggleInternalState, out list);
					ToggleEFT.EToggleInternalState etoggleInternalState2 = etoggleInternalState;
					List<GameObject> list2 = list;
					if (etoggleInternalState2 != value && !list2.IsNullOrEmpty<GameObject>())
					{
						foreach (GameObject gameObject in list2)
						{
							gameObject.SetActive(false);
						}
					}
				}
				List<GameObject> collection;
				if (this.Dictionary_0.TryGetValue(value, out collection))
				{
					foreach (GameObject gameObject2 in collection.EmptyIfNull<GameObject>())
					{
						gameObject2.SetActive(true);
					}
				}
			}
		}

		// Token: 0x0600E95C RID: 59740 RVA: 0x005B6B3C File Offset: 0x005B4D3C
		public void Show(ToggleEFT.EToggleState state)
		{
			this.UI.Dispose();
			this.bool_1 = false;
			this.bool_0 = (state > ToggleEFT.EToggleState.Disabled);
			CanvasGroup orAddComponent = base.gameObject.GetOrAddComponent<CanvasGroup>();
			orAddComponent.blocksRaycasts = this.bool_0;
			orAddComponent.interactable = this.bool_0;
			bool flag = state == ToggleEFT.EToggleState.On;
			if (this._toggleGroup != null)
			{
				this._toggleGroup.Register(this);
				if (flag)
				{
					flag = this._toggleGroup.TrySwitchState(this, true);
				}
			}
			this.bool_1 = flag;
			this.method_0();
			base.ShowGameObject();
		}

		// Token: 0x0600E95D RID: 59741 RVA: 0x005B6BCC File Offset: 0x005B4DCC
		public void method_0()
		{
			if (!this.bool_0)
			{
				this.EToggleInternalState_0 = ToggleEFT.EToggleInternalState.Disabled;
				return;
			}
			if (this.bool_1)
			{
				this.EToggleInternalState_0 = (this.bool_3 ? ToggleEFT.EToggleInternalState.OnPressed : (this.bool_2 ? ToggleEFT.EToggleInternalState.OnHover : ToggleEFT.EToggleInternalState.On));
				return;
			}
			this.EToggleInternalState_0 = (this.bool_3 ? ToggleEFT.EToggleInternalState.OffPressed : (this.bool_2 ? ToggleEFT.EToggleInternalState.OffHover : ToggleEFT.EToggleInternalState.Off));
		}

		// Token: 0x0600E95E RID: 59742 RVA: 0x00213D63 File Offset: 0x00211F63
		public void method_1(bool hoverState)
		{
			this.bool_2 = hoverState;
			this.method_0();
		}

		// Token: 0x0600E95F RID: 59743 RVA: 0x005B6C2C File Offset: 0x005B4E2C
		public void method_2(bool clickState)
		{
			if (this.bool_0 && this.bool_2 && this.bool_3 && !clickState && (this._toggleGroup == null || this._toggleGroup.TrySwitchState(this, !this.bool_1)))
			{
				this.bool_1 = !this.bool_1;
				this.gclass1626_0.Invoke(this.bool_1);
			}
			this.bool_3 = clickState;
			this.method_0();
		}

		// Token: 0x0600E960 RID: 59744 RVA: 0x00213D72 File Offset: 0x00211F72
		public override void Close()
		{
			if (this._toggleGroup != null)
			{
				this._toggleGroup.Unregister(this);
			}
		}

		// Token: 0x0600E961 RID: 59745 RVA: 0x00213D8E File Offset: 0x00211F8E
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.method_1(true);
		}

		// Token: 0x0600E962 RID: 59746 RVA: 0x00213D97 File Offset: 0x00211F97
		public void OnPointerExit(PointerEventData eventData)
		{
			this.method_1(false);
		}

		// Token: 0x0600E963 RID: 59747 RVA: 0x00213DA0 File Offset: 0x00211FA0
		public void OnPointerDown(PointerEventData eventData)
		{
			this.method_2(true);
		}

		// Token: 0x0600E964 RID: 59748 RVA: 0x00213DA9 File Offset: 0x00211FA9
		public void OnPointerUp(PointerEventData eventData)
		{
			this.method_2(false);
		}

		// Token: 0x0600E965 RID: 59749 RVA: 0x00213DB2 File Offset: 0x00211FB2
		[UsedImplicitly]
		public void OnDisable()
		{
			this.method_1(false);
			this.method_2(false);
		}

		// Token: 0x0600E966 RID: 59750 RVA: 0x00213DC2 File Offset: 0x00211FC2
		[UsedImplicitly]
		public void OnApplicationFocus(bool hasFocus)
		{
			if (hasFocus)
			{
				return;
			}
			this.method_1(false);
			this.method_2(false);
		}

		// Token: 0x0400B123 RID: 45347
		private readonly OnEventClass<bool> gclass1626_0 = new OnEventClass<bool>();

		// Token: 0x0400B124 RID: 45348
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private ToggleGroupEFT _toggleGroup;

		// Token: 0x0400B125 RID: 45349
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private List<GameObject> _disabledStateObjects;

		// Token: 0x0400B126 RID: 45350
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private List<GameObject> _onStateObjects;

		// Token: 0x0400B127 RID: 45351
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private List<GameObject> _onHoverStateObjects;

		// Token: 0x0400B128 RID: 45352
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private List<GameObject> _onPressedStateObjects;

		// Token: 0x0400B129 RID: 45353
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private List<GameObject> _offStateObjects;

		// Token: 0x0400B12A RID: 45354
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private List<GameObject> _offHoverStateObjects;

		// Token: 0x0400B12B RID: 45355
		[SerializeField]
		[UsedImplicitly(ImplicitUseKindFlags.Assign)]
		private List<GameObject> _offPressedStateObjects;

		// Token: 0x0400B12C RID: 45356
		private Dictionary<ToggleEFT.EToggleInternalState, List<GameObject>> dictionary_0;

		// Token: 0x0400B12D RID: 45357
		private bool bool_0;

		// Token: 0x0400B12E RID: 45358
		private bool bool_1;

		// Token: 0x0400B12F RID: 45359
		private bool bool_2;

		// Token: 0x0400B130 RID: 45360
		private bool bool_3;

		// Token: 0x02003417 RID: 13335
		[UsedImplicitly]
		public enum EToggleInternalState
		{
			// Token: 0x04011577 RID: 71031
			Disabled,
			// Token: 0x04011578 RID: 71032
			On,
			// Token: 0x04011579 RID: 71033
			OnHover,
			// Token: 0x0401157A RID: 71034
			OnPressed,
			// Token: 0x0401157B RID: 71035
			Off,
			// Token: 0x0401157C RID: 71036
			OffHover,
			// Token: 0x0401157D RID: 71037
			OffPressed
		}

		// Token: 0x02003418 RID: 13336
		[UsedImplicitly]
		public enum EToggleState
		{
			// Token: 0x0401157F RID: 71039
			Disabled,
			// Token: 0x04011580 RID: 71040
			On,
			// Token: 0x04011581 RID: 71041
			Off
		}
	}
}
