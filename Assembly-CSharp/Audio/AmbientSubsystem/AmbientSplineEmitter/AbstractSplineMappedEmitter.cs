using System;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter
{
	// Token: 0x02000B88 RID: 2952
	public abstract class AbstractSplineMappedEmitter : MonoBehaviour, GInterface110
	{
		// Token: 0x06005C89 RID: 23689 RVA: 0x001B6146 File Offset: 0x001B4346
		public void Awake()
		{
			this.OnAwake();
		}

		// Token: 0x06005C8A RID: 23690 RVA: 0x001B614E File Offset: 0x001B434E
		public virtual void OnAwake()
		{
		}

		// Token: 0x14000118 RID: 280
		// (add) Token: 0x06005C8B RID: 23691
		// (remove) Token: 0x06005C8C RID: 23692
		public abstract event Action StartEmit;

		// Token: 0x14000119 RID: 281
		// (add) Token: 0x06005C8D RID: 23693
		// (remove) Token: 0x06005C8E RID: 23694
		public abstract event Action Emitted;

		// Token: 0x1400011A RID: 282
		// (add) Token: 0x06005C8F RID: 23695
		// (remove) Token: 0x06005C90 RID: 23696
		public abstract event Action Stopped;

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06005C91 RID: 23697
		// (set) Token: 0x06005C92 RID: 23698
		public abstract Vector3 EmitterPosition { get; set; }

		// Token: 0x06005C93 RID: 23699
		public abstract void Translate(Vector3 position);

		// Token: 0x06005C94 RID: 23700
		public abstract void SetSpreadRange(Vector2 spreadRange);

		// Token: 0x06005C95 RID: 23701
		public abstract void UpdateSpread(float value);

		// Token: 0x06005C96 RID: 23702
		public abstract void UpdateSpatialBlend(float value);

		// Token: 0x06005C97 RID: 23703
		public abstract void ScaleMaxDistance(float value);

		// Token: 0x06005C98 RID: 23704
		public abstract void FadeOut(float fadeOutSec);

		// Token: 0x06005C99 RID: 23705
		public abstract void FadeIn(float fadeInSec);

		// Token: 0x06005C9A RID: 23706 RVA: 0x001B6150 File Offset: 0x001B4350
		public virtual void OnDestroy()
		{
		}

		// Token: 0x06005C9B RID: 23707 RVA: 0x001B6152 File Offset: 0x001B4352
		public AbstractSplineMappedEmitter()
		{
		}
	}
}
