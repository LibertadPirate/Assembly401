using System;
using EFT.UI.WeaponModding;
using UnityEngine;

// Token: 0x0200065D RID: 1629
public class PreviewPivot : MonoBehaviour
{
	// Token: 0x060036DA RID: 14042 RVA: 0x00347888 File Offset: 0x00345A88
	public void AutoAdjustPivot()
	{
		this.pivotPosition = WeaponPreview.GetBounds(base.gameObject).center;
	}

	// Token: 0x04002B71 RID: 11121
	public Vector3 pivotPosition = Vector3.zero;

	// Token: 0x04002B72 RID: 11122
	public Quaternion pivotRotation = Quaternion.identity;

	// Token: 0x04002B73 RID: 11123
	public Vector3 scale = Vector3.one;

	// Token: 0x04002B74 RID: 11124
	public Vector3 SpawnPosition = Vector3.zero;

	// Token: 0x04002B75 RID: 11125
	public PreviewPivot.IconSettings Icon = new PreviewPivot.IconSettings();

	// Token: 0x020023F4 RID: 9204
	[Serializable]
	public class IconSettings
	{
		// Token: 0x060112C5 RID: 70341 RVA: 0x006527E8 File Offset: 0x006509E8
		public void Apply(PreviewPivot.IconSettings newSettings)
		{
			this.position = newSettings.position;
			this.hasOffset = newSettings.hasOffset;
			this.rotation = newSettings.rotation;
			this.boundsScale = newSettings.boundsScale;
			this.perspective = newSettings.perspective;
			this.orthographic = newSettings.orthographic;
			this.orthographicSize = newSettings.orthographicSize;
		}

		// Token: 0x0400D621 RID: 54817
		public Vector3 position;

		// Token: 0x0400D622 RID: 54818
		public bool hasOffset;

		// Token: 0x0400D623 RID: 54819
		public Quaternion rotation;

		// Token: 0x0400D624 RID: 54820
		public float boundsScale = 1f;

		// Token: 0x0400D625 RID: 54821
		public float perspective = 15f;

		// Token: 0x0400D626 RID: 54822
		public bool orthographic;

		// Token: 0x0400D627 RID: 54823
		public float orthographicSize = 10f;

		// Token: 0x0400D628 RID: 54824
		public Sprite overrideIcon;
	}
}
