using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000D9B RID: 3483
	public class DemoGUIMessage : MonoBehaviour
	{
		// Token: 0x06006B10 RID: 27408 RVA: 0x001BF6B3 File Offset: 0x001BD8B3
		public void OnGUI()
		{
			GUI.color = this.color;
			GUILayout.Label(this.text, Array.Empty<GUILayoutOption>());
			GUI.color = Color.white;
		}

		// Token: 0x04005DEC RID: 24044
		public string text;

		// Token: 0x04005DED RID: 24045
		public Color color = Color.white;
	}
}
