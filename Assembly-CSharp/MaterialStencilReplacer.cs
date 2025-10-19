using System;
using System.IO;
using UnityEngine;

// Token: 0x02000875 RID: 2165
public class MaterialStencilReplacer : MonoBehaviour
{
	// Token: 0x04003A7C RID: 14972
	[HideInInspector]
	public int StencilType;

	// Token: 0x04003A7D RID: 14973
	public SearchOption SearchOption = SearchOption.AllDirectories;
}
