using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace EFT.UI
{
	// Token: 0x02001DEA RID: 7658
	public class VideoEnvironmentUIRoot : EnvironmentUIRoot
	{
		// Token: 0x0600EA9D RID: 60061 RVA: 0x005BA74C File Offset: 0x005B894C
		public override void Init(Camera alignmentCamera, IReadOnlyCollection<EEventType> events, bool isMain, ESessionMode sessionMode)
		{
			base.Init(alignmentCamera, events, isMain, sessionMode);
			if (this._videoHolderGameObject != null)
			{
				this._videoHolderGameObject.transform.SetParent(base.gameObject.transform.parent);
				this.videoPlayer_0 = this._videoHolderGameObject.GetComponentsInChildren<VideoPlayer>();
			}
		}

		// Token: 0x0600EA9E RID: 60062 RVA: 0x005BA7A4 File Offset: 0x005B89A4
		public void OnDestroy()
		{
			if (this.videoPlayer_0 != null)
			{
				foreach (VideoPlayer videoPlayer in this.videoPlayer_0)
				{
					if (!(videoPlayer == null))
					{
						videoPlayer.Stop();
						if (videoPlayer.targetTexture != null)
						{
							videoPlayer.targetTexture.Release();
						}
						UnityEngine.Object.Destroy(videoPlayer);
					}
				}
			}
			if (this._videoHolderGameObject != null)
			{
				UnityEngine.Object.Destroy(this._videoHolderGameObject);
			}
		}

		// Token: 0x0400B239 RID: 45625
		[SerializeField]
		private GameObject _videoHolderGameObject;

		// Token: 0x0400B23A RID: 45626
		private VideoPlayer[] videoPlayer_0;
	}
}
