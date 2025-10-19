using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200078C RID: 1932
public class LightKeeperEyesBlinking : MonoBehaviour
{
	// Token: 0x06004010 RID: 16400 RVA: 0x0036C62C File Offset: 0x0036A82C
	public void Awake()
	{
		this.dictionary_0.Clear();
		for (int i = 0; i < this._headMesh.sharedMesh.blendShapeCount; i++)
		{
			int num = i;
			string blendShapeName = this._headMesh.sharedMesh.GetBlendShapeName(num);
			this.dictionary_0[blendShapeName] = num;
		}
		this.coroutine_0 = base.StartCoroutine(this.method_0());
	}

	// Token: 0x06004011 RID: 16401 RVA: 0x001A250B File Offset: 0x001A070B
	public void OnDestroy()
	{
		if (this.coroutine_0 != null)
		{
			base.StopCoroutine(this.coroutine_0);
			this.coroutine_0 = null;
		}
	}

	// Token: 0x06004012 RID: 16402 RVA: 0x001A2528 File Offset: 0x001A0728
	public IEnumerator method_0()
	{
		LightKeeperEyesBlinking.Class558 @class = new LightKeeperEyesBlinking.Class558(0);
		@class.lightKeeperEyesBlinking_0 = this;
		return @class;
	}

	// Token: 0x04003427 RID: 13351
	[SerializeField]
	private SkinnedMeshRenderer _headMesh;

	// Token: 0x04003428 RID: 13352
	[SerializeField]
	private LightKeeperEyeTargetFollower _eyeTargetFollower;

	// Token: 0x04003429 RID: 13353
	[SerializeField]
	private float minDelayBetweenBlinking;

	// Token: 0x0400342A RID: 13354
	[SerializeField]
	private float maxDelayBetweenBlinking;

	// Token: 0x0400342B RID: 13355
	[SerializeField]
	private float minBlinkTime;

	// Token: 0x0400342C RID: 13356
	[SerializeField]
	private float maxBlinkTime;

	// Token: 0x0400342D RID: 13357
	[SerializeField]
	private float minTimeForClosedEyes;

	// Token: 0x0400342E RID: 13358
	[SerializeField]
	private float maxTimeForClosedEyes;

	// Token: 0x0400342F RID: 13359
	[SerializeField]
	private string leftEyeBlinkShape;

	// Token: 0x04003430 RID: 13360
	[SerializeField]
	private string rightEyeBlinkShape;

	// Token: 0x04003431 RID: 13361
	private Dictionary<string, int> dictionary_0 = new Dictionary<string, int>();

	// Token: 0x04003432 RID: 13362
	private Coroutine coroutine_0;

	// Token: 0x04003433 RID: 13363
	private WaitForSeconds waitForSeconds_0 = new WaitForSeconds(1f);
}
