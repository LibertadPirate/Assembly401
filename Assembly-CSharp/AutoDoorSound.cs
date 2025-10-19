using System;
using UnityEngine;

// Token: 0x0200077A RID: 1914
public class AutoDoorSound : MonoBehaviour
{
	// Token: 0x06003FAB RID: 16299 RVA: 0x0036B028 File Offset: 0x00369228
	public void OnStartOpen()
	{
		if (this._openClip == null)
		{
			return;
		}
		Vector3 position = base.transform.position;
		float distance = CameraClass.Instance.Distance(position);
		BetterSource betterSource = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(position, this._openClip, distance, BetterAudio.AudioSourceGroupType.InteractiveObjects, 15, 1f, EOcclusionTest.None, null, false);
		if (betterSource == null)
		{
			return;
		}
		betterSource.SetBaseVolume(this._volume);
	}

	// Token: 0x06003FAC RID: 16300 RVA: 0x0036B094 File Offset: 0x00369294
	public void OnStartClose()
	{
		if (this._closeClip == null)
		{
			return;
		}
		Vector3 position = base.transform.position;
		float distance = CameraClass.Instance.Distance(position);
		BetterSource betterSource = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(position, this._closeClip, distance, BetterAudio.AudioSourceGroupType.InteractiveObjects, 15, 1f, EOcclusionTest.None, null, false);
		if (betterSource == null)
		{
			return;
		}
		betterSource.SetBaseVolume(this._volume);
	}

	// Token: 0x040033F8 RID: 13304
	[SerializeField]
	private AudioClip _openClip;

	// Token: 0x040033F9 RID: 13305
	[SerializeField]
	private AudioClip _closeClip;

	// Token: 0x040033FA RID: 13306
	[SerializeField]
	[Range(0f, 1f)]
	private float _volume;
}
