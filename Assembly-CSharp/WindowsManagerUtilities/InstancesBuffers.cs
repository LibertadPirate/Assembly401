using System;
using System.Collections.Generic;
using UnityEngine;

namespace WindowsManagerUtilities
{
	// Token: 0x0200097D RID: 2429
	[CreateAssetMenu(menuName = "Windows Manager/Instances Buffers")]
	public class InstancesBuffers : ScriptableObject
	{
		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06004FCA RID: 20426 RVA: 0x001AD0D6 File Offset: 0x001AB2D6
		public List<TexturesOffsets> TexturesOffsetsList
		{
			get
			{
				return this._texturesOffsets;
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06004FCB RID: 20427 RVA: 0x001AD0DE File Offset: 0x001AB2DE
		public int TexturesOffsetsCount
		{
			get
			{
				return this._texturesOffsetsCount;
			}
		}

		// Token: 0x06004FCC RID: 20428 RVA: 0x001AD0E6 File Offset: 0x001AB2E6
		public void Clear()
		{
			this._allTransforms.Clear();
			this._allBounds.Clear();
			this._meshIndex.Clear();
			this._texturesOffsets.Clear();
			this._texturesOffsetsCount = 0;
		}

		// Token: 0x06004FCD RID: 20429 RVA: 0x001AD11B File Offset: 0x001AB31B
		public void AddTextureOffsets(TexturesOffsets offsets)
		{
			this._texturesOffsets.Add(offsets);
			this._texturesOffsetsCount = this._texturesOffsets.Count;
		}

		// Token: 0x0400462A RID: 17962
		public List<Matrix4x4> _allTransforms = new List<Matrix4x4>();

		// Token: 0x0400462B RID: 17963
		public List<Vector3> _allBounds = new List<Vector3>();

		// Token: 0x0400462C RID: 17964
		public List<int> _meshIndex = new List<int>();

		// Token: 0x0400462D RID: 17965
		[SerializeField]
		private List<TexturesOffsets> _texturesOffsets = new List<TexturesOffsets>();

		// Token: 0x0400462E RID: 17966
		[SerializeField]
		private int _texturesOffsetsCount;
	}
}
