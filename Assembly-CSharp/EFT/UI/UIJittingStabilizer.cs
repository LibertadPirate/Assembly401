using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F51 RID: 8017
	public class UIJittingStabilizer : MonoBehaviour
	{
		// Token: 0x0600F749 RID: 63305 RVA: 0x005ECDB4 File Offset: 0x005EAFB4
		public void Start()
		{
			UIJittingStabilizer.Class3149 @class = new UIJittingStabilizer.Class3149();
			this.ScrollRectCached = base.GetComponent<ScrollRect>();
			this.movementType_0 = this.ScrollRectCached.movementType;
			this.ScrollRectCached.onValueChanged.AddListener(new UnityAction<Vector2>(this.method_0));
			IEnumerable<RectTransform> componentsInChildren = base.GetComponentsInChildren<RectTransform>(true);
			@class.thisTransform = base.transform;
			Func<RectTransform, bool> predicate;
			if ((predicate = @class.func_0) == null)
			{
				predicate = (@class.func_0 = new Func<RectTransform, bool>(@class.method_0));
			}
			foreach (RectTransform rectTransform in componentsInChildren.Where(predicate))
			{
				this.ControlledElements.Add(new UIJittingStabilizer.JittedUiElement(rectTransform));
			}
		}

		// Token: 0x0600F74A RID: 63306 RVA: 0x0021EC41 File Offset: 0x0021CE41
		public void method_0(Vector2 arg0)
		{
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			if (!this.bool_0)
			{
				this.method_1();
				this.ScrollRectCached.movementType = this.movementType_0;
			}
		}

		// Token: 0x0600F74B RID: 63307 RVA: 0x0021EC70 File Offset: 0x0021CE70
		public void method_1()
		{
			this.float_0 = Time.realtimeSinceStartup + 3f;
		}

		// Token: 0x0600F74C RID: 63308 RVA: 0x0021EC83 File Offset: 0x0021CE83
		public bool method_2()
		{
			return Time.realtimeSinceStartup > this.float_0;
		}

		// Token: 0x0600F74D RID: 63309 RVA: 0x0021EC92 File Offset: 0x0021CE92
		public void OnEnable()
		{
			base.StartCoroutine(this.method_3());
		}

		// Token: 0x0600F74E RID: 63310 RVA: 0x0021ECA1 File Offset: 0x0021CEA1
		public void OnDisable()
		{
			base.StopAllCoroutines();
		}

		// Token: 0x0600F74F RID: 63311 RVA: 0x0021ECA9 File Offset: 0x0021CEA9
		public IEnumerator method_3()
		{
			UIJittingStabilizer.Class3150 @class = new UIJittingStabilizer.Class3150(0);
			@class.uijittingStabilizer_0 = this;
			return @class;
		}

		// Token: 0x0600F750 RID: 63312 RVA: 0x005ECE7C File Offset: 0x005EB07C
		public bool method_4()
		{
			Rect rect = new Rect(-UIJittingStabilizer.MinDeltaDistance, -UIJittingStabilizer.MinDeltaDistance, 1f + UIJittingStabilizer.MinDeltaDistance * 2f, 1f + UIJittingStabilizer.MinDeltaDistance * 2f);
			return rect.Contains(this.ScrollRectCached.normalizedPosition);
		}

		// Token: 0x0400BD66 RID: 48486
		public static float MinDeltaDistance = 0.01f;

		// Token: 0x0400BD67 RID: 48487
		public ScrollRect ScrollRectCached;

		// Token: 0x0400BD68 RID: 48488
		public List<UIJittingStabilizer.JittedUiElement> ControlledElements = new List<UIJittingStabilizer.JittedUiElement>();

		// Token: 0x0400BD69 RID: 48489
		private ScrollRect.MovementType movementType_0;

		// Token: 0x0400BD6A RID: 48490
		private bool bool_0;

		// Token: 0x0400BD6B RID: 48491
		private float float_0;

		// Token: 0x0200365E RID: 13918
		[Serializable]
		public class JittedUiElement
		{
			// Token: 0x06015117 RID: 86295 RVA: 0x0025CEE4 File Offset: 0x0025B0E4
			public JittedUiElement(RectTransform rectTransform)
			{
				this.GameObjectCached = rectTransform.gameObject;
				this.RectTransformCached = rectTransform;
				this.LastFramePosition = rectTransform.anchoredPosition;
			}

			// Token: 0x06015118 RID: 86296 RVA: 0x0070A17C File Offset: 0x0070837C
			public void UpdatePosition()
			{
				Vector2 anchoredPosition = this.RectTransformCached.anchoredPosition;
				float num = Vector2.Distance(anchoredPosition, this.LastFramePosition);
				if (!this.RectTransformCached.hasChanged)
				{
					this.IsJitted = false;
					this.LastFramePosition = anchoredPosition;
					return;
				}
				if (this.RectTransformCached.hasChanged && (this.IsJitted = (num > Mathf.Epsilon && num < UIJittingStabilizer.MinDeltaDistance)))
				{
					if (this.Stabilize)
					{
						this.RectTransformCached.anchoredPosition = this.LastFramePosition;
					}
					this.RectTransformCached.hasChanged = false;
					return;
				}
				this.LastFramePosition = anchoredPosition;
			}

			// Token: 0x04011D18 RID: 72984
			public GameObject GameObjectCached;

			// Token: 0x04011D19 RID: 72985
			public RectTransform RectTransformCached;

			// Token: 0x04011D1A RID: 72986
			public Vector2 LastFramePosition;

			// Token: 0x04011D1B RID: 72987
			public bool Stabilize = true;

			// Token: 0x04011D1C RID: 72988
			public bool IsJitted;
		}

		// Token: 0x0200365F RID: 13919
		[CompilerGenerated]
		[Serializable]
		public class Class3148
		{
			// Token: 0x0601511B RID: 86299 RVA: 0x0025CF26 File Offset: 0x0025B126
			public bool method_0(UIJittingStabilizer.JittedUiElement uiElement)
			{
				return uiElement.GameObjectCached && uiElement.GameObjectCached.activeInHierarchy;
			}

			// Token: 0x04011D1D RID: 72989
			public static readonly UIJittingStabilizer.Class3148 class3148_0 = new UIJittingStabilizer.Class3148();

			// Token: 0x04011D1E RID: 72990
			public static Func<UIJittingStabilizer.JittedUiElement, bool> func_0;
		}

		// Token: 0x02003660 RID: 13920
		[CompilerGenerated]
		public class Class3149
		{
			// Token: 0x0601511D RID: 86301 RVA: 0x0025CF4A File Offset: 0x0025B14A
			public bool method_0(RectTransform t)
			{
				return t.parent == this.thisTransform;
			}

			// Token: 0x04011D1F RID: 72991
			public Transform thisTransform;

			// Token: 0x04011D20 RID: 72992
			public Func<RectTransform, bool> func_0;
		}
	}
}
