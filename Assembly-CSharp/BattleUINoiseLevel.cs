using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020007F3 RID: 2035
public class BattleUINoiseLevel : MonoBehaviour
{
	// Token: 0x060042F9 RID: 17145 RVA: 0x001A4406 File Offset: 0x001A2606
	public void SetNoiseLevel(int index)
	{
		if (index >= 0 && index < this.Sprites.Length)
		{
			this.Image.sprite = this.Sprites[index];
			return;
		}
		Debug.LogErrorFormat("SetNoiseLevel with invalid index {0}", new object[]
		{
			index
		});
	}

	// Token: 0x040036B1 RID: 14001
	public Image Image;

	// Token: 0x040036B2 RID: 14002
	public Sprite[] Sprites;
}
