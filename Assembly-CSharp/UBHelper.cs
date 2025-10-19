using System;
using UnityEngine;

// Token: 0x020006F9 RID: 1785
public class UBHelper : MonoBehaviour
{
	// Token: 0x06003ABF RID: 15039 RVA: 0x003549A0 File Offset: 0x00352BA0
	public static bool GroupHeader(string text, bool isExpanded)
	{
		Rect rect = GUILayoutUtility.GetRect(16f, 22f, UBHelper.class501_0.header);
		UBHelper.class501_0.Backup();
		UBHelper.class501_0.Apply();
		if (Event.current.type == EventType.Repaint)
		{
			UBHelper.class501_0.header.Draw(rect, text, isExpanded, isExpanded, isExpanded, isExpanded);
		}
		Event current = Event.current;
		if (current.type == EventType.MouseDown && rect.Contains(current.mousePosition))
		{
			isExpanded = !isExpanded;
			current.Use();
		}
		UBHelper.class501_0.Revert();
		return isExpanded;
	}

	// Token: 0x04002EF3 RID: 12019
	private static UBHelper.Class501 class501_0 = new UBHelper.Class501();

	// Token: 0x0200244A RID: 9290
	public class Class501
	{
		// Token: 0x060113D0 RID: 70608 RVA: 0x006546B0 File Offset: 0x006528B0
		public Class501()
		{
			this.header.font = new GUIStyle("Label").font;
		}

		// Token: 0x060113D1 RID: 70609 RVA: 0x00654704 File Offset: 0x00652904
		public void Backup()
		{
			this.RectOffset_0 = UBHelper.class501_0.header.border;
			this.Float_0 = UBHelper.class501_0.header.fixedHeight;
			this.Vector2_0 = UBHelper.class501_0.header.contentOffset;
			this.TextAnchor_0 = UBHelper.class501_0.header.alignment;
			this.FontStyle_0 = UBHelper.class501_0.header.fontStyle;
			this.Int_0 = UBHelper.class501_0.header.fontSize;
		}

		// Token: 0x060113D2 RID: 70610 RVA: 0x00654790 File Offset: 0x00652990
		public void Apply()
		{
			UBHelper.class501_0.header.border = new RectOffset(7, 7, 4, 4);
			UBHelper.class501_0.header.fixedHeight = 22f;
			UBHelper.class501_0.header.contentOffset = new Vector2(20f, -2f);
			UBHelper.class501_0.header.alignment = TextAnchor.MiddleLeft;
			UBHelper.class501_0.header.fontStyle = FontStyle.Bold;
			UBHelper.class501_0.header.fontSize = 12;
		}

		// Token: 0x060113D3 RID: 70611 RVA: 0x00654818 File Offset: 0x00652A18
		public void Revert()
		{
			UBHelper.class501_0.header.border = this.RectOffset_0;
			UBHelper.class501_0.header.fixedHeight = this.Float_0;
			UBHelper.class501_0.header.contentOffset = this.Vector2_0;
			UBHelper.class501_0.header.alignment = this.TextAnchor_0;
			UBHelper.class501_0.header.fontStyle = this.FontStyle_0;
			UBHelper.class501_0.header.fontSize = this.Int_0;
		}

		// Token: 0x0400D71A RID: 55066
		public GUIStyle header = "ShurikenModuleTitle";

		// Token: 0x0400D71B RID: 55067
		public GUIStyle headerArrow = "AC RightArrow";

		// Token: 0x0400D71C RID: 55068
		[NonSerialized]
		public RectOffset RectOffset_0;

		// Token: 0x0400D71D RID: 55069
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400D71E RID: 55070
		[NonSerialized]
		public Vector2 Vector2_0;

		// Token: 0x0400D71F RID: 55071
		[NonSerialized]
		public TextAnchor TextAnchor_0;

		// Token: 0x0400D720 RID: 55072
		[NonSerialized]
		public FontStyle FontStyle_0;

		// Token: 0x0400D721 RID: 55073
		[NonSerialized]
		public int Int_0;
	}
}
