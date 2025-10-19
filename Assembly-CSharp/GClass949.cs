using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000840 RID: 2112
public abstract class GClass949
{
	// Token: 0x0600446B RID: 17515 RVA: 0x001A5302 File Offset: 0x001A3502
	public static int ActiveChildCount(this Transform transform)
	{
		return transform.Cast<Transform>().Count(new Func<Transform, bool>(GClass949.Class595.class595_0.method_0));
	}

	// Token: 0x0600446C RID: 17516 RVA: 0x0037C984 File Offset: 0x0037AB84
	public static void SetRectTransformParent(this RectTransform transform, RectTransform objectToCopy)
	{
		transform.SetParent(objectToCopy);
		transform.anchorMin = new Vector2(0f, 0f);
		transform.anchorMax = new Vector2(1f, 1f);
		transform.offsetMax = new Vector2(0f, 0f);
		transform.offsetMin = new Vector2(0f, 0f);
		Vector3 localPosition = transform.localPosition;
		localPosition = new Vector3(localPosition.x, localPosition.y, 0f);
		transform.localPosition = localPosition;
		transform.localScale = Vector3.one;
	}

	// Token: 0x0600446D RID: 17517 RVA: 0x001A532E File Offset: 0x001A352E
	public static void ResetTransform(this Transform target)
	{
		target.localPosition = Vector3.zero;
		target.localRotation = Quaternion.identity;
		target.localScale = Vector3.one;
	}

	// Token: 0x0600446E RID: 17518 RVA: 0x001A5351 File Offset: 0x001A3551
	public static void CopyValues(this Transform target, Vector3 position, Vector3 rotation, Vector3 scale)
	{
		target.localPosition = position;
		target.localRotation = Quaternion.Euler(rotation);
		target.localScale = scale;
	}

	// Token: 0x0600446F RID: 17519 RVA: 0x001A536D File Offset: 0x001A356D
	public static void CopyValues(this Transform target, Transform template)
	{
		target.localPosition = template.localPosition;
		target.localRotation = template.localRotation;
		target.localScale = template.localScale;
	}

	// Token: 0x06004470 RID: 17520 RVA: 0x001A5393 File Offset: 0x001A3593
	public static void CopyValuesWithDiff(this Transform target, Transform template, Vector3 diffPosition, Quaternion diffRotation)
	{
		target.localPosition = template.localPosition - diffPosition;
	}

	// Token: 0x06004471 RID: 17521 RVA: 0x001A53A7 File Offset: 0x001A35A7
	public static void CopyValues(this Transform target, Vector3 position, Quaternion rotation, Vector3 scale)
	{
		target.localPosition = position;
		target.localRotation = rotation;
		target.localScale = scale;
	}

	// Token: 0x06004472 RID: 17522 RVA: 0x001A53BE File Offset: 0x001A35BE
	public static void SetInCenter(this RectTransform transform)
	{
		transform.PlaceRelativeToCenter(Vector2.zero);
	}

	// Token: 0x06004473 RID: 17523 RVA: 0x0037CA20 File Offset: 0x0037AC20
	public static void PlaceRelativeToCenter(this RectTransform rectTransform, Vector2 relativePosition)
	{
		float num = 0.5f * (1f + relativePosition.x);
		float num2 = 0.5f * (1f + relativePosition.y);
		rectTransform.position = new Vector2((float)Screen.width * num, (float)Screen.height * num2);
		rectTransform.CorrectPositionResolution(rectTransform, default(MarginsStruct));
	}

	// Token: 0x06004474 RID: 17524 RVA: 0x0037CA84 File Offset: 0x0037AC84
	public static Rect GetGlobalBounds(this RectTransform rectTransform)
	{
		Rect rect = rectTransform.rect;
		Vector3 lossyScale = rectTransform.lossyScale;
		Vector3 v = rectTransform.TransformPoint(rect.xMin, rect.yMin, 0f).Divide(lossyScale);
		Vector2 size = rect.size;
		return new Rect(v, size);
	}

	// Token: 0x06004475 RID: 17525 RVA: 0x001A53CB File Offset: 0x001A35CB
	public static void Move(this Transform transform, Vector3 delta)
	{
		transform.localPosition += delta.Divide(transform.lossyScale);
	}

	// Token: 0x06004476 RID: 17526 RVA: 0x001A53EA File Offset: 0x001A35EA
	public static RectTransform RectTransform(this GameObject gameObject)
	{
		return gameObject.transform as RectTransform;
	}

	// Token: 0x06004477 RID: 17527 RVA: 0x001A53F7 File Offset: 0x001A35F7
	public static RectTransform RectTransform(this Component component)
	{
		return component.transform as RectTransform;
	}

	// Token: 0x06004478 RID: 17528 RVA: 0x0037CAD4 File Offset: 0x0037ACD4
	public static MarginsStruct GetDistanceToBorders(this RectTransform transform, RectTransform referenceTransform = null, MarginsStruct margins = default(MarginsStruct))
	{
		if (referenceTransform == null)
		{
			referenceTransform = transform;
		}
		Vector3 position = transform.position;
		Rect rect = transform.rect;
		Rect rect2 = referenceTransform.rect;
		margins = margins.Scale(transform.lossyScale);
		rect.Set(rect.x, rect.y, rect2.width, rect2.height);
		Rect rect3 = rect.Scale(transform.lossyScale);
		Vector2 vector = new Vector2(position.x + rect3.x, position.y + rect3.y);
		Vector2 vector2 = new Vector2(vector.x + rect3.width, vector.y + rect3.height);
		return new MarginsStruct(vector.x - margins.Left, (float)Screen.width - margins.Right - vector2.x, (float)Screen.height - margins.Top - vector2.y, vector.y - margins.Bottom);
	}

	// Token: 0x06004479 RID: 17529 RVA: 0x001A5404 File Offset: 0x001A3604
	public static void CorrectPositionResolution(this RectTransform transform, MarginsStruct margins = default(MarginsStruct))
	{
		transform.CorrectPositionResolution(transform, margins);
	}

	// Token: 0x0600447A RID: 17530 RVA: 0x0037CBE4 File Offset: 0x0037ADE4
	public static Vector2 GetTopLeftToPivotDelta(this RectTransform transform)
	{
		Vector2 b = new Vector2(0f, 1f) - transform.pivot;
		return transform.rect.size * b;
	}

	// Token: 0x0600447B RID: 17531 RVA: 0x0037CC20 File Offset: 0x0037AE20
	public static void CorrectPositionResolution(this RectTransform transform, RectTransform referenceTransform, MarginsStruct margins = default(MarginsStruct))
	{
		MarginsStruct distanceToBorders = transform.GetDistanceToBorders(referenceTransform, margins);
		Vector2 a = transform.position;
		if (distanceToBorders.Left.Negative())
		{
			a.x -= distanceToBorders.Left;
		}
		else if (distanceToBorders.Right.Negative())
		{
			a.x += distanceToBorders.Right;
		}
		if (distanceToBorders.Bottom.Negative())
		{
			a.y -= distanceToBorders.Bottom;
		}
		else if (distanceToBorders.Top.Negative())
		{
			a.y += distanceToBorders.Top;
		}
		Vector2 b = transform.GetTopLeftToPivotDelta() * transform.lossyScale;
		Vector2 vector = a + b;
		Vector2 a2 = new Vector2((float)Math.Round((double)vector.x), (float)Math.Round((double)vector.y));
		transform.position = a2 - b;
	}

	// Token: 0x0200251F RID: 9503
	[CompilerGenerated]
	[Serializable]
	public class Class595
	{
		// Token: 0x06011654 RID: 71252 RVA: 0x00234C1E File Offset: 0x00232E1E
		public bool method_0(Transform child)
		{
			return child.gameObject.activeSelf;
		}

		// Token: 0x0400DB00 RID: 56064
		public static readonly GClass949.Class595 class595_0 = new GClass949.Class595();

		// Token: 0x0400DB01 RID: 56065
		public static Func<Transform, bool> func_0;
	}
}
