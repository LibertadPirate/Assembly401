using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001F4F RID: 8015
public abstract class GClass3826
{
	// Token: 0x0600F73D RID: 63293 RVA: 0x005ECAC0 File Offset: 0x005EACC0
	public static Vector3 ClampMousePositionToScreenRect(this Vector3 mousePosition)
	{
		return new Vector3
		{
			x = Mathf.Clamp(mousePosition.x, 0f, (float)Screen.width),
			y = Mathf.Clamp(mousePosition.y, 0f, (float)Screen.height),
			z = mousePosition.z
		};
	}

	// Token: 0x0600F73E RID: 63294 RVA: 0x0021EB98 File Offset: 0x0021CD98
	public static bool GetIsScrollActive(this ScrollRect scroll)
	{
		return (scroll.verticalScrollbar != null && scroll.verticalScrollbar.isActiveAndEnabled) || (scroll.horizontalScrollbar != null && scroll.horizontalScrollbar.isActiveAndEnabled);
	}

	// Token: 0x0600F73F RID: 63295 RVA: 0x005ECB20 File Offset: 0x005EAD20
	public static void KeepChildInScrollViewPort(this ScrollRect scrollRect, RectTransform child, EMoveDirection moveDirection = EMoveDirection.None, Vector2 margin = default(Vector2))
	{
		Canvas.ForceUpdateCanvases();
		switch (moveDirection)
		{
		case EMoveDirection.None:
			break;
		case EMoveDirection.UpToDown:
			scrollRect.verticalNormalizedPosition = 0f;
			break;
		case EMoveDirection.DownToUp:
			scrollRect.verticalNormalizedPosition = 1f;
			break;
		case EMoveDirection.LeftToRight:
			scrollRect.horizontalNormalizedPosition = 0f;
			break;
		case EMoveDirection.RightToLeft:
			scrollRect.horizontalNormalizedPosition = 1f;
			break;
		default:
			throw new ArgumentOutOfRangeException("moveDirection", moveDirection, null);
		}
		Rect rect = scrollRect.viewport.rect;
		Vector2 min = rect.min;
		Vector2 max = rect.max;
		Vector2 vector = scrollRect.viewport.InverseTransformPoint(child.TransformPoint(child.rect.min));
		Vector2 vector2 = scrollRect.viewport.InverseTransformPoint(child.TransformPoint(child.rect.max));
		vector -= margin;
		vector2 += margin;
		Vector2 zero = Vector2.zero;
		bool flag = vector2.y - vector.y <= rect.height;
		if (vector2.y > max.y)
		{
			zero.y = vector2.y - max.y;
		}
		if (vector.x < min.x)
		{
			zero.x = vector.x - min.x;
		}
		if (vector2.x > max.x)
		{
			zero.x = vector2.x - max.x;
		}
		if (vector.y < min.y && flag)
		{
			zero.y = vector.y - min.y;
		}
		Vector3 direction = scrollRect.viewport.TransformDirection(zero);
		scrollRect.content.localPosition -= scrollRect.content.InverseTransformDirection(direction);
	}

	// Token: 0x0600F740 RID: 63296 RVA: 0x005ECD00 File Offset: 0x005EAF00
	public static Task<bool> TryShowDestroyItemsDialog(this IRaiseEvents operationResult)
	{
		GClass3826.Struct1166 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.operationResult = operationResult;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3826.Struct1166>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600F741 RID: 63297 RVA: 0x005ECD44 File Offset: 0x005EAF44
	public static Task<bool> TryShowDestroyItemsDialog(this Error operationError)
	{
		GClass1583 gclass = operationError as GClass1583;
		if (gclass == null)
		{
			return Task.FromResult<bool>(false);
		}
		GClass3834 gclass2;
		return ItemUiContext.Instance.ShowScrolledMessageWindow(out gclass2, GClass1583.GetFullLocalizedDescription(gclass.LimitedItems), "InventoryWarning/ItemsToBeDestroyed".Localized(null), true);
	}

	// Token: 0x0200365C RID: 13916
	[CompilerGenerated]
	public class Class3147
	{
		// Token: 0x06015111 RID: 86289 RVA: 0x0025CEB1 File Offset: 0x0025B0B1
		public void method_0(GEventArgs3 args)
		{
			this.method_3();
		}

		// Token: 0x06015112 RID: 86290 RVA: 0x0025CEB9 File Offset: 0x0025B0B9
		public void method_1(GEventArgs2 args)
		{
			this.method_3();
		}

		// Token: 0x06015113 RID: 86291 RVA: 0x0025CEC1 File Offset: 0x0025B0C1
		public void method_2(GEventArgs18 args)
		{
			this.method_3();
		}

		// Token: 0x06015114 RID: 86292 RVA: 0x0025CEC9 File Offset: 0x0025B0C9
		public void method_3()
		{
			this.messageContext.Close();
		}

		// Token: 0x04011D10 RID: 72976
		public GClass3834 messageContext;
	}
}
